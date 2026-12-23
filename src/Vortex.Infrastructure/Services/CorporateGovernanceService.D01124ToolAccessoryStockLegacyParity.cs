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

public partial class CorporateGovernanceService
{
    public async Task<Result<IReadOnlyList<ToolAccessoryProductItemDto>>> ListToolAccessoryDetailProductsLegacyAsync(
        int companyId,
        int detailId,
        CancellationToken ct = default)
    {
        if (companyId <= 0)
            return Result<IReadOnlyList<ToolAccessoryProductItemDto>>.Failure("Empresa requerida.");

        var items = await _dbContext.ToolAccessoryAssignmentProductItems
            .AsNoTracking()
            .Where(p => p.CompanyId == companyId && p.DetailId == detailId && !p.IsDeleted)
            .ToListAsync(ct);

        var prodIds = items.Select(i => i.ProductId).Distinct().ToList();
        var products = prodIds.Count == 0
            ? new Dictionary<int, ProductMasterLegacyRecord>()
            : await _dbContext.ProductMasterLegacyRecords
                .AsNoTracking()
                .Where(p => p.CompanyId == companyId && prodIds.Contains(p.Id))
                .ToDictionaryAsync(p => p.Id, ct);

        var rows = items.Select(i =>
        {
            products.TryGetValue(i.ProductId, out var prod);
            return new ToolAccessoryProductItemDto(
                i.Id,
                i.DetailId,
                i.ProductId,
                prod?.Code ?? $"PROD-{i.ProductId}",
                prod?.Description ?? string.Empty,
                i.WarehouseId,
                i.AvailableStockSnapshot,
                i.RequestedQuantity,
                i.ReservedQuantity,
                i.AssignedQuantity,
                i.ConfirmedQuantity,
                i.ReturnedQuantity,
                i.ChargeOperator,
                i.Status);
        }).ToList();

        return Result<IReadOnlyList<ToolAccessoryProductItemDto>>.Success(rows);
    }

    public async Task<Result<ToolAccessoryProductItemDto>> SetToolAccessoryProductQuantityLegacyAsync(
        int companyId,
        SetToolAccessoryProductQuantityRequest request,
        string actor,
        CancellationToken ct = default)
    {
        if (companyId <= 0)
            return Result<ToolAccessoryProductItemDto>.Failure("Empresa requerida.");
        if (request.Quantity <= 0m)
            return Result<ToolAccessoryProductItemDto>.Failure("La cantidad debe ser mayor a 0.");

        var detail = await _dbContext.ToolAccessoryAssignmentDetails
            .AsNoTracking()
            .FirstOrDefaultAsync(d => d.CompanyId == companyId && d.Id == request.DetailId && !d.IsDeleted, ct);
        if (detail is null)
            return Result<ToolAccessoryProductItemDto>.Failure("Detalle no encontrado.", "NOT_FOUND");

        var stock = await _dbContext.WarehouseStockItems
            .AsNoTracking()
            .FirstOrDefaultAsync(w =>
                w.CompanyId == companyId &&
                w.WarehouseStoreId == request.WarehouseId &&
                w.ProductId == request.ProductId &&
                !w.IsDeleted, ct);
        if (stock is null)
            return Result<ToolAccessoryProductItemDto>.Failure("Producto sin registro en el almacén seleccionado.", "NOT_FOUND");

        var existingItem = await _dbContext.ToolAccessoryAssignmentProductItems
            .FirstOrDefaultAsync(p =>
                p.CompanyId == companyId &&
                p.DetailId == request.DetailId &&
                p.ProductId == request.ProductId &&
                p.WarehouseId == request.WarehouseId &&
                !p.IsDeleted, ct);

        var alreadyAssigned = existingItem?.AssignedQuantity ?? 0m;
        if (stock.AvailableStock < alreadyAssigned + request.Quantity)
            return Result<ToolAccessoryProductItemDto>.Failure("Existencia insuficiente en almacén para asignar la cantidad solicitada.");

        var now = DateTime.UtcNow;
        var normalizedActor = string.IsNullOrWhiteSpace(actor) ? "SYSTEM" : actor.Trim();
        if (existingItem is null)
        {
            existingItem = new ToolAccessoryAssignmentProductItem
            {
                CompanyId = companyId,
                DetailId = request.DetailId,
                ProductId = request.ProductId,
                WarehouseId = request.WarehouseId,
                CreatedAtUtc = now,
                CreatedBy = normalizedActor
            };
            _dbContext.ToolAccessoryAssignmentProductItems.Add(existingItem);
        }

        existingItem.AvailableStockSnapshot = stock.AvailableStock;
        existingItem.RequestedQuantity = request.Quantity;
        existingItem.ReservedQuantity = request.Quantity;
        existingItem.ChargeOperator = request.ChargeOperator;
        existingItem.Status = "PENDIENTE";
        existingItem.UpdatedAtUtc = now;
        existingItem.UpdatedBy = normalizedActor;
        await _dbContext.SaveChangesAsync(ct);

        var prod = await _dbContext.ProductMasterLegacyRecords
            .AsNoTracking()
            .FirstOrDefaultAsync(p => p.CompanyId == companyId && p.Id == request.ProductId, ct);

        return Result<ToolAccessoryProductItemDto>.Success(new ToolAccessoryProductItemDto(
            existingItem.Id,
            existingItem.DetailId,
            existingItem.ProductId,
            prod?.Code ?? stock.ProductCode,
            prod?.Description ?? stock.Description,
            existingItem.WarehouseId,
            existingItem.AvailableStockSnapshot,
            existingItem.RequestedQuantity,
            existingItem.ReservedQuantity,
            existingItem.AssignedQuantity,
            existingItem.ConfirmedQuantity,
            existingItem.ReturnedQuantity,
            existingItem.ChargeOperator,
            existingItem.Status));
    }

    public async Task<Result<string>> ApplyToolAccessoryDetailLegacyAsync(
        int companyId,
        int detailId,
        string actor,
        CancellationToken ct = default)
    {
        if (companyId <= 0)
            return Result<string>.Failure("Empresa requerida.");

        var detail = await _dbContext.ToolAccessoryAssignmentDetails
            .FirstOrDefaultAsync(d => d.CompanyId == companyId && d.Id == detailId && !d.IsDeleted && d.Status != "ELIMINADO", ct);
        if (detail is null)
            return Result<string>.Failure("Detalle no encontrado.", "NOT_FOUND");

        var items = await _dbContext.ToolAccessoryAssignmentProductItems
            .Where(p => p.CompanyId == companyId && p.DetailId == detailId && !p.IsDeleted && p.ReservedQuantity > 0m)
            .ToListAsync(ct);
        if (items.Count == 0)
            return Result<string>.Failure("No existen productos pendientes por aplicar en el detalle.");

        var now = DateTime.UtcNow;
        var normalizedActor = string.IsNullOrWhiteSpace(actor) ? "SYSTEM" : actor.Trim();
        foreach (var item in items)
        {
            var stock = await _dbContext.WarehouseStockItems
                .FirstOrDefaultAsync(w =>
                    w.CompanyId == companyId &&
                    w.WarehouseStoreId == item.WarehouseId &&
                    w.ProductId == item.ProductId &&
                    !w.IsDeleted, ct);
            if (stock is null || stock.AvailableStock < item.ReservedQuantity)
                return Result<string>.Failure("Existencia insuficiente en almacén al aplicar herramientas.");

            stock.AvailableStock -= item.ReservedQuantity;
            stock.CurrentPhysicalStock = Math.Max(0m, stock.CurrentPhysicalStock - item.ReservedQuantity);
            stock.LastMovementAtUtc = now;
            stock.UpdatedAtUtc = now;
            stock.UpdatedBy = normalizedActor;

            item.AssignedQuantity += item.ReservedQuantity;
            item.ConfirmedQuantity += item.ReservedQuantity;
            item.ReservedQuantity = 0m;
            item.Status = "ASIGNADO";
            item.UpdatedAtUtc = now;
            item.UpdatedBy = normalizedActor;
        }

        detail.Status = "ASIGNADO";
        detail.UpdatedAtUtc = now;
        detail.UpdatedBy = normalizedActor;
        await _dbContext.SaveChangesAsync(ct);
        return Result<string>.Success("Herramientas aplicadas correctamente");
    }

    public async Task<Result<string>> ReturnToolAccessoryProductsLegacyAsync(
        int companyId,
        ReturnToolAccessoryProductRequest request,
        string actor,
        CancellationToken ct = default)
    {
        if (companyId <= 0)
            return Result<string>.Failure("Empresa requerida.");

        var query = _dbContext.ToolAccessoryAssignmentProductItems
            .Where(p => p.CompanyId == companyId && p.DetailId == request.DetailId && !p.IsDeleted && p.AssignedQuantity > p.ReturnedQuantity);
        if (request.ProductItemId.HasValue && request.ProductItemId.Value > 0)
            query = query.Where(p => p.Id == request.ProductItemId.Value);

        var items = await query.ToListAsync(ct);
        if (items.Count == 0)
            return Result<string>.Failure("No existen productos pendientes por devolver.", "NOT_FOUND");

        var now = DateTime.UtcNow;
        var normalizedActor = string.IsNullOrWhiteSpace(actor) ? "SYSTEM" : actor.Trim();
        foreach (var item in items)
        {
            var pendingReturn = item.AssignedQuantity - item.ReturnedQuantity;
            var qtyToReturn = request.ProductItemId.HasValue && request.ReturnQuantity.HasValue && request.ReturnQuantity.Value > 0m
                ? request.ReturnQuantity.Value
                : pendingReturn;
            if (qtyToReturn > pendingReturn)
                return Result<string>.Failure("La cantidad a devolver excede la cantidad asignada pendiente.");

            item.ReturnedQuantity += qtyToReturn;
            item.Status = item.ReturnedQuantity >= item.AssignedQuantity ? "DEVUELTO" : "DEVUELTO_PARCIAL";
            item.UpdatedAtUtc = now;
            item.UpdatedBy = normalizedActor;

            var stock = await _dbContext.WarehouseStockItems
                .FirstOrDefaultAsync(w =>
                    w.CompanyId == companyId &&
                    w.WarehouseStoreId == item.WarehouseId &&
                    w.ProductId == item.ProductId &&
                    !w.IsDeleted, ct);
            if (stock is not null)
            {
                stock.AvailableStock += qtyToReturn;
                stock.CurrentPhysicalStock += qtyToReturn;
                stock.LastMovementAtUtc = now;
                stock.UpdatedAtUtc = now;
                stock.UpdatedBy = normalizedActor;
            }
        }

        await _dbContext.SaveChangesAsync(ct);
        return Result<string>.Success("Productos devueltos exitosamente");
    }
}
