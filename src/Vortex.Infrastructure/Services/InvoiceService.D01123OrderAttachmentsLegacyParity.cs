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

public partial class InvoiceService
{
    public async Task<Result<string>> GetInvoiceClientForOrderAttachLegacyAsync(
        int companyId,
        int invoiceId,
        CancellationToken ct = default)
    {
        if (companyId <= 0)
            return Result<string>.Failure("Empresa requerida.");
        if (invoiceId <= 0)
            return Result<string>.Failure("Seleccione una factura");

        var invoice = await _context.Invoices
            .AsNoTracking()
            .FirstOrDefaultAsync(i => i.CompanyId == companyId && i.Id == invoiceId && !i.IsDeleted, ct);

        return invoice is null
            ? Result<string>.Failure("Factura no encontrada.", "NOT_FOUND")
            : Result<string>.Success(invoice.ClientBusinessName);
    }

    public async Task<Result<IReadOnlyList<InvoiceAvailableOrderRowDto>>> ListAvailableOrdersForInvoiceLegacyAsync(
        AvailableOrderForInvoiceFilterRequest filter,
        CancellationToken ct = default)
    {
        if (filter.CompanyId <= 0)
            return Result<IReadOnlyList<InvoiceAvailableOrderRowDto>>.Failure("Empresa requerida.");
        if (filter.InvoiceId <= 0)
            return Result<IReadOnlyList<InvoiceAvailableOrderRowDto>>.Failure("Seleccione una factura");

        var attachedOrderIds = await _context.InvoiceFreightOrderLinkRecords
            .AsNoTracking()
            .Where(l => l.CompanyId == filter.CompanyId && l.InvoiceId == filter.InvoiceId && !l.IsDeleted && l.Status == "ACTIVO")
            .Select(l => l.FreightOrderId)
            .ToListAsync(ct);

        var query = _context.CustomerFreightOrders
            .AsNoTracking()
            .Where(o => o.CompanyId == filter.CompanyId
                && !o.IsDeleted
                && o.Status != FreightOrderStatus.Cancelado
                && !attachedOrderIds.Contains(o.Id));

        if (filter.OrderId.HasValue && filter.OrderId.Value > 0)
            query = query.Where(o => o.Id == filter.OrderId.Value);

        if (filter.StartDate.HasValue)
        {
            var start = filter.StartDate.Value.Date;
            query = query.Where(o => o.OrderDateUtc >= start);
        }

        if (filter.EndDate.HasValue)
        {
            var end = filter.EndDate.Value.Date.AddDays(1).AddTicks(-1);
            query = query.Where(o => o.OrderDateUtc <= end);
        }

        if (!string.IsNullOrWhiteSpace(filter.CustomerName))
        {
            string cust = filter.CustomerName.Trim();
            query = query.Where(o => o.CustomerName.Contains(cust));
        }

        if (!string.IsNullOrWhiteSpace(filter.BookingReference))
        {
            string bk = filter.BookingReference.Trim();
            query = query.Where(o => o.BookingReference.Contains(bk));
        }

        if (!string.IsNullOrWhiteSpace(filter.AgreementName))
        {
            string ag = filter.AgreementName.Trim();
            query = query.Where(o => o.CommercialAgreementName.Contains(ag));
        }

        if (filter.IsFullTrip.HasValue)
            query = query.Where(o => o.IsFullTrip == filter.IsFullTrip.Value);

        if (!string.IsNullOrWhiteSpace(filter.OperatorName))
        {
            string op = filter.OperatorName.Trim();
            query = query.Where(o => o.AssignedDriverFullName.Contains(op));
        }

        if (!string.IsNullOrWhiteSpace(filter.PurchaseOrder))
        {
            string po = filter.PurchaseOrder.Trim();
            query = query.Where(o => o.CustomerPurchaseOrder.Contains(po));
        }

        var orders = await query
            .OrderByDescending(o => o.OrderDateUtc)
            .ThenBy(o => o.Folio)
            .ToListAsync(ct);

        if (!string.IsNullOrWhiteSpace(filter.Status))
        {
            string st = filter.Status.Trim();
            orders = orders.Where(o => string.Equals(o.Status.ToString(), st, StringComparison.OrdinalIgnoreCase)).ToList();
        }

        var rows = orders.Select(o => new InvoiceAvailableOrderRowDto(
            o.Id,
            o.Folio,
            o.BookingReference,
            o.CustomerName,
            o.CommercialAgreementName,
            o.CustomerPurchaseOrder,
            o.IsFullTrip,
            o.AssignedTractorCode,
            o.AssignedDriverFullName,
            o.FreightRateAmount,
            o.TotalAmount,
            o.Status.ToString(),
            o.OrderDateUtc)).ToList();

        return Result<IReadOnlyList<InvoiceAvailableOrderRowDto>>.Success(rows);
    }

    public async Task<Result<IReadOnlyList<AttachedInvoiceOrderRowDto>>> ListAttachedOrdersForInvoiceLegacyAsync(
        int companyId,
        int invoiceId,
        CancellationToken ct = default)
    {
        if (companyId <= 0)
            return Result<IReadOnlyList<AttachedInvoiceOrderRowDto>>.Failure("Empresa requerida.");
        if (invoiceId <= 0)
            return Result<IReadOnlyList<AttachedInvoiceOrderRowDto>>.Failure("Seleccione una factura");

        var links = await _context.InvoiceFreightOrderLinkRecords
            .AsNoTracking()
            .Where(l => l.CompanyId == companyId && l.InvoiceId == invoiceId && !l.IsDeleted && l.Status == "ACTIVO")
            .OrderBy(l => l.Id)
            .ToListAsync(ct);

        var orderIds = links.Select(l => l.FreightOrderId).ToList();
        var ordersById = await _context.CustomerFreightOrders
            .AsNoTracking()
            .Where(o => o.CompanyId == companyId && !o.IsDeleted && orderIds.Contains(o.Id))
            .ToDictionaryAsync(o => o.Id, ct);

        var rows = links.Select(l =>
        {
            ordersById.TryGetValue(l.FreightOrderId, out var ord);
            return new AttachedInvoiceOrderRowDto(
                l.Id,
                l.InvoiceId,
                l.FreightOrderId,
                ord?.Folio ?? string.Empty,
                ord?.CustomerName ?? string.Empty,
                l.RelationType,
                ord?.TotalAmount ?? 0m,
                l.SourceComponent,
                l.CreatedAtUtc);
        }).ToList();

        return Result<IReadOnlyList<AttachedInvoiceOrderRowDto>>.Success(rows);
    }

    public async Task<Result<AttachedInvoiceOrderRowDto>> AttachOrderToInvoiceLegacyAsync(
        int companyId,
        AttachOrderToInvoiceRequest request,
        string actor,
        CancellationToken ct = default)
    {
        if (companyId <= 0)
            return Result<AttachedInvoiceOrderRowDto>.Failure("Empresa requerida.");
        if (request.InvoiceId <= 0)
            return Result<AttachedInvoiceOrderRowDto>.Failure("Seleccione una factura");

        var invoiceExists = await _context.Invoices
            .AnyAsync(i => i.CompanyId == companyId && i.Id == request.InvoiceId && !i.IsDeleted, ct);
        if (!invoiceExists)
            return Result<AttachedInvoiceOrderRowDto>.Failure("Factura no encontrada.", "NOT_FOUND");

        var order = await _context.CustomerFreightOrders
            .AsNoTracking()
            .FirstOrDefaultAsync(o => o.CompanyId == companyId && o.Id == request.OrderId && !o.IsDeleted, ct);
        if (order is null)
            return Result<AttachedInvoiceOrderRowDto>.Failure("Pedido no encontrado.", "NOT_FOUND");

        bool duplicate = await _context.InvoiceFreightOrderLinkRecords
            .AnyAsync(l => l.CompanyId == companyId
                && l.InvoiceId == request.InvoiceId
                && l.FreightOrderId == request.OrderId
                && !l.IsDeleted
                && l.Status == "ACTIVO", ct);
        if (duplicate)
            return Result<AttachedInvoiceOrderRowDto>.Failure("El pedido ya se encuentra anexado a la factura.", "CONFLICT");

        string cleanActor = string.IsNullOrWhiteSpace(actor) ? "SYSTEM" : actor.Trim();
        var link = new InvoiceFreightOrderLinkRecord
        {
            CompanyId = companyId,
            InvoiceId = request.InvoiceId,
            FreightOrderId = request.OrderId,
            RelationType = "FACTURA_PEDIDO",
            SourceComponent = string.IsNullOrWhiteSpace(request.SourceComponent) ? "/brwAnadirQuitarPedidoToFactura.aspx" : request.SourceComponent.Trim(),
            Notes = request.Notes?.Trim(),
            IsReshipment = request.IsReshipment,
            Status = "ACTIVO",
            CreatedBy = cleanActor
        };

        _context.InvoiceFreightOrderLinkRecords.Add(link);
        await _context.SaveChangesAsync(ct);

        return Result<AttachedInvoiceOrderRowDto>.Success(new AttachedInvoiceOrderRowDto(
            link.Id,
            link.InvoiceId,
            link.FreightOrderId,
            order.Folio,
            order.CustomerName,
            link.RelationType,
            order.TotalAmount,
            link.SourceComponent,
            link.CreatedAtUtc));
    }

    public async Task<Result<string>> DetachOrderFromInvoiceLegacyAsync(
        int companyId,
        DetachOrderFromInvoiceRequest request,
        string actor,
        CancellationToken ct = default)
    {
        if (companyId <= 0)
            return Result<string>.Failure("Empresa requerida.");

        var link = await _context.InvoiceFreightOrderLinkRecords
            .FirstOrDefaultAsync(l => l.CompanyId == companyId
                && l.InvoiceId == request.InvoiceId
                && l.FreightOrderId == request.OrderId
                && !l.IsDeleted
                && l.Status == "ACTIVO", ct);

        if (link is null)
            return Result<string>.Failure("Relación factura-pedido no encontrada.", "NOT_FOUND");

        string cleanActor = string.IsNullOrWhiteSpace(actor) ? "SYSTEM" : actor.Trim();
        link.Status = "CANCELADO";
        link.IsDeleted = true;
        link.DeletedBy = cleanActor;
        link.DeletedAtUtc = DateTime.UtcNow;

        await _context.SaveChangesAsync(ct);
        return Result<string>.Success("Pedido eliminado de la factura correctamente.");
    }
}
