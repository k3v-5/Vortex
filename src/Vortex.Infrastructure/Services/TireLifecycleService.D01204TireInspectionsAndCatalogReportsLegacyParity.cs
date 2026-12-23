using System;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Vortex.Application.Dtos;
using Vortex.Common.Results;

namespace Vortex.Infrastructure.Services;

public partial class TireLifecycleService
{
    public async Task<Result<TireInspectionsReportResultLegacyDto>> QueryTireInspectionsReportLegacyAsync(
        int companyId,
        int? inspectionId = null,
        string? unitCode = null,
        string? tireEconomicNumber = null,
        string? positionCode = null,
        string? damageFilter = null,
        string? inspectorName = null,
        decimal? maxAverageDepthMm = null,
        DateTime? startDateUtc = null,
        DateTime? endDateUtc = null,
        CancellationToken ct = default)
    {
        if (companyId <= 0)
            return Result<TireInspectionsReportResultLegacyDto>.Failure("CompanyId debe ser mayor a 0.", "VALIDATION_ERROR");

        // Legacy default (brwReporteInspecciones.aspx.cs L25-26): Today-7d .. Today
        var nowUtc = DateTime.UtcNow;
        var start = DateTime.SpecifyKind((startDateUtc ?? nowUtc.AddDays(-7)).Date, DateTimeKind.Utc);
        var rawEnd = endDateUtc ?? nowUtc.Date;
        var end = DateTime.SpecifyKind(
            rawEnd.TimeOfDay == TimeSpan.Zero ? rawEnd.Date.AddDays(1).AddTicks(-1) : rawEnd,
            DateTimeKind.Utc);

        var query = _dbContext.TireLifecycleInspections
            .IgnoreQueryFilters()
            .AsNoTracking()
            .Where(i => !i.IsDeleted && i.CompanyId == companyId && i.InspectionDateUtc >= start && i.InspectionDateUtc <= end);

        if (inspectionId is > 0)
            query = query.Where(i => i.Id == inspectionId.Value);

        if (!string.IsNullOrWhiteSpace(unitCode))
        {
            var term = unitCode.Trim();
            query = query.Where(i => i.UnitEconomicNumber.Contains(term));
        }

        if (!string.IsNullOrWhiteSpace(tireEconomicNumber))
        {
            var term = tireEconomicNumber.Trim();
            query = query.Where(i => i.TireEconomicNumber.Contains(term));
        }

        if (!string.IsNullOrWhiteSpace(positionCode))
        {
            var term = positionCode.Trim();
            query = query.Where(i => i.PositionCode.Contains(term));
        }

        if (!string.IsNullOrWhiteSpace(damageFilter))
        {
            var term = damageFilter.Trim();
            query = query.Where(i => i.DamageNotes.Contains(term) || (i.HasDamage && term.Equals("DAÑO", StringComparison.OrdinalIgnoreCase)));
        }

        if (!string.IsNullOrWhiteSpace(inspectorName))
        {
            var term = inspectorName.Trim();
            query = query.Where(i => i.InspectorName.Contains(term));
        }

        if (maxAverageDepthMm.HasValue)
            query = query.Where(i => i.AverageDepthMm <= maxAverageDepthMm.Value);

        var items = await query
            .OrderByDescending(i => i.InspectionDateUtc)
            .ThenByDescending(i => i.Id)
            .Select(i => new TireInspectionReportItemLegacyDto(
                i.Id,
                i.UnitId,
                i.UnitEconomicNumber,
                i.TireId,
                i.TireEconomicNumber,
                i.PositionCode,
                i.PressurePsi,
                i.AverageDepthMm,
                i.DepthInternalMm,
                i.DepthCenterMm,
                i.DepthExternalMm,
                i.WearStatus,
                i.HasDamage,
                i.DamageNotes,
                i.InspectorName,
                i.InspectionDateUtc))
            .ToListAsync(ct);

        return Result<TireInspectionsReportResultLegacyDto>.Success(
            new TireInspectionsReportResultLegacyDto(
                companyId,
                start,
                end,
                items.Count,
                items.Count(x => x.HasDamage),
                items.Count(x => x.AverageDepthMm <= 3.0m),
                items));
    }

    public async Task<Result<TiresMasterReportResultLegacyDto>> QueryTiresMasterReportLegacyAsync(
        int companyId,
        int? tireId = null,
        string? warehouseName = null,
        string? economicNumber = null,
        string? status = null,
        string? treadPatternType = null,
        decimal? maxTreadDepthMm = null,
        decimal? minCost = null,
        DateTime? startDateUtc = null,
        DateTime? endDateUtc = null,
        CancellationToken ct = default)
    {
        if (companyId <= 0)
            return Result<TiresMasterReportResultLegacyDto>.Failure("CompanyId debe ser mayor a 0.", "VALIDATION_ERROR");

        // Legacy default (brwReporteLlantas.aspx.cs): Today-7d .. Today
        var nowUtc = DateTime.UtcNow;
        var start = DateTime.SpecifyKind((startDateUtc ?? nowUtc.AddDays(-7)).Date, DateTimeKind.Utc);
        var rawEnd = endDateUtc ?? nowUtc.Date;
        var end = DateTime.SpecifyKind(
            rawEnd.TimeOfDay == TimeSpan.Zero ? rawEnd.Date.AddDays(1).AddTicks(-1) : rawEnd,
            DateTimeKind.Utc);

        var query = _dbContext.TireMasters
            .IgnoreQueryFilters()
            .AsNoTracking()
            .Where(t => !t.IsDeleted && t.CompanyId == companyId && t.CreatedAtUtc >= start && t.CreatedAtUtc <= end);

        if (tireId is > 0)
            query = query.Where(t => t.Id == tireId.Value);

        if (!string.IsNullOrWhiteSpace(warehouseName))
        {
            var term = warehouseName.Trim();
            query = query.Where(t => t.WarehouseName.Contains(term));
        }

        if (!string.IsNullOrWhiteSpace(economicNumber))
        {
            var term = economicNumber.Trim();
            query = query.Where(t => t.EconomicNumber.Contains(term) || t.SerialNumber.Contains(term));
        }

        if (!string.IsNullOrWhiteSpace(status) && !string.Equals(status, "ALL", StringComparison.OrdinalIgnoreCase))
        {
            var st = status.Trim().ToUpperInvariant();
            query = query.Where(t => t.Status.ToUpper() == st);
        }

        if (!string.IsNullOrWhiteSpace(treadPatternType))
        {
            var term = treadPatternType.Trim();
            query = query.Where(t => t.TreadPatternType.Contains(term));
        }

        if (maxTreadDepthMm.HasValue)
            query = query.Where(t => t.CurrentTreadDepthMm <= maxTreadDepthMm.Value);

        if (minCost.HasValue)
            query = query.Where(t => t.TotalCost >= minCost.Value);

        var items = await query
            .OrderByDescending(t => t.CreatedAtUtc)
            .ThenByDescending(t => t.Id)
            .Select(t => new TireMasterReportItemLegacyDto(
                t.Id,
                t.Folio,
                t.EconomicNumber,
                t.SerialNumber,
                t.WarehouseName,
                t.BrandName,
                t.ModelName,
                t.SizeName,
                t.TireType,
                t.TreadPatternType,
                t.CurrentTreadDepthMm,
                t.TotalCost,
                t.Status,
                t.CurrentUnitEconomicNumber,
                t.CreatedAtUtc))
            .ToListAsync(ct);

        var avgDepth = items.Count > 0 ? Math.Round(items.Average(i => i.CurrentTreadDepthMm), 2) : 0m;
        return Result<TiresMasterReportResultLegacyDto>.Success(
            new TiresMasterReportResultLegacyDto(
                companyId,
                start,
                end,
                items.Count,
                items.Sum(i => i.TotalCostMxn),
                avgDepth,
                items));
    }
}
