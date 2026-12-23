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

public partial class DriverTravelExpenseService
{
    private static readonly DateTime LegacySentinelCutoffUtc = new(1901, 1, 1, 0, 0, 0, DateTimeKind.Utc);

    public async Task<Result<TravelAllowanceRateScheduleDto>> SaveTravelAllowanceRateScheduleLegacyAsync(
        int companyId,
        SaveTravelAllowanceRateScheduleRequest request,
        string user,
        CancellationToken ct = default)
    {
        if (companyId <= 0 || string.IsNullOrWhiteSpace(request.ConceptName) || request.DailyAmount < 0)
            return Result<TravelAllowanceRateScheduleDto>.Failure("Concepto válido e importe diario no negativo son obligatorios.");

        var normalizedUser = string.IsNullOrWhiteSpace(user) ? "SYSTEM" : user.Trim();
        var appType = request.ApplicationType?.Trim().ToUpperInvariant() switch
        {
            "SALIDA_REGRESO" => "SALIDA_REGRESO",
            "HOSPEDAJE" => "HOSPEDAJE",
            _ => "DIARIO"
        };

        TravelAllowanceRateScheduleItem? entity;
        if (request.Id > 0)
        {
            entity = await _context.TravelAllowanceRateScheduleItems
                .FirstOrDefaultAsync(x => x.Id == request.Id && x.CompanyId == companyId && !x.IsDeleted, ct);
            if (entity is null)
                return Result<TravelAllowanceRateScheduleDto>.Failure("Tarifa de concepto de viático no encontrada.");

            entity.ConceptCode = string.IsNullOrWhiteSpace(request.ConceptCode) ? request.ConceptName.Trim().ToUpperInvariant() : request.ConceptCode.Trim().ToUpperInvariant();
            entity.ConceptName = request.ConceptName.Trim();
            entity.ApplicationType = appType;
            entity.RateType = string.IsNullOrWhiteSpace(request.RateType) ? "A" : request.RateType.Trim().ToUpperInvariant();
            entity.DailyAmount = request.DailyAmount;
            entity.EffectiveDateUtc = request.EffectiveDateUtc ?? DateTime.UtcNow.AddYears(1);
            entity.IsActive = request.IsActive;
            entity.UpdatedAtUtc = DateTime.UtcNow;
            entity.UpdatedBy = normalizedUser;
        }
        else
        {
            entity = new TravelAllowanceRateScheduleItem
            {
                CompanyId = companyId,
                ConceptCode = string.IsNullOrWhiteSpace(request.ConceptCode) ? request.ConceptName.Trim().ToUpperInvariant() : request.ConceptCode.Trim().ToUpperInvariant(),
                ConceptName = request.ConceptName.Trim(),
                ApplicationType = appType,
                RateType = string.IsNullOrWhiteSpace(request.RateType) ? "A" : request.RateType.Trim().ToUpperInvariant(),
                DailyAmount = request.DailyAmount,
                EffectiveDateUtc = request.EffectiveDateUtc ?? DateTime.UtcNow.AddYears(1),
                IsActive = request.IsActive,
                CreatedAtUtc = DateTime.UtcNow,
                CreatedBy = normalizedUser
            };
            _context.TravelAllowanceRateScheduleItems.Add(entity);
        }

        await _context.SaveChangesAsync(ct);
        return Result<TravelAllowanceRateScheduleDto>.Success(new TravelAllowanceRateScheduleDto(
            entity.Id, entity.CompanyId, entity.ConceptCode, entity.ConceptName,
            entity.ApplicationType, entity.RateType, entity.DailyAmount, entity.EffectiveDateUtc, entity.IsActive));
    }

    public async Task<Result<IReadOnlyList<TravelAllowanceRateScheduleDto>>> ListTravelAllowanceRateSchedulesLegacyAsync(
        int companyId,
        CancellationToken ct = default)
    {
        var rows = await _context.TravelAllowanceRateScheduleItems
            .AsNoTracking()
            .Where(x => x.CompanyId == companyId && !x.IsDeleted)
            .OrderBy(x => x.ConceptName)
            .ThenByDescending(x => x.Id)
            .Select(x => new TravelAllowanceRateScheduleDto(
                x.Id, x.CompanyId, x.ConceptCode, x.ConceptName,
                x.ApplicationType, x.RateType, x.DailyAmount, x.EffectiveDateUtc, x.IsActive))
            .ToListAsync(ct);

        return Result<IReadOnlyList<TravelAllowanceRateScheduleDto>>.Success(rows);
    }

    public async Task<Result<RecalculatedViaticoBalanceResultDto>> RecalculateViaticoRequestedBalanceLegacyAsync(
        int companyId,
        RecalculateViaticoBalanceRequest request,
        string user,
        CancellationToken ct = default)
    {
        var advance = await _context.DriverTravelAdvances
            .FirstOrDefaultAsync(a => a.Id == request.DriverTravelAdvanceId && a.CompanyId == companyId && !a.IsDeleted, ct);
        if (advance is null)
            return Result<RecalculatedViaticoBalanceResultDto>.Failure("Solicitud de viático no encontrada.");

        var mode = string.Equals(request.Mode?.Trim(), "SIN_RUTA", StringComparison.OrdinalIgnoreCase) ? "SIN_RUTA" : "CON_RUTA";
        var start = SanitizeLegacyDate(request.StartDateUtc ?? advance.DepartureDateUtc);
        var end = SanitizeLegacyDate(request.EndDateUtc ?? advance.EstimatedReturnDateUtc);
        var numDays = Math.Max(0, (int)(end.Date - start.Date).TotalDays);
        var normalizedUser = string.IsNullOrWhiteSpace(user) ? "SYSTEM" : user.Trim();

        var computedLines = await RebuildAllowanceLinesAsync(advance, companyId, mode, end, numDays, normalizedUser, ct);
        return Result<RecalculatedViaticoBalanceResultDto>.Success(new RecalculatedViaticoBalanceResultDto(
            advance.Id, mode, numDays, advance.RequestedAmount, computedLines));
    }

    public async Task<Result<GenerateReimbursementOrViaticoResultDto>> GenerateReimbursementOrViaticoRequestV3LegacyAsync(
        int companyId,
        GenerateReimbursementOrViaticoRequestV3 request,
        string user,
        CancellationToken ct = default)
    {
        if (companyId <= 0 || request.EmployeeId <= 0)
            return Result<GenerateReimbursementOrViaticoResultDto>.Failure("CompanyId y solicitante son obligatorios.");

        var normalizedUser = string.IsNullOrWhiteSpace(user) ? "SYSTEM" : user.Trim();
        var requestType = string.Equals(request.RequestType?.Trim(), "REEMBOLSOS", StringComparison.OrdinalIgnoreCase)
            ? "REEMBOLSOS"
            : "VIATICOS";
        var startDate = SanitizeLegacyDate(request.StartDateUtc);
        var endDate = SanitizeLegacyDate(request.EndDateUtc);
        var numDays = Math.Max(0, (int)(endDate.Date - startDate.Date).TotalDays);

        DriverTravelAdvance? advance;
        if (request.Id > 0)
        {
            advance = await _context.DriverTravelAdvances
                .FirstOrDefaultAsync(a => a.Id == request.Id && a.CompanyId == companyId && !a.IsDeleted, ct);
            if (advance is null)
                return Result<GenerateReimbursementOrViaticoResultDto>.Failure("Solicitud no encontrada.");

            advance.OperatorEmployeeId = request.EmployeeId;
            advance.OperatorName = request.EmployeeName;
            advance.DepartureDateUtc = startDate;
            advance.EstimatedReturnDateUtc = endDate;
            advance.Comments = request.Observations ?? advance.Comments;
            advance.ParentAdvanceId = request.RelatedViaticoId ?? advance.ParentAdvanceId;
            advance.UpdatedAtUtc = DateTime.UtcNow;
            advance.UpdatedBy = normalizedUser;
        }
        else
        {
            advance = new DriverTravelAdvance
            {
                CompanyId = companyId,
                Folio = $"VIA-{DateTime.UtcNow:yyyyMMdd}-{Guid.NewGuid().ToString("N")[..6].ToUpperInvariant()}",
                OperatorEmployeeId = request.EmployeeId,
                OperatorName = request.EmployeeName,
                UnitId = request.UnitId ?? 0,
                UnitEconomicNumber = request.UnitEconomicNumber ?? string.Empty,
                RequestDateUtc = SanitizeLegacyDate(request.ReimbursementDateUtc),
                DepartureDateUtc = startDate,
                EstimatedReturnDateUtc = endDate,
                Status = DriverAdvanceStatus.SOLICITADO,
                ParentAdvanceId = request.RelatedViaticoId,
                Comments = request.Observations,
                CreatedAtUtc = DateTime.UtcNow,
                CreatedBy = normalizedUser
            };
            _context.DriverTravelAdvances.Add(advance);
            await _context.SaveChangesAsync(ct);
        }

        string modeApplied = "NONE";
        int linesCreated = 0;

        if (requestType == "VIATICOS" && request.Flag == 2)
        {
            var existingLines = await _context.DriverTravelAdvanceAllowanceLines
                .CountAsync(l => l.CompanyId == companyId && l.DriverTravelAdvanceId == advance.Id && !l.IsDeleted, ct);

            if (existingLines == 0)
            {
                modeApplied = request.HasRouteExpenses ? "CON_RUTA" : "SIN_RUTA";
                var created = await RebuildAllowanceLinesAsync(advance, companyId, modeApplied, endDate, numDays, normalizedUser, ct);
                linesCreated = created.Count;
            }
        }
        else if (requestType == "REEMBOLSOS")
        {
            modeApplied = "REEMBOLSOS";
            var proofSum = await _context.TravelExpenseProofs
                .Where(p => p.CompanyId == companyId && p.DriverTravelAdvanceId == advance.Id && p.Status != ExpenseProofStatus.RECHAZADO)
                .SumAsync(p => (decimal?)p.TotalAmount, ct) ?? 0m;
            advance.RequestedAmount = proofSum;
            await _context.SaveChangesAsync(ct);
        }
        else
        {
            advance.RequestedAmount = await _context.DriverTravelAdvanceAllowanceLines
                .Where(l => l.CompanyId == companyId && l.DriverTravelAdvanceId == advance.Id && !l.IsDeleted)
                .SumAsync(l => (decimal?)l.LineAmount, ct) ?? advance.RequestedAmount;
            await _context.SaveChangesAsync(ct);
        }

        return Result<GenerateReimbursementOrViaticoResultDto>.Success(new GenerateReimbursementOrViaticoResultDto(
            advance.Id, advance.Folio, requestType, advance.RequestedAmount, modeApplied, linesCreated, advance.Status.ToString()));
    }

    private async Task<List<DriverTravelAdvanceAllowanceLineDto>> RebuildAllowanceLinesAsync(
        DriverTravelAdvance advance,
        int companyId,
        string mode,
        DateTime endDate,
        int numDays,
        string user,
        CancellationToken ct)
    {
        var existing = await _context.DriverTravelAdvanceAllowanceLines
            .Where(l => l.CompanyId == companyId && l.DriverTravelAdvanceId == advance.Id && !l.IsDeleted)
            .ToListAsync(ct);

        foreach (var old in existing)
        {
            old.Status = "ELIMINADO";
            old.IsDeleted = true;
            old.DeletedAtUtc = DateTime.UtcNow;
            old.DeletedBy = user;
        }

        var schedules = await _context.TravelAllowanceRateScheduleItems
            .AsNoTracking()
            .Where(s => s.CompanyId == companyId && !s.IsDeleted && s.IsActive && s.RateType == "A" && s.EffectiveDateUtc.Date >= endDate.Date)
            .OrderByDescending(s => s.Id)
            .ToListAsync(ct);

        var latestByConcept = schedules
            .GroupBy(s => s.ConceptCode, StringComparer.OrdinalIgnoreCase)
            .Select(g => g.First())
            .Where(s => mode != "SIN_RUTA" ||
                        string.Equals(s.ConceptName, "EFECTIVO", StringComparison.OrdinalIgnoreCase) ||
                        string.Equals(s.ConceptCode, "EFECTIVO", StringComparison.OrdinalIgnoreCase))
            .OrderBy(s => s.ConceptName)
            .ToList();

        var newEntities = new List<DriverTravelAdvanceAllowanceLine>();
        foreach (var item in latestByConcept)
        {
            var multiplier = item.ApplicationType switch
            {
                "DIARIO" => numDays == 0 ? 1 : numDays,
                "SALIDA_REGRESO" => 2,
                "HOSPEDAJE" => numDays == 0 ? 0 : Math.Max(0, numDays - 1),
                _ => numDays == 0 ? 1 : numDays
            };

            var line = new DriverTravelAdvanceAllowanceLine
            {
                CompanyId = companyId,
                DriverTravelAdvanceId = advance.Id,
                AllowanceRateScheduleItemId = item.Id,
                ConceptName = item.ConceptName,
                ApplicationType = item.ApplicationType,
                RateType = item.RateType,
                UnitRateAmount = item.DailyAmount,
                MultiplierDays = multiplier,
                LineAmount = decimal.Round(item.DailyAmount * multiplier, 2),
                EffectiveDateUtc = endDate,
                Status = "ACTIVO",
                CreatedAtUtc = DateTime.UtcNow,
                CreatedBy = user
            };
            newEntities.Add(line);
            _context.DriverTravelAdvanceAllowanceLines.Add(line);
        }

        advance.RequestedAmount = newEntities.Sum(l => l.LineAmount);
        advance.UpdatedAtUtc = DateTime.UtcNow;
        advance.UpdatedBy = user;
        await _context.SaveChangesAsync(ct);

        return newEntities.Select(l => new DriverTravelAdvanceAllowanceLineDto(
            l.Id, l.DriverTravelAdvanceId, l.ConceptName, l.ApplicationType, l.RateType,
            l.UnitRateAmount, l.MultiplierDays, l.LineAmount, l.EffectiveDateUtc, l.Status)).ToList();
    }

    private static DateTime SanitizeLegacyDate(DateTime? dt) =>
        dt.HasValue && dt.Value > LegacySentinelCutoffUtc ? dt.Value : DateTime.UtcNow;
}
