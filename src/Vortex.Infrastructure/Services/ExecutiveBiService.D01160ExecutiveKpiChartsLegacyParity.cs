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

public partial class ExecutiveBiService
{
    public async Task<Result<List<ExecutiveKpiChartBundleLegacyDto>>> QueryExecutiveKpiChartBundlesLegacyAsync(
        int companyId,
        string? storedProcedureKey = null,
        int? filterByUserId = null,
        CancellationToken ct = default)
    {
        if (companyId <= 0)
            return Result<List<ExecutiveKpiChartBundleLegacyDto>>.Failure("CompanyId es obligatorio.", "VALIDATION_ERROR");

        var query = _dbContext.ExecutiveKpiChartSeriesRecords
            .AsNoTracking()
            .Where(x => !x.IsDeleted && x.CompanyId == companyId);

        if (!string.IsNullOrWhiteSpace(storedProcedureKey))
        {
            var spKey = storedProcedureKey.Trim();
            query = query.Where(x => x.StoredProcedureKey == spKey);
        }

        if (filterByUserId is > 0)
        {
            var allowedCodes = await _dbContext.UserKpiChartAssignmentRecords
                .AsNoTracking()
                .Where(a => !a.IsDeleted && a.CompanyId == companyId && a.TargetUserId == filterByUserId.Value)
                .Select(a => a.KpiChartCode)
                .Distinct()
                .ToListAsync(ct);

            if (allowedCodes.Count == 0)
                return Result<List<ExecutiveKpiChartBundleLegacyDto>>.Success(new List<ExecutiveKpiChartBundleLegacyDto>());

            query = query.Where(x => allowedCodes.Contains(x.StoredProcedureKey));
        }

        var rows = await query
            .OrderBy(x => x.StoredProcedureKey)
            .ThenBy(x => x.DisplayOrder)
            .ToListAsync(ct);

        var bundles = rows
            .GroupBy(r => new { r.StoredProcedureKey, r.ChartTitle })
            .Select(g =>
            {
                var points = g.Select(p => new ExecutiveKpiChartSeriesPointLegacyDto(
                    p.Id,
                    p.CategoryLabel,
                    p.SeriesName,
                    p.MetricValue,
                    p.CurrencyCode,
                    p.PeriodLabel,
                    p.DisplayOrder)).ToList();

                return new ExecutiveKpiChartBundleLegacyDto(
                    g.Key.StoredProcedureKey,
                    g.Key.ChartTitle,
                    points.Sum(p => p.MetricValue),
                    points);
            })
            .ToList();

        return Result<List<ExecutiveKpiChartBundleLegacyDto>>.Success(bundles);
    }

    public async Task<Result<ExecutiveKpiChartSeriesPointLegacyDto>> UpsertExecutiveKpiChartSeriesLegacyAsync(
        UpsertExecutiveKpiChartSeriesLegacyRequest request,
        CancellationToken ct = default)
    {
        var val = await new UpsertExecutiveKpiChartSeriesLegacyRequestValidator().ValidateAsync(request, ct);
        if (!val.IsValid)
            return Result<ExecutiveKpiChartSeriesPointLegacyDto>.Failure(string.Join("; ", val.Errors.Select(e => e.ErrorMessage)), "VALIDATION_ERROR");

        ExecutiveKpiChartSeriesRecord entity;
        if (request.Id > 0)
        {
            var existing = await _dbContext.ExecutiveKpiChartSeriesRecords
                .FirstOrDefaultAsync(x => x.Id == request.Id && x.CompanyId == request.CompanyId && !x.IsDeleted, ct);
            if (existing == null)
                return Result<ExecutiveKpiChartSeriesPointLegacyDto>.Failure($"Serie KPI #{request.Id} no encontrada.", "NOT_FOUND");
            entity = existing;
        }
        else
        {
            entity = new ExecutiveKpiChartSeriesRecord
            {
                CompanyId = request.CompanyId,
                CreatedBy = "SYSTEM"
            };
            _dbContext.ExecutiveKpiChartSeriesRecords.Add(entity);
        }

        entity.StoredProcedureKey = request.StoredProcedureKey.Trim();
        entity.ChartTitle = request.ChartTitle.Trim();
        entity.CategoryLabel = request.CategoryLabel.Trim();
        entity.SeriesName = request.SeriesName.Trim();
        entity.MetricValue = decimal.Round(request.MetricValue, 4);
        entity.CurrencyCode = request.CurrencyCode.Trim().ToUpperInvariant();
        entity.PeriodLabel = request.PeriodLabel.Trim();
        entity.DisplayOrder = request.DisplayOrder;
        entity.UpdatedBy = "SYSTEM";

        await _dbContext.SaveChangesAsync(ct);
        return Result<ExecutiveKpiChartSeriesPointLegacyDto>.Success(new ExecutiveKpiChartSeriesPointLegacyDto(
            entity.Id,
            entity.CategoryLabel,
            entity.SeriesName,
            entity.MetricValue,
            entity.CurrencyCode,
            entity.PeriodLabel,
            entity.DisplayOrder));
    }
}
