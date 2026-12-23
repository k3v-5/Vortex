using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Vortex.Application.Dtos;
using Vortex.Domain.Entities;

namespace Vortex.Infrastructure.Services;

public partial class ProcurementSupplierService
{
    private readonly record struct FulfillmentStockInfo(
        bool HasInventoryRecord,
        decimal AvailableStock,
        decimal UnitCost,
        bool RequiresSerialTracking,
        int? PartItemId,
        long? StockItemId,
        int? SupplyItemEntityId);

    private async Task<string?> ResolveWarehouseNameAsync(int companyId, long warehouseId, CancellationToken ct)
    {
        var master = await _dbContext.WarehouseMasters.IgnoreQueryFilters().AsNoTracking()
            .FirstOrDefaultAsync(w => !w.IsDeleted && w.CompanyId == companyId && w.Id == warehouseId, ct);
        if (master is not null)
            return master.Name;

        var loc = await _dbContext.WarehouseLocations.IgnoreQueryFilters().AsNoTracking()
            .FirstOrDefaultAsync(w => !w.IsDeleted && w.CompanyId == companyId && w.Id == warehouseId, ct);
        return loc?.WarehouseName;
    }

    private async Task<FulfillmentStockInfo> ResolveFulfillmentStockInfoAsync(
        int companyId,
        SupplyRequisitionItem item,
        long warehouseId,
        CancellationToken ct)
    {
        var part = await _dbContext.WarehousePartItems.IgnoreQueryFilters().AsNoTracking()
            .FirstOrDefaultAsync(p =>
                !p.IsDeleted && p.CompanyId == companyId &&
                (warehouseId <= 0 || p.WarehouseId == warehouseId) &&
                ((item.SupplyItemId > 0 && p.Id == item.SupplyItemId) ||
                 (!string.IsNullOrEmpty(item.SupplyItemCode) && item.SupplyItemCode != "MANUAL" && p.PartNumber == item.SupplyItemCode)), ct);

        if (part is not null)
        {
            var cost = part.AverageUnitCost > 0m ? part.AverageUnitCost : part.LastPurchasePrice;
            return new FulfillmentStockInfo(true, part.CurrentStock, cost, part.RequiresSerialNumberTracking, part.Id, null, null);
        }

        var stockItem = await _dbContext.WarehouseStockItems.IgnoreQueryFilters().AsNoTracking()
            .FirstOrDefaultAsync(s =>
                !s.IsDeleted && s.CompanyId == companyId &&
                (warehouseId <= 0 || s.WarehouseStoreId == warehouseId) &&
                ((item.SupplyItemId > 0 && s.ProductId == item.SupplyItemId) ||
                 (!string.IsNullOrEmpty(item.SupplyItemCode) && item.SupplyItemCode != "MANUAL" && s.ProductCode == item.SupplyItemCode)), ct);

        if (stockItem is not null)
        {
            var cost = stockItem.AverageUnitCost > 0m ? stockItem.AverageUnitCost : stockItem.LastPurchaseCost;
            return new FulfillmentStockInfo(true, stockItem.AvailableStock, cost, false, null, stockItem.Id, null);
        }

        var supply = await _dbContext.OperationalSupplyItems.IgnoreQueryFilters().AsNoTracking()
            .FirstOrDefaultAsync(s =>
                !s.IsDeleted && s.CompanyId == companyId &&
                ((item.SupplyItemId > 0 && s.Id == item.SupplyItemId) ||
                 (!string.IsNullOrEmpty(item.SupplyItemCode) && item.SupplyItemCode != "MANUAL" && s.ItemCode == item.SupplyItemCode)), ct);

        if (supply is not null)
        {
            var cost = supply.AverageCost > 0m ? supply.AverageCost : supply.LastPurchasePrice;
            return new FulfillmentStockInfo(true, supply.CurrentStock, cost, false, null, null, supply.Id);
        }

        return new FulfillmentStockInfo(false, decimal.MaxValue, item.EstimatedUnitPrice, false, null, null, null);
    }

    private async Task<RequisitionFulfillmentHistoryDto> ExecuteFulfillmentDispatchAsync(
        int companyId,
        SupplyRequisition req,
        SupplyRequisitionItem item,
        DispatchRequisitionItemRequest request,
        string warehouseName,
        string serialCsv,
        decimal unitPrice,
        RequisitionFulfillmentStagingRecord? staging,
        string actor,
        DateTime now,
        CancellationToken ct)
    {
        var ext = await _dbContext.SupplyRequisitionItemLegacyExtensions.IgnoreQueryFilters()
            .FirstOrDefaultAsync(e => !e.IsDeleted && e.CompanyId == companyId && e.SupplyRequisitionItemId == item.Id, ct);

        if (ext is null)
        {
            ext = new SupplyRequisitionItemLegacyExtension
            {
                CompanyId = companyId,
                SupplyRequisitionItemId = item.Id,
                UnitOfMeasureName = "PZA",
                CreatedBy = actor,
                CreatedAtUtc = now
            };
            _dbContext.SupplyRequisitionItemLegacyExtensions.Add(ext);
        }

        ext.WarehouseId = request.WarehouseId;
        ext.WarehouseName = warehouseName;
        ext.UpdatedBy = actor;
        ext.UpdatedAtUtc = now;

        await DeductFulfillmentInventoryAsync(companyId, req, item, request, serialCsv, unitPrice, actor, now, ct);

        item.QuantityDispensed += request.QuantityToDispatch;
        item.Status = item.QuantityDispensed >= item.QuantityRequested ? "SURTIDO" : "PARCIALMENTE_SURTIDO";
        item.UpdatedBy = actor;
        item.UpdatedAtUtc = now;
        ext.Status = item.Status;

        if (staging is not null)
        {
            staging.SerialNumbersCsv = serialCsv;
            staging.IsConsumed = true;
            staging.UpdatedBy = actor;
            staging.UpdatedAtUtc = now;
        }

        var totalAmount = Math.Round(request.QuantityToDispatch * unitPrice, 2, MidpointRounding.AwayFromZero);
        var dispatch = new RequisitionFulfillmentDispatchRecord
        {
            CompanyId = companyId,
            RequisitionId = req.Id,
            RequisitionItemId = item.Id,
            WarehouseId = request.WarehouseId,
            WarehouseName = warehouseName,
            SupplyItemId = item.SupplyItemId,
            ItemDescription = item.SupplyItemName,
            QuantityDispatched = request.QuantityToDispatch,
            UnitPrice = unitPrice,
            TotalAmount = totalAmount,
            SerialNumbersCsv = serialCsv,
            DispatchedBy = actor,
            DispatchedAtUtc = now,
            Notes = request.Notes?.Trim() ?? string.Empty,
            Status = "SURTIDO",
            CreatedAtUtc = now,
            CreatedBy = actor
        };
        _dbContext.RequisitionFulfillmentDispatchRecords.Add(dispatch);

        await _dbContext.SaveChangesAsync(ct);
        await SyncRequisitionFulfillmentHeaderStatusAsync(companyId, req, actor, ct);

        return MapFulfillmentHistoryDto(dispatch);
    }

    private async Task DeductFulfillmentInventoryAsync(
        int companyId,
        SupplyRequisition req,
        SupplyRequisitionItem item,
        DispatchRequisitionItemRequest request,
        string serialCsv,
        decimal unitPrice,
        string actor,
        DateTime now,
        CancellationToken ct)
    {
        var part = await _dbContext.WarehousePartItems.IgnoreQueryFilters()
            .FirstOrDefaultAsync(p =>
                !p.IsDeleted && p.CompanyId == companyId && p.WarehouseId == request.WarehouseId &&
                ((item.SupplyItemId > 0 && p.Id == item.SupplyItemId) ||
                 (!string.IsNullOrEmpty(item.SupplyItemCode) && item.SupplyItemCode != "MANUAL" && p.PartNumber == item.SupplyItemCode)), ct);

        if (part is not null)
        {
            part.CurrentStock -= request.QuantityToDispatch;
            part.UpdatedBy = actor;
            part.UpdatedAtUtc = now;

            _dbContext.WarehouseStockMovements.Add(new WarehouseStockMovement
            {
                CompanyId = companyId,
                MovementFolio = $"MOV-REQ-{now:yyyyMMddHHmmss}-{Guid.NewGuid():N}"[..30],
                WarehouseId = part.WarehouseId,
                MovementType = "OUT_REQUISITION",
                PartItemId = part.Id,
                PartNumber = part.PartNumber,
                Description = part.Description,
                Quantity = request.QuantityToDispatch,
                UnitCost = unitPrice,
                TotalAmount = Math.Round(request.QuantityToDispatch * unitPrice, 2, MidpointRounding.AwayFromZero),
                ReferenceFolio = req.RequisitionFolio,
                SerialNumber = string.IsNullOrWhiteSpace(serialCsv) ? null : serialCsv,
                RecipientPerson = req.RequestedByWorkerName,
                MovementDateUtc = now,
                Notes = request.Notes?.Trim() ?? string.Empty,
                CreatedAtUtc = now,
                CreatedBy = actor
            });
            return;
        }

        var stockItem = await _dbContext.WarehouseStockItems.IgnoreQueryFilters()
            .FirstOrDefaultAsync(s =>
                !s.IsDeleted && s.CompanyId == companyId && s.WarehouseStoreId == request.WarehouseId &&
                ((item.SupplyItemId > 0 && s.ProductId == item.SupplyItemId) ||
                 (!string.IsNullOrEmpty(item.SupplyItemCode) && item.SupplyItemCode != "MANUAL" && s.ProductCode == item.SupplyItemCode)), ct);

        if (stockItem is not null)
        {
            stockItem.AvailableStock -= request.QuantityToDispatch;
            stockItem.CurrentPhysicalStock -= request.QuantityToDispatch;
            stockItem.TotalInventoryValue = Math.Round(stockItem.CurrentPhysicalStock * stockItem.AverageUnitCost, 2, MidpointRounding.AwayFromZero);
            return;
        }

        var supply = await _dbContext.OperationalSupplyItems.IgnoreQueryFilters()
            .FirstOrDefaultAsync(s =>
                !s.IsDeleted && s.CompanyId == companyId &&
                ((item.SupplyItemId > 0 && s.Id == item.SupplyItemId) ||
                 (!string.IsNullOrEmpty(item.SupplyItemCode) && item.SupplyItemCode != "MANUAL" && s.ItemCode == item.SupplyItemCode)), ct);

        if (supply is not null)
        {
            supply.CurrentStock -= request.QuantityToDispatch;
            supply.UpdatedBy = actor;
            supply.UpdatedAtUtc = now;
        }
    }

    private async Task SyncRequisitionFulfillmentHeaderStatusAsync(
        int companyId,
        SupplyRequisition req,
        string actor,
        CancellationToken ct)
    {
        var activeItems = await _dbContext.SupplyRequisitionItems.IgnoreQueryFilters()
            .Where(i => !i.IsDeleted && i.CompanyId == companyId && i.RequisitionId == req.Id && i.Status != "CANCELADO")
            .ToListAsync(ct);

        if (activeItems.Count > 0)
        {
            var allDispatched = activeItems.All(i => i.QuantityDispensed >= i.QuantityRequested);
            var anyDispatched = activeItems.Any(i => i.QuantityDispensed > 0m);

            if (allDispatched)
                req.Status = "SURTIDA";
            else if (anyDispatched)
                req.Status = "PARCIALMENTE_SURTIDA";

            req.UpdatedBy = actor;
            req.UpdatedAtUtc = DateTime.UtcNow;
            await _dbContext.SaveChangesAsync(ct);
        }
    }

    private async Task<RequisitionFulfillmentDetailDto> BuildFulfillmentDetailAsync(
        int companyId,
        SupplyRequisition req,
        CancellationToken ct)
    {
        var whResult = await ListFulfillmentWarehousesLegacyAsync(companyId, ct);
        var warehouses = whResult.IsSuccess ? whResult.Value! : Array.Empty<FulfillmentWarehouseOptionDto>();

        var items = await _dbContext.SupplyRequisitionItems.IgnoreQueryFilters().AsNoTracking()
            .Where(i => !i.IsDeleted && i.CompanyId == companyId && i.RequisitionId == req.Id)
            .OrderBy(i => i.Id)
            .ToListAsync(ct);

        var itemIds = items.Select(i => i.Id).ToList();
        var exts = await _dbContext.SupplyRequisitionItemLegacyExtensions.IgnoreQueryFilters().AsNoTracking()
            .Where(e => !e.IsDeleted && e.CompanyId == companyId && itemIds.Contains(e.SupplyRequisitionItemId))
            .ToDictionaryAsync(e => e.SupplyRequisitionItemId, ct);

        var itemDtos = new List<RequisitionFulfillmentItemDto>(items.Count);
        foreach (var item in items)
        {
            exts.TryGetValue(item.Id, out var ext);
            var stockInfo = await ResolveFulfillmentStockInfoAsync(companyId, item, ext?.WarehouseId ?? 0, ct);
            itemDtos.Add(MapFulfillmentItemDto(item, ext, stockInfo));
        }

        var history = await _dbContext.RequisitionFulfillmentDispatchRecords.AsNoTracking()
            .Where(h => !h.IsDeleted && h.CompanyId == companyId && h.RequisitionId == req.Id)
            .OrderByDescending(h => h.Id)
            .Select(h => MapFulfillmentHistoryDto(h))
            .ToListAsync(ct);

        return new RequisitionFulfillmentDetailDto(
            req.Id,
            req.CompanyId,
            req.RequisitionFolio,
            req.RequestDate.ToString("yyyy-MM-dd"),
            req.RequiredDate.ToString("yyyy-MM-dd"),
            req.RequestedByWorkerName,
            req.Justification ?? string.Empty,
            req.Status,
            warehouses,
            itemDtos,
            history);
    }

    private static RequisitionFulfillmentItemDto MapFulfillmentItemDto(
        SupplyRequisitionItem item,
        SupplyRequisitionItemLegacyExtension? ext,
        FulfillmentStockInfo stockInfo)
    {
        var pending = Math.Max(0m, item.QuantityRequested - item.QuantityDispensed);
        var available = stockInfo.HasInventoryRecord ? stockInfo.AvailableStock : 0m;
        return new RequisitionFulfillmentItemDto(
            item.Id,
            item.RequisitionId,
            item.SupplyItemId,
            item.SupplyItemCode,
            item.SupplyItemName,
            ext?.WarehouseId ?? 0,
            ext?.WarehouseName ?? string.Empty,
            ext?.UnitOfMeasureName ?? "PZA",
            item.QuantityRequested,
            item.QuantityDispensed,
            pending,
            available,
            item.EstimatedUnitPrice,
            stockInfo.RequiresSerialTracking,
            item.Status,
            ext?.Observations ?? (item.Notes ?? string.Empty),
            item.Status == "AUTORIZADO" ? item.UpdatedAtUtc : null,
            item.Status == "AUTORIZADO" ? item.UpdatedBy : null);
    }

    private static RequisitionFulfillmentHistoryDto MapFulfillmentHistoryDto(RequisitionFulfillmentDispatchRecord h) => new(
        h.Id,
        h.RequisitionId,
        h.RequisitionItemId,
        h.WarehouseId,
        h.WarehouseName,
        h.ItemDescription,
        h.QuantityDispatched,
        h.UnitPrice,
        h.TotalAmount,
        h.SerialNumbersCsv,
        h.DispatchedBy,
        h.DispatchedAtUtc,
        h.Notes,
        h.Status);
}
