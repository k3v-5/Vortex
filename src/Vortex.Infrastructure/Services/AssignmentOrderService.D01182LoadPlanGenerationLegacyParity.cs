using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Vortex.Application.Dtos;
using Vortex.Common.Results;
using Vortex.Domain.Entities;

namespace Vortex.Infrastructure.Services;

public partial class AssignmentOrderService
{
    public async Task<Result<List<LoadPlanOrderGenerationLegacyDto>>> QueryLoadPlanOrderGenerationLegacyAsync(
        int companyId,
        string? batchToken = null,
        string? agreementCode = null,
        string? originName = null,
        string? destinationName = null,
        string? bookingRef = null,
        string? trailerCode = null,
        string? unitCode = null,
        DateTime? startDateUtc = null,
        DateTime? endDateUtc = null,
        CancellationToken ct = default)
    {
        if (companyId <= 0)
            return Result<List<LoadPlanOrderGenerationLegacyDto>>.Failure("CompanyId es obligatorio.", "VALIDATION_ERROR");

        var query = _context.LoadPlanOrderGenerationLegacyRecords.AsNoTracking().Where(x => x.CompanyId == companyId);

        if (!string.IsNullOrWhiteSpace(batchToken))
            query = query.Where(x => x.BatchToken == batchToken.Trim());
        if (!string.IsNullOrWhiteSpace(agreementCode))
            query = query.Where(x => x.AgreementCode.ToUpper().Contains(agreementCode.Trim().ToUpperInvariant()));
        if (!string.IsNullOrWhiteSpace(originName))
            query = query.Where(x => x.OriginName.ToUpper().Contains(originName.Trim().ToUpperInvariant()));
        if (!string.IsNullOrWhiteSpace(destinationName))
            query = query.Where(x => x.DestinationName.ToUpper().Contains(destinationName.Trim().ToUpperInvariant()));
        if (!string.IsNullOrWhiteSpace(bookingRef))
            query = query.Where(x => x.BookingRef.ToUpper().Contains(bookingRef.Trim().ToUpperInvariant()));
        if (!string.IsNullOrWhiteSpace(trailerCode))
            query = query.Where(x => x.TrailerCode.ToUpper().Contains(trailerCode.Trim().ToUpperInvariant()));
        if (!string.IsNullOrWhiteSpace(unitCode))
            query = query.Where(x => x.UnitCode.ToUpper().Contains(unitCode.Trim().ToUpperInvariant()));
        if (startDateUtc.HasValue)
            query = query.Where(x => x.LoadAppointmentUtc >= startDateUtc.Value.Date);
        if (endDateUtc.HasValue)
            query = query.Where(x => x.LoadAppointmentUtc < endDateUtc.Value.Date.AddDays(1));

        var list = await query.OrderBy(x => x.LoadAppointmentUtc).ThenBy(x => x.Id).ToListAsync(ct);
        return Result<List<LoadPlanOrderGenerationLegacyDto>>.Success(list.Select(MapLoadPlanOrderDto).ToList());
    }

    public async Task<Result<GenerateLoadPlanOrdersResultLegacyDto>> GenerateLoadPlanOrdersLegacyAsync(
        GenerateLoadPlanOrdersLegacyRequest request,
        CancellationToken ct = default)
    {
        if (request.CompanyId <= 0)
            return Result<GenerateLoadPlanOrdersResultLegacyDto>.Failure("CompanyId es obligatorio.", "VALIDATION_ERROR");

        if (!request.SameDayMode && string.IsNullOrWhiteSpace(request.ExcludedDaysCsv))
            return Result<GenerateLoadPlanOrdersResultLegacyDto>.Failure("Seleccione al menos un día para generar los pedidos.", "MISSING_DAY_SELECTION");

        if (request.AgreementId <= 0)
            return Result<GenerateLoadPlanOrdersResultLegacyDto>.Failure("Seleccione un convenio.", "MISSING_AGREEMENT");

        if (request.ReplicaCount <= 0)
            return Result<GenerateLoadPlanOrdersResultLegacyDto>.Failure("La cantidad a generar debe ser mayor a 0.", "INVALID_REPLICA_COUNT");

        var trailerNorm = request.TrailerCode?.Trim().ToUpperInvariant() ?? string.Empty;
        var unitNorm = request.UnitCode?.Trim().ToUpperInvariant() ?? string.Empty;

        if (request.ValidateEquipmentCatalog && !string.IsNullOrEmpty(trailerNorm))
        {
            bool trailerExists = await _context.Units.AsNoTracking()
                .AnyAsync(u => u.CompanyId == request.CompanyId && u.EconomicNumber.ToUpper() == trailerNorm && u.UnitType.ToUpper() == "REMOLQUE", ct);
            if (!trailerExists)
                return Result<GenerateLoadPlanOrdersResultLegacyDto>.Failure("El remolque que ingresó no existe, verifique la información.", "TRAILER_NOT_FOUND");
        }

        if (request.ValidateEquipmentCatalog && !string.IsNullOrEmpty(unitNorm))
        {
            bool unitExists = await _context.Units.AsNoTracking()
                .AnyAsync(u => u.CompanyId == request.CompanyId && u.EconomicNumber.ToUpper() == unitNorm && u.UnitType.ToUpper() != "REMOLQUE", ct);
            if (!unitExists)
                return Result<GenerateLoadPlanOrdersResultLegacyDto>.Failure("La Unidad que ingresó no existe, verifique la información.", "UNIT_NOT_FOUND");
        }

        if (!request.IsEquipmentDispatchable)
            return Result<GenerateLoadPlanOrdersResultLegacyDto>.Failure(
                request.DispatchWarningMessage ?? "La unidad o remolque no está habilitado para despacho.",
                "EQUIPMENT_NOT_DISPATCHABLE");

        if (request.ValidateClientCredit && !request.ClientCreditValid)
            return Result<GenerateLoadPlanOrdersResultLegacyDto>.Failure(
                request.CreditValidationMessage ?? "El cliente excede el crédito disponible para generar pedidos.",
                "CREDIT_LIMIT_EXCEEDED");

        var batchToken = Guid.NewGuid().ToString("N");
        var step = request.IntervalStep > 0 ? request.IntervalStep : 1;
        var unit = request.IntervalUnit?.Trim().ToLowerInvariant() ?? "dias";
        var excludedDays = ParseExcludedDays(request.ExcludedDaysCsv);
        var duration = request.UnloadAppointmentUtc >= request.LoadAppointmentUtc
            ? request.UnloadAppointmentUtc - request.LoadAppointmentUtc
            : TimeSpan.FromHours(24);
        var currentLoad = request.LoadAppointmentUtc;
        var actor = string.IsNullOrWhiteSpace(request.PerformedBy) ? "SYSTEM" : request.PerformedBy.Trim();
        var created = new List<LoadPlanOrderGenerationLegacyRecord>(request.ReplicaCount);

        for (int i = 0; i < request.ReplicaCount; i++)
        {
            if (i > 0 && !request.SameDayMode)
            {
                currentLoad = unit switch
                {
                    "hrs" => currentLoad.AddHours(step),
                    "minutos" => currentLoad.AddMinutes(step),
                    _ => currentLoad.AddDays(step)
                };

                int guard = 0;
                while (excludedDays.Count < 7 && excludedDays.Contains(currentLoad.DayOfWeek) && guard++ < 14)
                    currentLoad = currentLoad.AddDays(1);
            }

            var rec = new LoadPlanOrderGenerationLegacyRecord
            {
                CompanyId = request.CompanyId,
                BatchToken = batchToken,
                AgreementId = request.AgreementId,
                AgreementCode = request.AgreementCode?.Trim().ToUpperInvariant() ?? string.Empty,
                ClientId = request.ClientId,
                ClientName = request.ClientName?.Trim() ?? string.Empty,
                OriginName = request.OriginName?.Trim() ?? string.Empty,
                DestinationName = request.DestinationName?.Trim() ?? string.Empty,
                TrailerCode = trailerNorm,
                UnitCode = unitNorm,
                LoadAppointmentUtc = currentLoad,
                UnloadAppointmentUtc = currentLoad.Add(duration),
                Status = "GENERADO",
                CreatedBy = actor
            };
            created.Add(rec);
            _context.LoadPlanOrderGenerationLegacyRecords.Add(rec);
        }

        await _context.SaveChangesAsync(ct);
        return Result<GenerateLoadPlanOrdersResultLegacyDto>.Success(new GenerateLoadPlanOrdersResultLegacyDto(
            batchToken, created.Count, created.Select(MapLoadPlanOrderDto).ToList()));
    }

    public async Task<Result<LoadPlanOrderGenerationLegacyDto>> SaveLoadPlanOrderInlineLegacyAsync(
        SaveLoadPlanOrderInlineLegacyRequest request,
        CancellationToken ct = default)
    {
        var rec = await _context.LoadPlanOrderGenerationLegacyRecords
            .FirstOrDefaultAsync(x => x.Id == request.Id && x.CompanyId == request.CompanyId, ct);
        if (rec is null)
            return Result<LoadPlanOrderGenerationLegacyDto>.Failure("Pedido no encontrado.", "NOT_FOUND");

        var err = await ApplyInlineOrderUpdateAsync(rec, request, ct);
        if (err is not null)
            return Result<LoadPlanOrderGenerationLegacyDto>.Failure(err.Value.Message, err.Value.Code);

        await _context.SaveChangesAsync(ct);
        return Result<LoadPlanOrderGenerationLegacyDto>.Success(MapLoadPlanOrderDto(rec));
    }

    public async Task<Result<List<LoadPlanOrderGenerationLegacyDto>>> SaveLoadPlanOrdersBatchLegacyAsync(
        SaveLoadPlanOrdersBatchLegacyRequest request,
        CancellationToken ct = default)
    {
        if (request.Items is null || request.Items.Count == 0)
            return Result<List<LoadPlanOrderGenerationLegacyDto>>.Failure("Sin registros por guardar.", "EMPTY_BATCH");

        var ids = request.Items.Select(i => i.Id).ToList();
        var records = await _context.LoadPlanOrderGenerationLegacyRecords
            .Where(x => x.CompanyId == request.CompanyId && ids.Contains(x.Id))
            .ToDictionaryAsync(x => x.Id, ct);

        foreach (var item in request.Items)
        {
            if (!records.TryGetValue(item.Id, out var rec))
                return Result<List<LoadPlanOrderGenerationLegacyDto>>.Failure($"Pedido {item.Id} no encontrado.", "NOT_FOUND");

            var err = await ApplyInlineOrderUpdateAsync(rec, item with { CompanyId = request.CompanyId, PerformedBy = item.PerformedBy ?? request.PerformedBy }, ct);
            if (err is not null)
                return Result<List<LoadPlanOrderGenerationLegacyDto>>.Failure(err.Value.Message, err.Value.Code);
        }

        await _context.SaveChangesAsync(ct);
        return Result<List<LoadPlanOrderGenerationLegacyDto>>.Success(records.Values.OrderBy(r => r.Id).Select(MapLoadPlanOrderDto).ToList());
    }

    public async Task<Result<int>> DeleteLoadPlanOrdersLegacyAsync(
        int companyId,
        IReadOnlyList<int> ids,
        string? user = null,
        CancellationToken ct = default)
    {
        if (ids is null || ids.Count == 0)
            return Result<int>.Failure("Debe seleccionar al menos un pedido.", "EMPTY_SELECTION");

        var records = await _context.LoadPlanOrderGenerationLegacyRecords
            .Where(x => x.CompanyId == companyId && ids.Contains(x.Id))
            .ToListAsync(ct);

        var actor = string.IsNullOrWhiteSpace(user) ? "SYSTEM" : user.Trim();
        foreach (var rec in records)
        {
            rec.IsDeleted = true;
            rec.DeletedAtUtc = DateTime.UtcNow;
            rec.DeletedBy = actor;
        }

        await _context.SaveChangesAsync(ct);
        return Result<int>.Success(records.Count);
    }

    private async Task<(string Code, string Message)?> ApplyInlineOrderUpdateAsync(
        LoadPlanOrderGenerationLegacyRecord rec, SaveLoadPlanOrderInlineLegacyRequest item, CancellationToken ct)
    {
        var booking = item.BookingRef?.Trim().ToUpperInvariant() ?? string.Empty;
        if (item.ValidateLoadRequired && string.IsNullOrWhiteSpace(booking))
            return ("EMPTY_LOAD_REFERENCE", "El Campo Load se encuentra vacio ");

        if (!item.IsEquipmentDispatchable)
            return ("EQUIPMENT_NOT_DISPATCHABLE", item.DispatchBlockingMessage ?? "El equipo no cumple reglas de despacho.");

        if (!string.IsNullOrEmpty(booking))
        {
            bool dup = await _context.LoadPlanOrderGenerationLegacyRecords.AsNoTracking()
                .AnyAsync(x => x.CompanyId == item.CompanyId && x.Id != rec.Id && x.BookingRef.ToUpper() == booking, ct);
            if (dup)
                return ("DUPLICATE_LOAD_CONFIRMATION", $"Load Confirmation '{booking}' ya existe en otro pedido.");
        }

        rec.LoadAppointmentUtc = item.LoadAppointmentUtc;
        rec.UnloadAppointmentUtc = item.UnloadAppointmentUtc;
        rec.CrossDateUtc = item.CrossDateUtc;
        rec.BookingRef = booking;
        rec.SealLow = item.SealLow?.Trim() ?? string.Empty;
        rec.SealHigh = item.SealHigh?.Trim() ?? string.Empty;
        rec.SealUltra = item.SealUltra?.Trim() ?? string.Empty;
        rec.PurchaseOrderRef = item.PurchaseOrderRef?.Trim() ?? string.Empty;
        rec.FolioOtm = item.FolioOtm?.Trim() ?? string.Empty;
        rec.TrailerCode = item.TrailerCode?.Trim().ToUpperInvariant() ?? rec.TrailerCode;
        rec.UnitCode = item.UnitCode?.Trim().ToUpperInvariant() ?? rec.UnitCode;
        rec.Status = "GUARDADO";
        rec.UpdatedAtUtc = DateTime.UtcNow;
        rec.UpdatedBy = string.IsNullOrWhiteSpace(item.PerformedBy) ? "SYSTEM" : item.PerformedBy.Trim();
        return null;
    }

    private static HashSet<DayOfWeek> ParseExcludedDays(string? csv)
    {
        var set = new HashSet<DayOfWeek>();
        if (string.IsNullOrWhiteSpace(csv)) return set;
        foreach (var raw in csv.Split(',', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries))
        {
            var token = raw.ToUpperInvariant();
            if (token is "0" or "DOMINGO" or "SUNDAY") set.Add(DayOfWeek.Sunday);
            else if (token is "1" or "LUNES" or "MONDAY") set.Add(DayOfWeek.Monday);
            else if (token is "2" or "MARTES" or "TUESDAY") set.Add(DayOfWeek.Tuesday);
            else if (token is "3" or "MIERCOLES" or "MIÉRCOLES" or "WEDNESDAY") set.Add(DayOfWeek.Wednesday);
            else if (token is "4" or "JUEVES" or "THURSDAY") set.Add(DayOfWeek.Thursday);
            else if (token is "5" or "VIERNES" or "FRIDAY") set.Add(DayOfWeek.Friday);
            else if (token is "6" or "SABADO" or "SÁBADO" or "SATURDAY") set.Add(DayOfWeek.Saturday);
        }
        return set;
    }

    private static LoadPlanOrderGenerationLegacyDto MapLoadPlanOrderDto(LoadPlanOrderGenerationLegacyRecord x) => new(
        x.Id, x.CompanyId, x.BatchToken, x.AgreementId, x.AgreementCode, x.ClientId, x.ClientName,
        x.OriginName, x.DestinationName, x.TrailerCode, x.UnitCode, x.LoadAppointmentUtc,
        x.UnloadAppointmentUtc, x.CrossDateUtc, x.BookingRef, x.SealLow, x.SealHigh,
        x.SealUltra, x.PurchaseOrderRef, x.FolioOtm, x.Status);
}
