using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Vortex.Application.Dtos;
using Vortex.Common.Results;
using Vortex.Domain.Entities;
using Vortex.Domain.Policies;
using FluentValidation.Results;
using Microsoft.EntityFrameworkCore;

namespace Vortex.Infrastructure.Services;

public partial class WarehouseInventoryService
{
	public async Task<List<WarehouseOutboundDispatchDto>> GetOutboundDispatchesAsync(int companyId, int? warehouseStoreId, WarehouseDispatchStatus? status, WarehouseDispatchType? dispatchType, string? search, int pageNumber = 1, int pageSize = 20, CancellationToken ct = default(CancellationToken))
	{
		IQueryable<WarehouseOutboundDispatch> query = from d in _dbContext.WarehouseOutboundDispatches.Include((WarehouseOutboundDispatch d) => d.Items.Where((WarehouseOutboundItem i) => !i.IsDeleted))
			where d.CompanyId == (long)companyId && !d.IsDeleted
			select d;
		if (warehouseStoreId.HasValue && warehouseStoreId.Value > 0)
		{
			query = query.Where((WarehouseOutboundDispatch d) => d.WarehouseStoreId == (long)((int?)warehouseStoreId).Value);
		}
		if (status.HasValue)
		{
			query = query.Where((WarehouseOutboundDispatch d) => (int)d.Status == (int)((WarehouseDispatchStatus?)status).Value);
		}
		if (dispatchType.HasValue)
		{
			query = query.Where((WarehouseOutboundDispatch d) => (int)d.DispatchType == (int)((WarehouseDispatchType?)dispatchType).Value);
		}
		return await (from d in query.OrderByDescending((WarehouseOutboundDispatch d) => d.DispatchDateUtc).Skip((pageNumber - 1) * pageSize).Take(pageSize)
			select new WarehouseOutboundDispatchDto(d.Id, d.CompanyId, d.WarehouseStoreId, d.DispatchFolio, d.DispatchType, d.WorkOrderId, d.VehicleEconomicNumber, d.RequestedByEmployeeName, d.DispatchedByEmployeeName, d.DispatchDateUtc, d.TotalCostValue, d.Status, d.Notes, d.Items.Select((WarehouseOutboundItem i) => new WarehouseOutboundItemDto(i.Id, i.WarehouseOutboundDispatchId, i.ProductCode, i.Description, i.UnitOfMeasure, i.QuantityDispatched, i.UnitCost, i.TotalCost)).ToList())).ToListAsync(ct);
	}

	public async Task<WarehouseOutboundDispatchDto> GetOutboundDispatchByIdAsync(long id, CancellationToken ct = default(CancellationToken))
	{
		WarehouseOutboundDispatch? d = await _dbContext.WarehouseOutboundDispatches.Include((WarehouseOutboundDispatch x) => x.Items.Where((WarehouseOutboundItem i) => !i.IsDeleted)).FirstOrDefaultAsync((WarehouseOutboundDispatch x) => x.Id == id && !x.IsDeleted, ct);
		if (d == null)
		{
			throw new KeyNotFoundException($"Despacho con ID {id} no encontrado.");
		}
		return new WarehouseOutboundDispatchDto(d.Id, d.CompanyId, d.WarehouseStoreId, d.DispatchFolio, d.DispatchType, d.WorkOrderId, d.VehicleEconomicNumber, d.RequestedByEmployeeName, d.DispatchedByEmployeeName, d.DispatchDateUtc, d.TotalCostValue, d.Status, d.Notes, d.Items.Select((WarehouseOutboundItem i) => new WarehouseOutboundItemDto(i.Id, i.WarehouseOutboundDispatchId, i.ProductCode, i.Description, i.UnitOfMeasure, i.QuantityDispatched, i.UnitCost, i.TotalCost)).ToList());
	}

	public async Task<WarehouseOutboundDispatchDto> CreateOutboundDispatchAsync(CreateWarehouseOutboundDispatchDto request, CancellationToken ct = default(CancellationToken))
	{
		IWarehouseInventoryPolicy policy = _tenantPolicyProvider.GetPolicy<IWarehouseInventoryPolicy>((int)request.CompanyId);
		WarehouseOutboundDispatch dispatch = new WarehouseOutboundDispatch
		{
			CompanyId = request.CompanyId,
			WarehouseStoreId = request.WarehouseStoreId,
			DispatchFolio = request.DispatchFolio.Trim().ToUpperInvariant(),
			DispatchType = request.DispatchType,
			WorkOrderId = request.WorkOrderId,
			VehicleEconomicNumber = (request.VehicleEconomicNumber ?? string.Empty),
			DestinationWarehouseStoreId = request.DestinationWarehouseStoreId,
			RequestedByEmployeeName = request.RequestedByEmployeeName,
			DispatchedByEmployeeName = request.DispatchedByEmployeeName,
			DispatchDateUtc = DateTime.UtcNow,
			Status = WarehouseDispatchStatus.Despachado,
			Notes = (request.Notes ?? string.Empty),
			CreatedAtUtc = DateTime.UtcNow,
			CreatedBy = request.DispatchedByEmployeeName
		};
		decimal totalCost = 0m;
		foreach (AddOutboundItemDto item in request.Items)
		{
			WarehouseStockItem? stockItem = await _dbContext.WarehouseStockItems.FirstOrDefaultAsync((WarehouseStockItem s) => s.CompanyId == request.CompanyId && s.WarehouseStoreId == request.WarehouseStoreId && s.ProductCode == item.ProductCode && !s.IsDeleted, ct);
			if (stockItem == null)
			{
				throw new InvalidOperationException("Stock insuficiente en almacén para el producto '" + item.ProductCode + "'. No existe registro en inventario.");
			}
			policy.ValidateOutboundDispatch(stockItem, item.QuantityDispatched);
			decimal lineCost = item.QuantityDispatched * stockItem.AverageUnitCost;
			totalCost += lineCost;
			stockItem.CurrentPhysicalStock -= item.QuantityDispatched;
			stockItem.AvailableStock = stockItem.CurrentPhysicalStock - stockItem.ReservedStock;
			stockItem.TotalInventoryValue = stockItem.CurrentPhysicalStock * stockItem.AverageUnitCost;
			stockItem.UpdatedAtUtc = DateTime.UtcNow;
			stockItem.UpdatedBy = request.DispatchedByEmployeeName;
			dispatch.Items.Add(new WarehouseOutboundItem
			{
				ProductCode = item.ProductCode,
				Description = stockItem.Description,
				UnitOfMeasure = stockItem.UnitOfMeasure,
				QuantityDispatched = item.QuantityDispatched,
				UnitCost = stockItem.AverageUnitCost,
				TotalCost = lineCost,
				SourceShelfLocation = stockItem.BinLocation
			});
			InventoryKardexMovement kardex = new InventoryKardexMovement
			{
				CompanyId = request.CompanyId,
				WarehouseStoreId = request.WarehouseStoreId,
				ProductCode = item.ProductCode,
				MovementDateUtc = DateTime.UtcNow,
				MovementFolio = request.DispatchFolio,
				MovementType = KardexMovementType.SalidaConsumoOT,
				QuantityChange = -item.QuantityDispatched,
				BalanceQuantity = stockItem.CurrentPhysicalStock,
				UnitCost = stockItem.AverageUnitCost,
				TotalMovementCost = lineCost,
				BalanceTotalValue = stockItem.TotalInventoryValue,
				ReferenceWorkOrderOrInvoice = request.DispatchFolio,
				Notes = "Salida por " + request.DispatchFolio,
				CreatedBy = request.DispatchedByEmployeeName
			};
			_dbContext.InventoryKardexMovements.Add(kardex);
		}
		dispatch.TotalCostValue = totalCost;
		_dbContext.WarehouseOutboundDispatches.Add(dispatch);
		await _dbContext.SaveChangesAsync(ct);
		return await GetOutboundDispatchByIdAsync(dispatch.Id, ct);
	}

	public async Task<WarehouseOutboundDispatchDto> DispatchAndRelieveStockAsync(long id, string dispatchedBy, CancellationToken ct = default(CancellationToken))
	{
		return await GetOutboundDispatchByIdAsync(id, ct);
	}

	public async Task<Result<WarehouseMovementDetailDto>> CreateExpressIssueAsync(RegisterExpressIssueRequest request, CancellationToken ct = default(CancellationToken))
	{
		if (_expressIssueValidator != null)
		{
			ValidationResult validation = await _expressIssueValidator.ValidateAsync(request, ct);
			if (!validation.IsValid)
			{
				return Result<WarehouseMovementDetailDto>.Failure(string.Join("; ", validation.Errors.Select((ValidationFailure e) => e.ErrorMessage)));
			}
		}
		IWarehouseInventoryPolicy policy = _tenantPolicyProvider.GetPolicy<IWarehouseInventoryPolicy>((int)request.CompanyId);
		decimal totalIssueAmount = 0m;
		List<(WarehouseStockItem stockItem, decimal requestedQty, decimal unitPrice)> stockItemsToUpdate = new List<(WarehouseStockItem, decimal, decimal)>();
		foreach (MovementItemInputDto itemInput in request.Items)
		{
			WarehouseStockItem? stockItem = await _dbContext.WarehouseStockItems.FirstOrDefaultAsync((WarehouseStockItem s) => s.CompanyId == request.CompanyId && s.WarehouseStoreId == request.SourceWarehouseId && s.ProductId == itemInput.ProductId && !s.IsDeleted, ct);
			if (stockItem == null)
			{
				stockItem = await _dbContext.WarehouseStockItems.FirstOrDefaultAsync((WarehouseStockItem s) => s.CompanyId == request.CompanyId && s.WarehouseStoreId == request.SourceWarehouseId && s.ProductCode == itemInput.ProductCode && !s.IsDeleted, ct);
			}
			if (stockItem == null)
			{
				return Result<WarehouseMovementDetailDto>.Failure($"El producto '{itemInput.ProductCode} - {itemInput.ProductName}' no existe en el almacén '{request.SourceWarehouseCode}'.");
			}
			decimal unitPrice = ((itemInput.UnitPriceMxn > 0m) ? itemInput.UnitPriceMxn : stockItem.AverageUnitCost);
			decimal lineValue = itemInput.Quantity * unitPrice;
			totalIssueAmount += lineValue;
			var (isAllowed, reason) = policy.ValidateExpressIssue(stockItem.AvailableStock, itemInput.Quantity, request.WorkOrderId.HasValue && request.WorkOrderId.Value > 0, lineValue);
			if (!isAllowed)
			{
				return Result<WarehouseMovementDetailDto>.Failure("Validación de Salida Express denegada para '" + stockItem.ProductCode + "': " + reason);
			}
			stockItemsToUpdate.Add((stockItem, itemInput.Quantity, unitPrice));
		}
		int issueCount = await _dbContext.WarehouseMovementDocuments.CountAsync((WarehouseMovementDocument m) => m.CompanyId == request.CompanyId && (int)m.DocumentType == 2, ct);
		string folio = $"EXP-{DateTime.UtcNow:yyyyMMdd}-{issueCount + 1:D4}";
		string movementHash = policy.GenerateMovementHash(request.CompanyId, folio, request.SourceWarehouseCode, WarehouseMovementDocumentType.ExpressWorkshopIssue.ToString(), totalIssueAmount, request.DispatcherEmployeeName);
		WarehouseMovementDocument doc = new WarehouseMovementDocument
		{
			CompanyId = request.CompanyId,
			Folio = folio,
			DocumentType = WarehouseMovementDocumentType.ExpressWorkshopIssue,
			SourceWarehouseId = request.SourceWarehouseId,
			SourceWarehouseCode = request.SourceWarehouseCode,
			WorkOrderId = request.WorkOrderId,
			VehicleUnitId = request.VehicleUnitId,
			VehicleEcoNumber = (request.VehicleEcoNumber ?? string.Empty),
			RequesterEmployeeId = request.RequesterEmployeeId,
			RequesterEmployeeName = request.RequesterEmployeeName,
			DispatcherEmployeeId = request.DispatcherEmployeeId,
			DispatcherEmployeeName = request.DispatcherEmployeeName,
			DocumentDateUtc = DateTime.UtcNow,
			TotalCostMxn = totalIssueAmount,
			Status = WarehouseMovementStatus.CompletedReceived,
			Notes = (request.Notes ?? string.Empty),
			IntegrityHash = movementHash,
			CreatedAtUtc = DateTime.UtcNow,
			CreatedBy = request.DispatcherEmployeeName
		};
		for (int i = 0; i < request.Items.Count; i++)
		{
			MovementItemInputDto itemInput2 = request.Items[i];
			var (stockItem2, requestedQty, unitPrice2) = stockItemsToUpdate[i];
			stockItem2.CurrentPhysicalStock -= requestedQty;
			stockItem2.AvailableStock = stockItem2.CurrentPhysicalStock - stockItem2.ReservedStock;
			stockItem2.TotalInventoryValue = stockItem2.CurrentPhysicalStock * stockItem2.AverageUnitCost;
			stockItem2.UpdatedAtUtc = DateTime.UtcNow;
			stockItem2.UpdatedBy = request.DispatcherEmployeeName;
			WarehouseMovementItem lineItem = new WarehouseMovementItem
			{
				CompanyId = request.CompanyId,
				MovementFolio = folio,
				ProductId = itemInput2.ProductId,
				ProductCode = itemInput2.ProductCode,
				ProductName = itemInput2.ProductName,
				Quantity = requestedQty,
				UnitPriceMxn = unitPrice2,
				LineTotalMxn = requestedQty * unitPrice2,
				SerialNumber = (itemInput2.SerialNumber ?? string.Empty),
				BatchNumber = (itemInput2.BatchNumber ?? string.Empty),
				StorageBin = (string.IsNullOrWhiteSpace(itemInput2.StorageBin) ? stockItem2.BinLocation : itemInput2.StorageBin),
				Observations = (itemInput2.Observations ?? string.Empty),
				CreatedAtUtc = DateTime.UtcNow,
				CreatedBy = request.DispatcherEmployeeName
			};
			doc.Items.Add(lineItem);
		}
		_dbContext.WarehouseMovementDocuments.Add(doc);
		await _dbContext.SaveChangesAsync(ct);
		await LogAuditAsync(request.CompanyId, "WarehouseMovementDocument", doc.Id, "EXPRESS_ISSUE", $"Salida Express {folio} despachada a taller. Total: ${totalIssueAmount:N2} MXN.", request.DispatcherEmployeeName, ct);
		List<WarehouseMovementItemDto> itemsDto = doc.Items.Select((WarehouseMovementItem it) => new WarehouseMovementItemDto(it.Id, doc.Id, folio, it.ProductId, it.ProductCode, it.ProductName, it.Quantity, it.UnitPriceMxn, it.LineTotalMxn, it.SerialNumber, it.BatchNumber, it.StorageBin, it.Observations)).ToList();
		WarehouseMovementDetailDto resultDto = new WarehouseMovementDetailDto(doc.Id, doc.CompanyId, doc.Folio, doc.DocumentType, doc.SourceWarehouseId, doc.SourceWarehouseCode, null, string.Empty, doc.WorkOrderId, doc.VehicleUnitId, doc.VehicleEcoNumber, null, string.Empty, string.Empty, doc.RequesterEmployeeId, doc.RequesterEmployeeName, doc.DispatcherEmployeeId, doc.DispatcherEmployeeName, null, string.Empty, doc.DocumentDateUtc, doc.TotalCostMxn, doc.Status, doc.Notes, doc.IntegrityHash, itemsDto);
		return Result<WarehouseMovementDetailDto>.Success(resultDto);
	}
}
