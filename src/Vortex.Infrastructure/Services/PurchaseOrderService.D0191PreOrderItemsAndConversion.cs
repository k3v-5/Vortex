using System;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Vortex.Application.Dtos;
using Vortex.Common.Results;
using Vortex.Domain.Entities;

namespace Vortex.Infrastructure.Services;

public partial class PurchaseOrderService
{
    public async Task<Result<PurchasePreOrderOperationResultDto>> SavePurchasePreOrderItemLegacyAsync(
        int companyId,
        SavePurchasePreOrderItemLegacyRequest request,
        string user,
        CancellationToken ct = default)
    {
        if (companyId <= 0)
            return Result<PurchasePreOrderOperationResultDto>.Failure("Empresa requerida.");

        var preOrder = await _dbContext.PurchasePreOrders
            .Include(p => p.Items.Where(i => !i.IsDeleted && !i.IsCancelled))
            .FirstOrDefaultAsync(p => p.Id == request.PurchasePreOrderId && p.CompanyId == companyId && !p.IsDeleted, ct);

        if (preOrder == null)
            return Result<PurchasePreOrderOperationResultDto>.Failure("Preorden de compra no encontrada.");

        if (preOrder.IsAuthorized || preOrder.AuthorizedDetailCount > 0)
            return Result<PurchasePreOrderOperationResultDto>.Failure("La Preorden de Compra fue autorizada, favor de revisar", "PREORDER_AUTHORIZED");

        if (!request.HasValidityDaysCaptured)
            return Result<PurchasePreOrderOperationResultDto>.Failure("El articulo no tiene días de vigencia capturados, no se agregará el articulo", "NO_VALIDITY_DAYS");

        if (request.QuotationValidUntilUtc.HasValue && request.QuotationValidUntilUtc.Value.Date < DateTime.UtcNow.Date)
            return Result<PurchasePreOrderOperationResultDto>.Failure("La cotización ha caducado, no se agregará el articulo", "QUOTATION_EXPIRED");

        if (request.Quantity <= 0 || request.UnitPrice < 0)
            return Result<PurchasePreOrderOperationResultDto>.Failure("Cantidad y precio unitario inválidos.");

        var duplicateArticle = preOrder.Items.Any(i => i.ProductId == request.ProductId && i.Id != request.ItemId && !i.IsDeleted && !i.IsCancelled);
        if (duplicateArticle)
            return Result<PurchasePreOrderOperationResultDto>.Failure("El artículo ya se encuentra agregado en la preorden.");

        var subtotal = Math.Round(request.Quantity * request.UnitPrice, 2, MidpointRounding.AwayFromZero);
        var tax = Math.Round(subtotal * (request.TaxPercentage / 100m), 2, MidpointRounding.AwayFromZero);
        var total = subtotal + tax;
        var actor = string.IsNullOrWhiteSpace(user) ? "SYSTEM" : user.Trim();
        var now = DateTime.UtcNow;

        if (request.ItemId > 0)
        {
            var existingItem = preOrder.Items.FirstOrDefault(i => i.Id == request.ItemId);
            if (existingItem == null)
                return Result<PurchasePreOrderOperationResultDto>.Failure("Partida de preorden no encontrada.");

            existingItem.ProductId = request.ProductId;
            existingItem.ProductCode = request.ProductCode.Trim();
            existingItem.Description = request.Description.Trim();
            existingItem.PurchaseUnitId = request.PurchaseUnitId;
            existingItem.PurchaseUnitName = string.IsNullOrWhiteSpace(request.PurchaseUnitName) ? "PZA" : request.PurchaseUnitName.Trim();
            existingItem.Quantity = request.Quantity;
            existingItem.UnitPrice = request.UnitPrice;
            existingItem.TaxPercentage = request.TaxPercentage;
            existingItem.Subtotal = subtotal;
            existingItem.Tax = tax;
            existingItem.Total = total;
            existingItem.QuotationValidUntilUtc = request.QuotationValidUntilUtc;
            existingItem.HasValidityDaysCaptured = request.HasValidityDaysCaptured;
            existingItem.UpdatedAtUtc = now;
            existingItem.UpdatedBy = actor;
        }
        else
        {
            preOrder.Items.Add(new PurchasePreOrderItem
            {
                CompanyId = companyId,
                PurchasePreOrderId = preOrder.Id,
                ProductId = request.ProductId,
                ProductCode = request.ProductCode.Trim(),
                Description = request.Description.Trim(),
                PurchaseUnitId = request.PurchaseUnitId,
                PurchaseUnitName = string.IsNullOrWhiteSpace(request.PurchaseUnitName) ? "PZA" : request.PurchaseUnitName.Trim(),
                Quantity = request.Quantity,
                UnitPrice = request.UnitPrice,
                TaxPercentage = request.TaxPercentage,
                Subtotal = subtotal,
                Tax = tax,
                Total = total,
                QuotationValidUntilUtc = request.QuotationValidUntilUtc,
                HasValidityDaysCaptured = request.HasValidityDaysCaptured,
                CreatedAtUtc = now,
                CreatedBy = actor
            });
        }

        await _dbContext.SaveChangesAsync(ct);
        var dto = MapPreOrderDto(preOrder);
        return Result<PurchasePreOrderOperationResultDto>.Success(
            new PurchasePreOrderOperationResultDto(preOrder.Id, "Artículo guardado en la preorden de compra.", dto));
    }

    public async Task<Result<PurchasePreOrderOperationResultDto>> CancelPurchasePreOrderItemLegacyAsync(
        int companyId,
        int preOrderId,
        int itemId,
        string user,
        CancellationToken ct = default)
    {
        if (companyId <= 0)
            return Result<PurchasePreOrderOperationResultDto>.Failure("Empresa requerida.");

        var preOrder = await _dbContext.PurchasePreOrders
            .Include(p => p.Items.Where(i => !i.IsDeleted && !i.IsCancelled))
            .FirstOrDefaultAsync(p => p.Id == preOrderId && p.CompanyId == companyId && !p.IsDeleted, ct);

        if (preOrder == null)
            return Result<PurchasePreOrderOperationResultDto>.Failure("Preorden de compra no encontrada.");

        if (preOrder.IsAuthorized || preOrder.AuthorizedDetailCount > 0)
            return Result<PurchasePreOrderOperationResultDto>.Failure("La Preorden de Compra fue autorizada, favor de revisar", "PREORDER_AUTHORIZED");

        var item = preOrder.Items.FirstOrDefault(i => i.Id == itemId);
        if (item == null)
            return Result<PurchasePreOrderOperationResultDto>.Failure("Partida de preorden no encontrada.");

        if (item.WarehouseEntryQuantity > 0)
            return Result<PurchasePreOrderOperationResultDto>.Failure("No se puede cancelar la partida porque ya tiene entradas de almacén.");

        var actor = string.IsNullOrWhiteSpace(user) ? "SYSTEM" : user.Trim();
        var now = DateTime.UtcNow;
        item.IsCancelled = true;
        item.IsDeleted = true;
        item.DeletedAtUtc = now;
        item.DeletedBy = actor;
        item.UpdatedAtUtc = now;
        item.UpdatedBy = actor;

        await _dbContext.SaveChangesAsync(ct);
        var dto = MapPreOrderDto(preOrder);
        return Result<PurchasePreOrderOperationResultDto>.Success(
            new PurchasePreOrderOperationResultDto(itemId, "Partida de preorden cancelada.", dto));
    }

    public async Task<Result<PurchasePreOrderOperationResultDto>> ConvertPurchasePreOrderToOrderLegacyAsync(
        int companyId,
        int preOrderId,
        ConvertPurchasePreOrderToOrderLegacyRequest request,
        string user,
        CancellationToken ct = default)
    {
        if (companyId <= 0)
            return Result<PurchasePreOrderOperationResultDto>.Failure("Empresa requerida.");

        var preOrder = await _dbContext.PurchasePreOrders
            .Include(p => p.Items.Where(i => !i.IsDeleted && !i.IsCancelled))
            .FirstOrDefaultAsync(p => p.Id == preOrderId && p.CompanyId == companyId && !p.IsDeleted, ct);

        if (preOrder == null)
            return Result<PurchasePreOrderOperationResultDto>.Failure("Preorden de compra no encontrada.");

        var effectiveBaseId = request.BaseId > 0 ? request.BaseId : preOrder.BaseId;
        if (request.RequiresBaseAuthorization && effectiveBaseId <= 0)
            return Result<PurchasePreOrderOperationResultDto>.Failure("La base es requerida.");

        var activeItems = preOrder.Items.Where(i => !i.IsDeleted && !i.IsCancelled).ToList();
        if (activeItems.Count == 0)
            return Result<PurchasePreOrderOperationResultDto>.Failure("No existen artículos activos en la preorden de compra.");

        var actor = string.IsNullOrWhiteSpace(user) ? "SYSTEM" : user.Trim();
        var now = DateTime.UtcNow;
        var ocFolio = $"OC-PRE-{preOrder.Id}-{now:yyyyMMddHHmmss}";

        var order = new PurchaseOrder(
            companyId,
            ocFolio,
            preOrder.SupplierId,
            preOrder.SupplierName,
            request.RequesterId > 0 ? request.RequesterId : 1,
            string.IsNullOrWhiteSpace(request.RequesterName) ? actor : request.RequesterName.Trim(),
            preOrder.WarehouseId,
            preOrder.WarehouseName,
            string.IsNullOrWhiteSpace(request.Destination) ? preOrder.WarehouseName : request.Destination.Trim(),
            preOrder.Currency,
            request.Notes ?? preOrder.Notes,
            actor,
            request.PromisedDeliveryDate);

        foreach (var line in activeItems)
        {
            order.AddItem(line.ProductId, line.ProductCode, line.Description, line.Quantity, line.UnitPrice, line.TaxPercentage, actor);
        }

        _dbContext.PurchaseOrders.Add(order);
        await _dbContext.SaveChangesAsync(ct);

        preOrder.BaseId = effectiveBaseId;
        preOrder.IsAuthorized = true;
        preOrder.AuthorizedBy = actor;
        preOrder.AuthorizedAtUtc = now;
        preOrder.AuthorizedDetailCount = activeItems.Count;
        preOrder.Status = "CONVERTIDA_OC";
        preOrder.ConvertedPurchaseOrderId = order.Id;
        preOrder.ConvertedPurchaseOrderFolio = order.Folio;
        preOrder.UpdatedAtUtc = now;
        preOrder.UpdatedBy = actor;
        foreach (var line in activeItems)
        {
            line.IsAuthorized = true;
            line.UpdatedAtUtc = now;
            line.UpdatedBy = actor;
        }

        await _dbContext.SaveChangesAsync(ct);

        var dto = MapPreOrderDto(preOrder);
        return Result<PurchasePreOrderOperationResultDto>.Success(
            new PurchasePreOrderOperationResultDto(
                order.Id,
                $"La OC fue generada: {order.Folio} con los articulos seleccionados.",
                dto,
                order.Id,
                order.Folio));
    }
}
