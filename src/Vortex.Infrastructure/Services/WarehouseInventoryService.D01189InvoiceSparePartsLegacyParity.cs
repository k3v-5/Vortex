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

public partial class WarehouseInventoryService
{
    public async Task<Result<IReadOnlyList<InvoiceSparePartCatalogItemLegacyDto>>> QueryInvoiceSparePartsCatalogLegacyAsync(
        int companyId,
        string? code = null,
        string? partName = null,
        string? warehouseCode = null,
        bool onlyWithStock = true,
        CancellationToken ct = default)
    {
        if (companyId <= 0)
            return Result<IReadOnlyList<InvoiceSparePartCatalogItemLegacyDto>>.Failure("CompanyId es obligatorio.", "VALIDATION_ERROR");

        long cid = companyId;
        var query = _dbContext.WarehouseStockItems
            .AsNoTracking()
            .Where(s => s.CompanyId == cid && s.IsActive && !s.IsDeleted);

        if (onlyWithStock)
            query = query.Where(s => s.AvailableStock > 0m);
        if (!string.IsNullOrWhiteSpace(code))
        {
            var c = code.Trim().ToUpperInvariant();
            query = query.Where(s => s.ProductCode.ToUpper().Contains(c));
        }
        if (!string.IsNullOrWhiteSpace(partName))
        {
            var pn = partName.Trim().ToUpperInvariant();
            query = query.Where(s => s.Description.ToUpper().Contains(pn));
        }
        if (!string.IsNullOrWhiteSpace(warehouseCode))
        {
            var wc = warehouseCode.Trim().ToUpperInvariant();
            query = query.Where(s => s.WarehouseCode.ToUpper().Contains(wc));
        }

        var items = await query
            .OrderBy(s => s.ProductCode)
            .Select(s => new InvoiceSparePartCatalogItemLegacyDto(
                s.Id, s.ProductId, s.ProductCode, s.Description, s.WarehouseStoreId, s.WarehouseCode, s.AvailableStock, s.AverageUnitCost))
            .ToListAsync(ct);

        return Result<IReadOnlyList<InvoiceSparePartCatalogItemLegacyDto>>.Success(items);
    }

    public async Task<Result<IReadOnlyList<InvoiceAssociatedPartItemLegacyDto>>> ListInvoiceAssociatedPartsLegacyAsync(
        int companyId,
        int invoiceMasterId,
        CancellationToken ct = default)
    {
        if (companyId <= 0 || invoiceMasterId <= 0)
            return Result<IReadOnlyList<InvoiceAssociatedPartItemLegacyDto>>.Failure("CompanyId e InvoiceMasterId son obligatorios.", "VALIDATION_ERROR");

        var items = await _dbContext.BillingInvoiceItems
            .AsNoTracking()
            .Where(i => i.CompanyId == companyId && i.InvoiceMasterId == invoiceMasterId && !i.IsDeleted)
            .OrderBy(i => i.Id)
            .Select(i => new InvoiceAssociatedPartItemLegacyDto(
                i.Id, i.InvoiceMasterId, i.SatProductCode, i.Description, i.Quantity, i.UnitPrice, i.SubtotalAmount, i.VatAmount, i.TotalAmount))
            .ToListAsync(ct);

        return Result<IReadOnlyList<InvoiceAssociatedPartItemLegacyDto>>.Success(items);
    }

    public async Task<Result<InvoiceAssociatedPartItemLegacyDto>> AddPartToInvoiceLegacyAsync(
        AddInvoiceAssociatedPartLegacyRequest request,
        CancellationToken ct = default)
    {
        if (request.CompanyId <= 0 || request.InvoiceMasterId <= 0 || request.StockItemId <= 0)
            return Result<InvoiceAssociatedPartItemLegacyDto>.Failure("Datos incompletos para asociar refacción.", "VALIDATION_ERROR");
        if (request.Quantity <= 0m)
            return Result<InvoiceAssociatedPartItemLegacyDto>.Failure("La cantidad debe ser mayor a cero.", "INVALID_QUANTITY");

        long cid = request.CompanyId;
        var stock = await _dbContext.WarehouseStockItems
            .FirstOrDefaultAsync(s => s.Id == request.StockItemId && s.CompanyId == cid && !s.IsDeleted, ct);
        if (stock is null)
            return Result<InvoiceAssociatedPartItemLegacyDto>.Failure("Refacción no encontrada en inventario.", "NOT_FOUND");
        if (request.Quantity > stock.AvailableStock)
            return Result<InvoiceAssociatedPartItemLegacyDto>.Failure("La cantidad debe ser menor o igual a la existencia.", "INSUFFICIENT_STOCK");

        var invoice = await _dbContext.BillingInvoiceMasters
            .FirstOrDefaultAsync(m => m.Id == request.InvoiceMasterId && m.CompanyId == request.CompanyId && !m.IsDeleted, ct);
        if (invoice is null)
            return Result<InvoiceAssociatedPartItemLegacyDto>.Failure("Factura no encontrada.", "INVOICE_NOT_FOUND");

        var actor = string.IsNullOrWhiteSpace(request.User) ? "SYSTEM" : request.User.Trim();
        var token = string.IsNullOrWhiteSpace(request.ReservationToken)
            ? $"{DateTime.UtcNow:yyyyMMddHHmmssfff}-{Guid.NewGuid():N}"[..36]
            : request.ReservationToken.Trim();

        decimal prevStock = stock.AvailableStock;
        stock.AvailableStock -= request.Quantity;
        stock.ReservedStock += request.Quantity;
        stock.UpdatedAtUtc = DateTime.UtcNow;
        stock.UpdatedBy = actor;

        decimal subtotal = Math.Round(request.Quantity * stock.AverageUnitCost, 2, MidpointRounding.AwayFromZero);
        decimal vat = Math.Round(subtotal * (invoice.VatPercentage / 100m), 2, MidpointRounding.AwayFromZero);
        decimal total = subtotal + vat;

        var outbound = new WarehouseOutboundDispatch
        {
            CompanyId = cid,
            WarehouseStoreId = stock.WarehouseStoreId,
            DispatchFolio = $"FAC-{invoice.Id}-{Guid.NewGuid().ToString("N")[..8]}".ToUpperInvariant(),
            DispatchType = WarehouseDispatchType.ConsumoInterno,
            WorkOrderId = invoice.Id,
            TransferTrackingToken = token,
            RequestedByEmployeeName = actor,
            DispatchedByEmployeeName = actor,
            TotalCostValue = subtotal,
            Status = WarehouseDispatchStatus.Despachado,
            Notes = $"Refacción asociada a factura #{invoice.Id}",
            CreatedBy = actor
        };
        outbound.Items.Add(new WarehouseOutboundItem
        {
            ProductCode = stock.ProductCode,
            Description = stock.Description,
            UnitOfMeasure = stock.UnitOfMeasure,
            QuantityDispatched = request.Quantity,
            UnitCost = stock.AverageUnitCost,
            TotalCost = subtotal,
            PreviousStock = prevStock,
            PostStock = stock.AvailableStock
        });
        _dbContext.WarehouseOutboundDispatches.Add(outbound);

        var line = new BillingInvoiceItem
        {
            CompanyId = request.CompanyId,
            InvoiceMasterId = invoice.Id,
            SatProductCode = string.IsNullOrWhiteSpace(stock.ProductCode) ? "78101800" : stock.ProductCode,
            SatUnitCode = string.IsNullOrWhiteSpace(stock.UnitOfMeasure) ? "PZA" : stock.UnitOfMeasure,
            Description = stock.Description,
            Quantity = request.Quantity,
            UnitPrice = stock.AverageUnitCost,
            SubtotalAmount = subtotal,
            VatAmount = vat,
            TotalAmount = total,
            CreatedBy = actor
        };
        _dbContext.BillingInvoiceItems.Add(line);

        invoice.SubtotalAmount += subtotal;
        invoice.VatAmount += vat;
        invoice.TotalAmount += total;
        invoice.PendingBalance += total;
        invoice.UpdatedAtUtc = DateTime.UtcNow;
        invoice.UpdatedBy = actor;

        await _dbContext.SaveChangesAsync(ct);

        return Result<InvoiceAssociatedPartItemLegacyDto>.Success(new InvoiceAssociatedPartItemLegacyDto(
            line.Id, line.InvoiceMasterId, line.SatProductCode, line.Description, line.Quantity,
            line.UnitPrice, line.SubtotalAmount, line.VatAmount, line.TotalAmount));
    }

    public async Task<Result<string>> RemovePartFromInvoiceLegacyAsync(
        RemoveInvoiceAssociatedPartLegacyRequest request,
        CancellationToken ct = default)
    {
        if (request.CompanyId <= 0 || request.InvoiceMasterId <= 0 || request.InvoiceItemId <= 0)
            return Result<string>.Failure("CompanyId, InvoiceMasterId e InvoiceItemId son obligatorios.", "VALIDATION_ERROR");

        var item = await _dbContext.BillingInvoiceItems
            .FirstOrDefaultAsync(i => i.Id == request.InvoiceItemId && i.InvoiceMasterId == request.InvoiceMasterId && i.CompanyId == request.CompanyId && !i.IsDeleted, ct);
        if (item is null)
            return Result<string>.Failure("Concepto de factura no encontrado.", "NOT_FOUND");

        var actor = string.IsNullOrWhiteSpace(request.User) ? "SYSTEM" : request.User.Trim();
        var now = DateTime.UtcNow;
        item.IsDeleted = true;
        item.DeletedAtUtc = now;
        item.DeletedBy = actor;
        item.UpdatedAtUtc = now;
        item.UpdatedBy = actor;

        var invoice = await _dbContext.BillingInvoiceMasters
            .FirstOrDefaultAsync(m => m.Id == request.InvoiceMasterId && m.CompanyId == request.CompanyId && !m.IsDeleted, ct);
        if (invoice is not null)
        {
            invoice.SubtotalAmount = Math.Max(0m, invoice.SubtotalAmount - item.SubtotalAmount);
            invoice.VatAmount = Math.Max(0m, invoice.VatAmount - item.VatAmount);
            invoice.TotalAmount = Math.Max(0m, invoice.TotalAmount - item.TotalAmount);
            invoice.PendingBalance = Math.Max(0m, invoice.PendingBalance - item.TotalAmount);
            invoice.UpdatedAtUtc = now;
            invoice.UpdatedBy = actor;
        }

        if (request.StockItemId.HasValue && request.StockItemId.Value > 0)
        {
            long cid = request.CompanyId;
            var stock = await _dbContext.WarehouseStockItems
                .FirstOrDefaultAsync(s => s.Id == request.StockItemId.Value && s.CompanyId == cid && !s.IsDeleted, ct);
            if (stock is not null)
            {
                stock.AvailableStock += item.Quantity;
                stock.ReservedStock = Math.Max(0m, stock.ReservedStock - item.Quantity);
                stock.UpdatedAtUtc = now;
                stock.UpdatedBy = actor;
            }
        }

        await _dbContext.SaveChangesAsync(ct);
        return Result<string>.Success("Refacción desasociada de factura correctamente.");
    }
}
