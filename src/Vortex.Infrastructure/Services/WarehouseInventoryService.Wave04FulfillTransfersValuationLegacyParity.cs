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
    public async Task<Result<IReadOnlyList<FulfillRequisitionBrowserRowWave04Dto>>> GetRequisitionsToFulfillWave04Async(
        int companyId, int? warehouseId = null, string? status = null, CancellationToken ct = default)
    {
        var reqQuery = _dbContext.WarehouseRequisitions.AsNoTracking()
            .Where(r => r.CompanyId == companyId && !r.IsDeleted);
        if (warehouseId.HasValue)
            reqQuery = reqQuery.Where(r => r.WarehouseId == warehouseId.Value);
        if (!string.IsNullOrWhiteSpace(status))
            reqQuery = reqQuery.Where(r => r.RequisitionStatus.ToUpper() == status.Trim().ToUpper());

        var reqs = await reqQuery.OrderByDescending(r => r.Id).Take(250).ToListAsync(ct);
        var reqIds = reqs.Select(r => r.Id).ToList();
        var items = reqIds.Count == 0
            ? new List<WarehouseRequisitionItem>()
            : await _dbContext.WarehouseRequisitionItems.AsNoTracking()
                .Where(i => i.CompanyId == companyId && !i.IsDeleted && reqIds.Contains(i.RequisitionId))
                .ToListAsync(ct);

        var itemsByReq = items.GroupBy(i => i.RequisitionId).ToDictionary(g => g.Key, g => g.ToList());
        var rows = reqs.Select(r =>
        {
            var rItems = itemsByReq.TryGetValue(r.Id, out var list) ? list : new List<WarehouseRequisitionItem>();
            var pending = rItems.Count(i => i.DispatchedQuantity < i.RequestedQuantity);
            return new FulfillRequisitionBrowserRowWave04Dto(
                r.Id, r.RequisitionFolio, r.WarehouseId, r.WorkOrderFolio,
                r.UnitEconomicNumber, r.RequestedBy, r.Priority,
                r.RequisitionStatus, r.TotalEstimatedCost, rItems.Count, pending);
        }).ToList();

        return Result<IReadOnlyList<FulfillRequisitionBrowserRowWave04Dto>>.Success(rows);
    }

    public async Task<Result<FulfillRequisitionResultWave04Dto>> FulfillRequisitionWave04Async(
        int companyId, FulfillRequisitionWave04Request request, string user = "system", CancellationToken ct = default)
    {
        var req = await _dbContext.WarehouseRequisitions
            .FirstOrDefaultAsync(r => r.Id == request.RequisitionId && r.CompanyId == companyId && !r.IsDeleted, ct);
        if (req is null)
            return Result<FulfillRequisitionResultWave04Dto>.Failure("Requisición de almacén no encontrada.");

        var dbItems = await _dbContext.WarehouseRequisitionItems
            .Where(i => i.RequisitionId == req.Id && i.CompanyId == companyId && !i.IsDeleted)
            .ToListAsync(ct);

        var actor = string.IsNullOrWhiteSpace(user) ? "system" : user;
        int updated = 0;
        foreach (var line in request.Items)
        {
            var item = dbItems.FirstOrDefault(i => i.Id == line.RequisitionItemId);
            if (item is null || line.DispatchQuantity <= 0)
                continue;
            item.DispatchedQuantity = Math.Min(item.RequestedQuantity, item.DispatchedQuantity + line.DispatchQuantity);
            item.ItemStatus = item.DispatchedQuantity >= item.RequestedQuantity ? "SURTIDO" : "PARCIAL";
            item.UpdatedAtUtc = DateTime.UtcNow;
            item.UpdatedBy = actor;
            updated++;
        }

        if (updated == 0)
            return Result<FulfillRequisitionResultWave04Dto>.Failure("Debe seleccionar al menos un artículo con cantidad válida.");

        var allFulfilled = dbItems.All(i => i.DispatchedQuantity >= i.RequestedQuantity);
        req.RequisitionStatus = allFulfilled ? "SURTIDA_TOTAL" : "SURTIDA_PARCIAL";
        req.UpdatedAtUtc = DateTime.UtcNow;
        req.UpdatedBy = actor;
        await _dbContext.SaveChangesAsync(ct);

        return Result<FulfillRequisitionResultWave04Dto>.Success(
            new FulfillRequisitionResultWave04Dto(req.Id, req.RequisitionFolio, req.RequisitionStatus, updated, "Requisición surtida correctamente."));
    }

    public async Task<Result<IReadOnlyList<InterWarehouseTransferRowWave04Dto>>> GetInterWarehouseTransfersWave04Async(
        int companyId, int? sourceWarehouseId = null, int? destinationWarehouseId = null, string? status = null, CancellationToken ct = default)
    {
        var query = _dbContext.InterWarehouseTransferConfirmationRecords.AsNoTracking()
            .Where(t => t.CompanyId == companyId && !t.IsDeleted);
        if (sourceWarehouseId.HasValue)
            query = query.Where(t => t.SourceWarehouseId == sourceWarehouseId.Value);
        if (destinationWarehouseId.HasValue)
            query = query.Where(t => t.DestinationWarehouseId == destinationWarehouseId.Value);
        if (!string.IsNullOrWhiteSpace(status))
            query = query.Where(t => t.Status.ToUpper() == status.Trim().ToUpper());

        var rows = await query.OrderByDescending(t => t.Id).Take(300)
            .Select(t => new InterWarehouseTransferRowWave04Dto(
                t.Id, t.TransferFolio, t.SourceWarehouseId, t.DestinationWarehouseId,
                t.DestinationWarehouseName, t.ProductName, t.SentQuantity,
                t.ConfirmedQuantity, t.TransferDateUtc, t.Status))
            .ToListAsync(ct);

        return Result<IReadOnlyList<InterWarehouseTransferRowWave04Dto>>.Success(rows);
    }

    public async Task<Result<InterWarehouseTransferResultWave04Dto>> CreateInterWarehouseTransferWave04Async(
        int companyId, CreateInterWarehouseTransferWave04Request request, string user = "system", CancellationToken ct = default)
    {
        if (!request.EmployeeId.HasValue || request.EmployeeId.Value <= 0)
            return Result<InterWarehouseTransferResultWave04Dto>.Failure("Debe seleccionar un trabajador.");
        if (request.Lines is null || request.Lines.Count == 0)
            return Result<InterWarehouseTransferResultWave04Dto>.Failure("Debe seleccionar al menos un registro.");

        var stockIds = request.Lines.Select(l => l.StockItemId).Distinct().ToList();
        var stockItems = await _dbContext.WarehouseStockItems
            .Where(s => s.CompanyId == (long)companyId && !s.IsDeleted && stockIds.Contains(s.Id))
            .ToListAsync(ct);

        var now = DateTime.UtcNow;
        var folio = $"TRAS-{now:yyyyMMddHHmmssfff}";
        var actor = string.IsNullOrWhiteSpace(user) ? "system" : user;
        decimal totalQty = 0m;
        int count = 0;

        foreach (var line in request.Lines)
        {
            var stock = stockItems.FirstOrDefault(s => s.Id == line.StockItemId);
            if (stock is null || line.Quantity <= 0)
                continue;
            if (stock.AvailableStock < line.Quantity)
                return Result<InterWarehouseTransferResultWave04Dto>.Failure($"Existencia insuficiente para {stock.ProductCode}.");

            stock.CurrentPhysicalStock -= line.Quantity;
            stock.AvailableStock -= line.Quantity;
            stock.UpdatedAtUtc = now;
            stock.UpdatedBy = actor;

            _dbContext.InterWarehouseTransferConfirmationRecords.Add(new InterWarehouseTransferConfirmationRecord
            {
                CompanyId = companyId,
                TransferFolio = folio,
                SourceWarehouseId = request.SourceWarehouseId,
                DestinationWarehouseId = request.DestinationWarehouseId,
                DestinationWarehouseName = request.DestinationWarehouseName.Trim(),
                ProductName = $"{stock.ProductCode} - {stock.Description}",
                SentQuantity = line.Quantity,
                ConfirmedQuantity = line.Quantity,
                TransferDateUtc = now,
                ConfirmedDateUtc = now,
                Status = "CONFIRMADO",
                CreatedAtUtc = now,
                CreatedBy = actor
            });
            totalQty += line.Quantity;
            count++;
        }

        if (count == 0)
            return Result<InterWarehouseTransferResultWave04Dto>.Failure("Debe seleccionar al menos un registro.");

        await _dbContext.SaveChangesAsync(ct);
        return Result<InterWarehouseTransferResultWave04Dto>.Success(
            new InterWarehouseTransferResultWave04Dto(folio, count, totalQty, "Traspaso entre almacenes guardado correctamente."));
    }

    public async Task<Result<InventoryValuationResponseWave04Dto>> GetInventoryValuationWave04Async(
        int companyId, long? warehouseId = null, string? category = null, string? search = null, CancellationToken ct = default)
    {
        var query = from s in _dbContext.WarehouseStockItems.AsNoTracking()
                    join w in _dbContext.WarehouseStores.AsNoTracking() on s.WarehouseStoreId equals w.Id
                    where !s.IsDeleted && !w.IsDeleted && s.CompanyId == (long)companyId
                    select new { Stock = s, WarehouseName = w.Name };

        if (warehouseId.HasValue)
            query = query.Where(x => x.Stock.WarehouseStoreId == warehouseId.Value);
        if (!string.IsNullOrWhiteSpace(category))
            query = query.Where(x => x.Stock.ProductCategory.ToUpper() == category.Trim().ToUpper());
        if (!string.IsNullOrWhiteSpace(search))
        {
            var term = search.Trim().ToLower();
            query = query.Where(x => x.Stock.ProductCode.ToLower().Contains(term) || x.Stock.Description.ToLower().Contains(term));
        }

        var list = await query.OrderBy(x => x.Stock.ProductCode).Take(400).ToListAsync(ct);
        var rows = list.Select(x => new InventoryValuationRowWave04Dto(
            x.Stock.Id, x.Stock.WarehouseStoreId, x.WarehouseName,
            x.Stock.ProductCode, x.Stock.Description, x.Stock.ProductCategory,
            x.Stock.UnitOfMeasure, x.Stock.CurrentPhysicalStock,
            x.Stock.ReservedStock, x.Stock.AvailableStock,
            x.Stock.AverageUnitCost, Math.Round(x.Stock.CurrentPhysicalStock * x.Stock.AverageUnitCost, 2)))
            .ToList();

        return Result<InventoryValuationResponseWave04Dto>.Success(new InventoryValuationResponseWave04Dto(
            rows.Count, rows.Sum(r => r.CurrentPhysicalStock), rows.Sum(r => r.TotalValue), rows));
    }
}
