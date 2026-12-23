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
    public async Task<Result<MaintenanceIncidentsTrackingReportWave03Dto>> QueryMaintenanceIncidentsTrackingWave03Async(
        int companyId,
        string? unitCode = null,
        string? status = null,
        DateTime? startDateUtc = null,
        DateTime? endDateUtc = null,
        CancellationToken ct = default)
    {
        if (companyId <= 0)
            return Result<MaintenanceIncidentsTrackingReportWave03Dto>.Failure("CompanyId debe ser mayor a 0.", "VALIDATION_ERROR");

        var query = _context.WorkOrders
            .IgnoreQueryFilters()
            .AsNoTracking()
            .Include(w => w.Costs)
            .Where(w => !w.IsDeleted && w.CompanyId == companyId && w.OrderType == "CORRECTIVO");

        if (!string.IsNullOrWhiteSpace(unitCode))
            query = query.Where(w => w.UnitEconomicNumber.Contains(unitCode.Trim()));

        if (!string.IsNullOrWhiteSpace(status))
            query = query.Where(w => w.Status == status.Trim());

        if (startDateUtc.HasValue)
        {
            var s = DateTime.SpecifyKind(startDateUtc.Value.Date, DateTimeKind.Utc);
            query = query.Where(w => w.CreatedAtUtc >= s);
        }

        if (endDateUtc.HasValue)
        {
            var e = DateTime.SpecifyKind(endDateUtc.Value.Date.AddDays(1).AddTicks(-1), DateTimeKind.Utc);
            query = query.Where(w => w.CreatedAtUtc <= e);
        }

        var rows = await query.OrderByDescending(w => w.CreatedAtUtc).ToListAsync(ct);
        var items = rows.Select(w => new MaintenanceIncidentTrackingItemWave03Dto(
            w.Id,
            w.Folio,
            w.OrderType,
            w.UnitEconomicNumber,
            w.WorkshopName,
            w.FailureReported,
            w.Costs?.EstimatedCost ?? 0m,
            w.Status,
            w.CreatedAtUtc)).ToList();

        var openCount = items.Count(i => !string.Equals(i.Status, "CERRADA", StringComparison.OrdinalIgnoreCase)
            && !string.Equals(i.Status, "CANCELADA", StringComparison.OrdinalIgnoreCase));

        return Result<MaintenanceIncidentsTrackingReportWave03Dto>.Success(
            new MaintenanceIncidentsTrackingReportWave03Dto(companyId, items.Count, openCount, items));
    }

    public async Task<Result<ExternalMaintenanceTrackingReportWave03Dto>> QueryExternalMaintenanceTrackingWave03Async(
        int companyId,
        string? workshopName = null,
        string? unitCode = null,
        string? status = null,
        CancellationToken ct = default)
    {
        if (companyId <= 0)
            return Result<ExternalMaintenanceTrackingReportWave03Dto>.Failure("CompanyId debe ser mayor a 0.", "VALIDATION_ERROR");

        var query = _context.WorkOrders
            .IgnoreQueryFilters()
            .AsNoTracking()
            .Include(w => w.Costs)
            .Where(w => !w.IsDeleted && w.CompanyId == companyId && w.OrderType == "EXTERNO");

        if (!string.IsNullOrWhiteSpace(workshopName))
            query = query.Where(w => w.WorkshopName.Contains(workshopName.Trim()));

        if (!string.IsNullOrWhiteSpace(unitCode))
            query = query.Where(w => w.UnitEconomicNumber.Contains(unitCode.Trim()));

        if (!string.IsNullOrWhiteSpace(status))
            query = query.Where(w => w.Status == status.Trim());

        var rows = await query.OrderByDescending(w => w.CreatedAtUtc).ToListAsync(ct);
        var items = rows.Select(w => new ExternalMaintenanceItemWave03Dto(
            w.Id,
            w.Folio,
            w.UnitEconomicNumber,
            w.WorkshopName,
            w.Costs?.LaborCost ?? 0m,
            w.Costs?.PartsCost ?? 0m,
            w.Costs?.EstimatedCost ?? 0m,
            w.Status,
            w.CreatedAtUtc)).ToList();

        return Result<ExternalMaintenanceTrackingReportWave03Dto>.Success(
            new ExternalMaintenanceTrackingReportWave03Dto(companyId, items.Count, items.Sum(i => i.EstimatedCost), items));
    }
}
