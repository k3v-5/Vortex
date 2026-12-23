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

public partial class TreasuryService
{
    public async Task<Result<WeeklyCashFlowSummaryLegacyDto>> QueryWeeklyCashFlowForecastLegacyAsync(
        int companyId,
        string? filtro = null,
        string? flowType = null,
        string? certaintyLevel = null,
        string? status = null,
        int? weekYear = null,
        int? weekNumber = null,
        CancellationToken ct = default)
    {
        if (companyId <= 0)
            return Result<WeeklyCashFlowSummaryLegacyDto>.Failure("CompanyId es obligatorio.", "VALIDATION_ERROR");

        var query = _context.WeeklyCashFlowForecastRecords
            .AsNoTracking()
            .Where(x => !x.IsDeleted && x.CompanyId == companyId);

        if (!string.IsNullOrWhiteSpace(filtro))
        {
            var term = filtro.Trim();
            query = query.Where(x => x.Category.Contains(term) || x.Description.Contains(term));
        }

        if (!string.IsNullOrWhiteSpace(flowType) && !string.Equals(flowType, "TODOS", StringComparison.OrdinalIgnoreCase))
            query = query.Where(x => x.FlowType == flowType.Trim().ToUpperInvariant());

        if (!string.IsNullOrWhiteSpace(certaintyLevel) && !string.Equals(certaintyLevel, "TODOS", StringComparison.OrdinalIgnoreCase))
            query = query.Where(x => x.CertaintyLevel == certaintyLevel.Trim().ToUpperInvariant());

        if (!string.IsNullOrWhiteSpace(status) && !string.Equals(status, "TODOS", StringComparison.OrdinalIgnoreCase))
            query = query.Where(x => x.Status == status.Trim().ToUpperInvariant());

        if (weekYear is > 0)
            query = query.Where(x => x.WeekYear == weekYear.Value);

        if (weekNumber is > 0)
            query = query.Where(x => x.WeekNumber == weekNumber.Value);

        var rows = await query
            .OrderBy(x => x.WeekYear)
            .ThenBy(x => x.WeekNumber)
            .ThenBy(x => x.ForecastDateUtc)
            .ToListAsync(ct);

        var dtos = rows.Select(MapWeeklyCashFlowDto).ToList();
        var projectedInflow = dtos.Where(d => d.FlowType == "INGRESO").Sum(d => d.ProjectedAmount);
        var projectedOutflow = dtos.Where(d => d.FlowType == "EGRESO").Sum(d => d.ProjectedAmount);
        var realizedInflow = dtos.Where(d => d.FlowType == "INGRESO").Sum(d => d.RealizedAmount);
        var realizedOutflow = dtos.Where(d => d.FlowType == "EGRESO").Sum(d => d.RealizedAmount);
        var netProjected = projectedInflow - projectedOutflow;
        var netRealized = realizedInflow - realizedOutflow;

        return Result<WeeklyCashFlowSummaryLegacyDto>.Success(new WeeklyCashFlowSummaryLegacyDto(
            projectedInflow,
            projectedOutflow,
            netProjected,
            netRealized,
            netRealized - netProjected,
            dtos));
    }

    public async Task<Result<WeeklyCashFlowForecastLegacyDto>> UpsertWeeklyCashFlowForecastLegacyAsync(
        UpsertWeeklyCashFlowForecastLegacyRequest request,
        CancellationToken ct = default)
    {
        var val = await new UpsertWeeklyCashFlowForecastLegacyRequestValidator().ValidateAsync(request, ct);
        if (!val.IsValid)
            return Result<WeeklyCashFlowForecastLegacyDto>.Failure(string.Join("; ", val.Errors.Select(e => e.ErrorMessage)), "VALIDATION_ERROR");

        WeeklyCashFlowForecastRecord entity;
        if (request.Id > 0)
        {
            var existing = await _context.WeeklyCashFlowForecastRecords
                .FirstOrDefaultAsync(x => x.Id == request.Id && x.CompanyId == request.CompanyId && !x.IsDeleted, ct);
            if (existing == null)
                return Result<WeeklyCashFlowForecastLegacyDto>.Failure($"Proyección de flujo #{request.Id} no encontrada.", "NOT_FOUND");
            entity = existing;
        }
        else
        {
            entity = new WeeklyCashFlowForecastRecord
            {
                CompanyId = request.CompanyId,
                CreatedBy = string.IsNullOrWhiteSpace(request.User) ? "SYSTEM" : request.User.Trim()
            };
            _context.WeeklyCashFlowForecastRecords.Add(entity);
        }

        entity.ForecastDateUtc = request.ForecastDateUtc;
        entity.WeekYear = request.WeekYear;
        entity.WeekNumber = request.WeekNumber;
        entity.FlowType = request.FlowType.Trim().ToUpperInvariant();
        entity.Category = request.Category.Trim();
        entity.ProjectedAmount = decimal.Round(request.ProjectedAmount, 4);
        entity.RealizedAmount = decimal.Round(request.RealizedAmount, 4);
        entity.Variance = decimal.Round(entity.RealizedAmount - entity.ProjectedAmount, 4);
        entity.CertaintyLevel = request.CertaintyLevel.Trim().ToUpperInvariant();
        entity.Status = string.IsNullOrWhiteSpace(request.Status) ? "PROYECTADO" : request.Status.Trim().ToUpperInvariant();
        entity.Description = request.Description.Trim();
        entity.UpdatedBy = string.IsNullOrWhiteSpace(request.User) ? "SYSTEM" : request.User.Trim();

        await _context.SaveChangesAsync(ct);
        return Result<WeeklyCashFlowForecastLegacyDto>.Success(MapWeeklyCashFlowDto(entity));
    }

    private static WeeklyCashFlowForecastLegacyDto MapWeeklyCashFlowDto(WeeklyCashFlowForecastRecord r) => new(
        r.Id,
        r.CompanyId,
        r.ForecastDateUtc,
        r.WeekYear,
        r.WeekNumber,
        r.FlowType,
        r.Category,
        r.ProjectedAmount,
        r.RealizedAmount,
        r.Variance,
        r.CertaintyLevel,
        r.Status,
        r.Description);
}
