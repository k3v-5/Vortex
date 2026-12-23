using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Vortex.Application.Dtos;
using Vortex.Application.Validators;
using Vortex.Common.Results;
using Vortex.Domain.Entities;

namespace Vortex.Infrastructure.Services;

public partial class FleetMasterService
{
    public async Task<Result<List<CarrierPermitDispatchLegacyDto>>> QueryCarrierPermitDispatchesLegacyAsync(
        int companyId,
        string? orderFolio = null,
        string? carrierName = null,
        CancellationToken ct = default)
    {
        if (companyId <= 0)
            return Result<List<CarrierPermitDispatchLegacyDto>>.Failure("CompanyId es obligatorio.", "VALIDATION_ERROR");

        var query = _context.CarrierPermitDispatchLegacyRecords
            .AsNoTracking()
            .Where(r => r.CompanyId == companyId);

        if (!string.IsNullOrWhiteSpace(orderFolio))
        {
            var f = orderFolio.Trim().ToUpperInvariant();
            query = query.Where(r => r.OrderFolio != null && r.OrderFolio.ToUpper().Contains(f));
        }

        if (!string.IsNullOrWhiteSpace(carrierName))
        {
            var c = carrierName.Trim().ToUpperInvariant();
            query = query.Where(r => r.CarrierName != null && r.CarrierName.ToUpper().Contains(c));
        }

        var rows = await query.OrderByDescending(r => r.Id).ToListAsync(ct);
        return Result<List<CarrierPermitDispatchLegacyDto>>.Success(
            rows.Select(MapCarrierPermitToDto).ToList());
    }

    public async Task<Result<CarrierPermitDispatchLegacyDto>> SaveCarrierPermitDispatchLegacyAsync(
        SaveCarrierPermitDispatchLegacyRequest request,
        CancellationToken ct = default)
    {
        var validation = await new SaveCarrierPermitDispatchLegacyRequestValidator().ValidateAsync(request, ct);
        if (!validation.IsValid)
            return Result<CarrierPermitDispatchLegacyDto>.Failure(validation.Errors[0].ErrorMessage, "VALIDATION_ERROR");

        var actor = string.IsNullOrWhiteSpace(request.User) ? "SYSTEM" : request.User.Trim();
        var folio = request.OrderFolio.Trim().ToUpperInvariant();
        var existing = await _context.CarrierPermitDispatchLegacyRecords
            .FirstOrDefaultAsync(r => r.CompanyId == request.CompanyId && r.OrderFolio == folio, ct);

        if (existing is null)
        {
            existing = new CarrierPermitDispatchLegacyRecord
            {
                CompanyId = request.CompanyId,
                OrderFolio = folio,
                CreatedBy = actor,
                CreatedAtUtc = DateTime.UtcNow
            };
            _context.CarrierPermitDispatchLegacyRecords.Add(existing);
        }

        existing.CarrierBeneficiaryId = request.CarrierBeneficiaryId;
        existing.CarrierName = request.CarrierName.Trim();
        existing.HasRoutes = request.HasRoutes;
        existing.AllowUndefinedDates = request.AllowUndefinedDates;
        existing.PickupDateUtc = request.PickupDateUtc.Date;
        existing.UnloadDateUtc = request.UnloadDateUtc.Date;
        existing.PurchaseOrderRef = (request.PurchaseOrderRef ?? string.Empty).Trim();
        existing.InstructionLetterFolio = (request.InstructionLetterFolio ?? string.Empty).Trim();
        existing.CarrierXmlAttached = request.CarrierXmlAttached;
        existing.UpdatedBy = actor;
        existing.UpdatedAtUtc = DateTime.UtcNow;

        await _context.SaveChangesAsync(ct);
        return Result<CarrierPermitDispatchLegacyDto>.Success(MapCarrierPermitToDto(existing));
    }

    public async Task<Result<CarrierPermitDispatchLegacyDto>> AssignInstructionLetterLegacyAsync(
        AssignInstructionLetterLegacyRequest request,
        CancellationToken ct = default)
    {
        if (request.CompanyId <= 0 || request.RecordId <= 0 || string.IsNullOrWhiteSpace(request.InstructionLetterFolio))
            return Result<CarrierPermitDispatchLegacyDto>.Failure("CompanyId, RecordId y Carta de Instrucciones son obligatorios.", "VALIDATION_ERROR");

        var row = await _context.CarrierPermitDispatchLegacyRecords
            .FirstOrDefaultAsync(r => r.CompanyId == request.CompanyId && r.Id == request.RecordId, ct);
        if (row is null)
            return Result<CarrierPermitDispatchLegacyDto>.Failure("Orden de permisionario no encontrada.", "NOT_FOUND");

        var letter = request.InstructionLetterFolio.Trim();
        if (!string.IsNullOrWhiteSpace(row.PurchaseOrderRef)
            && string.Equals(letter, row.PurchaseOrderRef.Trim(), StringComparison.OrdinalIgnoreCase))
        {
            return Result<CarrierPermitDispatchLegacyDto>.Failure(
                "Favor de revisar la Carta Instrucciones con el SUAT.",
                "SUAT_CONFLICT");
        }

        var duplicate = await _context.CarrierPermitDispatchLegacyRecords
            .AsNoTracking()
            .AnyAsync(r => r.CompanyId == request.CompanyId
                && r.Id != row.Id
                && r.InstructionLetterFolio.ToUpper() == letter.ToUpperInvariant(), ct);
        if (duplicate)
        {
            return Result<CarrierPermitDispatchLegacyDto>.Failure(
                $"La carta de instrucción {letter} ya se encuentra asignada",
                "DUPLICATE_INSTRUCTION_LETTER");
        }

        row.InstructionLetterFolio = letter;
        row.UpdatedBy = string.IsNullOrWhiteSpace(request.User) ? "SYSTEM" : request.User.Trim();
        row.UpdatedAtUtc = DateTime.UtcNow;

        await _context.SaveChangesAsync(ct);
        return Result<CarrierPermitDispatchLegacyDto>.Success(MapCarrierPermitToDto(row));
    }

    public async Task<Result<CarrierPermitDispatchLegacyDto>> DeleteCarrierXmlLegacyAsync(
        int companyId,
        int recordId,
        string? user = null,
        CancellationToken ct = default)
    {
        if (companyId <= 0 || recordId <= 0)
            return Result<CarrierPermitDispatchLegacyDto>.Failure("CompanyId y RecordId son obligatorios.", "VALIDATION_ERROR");

        var row = await _context.CarrierPermitDispatchLegacyRecords
            .FirstOrDefaultAsync(r => r.CompanyId == companyId && r.Id == recordId, ct);
        if (row is null)
            return Result<CarrierPermitDispatchLegacyDto>.Failure("Orden de permisionario no encontrada.", "NOT_FOUND");

        row.CarrierXmlAttached = false;
        row.UpdatedBy = string.IsNullOrWhiteSpace(user) ? "SYSTEM" : user.Trim();
        row.UpdatedAtUtc = DateTime.UtcNow;
        await _context.SaveChangesAsync(ct);

        return Result<CarrierPermitDispatchLegacyDto>.Success(MapCarrierPermitToDto(row));
    }

    public async Task<Result<CarrierPermitDispatchLegacyDto>> GenerateCarrierInstructionDispatchLegacyAsync(
        int companyId,
        int recordId,
        bool validateRoutesRule = true,
        string? user = null,
        CancellationToken ct = default)
    {
        if (companyId <= 0 || recordId <= 0)
            return Result<CarrierPermitDispatchLegacyDto>.Failure("CompanyId y RecordId son obligatorios.", "VALIDATION_ERROR");

        var row = await _context.CarrierPermitDispatchLegacyRecords
            .FirstOrDefaultAsync(r => r.CompanyId == companyId && r.Id == recordId, ct);
        if (row is null)
            return Result<CarrierPermitDispatchLegacyDto>.Failure("Orden de permisionario no encontrada.", "NOT_FOUND");

        if (validateRoutesRule && !row.HasRoutes)
            return Result<CarrierPermitDispatchLegacyDto>.Failure(
                "Para generar la carta de instrucciones debe agregar por lo menos una ruta.",
                "MISSING_ROUTES");

        if (!row.AllowUndefinedDates)
        {
            if (row.PickupDateUtc.Date > row.UnloadDateUtc.Date)
                return Result<CarrierPermitDispatchLegacyDto>.Failure(
                    "La fecha de Carga no debe ser mayor a la fecha de Descarga.",
                    "LOAD_DATE_AFTER_UNLOAD");

            if (row.PickupDateUtc.Date == row.UnloadDateUtc.Date)
                return Result<CarrierPermitDispatchLegacyDto>.Failure(
                    "La fecha de Carga no debe ser Igual a la fecha de Descarga.",
                    "LOAD_DATE_EQUALS_UNLOAD");
        }

        var nextAssignId = (await _context.CarrierPermitDispatchLegacyRecords
            .AsNoTracking()
            .Where(r => r.CompanyId == companyId && r.AssignmentId != null)
            .MaxAsync(r => (int?)r.AssignmentId, ct) ?? 9000) + 1;

        var actor = string.IsNullOrWhiteSpace(user) ? "SYSTEM" : user.Trim();
        row.AssignmentId = nextAssignId;
        row.CarrierUnitAssignedId = row.CarrierBeneficiaryId * 100 + (nextAssignId % 100);
        row.InstructionStatus = "GENERADA";
        row.UpdatedBy = actor;
        row.UpdatedAtUtc = DateTime.UtcNow;

        await _context.SaveChangesAsync(ct);
        return Result<CarrierPermitDispatchLegacyDto>.Success(MapCarrierPermitToDto(row));
    }

    private static CarrierPermitDispatchLegacyDto MapCarrierPermitToDto(CarrierPermitDispatchLegacyRecord r) => new(
        r.Id, r.CompanyId, r.OrderFolio, r.CarrierBeneficiaryId, r.CarrierName,
        r.HasRoutes, r.AllowUndefinedDates, r.PickupDateUtc, r.UnloadDateUtc,
        r.PurchaseOrderRef, r.InstructionLetterFolio, r.CarrierUnitAssignedId,
        r.CarrierXmlAttached, r.InstructionStatus, r.AssignmentId);
}
