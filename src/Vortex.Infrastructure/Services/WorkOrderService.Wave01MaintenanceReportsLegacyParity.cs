using System;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Vortex.Application.Dtos;
using Vortex.Common.Results;

namespace Vortex.Infrastructure.Services;

public partial class WorkOrderService
{
    public async Task<Result<WeeklyMaintenanceReportResultLegacyDto>> QueryWeeklyMaintenanceDetailReportLegacyAsync(
        int companyId,
        DateTime? startDateUtc = null,
        DateTime? endDateUtc = null,
        string? unitCode = null,
        CancellationToken ct = default)
    {
        if (companyId <= 0)
            return Result<WeeklyMaintenanceReportResultLegacyDto>.Failure("CompanyId debe ser mayor a 0.", "VALIDATION_ERROR");

        // Legacy default (brwReporteMtto.aspx.cs L36-37): 1st day of month .. Today
        var nowUtc = DateTime.UtcNow;
        var start = DateTime.SpecifyKind((startDateUtc ?? new DateTime(nowUtc.Year, nowUtc.Month, 1)).Date, DateTimeKind.Utc);
        var rawEnd = endDateUtc ?? nowUtc.Date;
        var end = DateTime.SpecifyKind(rawEnd.TimeOfDay == TimeSpan.Zero ? rawEnd.Date.AddDays(1).AddTicks(-1) : rawEnd, DateTimeKind.Utc);

        var query = _context.WorkOrders
            .IgnoreQueryFilters()
            .AsNoTracking()
            .Include(w => w.Costs)
            .Where(w => !w.IsDeleted && w.CompanyId == companyId && w.CreatedAtUtc >= start && w.CreatedAtUtc <= end);

        if (!string.IsNullOrWhiteSpace(unitCode))
        {
            var term = unitCode.Trim();
            query = query.Where(w => w.UnitEconomicNumber.Contains(term));
        }

        var rows = await query
            .OrderByDescending(w => w.CreatedAtUtc)
            .ThenByDescending(w => w.Id)
            .Select(w => new WeeklyMaintenanceDetailItemLegacyDto(
                w.Id,
                w.Folio,
                w.OrderType,
                w.Status,
                w.UnitId,
                w.UnitEconomicNumber,
                w.WorkshopName,
                w.Mileage,
                w.Costs != null ? w.Costs.LaborCost : 0m,
                w.Costs != null ? w.Costs.PartsCost : 0m,
                w.Costs != null ? w.Costs.EstimatedCost : 0m,
                w.FailureReported ?? string.Empty,
                w.CreatedAtUtc))
            .ToListAsync(ct);

        return Result<WeeklyMaintenanceReportResultLegacyDto>.Success(
            new WeeklyMaintenanceReportResultLegacyDto(
                companyId,
                start,
                end,
                rows.Count,
                rows.Sum(r => r.LaborCostMxn),
                rows.Sum(r => r.PartsCostMxn),
                rows.Sum(r => r.EstimatedCostMxn),
                rows));
    }

    public async Task<Result<MaintenanceByDayReportResultLegacyDto>> QueryMaintenanceByDayReportLegacyAsync(
        int companyId,
        DateTime? startDateUtc = null,
        DateTime? endDateUtc = null,
        CancellationToken ct = default)
    {
        if (companyId <= 0)
            return Result<MaintenanceByDayReportResultLegacyDto>.Failure("CompanyId debe ser mayor a 0.", "VALIDATION_ERROR");

        var nowUtc = DateTime.UtcNow;
        var start = DateTime.SpecifyKind((startDateUtc ?? new DateTime(nowUtc.Year, nowUtc.Month, 1)).Date, DateTimeKind.Utc);
        var rawEnd = endDateUtc ?? nowUtc.Date;
        var end = DateTime.SpecifyKind(rawEnd.TimeOfDay == TimeSpan.Zero ? rawEnd.Date.AddDays(1).AddTicks(-1) : rawEnd, DateTimeKind.Utc);

        var orders = await _context.WorkOrders
            .IgnoreQueryFilters()
            .AsNoTracking()
            .Include(w => w.Costs)
            .Where(w => !w.IsDeleted && w.CompanyId == companyId && w.CreatedAtUtc >= start && w.CreatedAtUtc <= end)
            .ToListAsync(ct);

        var items = orders
            .GroupBy(w => w.CreatedAtUtc.Date)
            .OrderByDescending(g => g.Key)
            .Select(g => new MaintenanceByDayItemLegacyDto(
                DateTime.SpecifyKind(g.Key, DateTimeKind.Utc),
                g.Count(),
                g.Sum(o => o.Costs?.LaborCost ?? 0m),
                g.Sum(o => o.Costs?.PartsCost ?? 0m),
                g.Sum(o => (o.Costs?.LaborCost ?? 0m) + (o.Costs?.PartsCost ?? 0m))))
            .ToList();

        return Result<MaintenanceByDayReportResultLegacyDto>.Success(
            new MaintenanceByDayReportResultLegacyDto(
                companyId,
                start,
                end,
                items.Count,
                items.Sum(i => i.WorkOrdersCount),
                items.Sum(i => i.TotalCostMxn),
                items));
    }

    public async Task<Result<MaintenanceByUnitReportResultLegacyDto>> QueryMaintenanceByUnitReportLegacyAsync(
        int companyId,
        DateTime? startDateUtc = null,
        DateTime? endDateUtc = null,
        string? unitCode = null,
        CancellationToken ct = default)
    {
        if (companyId <= 0)
            return Result<MaintenanceByUnitReportResultLegacyDto>.Failure("CompanyId debe ser mayor a 0.", "VALIDATION_ERROR");

        var nowUtc = DateTime.UtcNow;
        var start = DateTime.SpecifyKind((startDateUtc ?? new DateTime(nowUtc.Year, nowUtc.Month, 1)).Date, DateTimeKind.Utc);
        var rawEnd = endDateUtc ?? nowUtc.Date;
        var end = DateTime.SpecifyKind(rawEnd.TimeOfDay == TimeSpan.Zero ? rawEnd.Date.AddDays(1).AddTicks(-1) : rawEnd, DateTimeKind.Utc);

        var query = _context.WorkOrders
            .IgnoreQueryFilters()
            .AsNoTracking()
            .Include(w => w.Costs)
            .Where(w => !w.IsDeleted && w.CompanyId == companyId && w.CreatedAtUtc >= start && w.CreatedAtUtc <= end);

        if (!string.IsNullOrWhiteSpace(unitCode))
        {
            var term = unitCode.Trim();
            query = query.Where(w => w.UnitEconomicNumber.Contains(term));
        }

        var orders = await query.ToListAsync(ct);

        var items = orders
            .GroupBy(w => new { w.UnitId, w.UnitEconomicNumber })
            .OrderByDescending(g => g.Sum(o => (o.Costs?.LaborCost ?? 0m) + (o.Costs?.PartsCost ?? 0m)))
            .Select(g => new MaintenanceByUnitItemLegacyDto(
                g.Key.UnitId,
                g.Key.UnitEconomicNumber,
                g.Count(),
                g.Sum(o => o.Costs?.LaborCost ?? 0m),
                g.Sum(o => o.Costs?.PartsCost ?? 0m),
                g.Sum(o => (o.Costs?.LaborCost ?? 0m) + (o.Costs?.PartsCost ?? 0m)),
                g.Max(o => o.CreatedAtUtc)))
            .ToList();

        return Result<MaintenanceByUnitReportResultLegacyDto>.Success(
            new MaintenanceByUnitReportResultLegacyDto(
                companyId,
                start,
                end,
                items.Count,
                items.Sum(i => i.WorkOrdersCount),
                items.Sum(i => i.TotalCostMxn),
                items));
    }
}
