using System;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Vortex.Application.Dtos;
using Vortex.Common.Results;
using Vortex.Domain.Entities;

namespace Vortex.Infrastructure.Services;

public partial class FreightOrderService
{
    public async Task<Result<UnlinkedInvoiceOrdersReportWave02Dto>> QueryUnlinkedInvoiceOrdersWave02Async(
        int companyId,
        int? customerId = null,
        string? folio = null,
        string? bitacora = null,
        DateTime? startDateUtc = null,
        DateTime? endDateUtc = null,
        CancellationToken ct = default)
    {
        if (companyId <= 0)
            return Result<UnlinkedInvoiceOrdersReportWave02Dto>.Failure("CompanyId debe ser mayor a 0.", "VALIDATION_ERROR");

        var query = _dbContext.CustomerFreightOrders
            .IgnoreQueryFilters()
            .AsNoTracking()
            .Where(o => !o.IsDeleted
                && o.CompanyId == companyId
                && o.Status != FreightOrderStatus.Cancelado
                && string.IsNullOrWhiteSpace(o.InvoiceFolio));

        if (customerId is > 0)
            query = query.Where(o => o.CustomerId == customerId.Value);

        if (!string.IsNullOrWhiteSpace(folio))
        {
            var term = folio.Trim();
            query = query.Where(o => o.Folio.Contains(term));
        }

        if (!string.IsNullOrWhiteSpace(bitacora))
        {
            var term = bitacora.Trim();
            query = query.Where(o => o.AssignmentOrderFolio.Contains(term));
        }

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

        var orders = await query
            .OrderByDescending(o => o.OrderDateUtc)
            .ThenByDescending(o => o.Id)
            .ToListAsync(ct);

        var assignmentIds = orders
            .Where(o => o.AssignmentOrderId.HasValue)
            .Select(o => o.AssignmentOrderId!.Value)
            .Distinct()
            .ToList();

        var cpCounts = assignmentIds.Count == 0
            ? new System.Collections.Generic.Dictionary<int, int>()
            : await _dbContext.CartaPorteComprobantes
                .IgnoreQueryFilters()
                .AsNoTracking()
                .Where(c => !c.IsDeleted
                    && c.CompanyId == companyId
                    && c.AssignmentOrderId.HasValue
                    && assignmentIds.Contains(c.AssignmentOrderId.Value))
                .GroupBy(c => c.AssignmentOrderId!.Value)
                .Select(g => new { AssignmentOrderId = g.Key, Count = g.Count() })
                .ToDictionaryAsync(x => x.AssignmentOrderId, x => x.Count, ct);

        var items = orders.Select(o => new UnlinkedInvoiceOrderItemWave02Dto(
            o.Id,
            o.Folio,
            o.CustomerId,
            o.CustomerName,
            o.AssignmentOrderFolio,
            o.OrderDateUtc,
            o.FreightRateAmount,
            o.TotalAmount,
            o.Status.ToString(),
            o.AssignmentOrderId.HasValue && cpCounts.TryGetValue(o.AssignmentOrderId.Value, out var cnt) ? cnt : 0))
            .ToList();

        return Result<UnlinkedInvoiceOrdersReportWave02Dto>.Success(
            new UnlinkedInvoiceOrdersReportWave02Dto(companyId, items.Count, items.Sum(i => i.TotalAmount), items));
    }

    public async Task<Result<LinkOrderToInvoiceWave02Response>> LinkOrderToInvoiceWave02Async(
        int companyId,
        LinkOrderToInvoiceWave02Request request,
        CancellationToken ct = default)
    {
        if (companyId <= 0 || request.OrderId <= 0 || request.InvoiceId <= 0)
            return Result<LinkOrderToInvoiceWave02Response>.Failure("Ocurrió un error al ligar el pedido, llame a soporte por favor", "VALIDATION_ERROR");

        var order = await _dbContext.CustomerFreightOrders
            .IgnoreQueryFilters()
            .FirstOrDefaultAsync(o => !o.IsDeleted && o.CompanyId == companyId && o.Id == request.OrderId, ct);

        var invoice = await _dbContext.FreightInvoices
            .IgnoreQueryFilters()
            .AsNoTracking()
            .FirstOrDefaultAsync(i => !i.IsDeleted && i.CompanyId == companyId && i.Id == request.InvoiceId, ct);

        if (order is null || invoice is null)
            return Result<LinkOrderToInvoiceWave02Response>.Failure("Ocurrió un error al ligar el pedido, llame a soporte por favor", "NOT_FOUND");

        order.InvoiceFolio = invoice.Folio;
        order.InvoiceUuid = invoice.FiscalUuid ?? string.Empty;
        order.InvoiceDateUtc = invoice.TimbradoAtUtc ?? DateTime.UtcNow;
        order.Status = FreightOrderStatus.Facturado;
        order.UpdatedBy = string.IsNullOrWhiteSpace(request.PerformedBy) ? "system" : request.PerformedBy.Trim();
        order.UpdatedAtUtc = DateTime.UtcNow;

        await _dbContext.SaveChangesAsync(ct);

        return Result<LinkOrderToInvoiceWave02Response>.Success(
            new LinkOrderToInvoiceWave02Response(order.Id, order.Folio, invoice.Folio, "El pedido se ha ligado correctamente"));
    }

    public async Task<Result<ReleaseOrderCartaPorteWave02Response>> ReleaseOrderCartaPorteWave02Async(
        int companyId,
        ReleaseOrderCartaPorteWave02Request request,
        CancellationToken ct = default)
    {
        if (companyId <= 0 || request.OrderId <= 0)
            return Result<ReleaseOrderCartaPorteWave02Response>.Failure("Ocurrió un error al liberar la CartaPorte, llame a soporte por favor", "VALIDATION_ERROR");

        var order = await _dbContext.CustomerFreightOrders
            .IgnoreQueryFilters()
            .FirstOrDefaultAsync(o => !o.IsDeleted && o.CompanyId == companyId && o.Id == request.OrderId, ct);

        if (order is null)
            return Result<ReleaseOrderCartaPorteWave02Response>.Failure("Ocurrió un error al liberar la CartaPorte, llame a soporte por favor", "NOT_FOUND");

        var cpQuery = _dbContext.CartaPorteComprobantes
            .IgnoreQueryFilters()
            .Where(c => !c.IsDeleted && c.CompanyId == companyId);

        if (request.CartaPorteComprobanteId is > 0)
        {
            cpQuery = cpQuery.Where(c => c.Id == request.CartaPorteComprobanteId.Value);
        }
        else if (order.AssignmentOrderId.HasValue)
        {
            var assignId = order.AssignmentOrderId.Value;
            cpQuery = cpQuery.Where(c => c.AssignmentOrderId == assignId);
        }
        else
        {
            return Result<ReleaseOrderCartaPorteWave02Response>.Failure("Ocurrió un error al liberar la CartaPorte, llame a soporte por favor", "NOT_FOUND");
        }

        var comprobantes = await cpQuery.ToListAsync(ct);
        var user = string.IsNullOrWhiteSpace(request.PerformedBy) ? "system" : request.PerformedBy.Trim();
        var now = DateTime.UtcNow;

        foreach (var cp in comprobantes)
        {
            cp.AssignmentOrderId = null;
            cp.AssignmentOrderFolio = string.Empty;
            cp.UpdatedBy = user;
            cp.UpdatedAtUtc = now;
        }

        if (!request.CartaPorteComprobanteId.HasValue)
        {
            order.AssignmentOrderId = null;
            order.AssignmentOrderFolio = string.Empty;
            order.UpdatedBy = user;
            order.UpdatedAtUtc = now;
        }

        await _dbContext.SaveChangesAsync(ct);

        return Result<ReleaseOrderCartaPorteWave02Response>.Success(
            new ReleaseOrderCartaPorteWave02Response(order.Id, comprobantes.Count, "La CartaPorte se ha liberado correctamente"));
    }

    public async Task<Result<DispatchedOrdersWithoutPoReportWave02Dto>> QueryDispatchedOrdersWithoutPoWave02Async(
        int companyId,
        int? customerId = null,
        string? folio = null,
        DateTime? startDateUtc = null,
        DateTime? endDateUtc = null,
        CancellationToken ct = default)
    {
        if (companyId <= 0)
            return Result<DispatchedOrdersWithoutPoReportWave02Dto>.Failure("CompanyId debe ser mayor a 0.", "VALIDATION_ERROR");

        var dispatchedStatuses = new[]
        {
            FreightOrderStatus.AsignadoEnDespacho,
            FreightOrderStatus.EnTransito,
            FreightOrderStatus.EntregadoPendienteFacturar,
            FreightOrderStatus.Facturado
        };

        var query = _dbContext.CustomerFreightOrders
            .IgnoreQueryFilters()
            .AsNoTracking()
            .Where(o => !o.IsDeleted
                && o.CompanyId == companyId
                && dispatchedStatuses.Contains(o.Status)
                && string.IsNullOrWhiteSpace(o.CustomerPurchaseOrder));

        if (customerId is > 0)
            query = query.Where(o => o.CustomerId == customerId.Value);

        if (!string.IsNullOrWhiteSpace(folio))
        {
            var term = folio.Trim();
            query = query.Where(o => o.Folio.Contains(term));
        }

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
        var items = rows.Select(o => new DispatchedOrderWithoutPoItemWave02Dto(
            o.Id,
            o.Folio,
            o.CustomerId,
            o.CustomerName,
            o.AssignmentOrderFolio,
            o.OrderDateUtc,
            o.OriginLocationName,
            o.DestinationLocationName,
            o.TotalAmount,
            o.Status.ToString())).ToList();

        return Result<DispatchedOrdersWithoutPoReportWave02Dto>.Success(
            new DispatchedOrdersWithoutPoReportWave02Dto(companyId, items.Count, items.Sum(i => i.TotalAmount), items));
    }

    public async Task<Result<OrdersWithoutInvoicedAmountsReportWave02Dto>> QueryOrdersWithoutInvoicedAmountsWave02Async(
        int companyId,
        int? customerId = null,
        string? folio = null,
        string? bitacora = null,
        DateTime? startDateUtc = null,
        DateTime? endDateUtc = null,
        CancellationToken ct = default)
    {
        if (companyId <= 0)
            return Result<OrdersWithoutInvoicedAmountsReportWave02Dto>.Failure("CompanyId debe ser mayor a 0.", "VALIDATION_ERROR");

        var query = _dbContext.CustomerFreightOrders
            .IgnoreQueryFilters()
            .AsNoTracking()
            .Where(o => !o.IsDeleted
                && o.CompanyId == companyId
                && o.Status != FreightOrderStatus.Cancelado
                && (o.TotalAmount <= 0m || o.FreightRateAmount <= 0m));

        if (customerId is > 0)
            query = query.Where(o => o.CustomerId == customerId.Value);

        if (!string.IsNullOrWhiteSpace(folio))
        {
            var term = folio.Trim();
            query = query.Where(o => o.Folio.Contains(term));
        }

        if (!string.IsNullOrWhiteSpace(bitacora))
        {
            var term = bitacora.Trim();
            query = query.Where(o => o.AssignmentOrderFolio.Contains(term));
        }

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
        var items = rows.Select(o => new OrderWithoutInvoicedAmountItemWave02Dto(
            o.Id,
            o.Folio,
            o.CustomerId,
            o.CustomerName,
            o.AssignmentOrderFolio,
            o.InvoiceFolio,
            o.OrderDateUtc,
            o.FreightRateAmount,
            o.VatAmount,
            o.VatRetentionAmount,
            o.TotalAmount,
            o.Status.ToString())).ToList();

        return Result<OrdersWithoutInvoicedAmountsReportWave02Dto>.Success(
            new OrdersWithoutInvoicedAmountsReportWave02Dto(companyId, items.Count, items));
    }

    public async Task<Result<UpdateOrderInvoicedAmountWave02Response>> UpdateOrderInvoicedAmountWave02Async(
        int companyId,
        UpdateOrderInvoicedAmountWave02Request request,
        CancellationToken ct = default)
    {
        if (companyId <= 0 || request.OrderId <= 0 || request.FreightRateAmount <= 0m)
            return Result<UpdateOrderInvoicedAmountWave02Response>.Failure("Ocurrió un error al actualizar el pedido, llame a soporte por favor", "VALIDATION_ERROR");

        var order = await _dbContext.CustomerFreightOrders
            .IgnoreQueryFilters()
            .FirstOrDefaultAsync(o => !o.IsDeleted && o.CompanyId == companyId && o.Id == request.OrderId, ct);

        if (order is null)
            return Result<UpdateOrderInvoicedAmountWave02Response>.Failure("Ocurrió un error al actualizar el pedido, llame a soporte por favor", "NOT_FOUND");

        var vatPct = order.VatPercentage > 0m ? order.VatPercentage : 16m;
        var retPct = order.VatRetentionPercentage >= 0m ? order.VatRetentionPercentage : 4m;

        order.FreightRateAmount = request.FreightRateAmount;
        order.VatAmount = Math.Round(request.FreightRateAmount * (vatPct / 100m), 2);
        order.VatRetentionAmount = Math.Round(request.FreightRateAmount * (retPct / 100m), 2);
        order.TotalAmount = order.FreightRateAmount + order.VatAmount - order.VatRetentionAmount;
        order.UpdatedBy = string.IsNullOrWhiteSpace(request.PerformedBy) ? "system" : request.PerformedBy.Trim();
        order.UpdatedAtUtc = DateTime.UtcNow;

        await _dbContext.SaveChangesAsync(ct);

        return Result<UpdateOrderInvoicedAmountWave02Response>.Success(
            new UpdateOrderInvoicedAmountWave02Response(
                order.Id,
                order.Folio,
                order.FreightRateAmount,
                order.VatAmount,
                order.VatRetentionAmount,
                order.TotalAmount,
                "El pedido se actualizo correctamente"));
    }
}
