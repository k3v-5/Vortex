using System;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Vortex.Application.Dtos;
using Vortex.Application.Validators;
using Vortex.Common.Results;
using Vortex.Domain.Entities;

namespace Vortex.Infrastructure.Services;

public partial class FreightOrderService
{
    public async Task<Result<OrderAmountModificationReportResultLegacyDto>> QueryOrderAmountModificationReportLegacyAsync(
        int companyId,
        DateTime? startDateUtc = null,
        DateTime? endDateUtc = null,
        int? orderId = null,
        string? customerName = null,
        string? bookingReference = null,
        string? containerNumber = null,
        string? origin = null,
        string? destination = null,
        CancellationToken ct = default)
    {
        if (companyId <= 0)
            return Result<OrderAmountModificationReportResultLegacyDto>.Failure("CompanyId debe ser mayor a 0.", "VALIDATION_ERROR");

        // Legacy default (brwReporteModificarImportePedidos.aspx.cs): Today-1d .. Today
        var nowUtc = DateTime.UtcNow;
        var start = DateTime.SpecifyKind((startDateUtc ?? nowUtc.AddDays(-1)).Date, DateTimeKind.Utc);
        var rawEnd = endDateUtc ?? nowUtc.Date;
        var end = DateTime.SpecifyKind(rawEnd.TimeOfDay == TimeSpan.Zero ? rawEnd.Date.AddDays(1).AddTicks(-1) : rawEnd, DateTimeKind.Utc);

        var query = _dbContext.CustomerFreightOrders
            .IgnoreQueryFilters()
            .AsNoTracking()
            .Where(o => !o.IsDeleted && o.CompanyId == companyId && o.OrderDateUtc >= start && o.OrderDateUtc <= end);

        if (orderId is > 0)
            query = query.Where(o => o.Id == orderId.Value);

        if (!string.IsNullOrWhiteSpace(customerName))
        {
            var term = customerName.Trim();
            query = query.Where(o => o.CustomerName.Contains(term));
        }

        if (!string.IsNullOrWhiteSpace(bookingReference))
        {
            var term = bookingReference.Trim();
            query = query.Where(o => o.BookingReference.Contains(term) || o.Folio.Contains(term));
        }

        if (!string.IsNullOrWhiteSpace(containerNumber))
        {
            var term = containerNumber.Trim();
            query = query.Where(o => o.ContainerNumber.Contains(term));
        }

        if (!string.IsNullOrWhiteSpace(origin))
        {
            var term = origin.Trim();
            query = query.Where(o => o.OriginLocationName.Contains(term));
        }

        if (!string.IsNullOrWhiteSpace(destination))
        {
            var term = destination.Trim();
            query = query.Where(o => o.DestinationLocationName.Contains(term));
        }

        var items = await query
            .OrderByDescending(o => o.OrderDateUtc)
            .ThenByDescending(o => o.Id)
            .Select(o => new OrderAmountModificationItemLegacyDto(
                o.Id,
                o.Folio,
                o.BookingReference,
                o.CustomerId,
                o.CustomerName,
                o.OriginLocationName,
                o.DestinationLocationName,
                o.ContainerNumber,
                o.FreightRateAmount,
                o.VatPercentage,
                o.VatAmount,
                o.VatRetentionPercentage,
                o.VatRetentionAmount,
                o.TotalAmount,
                o.OrderDateUtc,
                o.Status.ToString()))
            .ToListAsync(ct);

        return Result<OrderAmountModificationReportResultLegacyDto>.Success(
            new OrderAmountModificationReportResultLegacyDto(
                companyId,
                start,
                end,
                items.Count,
                items.Sum(i => i.FreightRateAmount),
                items.Sum(i => i.TotalAmount),
                items));
    }

    public async Task<Result<OrderAmountModificationItemLegacyDto>> ModifyOrderBillingAmountLegacyAsync(
        ModifyOrderBillingAmountLegacyRequest request,
        CancellationToken ct = default)
    {
        var validation = await new ModifyOrderBillingAmountLegacyRequestValidator().ValidateAsync(request, ct);
        if (!validation.IsValid)
            return Result<OrderAmountModificationItemLegacyDto>.Failure(validation.Errors[0].ErrorMessage, "VALIDATION_ERROR");

        var order = await _dbContext.CustomerFreightOrders
            .IgnoreQueryFilters()
            .FirstOrDefaultAsync(o => !o.IsDeleted && o.CompanyId == request.CompanyId && o.Id == request.OrderId, ct);

        if (order == null)
            return Result<OrderAmountModificationItemLegacyDto>.Failure("Pedido no encontrado.", "NOT_FOUND");

        var vatPct = request.VatPercentage ?? order.VatPercentage;
        var retPct = request.VatRetentionPercentage ?? order.VatRetentionPercentage;
        var vatAmt = Math.Round(request.NewFreightRateAmount * vatPct / 100m, 2);
        var retAmt = Math.Round(request.NewFreightRateAmount * retPct / 100m, 2);
        var total = request.NewFreightRateAmount + vatAmt - retAmt;

        order.FreightRateAmount = request.NewFreightRateAmount;
        order.VatPercentage = vatPct;
        order.VatAmount = vatAmt;
        order.VatRetentionPercentage = retPct;
        order.VatRetentionAmount = retAmt;
        order.TotalAmount = total;
        order.UpdatedAtUtc = DateTime.UtcNow;
        order.UpdatedBy = string.IsNullOrWhiteSpace(request.PerformedBy) ? "SYSTEM" : request.PerformedBy.Trim();
        await _dbContext.SaveChangesAsync(ct);

        return Result<OrderAmountModificationItemLegacyDto>.Success(
            new OrderAmountModificationItemLegacyDto(
                order.Id,
                order.Folio,
                order.BookingReference,
                order.CustomerId,
                order.CustomerName,
                order.OriginLocationName,
                order.DestinationLocationName,
                order.ContainerNumber,
                order.FreightRateAmount,
                order.VatPercentage,
                order.VatAmount,
                order.VatRetentionPercentage,
                order.VatRetentionAmount,
                order.TotalAmount,
                order.OrderDateUtc,
                order.Status.ToString()));
    }

    public async Task<Result<FreightOrdersOperationalReportResultLegacyDto>> QueryFreightOrdersOperationalReportLegacyAsync(
        int companyId,
        DateTime? startDateUtc = null,
        DateTime? endDateUtc = null,
        int? orderId = null,
        string? customerName = null,
        string? origin = null,
        string? destination = null,
        string? status = null,
        string? unitCode = null,
        string? trailerCode = null,
        string? containerNumber = null,
        string? bookingReference = null,
        bool? isFullTrip = null,
        bool? invoicedOnly = null,
        bool? undispatchedOnly = null,
        CancellationToken ct = default)
    {
        if (companyId <= 0)
            return Result<FreightOrdersOperationalReportResultLegacyDto>.Failure("CompanyId debe ser mayor a 0.", "VALIDATION_ERROR");

        // Legacy default (brwReportePedidos.aspx.cs): Today .. Today
        var nowUtc = DateTime.UtcNow;
        var start = DateTime.SpecifyKind((startDateUtc ?? nowUtc.Date).Date, DateTimeKind.Utc);
        var rawEnd = endDateUtc ?? nowUtc.Date;
        var end = DateTime.SpecifyKind(rawEnd.TimeOfDay == TimeSpan.Zero ? rawEnd.Date.AddDays(1).AddTicks(-1) : rawEnd, DateTimeKind.Utc);

        var query = _dbContext.CustomerFreightOrders
            .IgnoreQueryFilters()
            .AsNoTracking()
            .Where(o => !o.IsDeleted && o.CompanyId == companyId && o.OrderDateUtc >= start && o.OrderDateUtc <= end);

        if (orderId is > 0)
            query = query.Where(o => o.Id == orderId.Value);

        if (!string.IsNullOrWhiteSpace(customerName))
        {
            var term = customerName.Trim();
            query = query.Where(o => o.CustomerName.Contains(term));
        }

        if (!string.IsNullOrWhiteSpace(origin))
        {
            var term = origin.Trim();
            query = query.Where(o => o.OriginLocationName.Contains(term));
        }

        if (!string.IsNullOrWhiteSpace(destination))
        {
            var term = destination.Trim();
            query = query.Where(o => o.DestinationLocationName.Contains(term));
        }

        if (!string.IsNullOrWhiteSpace(unitCode))
        {
            var term = unitCode.Trim();
            query = query.Where(o => o.AssignedTractorCode.Contains(term));
        }

        if (!string.IsNullOrWhiteSpace(trailerCode))
        {
            var term = trailerCode.Trim();
            query = query.Where(o => o.AssignedTrailerCode.Contains(term));
        }

        if (!string.IsNullOrWhiteSpace(containerNumber))
        {
            var term = containerNumber.Trim();
            query = query.Where(o => o.ContainerNumber.Contains(term));
        }

        if (!string.IsNullOrWhiteSpace(bookingReference))
        {
            var term = bookingReference.Trim();
            query = query.Where(o => o.BookingReference.Contains(term) || o.Folio.Contains(term));
        }

        if (isFullTrip.HasValue)
            query = query.Where(o => o.IsFullTrip == isFullTrip.Value);

        if (invoicedOnly == true)
            query = query.Where(o => o.Status == FreightOrderStatus.Facturado || !string.IsNullOrEmpty(o.InvoiceFolio));

        if (undispatchedOnly == true)
            query = query.Where(o => !o.AssignmentOrderId.HasValue);

        var rows = await query.OrderByDescending(o => o.OrderDateUtc).ThenByDescending(o => o.Id).ToListAsync(ct);

        if (!string.IsNullOrWhiteSpace(status) && !string.Equals(status, "ALL", StringComparison.OrdinalIgnoreCase))
            rows = rows.Where(o => string.Equals(o.Status.ToString(), status.Trim(), StringComparison.OrdinalIgnoreCase)).ToList();

        var items = rows.Select(o => new FreightOrderOperationalReportItemLegacyDto(
            o.Id,
            o.Folio,
            o.BookingReference,
            o.CustomerId,
            o.CustomerName,
            o.OriginLocationName,
            o.DestinationLocationName,
            o.AssignedTractorCode,
            o.AssignedTrailerCode,
            o.ContainerNumber,
            o.IsFullTrip,
            o.FreightRateAmount,
            o.TotalAmount,
            o.InvoiceFolio,
            o.Status.ToString(),
            o.Notes,
            o.OrderDateUtc)).ToList();

        return Result<FreightOrdersOperationalReportResultLegacyDto>.Success(
            new FreightOrdersOperationalReportResultLegacyDto(
                companyId,
                start,
                end,
                items.Count,
                items.Sum(i => i.FreightRateAmount),
                items.Sum(i => i.TotalAmount),
                items));
    }

    public async Task<Result<FreightOrderOperationalReportItemLegacyDto>> SaveOrderDelayObservationLegacyAsync(
        SaveOrderDelayObservationLegacyRequest request,
        CancellationToken ct = default)
    {
        var validation = await new SaveOrderDelayObservationLegacyRequestValidator().ValidateAsync(request, ct);
        if (!validation.IsValid)
            return Result<FreightOrderOperationalReportItemLegacyDto>.Failure(validation.Errors[0].ErrorMessage, "VALIDATION_ERROR");

        var order = await _dbContext.CustomerFreightOrders
            .IgnoreQueryFilters()
            .FirstOrDefaultAsync(o => !o.IsDeleted && o.CompanyId == request.CompanyId && o.Id == request.OrderId, ct);

        if (order == null)
            return Result<FreightOrderOperationalReportItemLegacyDto>.Failure("Pedido no encontrado.", "NOT_FOUND");

        order.Notes = request.ObservationText.Trim();
        order.UpdatedAtUtc = DateTime.UtcNow;
        order.UpdatedBy = string.IsNullOrWhiteSpace(request.PerformedBy) ? "SYSTEM" : request.PerformedBy.Trim();
        await _dbContext.SaveChangesAsync(ct);

        return Result<FreightOrderOperationalReportItemLegacyDto>.Success(
            new FreightOrderOperationalReportItemLegacyDto(
                order.Id,
                order.Folio,
                order.BookingReference,
                order.CustomerId,
                order.CustomerName,
                order.OriginLocationName,
                order.DestinationLocationName,
                order.AssignedTractorCode,
                order.AssignedTrailerCode,
                order.ContainerNumber,
                order.IsFullTrip,
                order.FreightRateAmount,
                order.TotalAmount,
                order.InvoiceFolio,
                order.Status.ToString(),
                order.Notes,
                order.OrderDateUtc));
    }
}
