using System;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Vortex.Application.Dtos;
using Vortex.Common.Results;

namespace Vortex.Infrastructure.Services;

public partial class FreightOrderService
{
    public async Task<Result<OrdersTrackingReportWave03Dto>> QueryOrdersTrackingReportWave03Async(
        int companyId,
        string? folio = null,
        string? customerSearch = null,
        string? status = null,
        DateTime? startDateUtc = null,
        DateTime? endDateUtc = null,
        CancellationToken ct = default)
    {
        if (companyId <= 0)
            return Result<OrdersTrackingReportWave03Dto>.Failure("CompanyId debe ser mayor a 0.", "VALIDATION_ERROR");

        var query = _dbContext.CustomerFreightOrders
            .IgnoreQueryFilters()
            .AsNoTracking()
            .Where(o => !o.IsDeleted && o.CompanyId == companyId);

        if (!string.IsNullOrWhiteSpace(folio))
            query = query.Where(o => o.Folio.Contains(folio.Trim()));

        if (!string.IsNullOrWhiteSpace(customerSearch))
            query = query.Where(o => o.CustomerName.Contains(customerSearch.Trim()));

        if (startDateUtc.HasValue)
        {
            var s = DateTime.SpecifyKind(startDateUtc.Value.Date, DateTimeKind.Utc);
            query = query.Where(o => o.OrderDateUtc >= s);
        }

        if (endDateUtc.HasValue)
        {
            var e = DateTime.SpecifyKind(endDateUtc.Value.Date.AddDays(1).AddTicks(-1), DateTimeKind.Utc);
            query = query.Where(o => o.OrderDateUtc <= e);
        }

        var rows = await query.OrderByDescending(o => o.OrderDateUtc).ToListAsync(ct);

        if (!string.IsNullOrWhiteSpace(status))
            rows = rows.Where(o => string.Equals(o.Status.ToString(), status.Trim(), StringComparison.OrdinalIgnoreCase)).ToList();

        var items = rows.Select(o => new OrderTrackingItemWave03Dto(
            o.Id,
            o.Folio,
            o.CustomerName,
            o.OriginLocationName,
            o.DestinationLocationName,
            o.OrderDateUtc,
            o.ScheduledLoadingDateUtc,
            o.EstimatedDeliveryDateUtc,
            o.AssignmentOrderFolio,
            o.TotalAmount,
            o.Status.ToString())).ToList();

        return Result<OrdersTrackingReportWave03Dto>.Success(new OrdersTrackingReportWave03Dto(companyId, items.Count, items));
    }

    public async Task<Result<TripTrackingV2ReportWave03Dto>> QueryTripTrackingV2ReportWave03Async(
        int companyId,
        string? folio = null,
        string? containerNumber = null,
        string? status = null,
        CancellationToken ct = default)
    {
        if (companyId <= 0)
            return Result<TripTrackingV2ReportWave03Dto>.Failure("CompanyId debe ser mayor a 0.", "VALIDATION_ERROR");

        var query = _dbContext.CustomerFreightOrders
            .IgnoreQueryFilters()
            .AsNoTracking()
            .Where(o => !o.IsDeleted && o.CompanyId == companyId);

        if (!string.IsNullOrWhiteSpace(folio))
            query = query.Where(o => o.Folio.Contains(folio.Trim()) || o.AssignmentOrderFolio.Contains(folio.Trim()));

        if (!string.IsNullOrWhiteSpace(containerNumber))
            query = query.Where(o => o.ContainerNumber.Contains(containerNumber.Trim()));

        var rows = await query.OrderByDescending(o => o.OrderDateUtc).ToListAsync(ct);

        if (!string.IsNullOrWhiteSpace(status))
            rows = rows.Where(o => string.Equals(o.Status.ToString(), status.Trim(), StringComparison.OrdinalIgnoreCase)).ToList();

        var items = rows.Select(o => new TripTrackingV2ItemWave03Dto(
            o.Id,
            o.Folio,
            o.CustomerName,
            o.OriginLocationName,
            o.DestinationLocationName,
            o.ContainerNumber,
            o.ContainerType,
            o.Notes,
            o.AssignmentOrderFolio,
            o.AssignedTractorCode,
            o.AssignedDriverFullName,
            o.Status.ToString())).ToList();

        return Result<TripTrackingV2ReportWave03Dto>.Success(new TripTrackingV2ReportWave03Dto(companyId, items.Count, items));
    }

    public async Task<Result<UpdateTripTrackingLogisticsWave03Response>> UpdateTripTrackingLogisticsWave03Async(
        int companyId,
        int orderId,
        UpdateTripTrackingLogisticsWave03Request request,
        CancellationToken ct = default)
    {
        var order = await _dbContext.CustomerFreightOrders
            .IgnoreQueryFilters()
            .FirstOrDefaultAsync(o => !o.IsDeleted && o.CompanyId == companyId && o.Id == orderId, ct);

        if (order is null)
        {
            return Result<UpdateTripTrackingLogisticsWave03Response>.Failure(
                "El registro no fue actualizado, intente más tarde o llame a soporte por favor.",
                "NOT_FOUND");
        }

        if (!string.IsNullOrWhiteSpace(request.ContainerNumber))
            order.ContainerNumber = request.ContainerNumber.Trim();

        if (!string.IsNullOrWhiteSpace(request.ContainerType))
            order.ContainerType = request.ContainerType.Trim();

        if (!string.IsNullOrWhiteSpace(request.SealsOrYardNotes))
            order.Notes = request.SealsOrYardNotes.Trim();

        order.UpdatedBy = string.IsNullOrWhiteSpace(request.PerformedBy) ? "system" : request.PerformedBy.Trim();
        order.UpdatedAtUtc = DateTime.UtcNow;

        await _dbContext.SaveChangesAsync(ct);

        return Result<UpdateTripTrackingLogisticsWave03Response>.Success(
            new UpdateTripTrackingLogisticsWave03Response(order.Id, order.Folio, order.ContainerNumber, "Datos guardados correctamente"));
    }
}
