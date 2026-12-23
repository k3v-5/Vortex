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
	public async Task<Result<IReadOnlyList<WarehouseMovementSummaryDto>>> GetMovementsAsync(long companyId, WarehouseMovementDocumentType? docType = null, WarehouseMovementStatus? status = null, DateTime? fromDate = null, DateTime? toDate = null, CancellationToken ct = default(CancellationToken))
	{
		IQueryable<WarehouseMovementDocument> query = _dbContext.WarehouseMovementDocuments.Where((WarehouseMovementDocument m) => m.CompanyId == companyId && !m.IsDeleted);
		if (docType.HasValue)
		{
			query = query.Where((WarehouseMovementDocument m) => (int)m.DocumentType == (int)((WarehouseMovementDocumentType?)docType).Value);
		}
		if (status.HasValue)
		{
			query = query.Where((WarehouseMovementDocument m) => (int)m.Status == (int)((WarehouseMovementStatus?)status).Value);
		}
		if (fromDate.HasValue)
		{
			query = query.Where((WarehouseMovementDocument m) => m.DocumentDateUtc >= ((DateTime?)fromDate).Value);
		}
		if (toDate.HasValue)
		{
			query = query.Where((WarehouseMovementDocument m) => m.DocumentDateUtc <= ((DateTime?)toDate).Value);
		}
		return Result<IReadOnlyList<WarehouseMovementSummaryDto>>.Success(await (from m in query
			orderby m.DocumentDateUtc descending
			select new WarehouseMovementSummaryDto(m.Id, m.CompanyId, m.Folio, m.DocumentType, m.SourceWarehouseId, m.SourceWarehouseCode, m.TargetWarehouseId, m.TargetWarehouseCode, m.WorkOrderId, m.VehicleEcoNumber, m.SupplierInvoiceNumber, m.RequesterEmployeeName, m.DispatcherEmployeeName, m.ReceiverEmployeeName, m.DocumentDateUtc, m.TotalCostMxn, m.Status, m.IntegrityHash)).ToListAsync(ct));
	}

	public async Task<Result<WarehouseMovementDetailDto>> GetMovementByIdAsync(long id, CancellationToken ct = default(CancellationToken))
	{
		WarehouseMovementDocument? doc = await _dbContext.WarehouseMovementDocuments.Include((WarehouseMovementDocument m) => m.Items.Where((WarehouseMovementItem i) => !i.IsDeleted)).FirstOrDefaultAsync((WarehouseMovementDocument m) => m.Id == id && !m.IsDeleted, ct);
		if (doc == null)
		{
			return Result<WarehouseMovementDetailDto>.Failure($"Movimiento ID {id} no encontrado.");
		}
		WarehouseMovementDetailDto dto = new WarehouseMovementDetailDto(Items: doc.Items.Select((WarehouseMovementItem i) => new WarehouseMovementItemDto(i.Id, i.MovementDocumentId, i.MovementFolio, i.ProductId, i.ProductCode, i.ProductName, i.Quantity, i.UnitPriceMxn, i.LineTotalMxn, i.SerialNumber, i.BatchNumber, i.StorageBin, i.Observations)).ToList(), Id: doc.Id, CompanyId: doc.CompanyId, Folio: doc.Folio, DocumentType: doc.DocumentType, SourceWarehouseId: doc.SourceWarehouseId, SourceWarehouseCode: doc.SourceWarehouseCode, TargetWarehouseId: doc.TargetWarehouseId, TargetWarehouseCode: doc.TargetWarehouseCode, WorkOrderId: doc.WorkOrderId, VehicleUnitId: doc.VehicleUnitId, VehicleEcoNumber: doc.VehicleEcoNumber, SupplierId: doc.SupplierId, SupplierInvoiceNumber: doc.SupplierInvoiceNumber, SupplierInvoiceUuid: doc.SupplierInvoiceUuid, RequesterEmployeeId: doc.RequesterEmployeeId, RequesterEmployeeName: doc.RequesterEmployeeName, DispatcherEmployeeId: doc.DispatcherEmployeeId, DispatcherEmployeeName: doc.DispatcherEmployeeName, ReceiverEmployeeId: doc.ReceiverEmployeeId, ReceiverEmployeeName: doc.ReceiverEmployeeName, DocumentDateUtc: doc.DocumentDateUtc, TotalCostMxn: doc.TotalCostMxn, Status: doc.Status, Notes: doc.Notes, IntegrityHash: doc.IntegrityHash);
		return Result<WarehouseMovementDetailDto>.Success(dto);
	}

	public async Task<Result<WarehouseMovementDetailDto>> CreateInterWarehouseTransferAsync(CreateInterWarehouseTransferRequest request, CancellationToken ct = default(CancellationToken))
	{
		if (_transferValidator != null)
		{
			ValidationResult validation = await _transferValidator.ValidateAsync(request, ct);
			if (!validation.IsValid)
			{
				return Result<WarehouseMovementDetailDto>.Failure(string.Join("; ", validation.Errors.Select((ValidationFailure e) => e.ErrorMessage)));
			}
		}
		IWarehouseInventoryPolicy policy = _tenantPolicyProvider.GetPolicy<IWarehouseInventoryPolicy>((int)request.CompanyId);
		decimal totalTransferAmount = 0m;
		List<(WarehouseStockItem stockItem, decimal transferQty, decimal unitPrice)> stockItemsToDeduct = new List<(WarehouseStockItem, decimal, decimal)>();
		foreach (MovementItemInputDto itemInput in request.Items)
		{
			WarehouseStockItem? stockItem = await _dbContext.WarehouseStockItems.FirstOrDefaultAsync((WarehouseStockItem s) => s.CompanyId == request.CompanyId && s.WarehouseStoreId == request.SourceWarehouseId && (s.ProductId == itemInput.ProductId || s.ProductCode == itemInput.ProductCode) && !s.IsDeleted, ct);
			if (stockItem == null)
			{
				return Result<WarehouseMovementDetailDto>.Failure($"El producto '{itemInput.ProductCode}' no existe en el almacén de origen '{request.SourceWarehouseCode}'.");
			}
			if (stockItem.AvailableStock < itemInput.Quantity)
			{
				return Result<WarehouseMovementDetailDto>.Failure($"Existencia insuficiente para traspaso de '{stockItem.ProductCode}' (Disponible: {stockItem.AvailableStock}, Requerido: {itemInput.Quantity}).");
			}
			decimal unitPrice = ((itemInput.UnitPriceMxn > 0m) ? itemInput.UnitPriceMxn : stockItem.AverageUnitCost);
			totalTransferAmount += itemInput.Quantity * unitPrice;
			stockItemsToDeduct.Add((stockItem, itemInput.Quantity, unitPrice));
		}
		int transferCount = await _dbContext.WarehouseMovementDocuments.CountAsync((WarehouseMovementDocument m) => m.CompanyId == request.CompanyId && (int)m.DocumentType == 3, ct);
		string folio = $"TRP-{DateTime.UtcNow:yyyyMMdd}-{transferCount + 1:D4}";
		string movementHash = policy.GenerateMovementHash(request.CompanyId, folio, request.SourceWarehouseCode, WarehouseMovementDocumentType.InterWarehouseTransferOut.ToString(), totalTransferAmount, request.DispatcherEmployeeName);
		WarehouseMovementDocument doc = new WarehouseMovementDocument
		{
			CompanyId = request.CompanyId,
			Folio = folio,
			DocumentType = WarehouseMovementDocumentType.InterWarehouseTransferOut,
			SourceWarehouseId = request.SourceWarehouseId,
			SourceWarehouseCode = request.SourceWarehouseCode,
			TargetWarehouseId = request.TargetWarehouseId,
			TargetWarehouseCode = request.TargetWarehouseCode,
			DispatcherEmployeeId = request.DispatcherEmployeeId,
			DispatcherEmployeeName = request.DispatcherEmployeeName,
			DocumentDateUtc = DateTime.UtcNow,
			TotalCostMxn = totalTransferAmount,
			Status = WarehouseMovementStatus.DispatchedInTransit,
			Notes = (request.Notes ?? string.Empty),
			IntegrityHash = movementHash,
			CreatedAtUtc = DateTime.UtcNow,
			CreatedBy = request.DispatcherEmployeeName
		};
		for (int i = 0; i < request.Items.Count; i++)
		{
			MovementItemInputDto itemInput2 = request.Items[i];
			var (stockItem2, transferQty, unitPrice2) = stockItemsToDeduct[i];
			stockItem2.CurrentPhysicalStock -= transferQty;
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
				Quantity = transferQty,
				UnitPriceMxn = unitPrice2,
				LineTotalMxn = transferQty * unitPrice2,
				SerialNumber = (itemInput2.SerialNumber ?? string.Empty),
				BatchNumber = (itemInput2.BatchNumber ?? string.Empty),
				StorageBin = (itemInput2.StorageBin ?? string.Empty),
				Observations = (itemInput2.Observations ?? string.Empty),
				CreatedAtUtc = DateTime.UtcNow,
				CreatedBy = request.DispatcherEmployeeName
			};
			doc.Items.Add(lineItem);
		}
		_dbContext.WarehouseMovementDocuments.Add(doc);
		await _dbContext.SaveChangesAsync(ct);
		await LogAuditAsync(request.CompanyId, "WarehouseMovementDocument", doc.Id, "INTER_WAREHOUSE_TRANSFER_DISPATCH", $"Traspaso {folio} despachado hacia {request.TargetWarehouseCode}. Total: ${totalTransferAmount:N2} MXN.", request.DispatcherEmployeeName, ct);
		List<WarehouseMovementItemDto> itemsDto = doc.Items.Select((WarehouseMovementItem it) => new WarehouseMovementItemDto(it.Id, doc.Id, folio, it.ProductId, it.ProductCode, it.ProductName, it.Quantity, it.UnitPriceMxn, it.LineTotalMxn, it.SerialNumber, it.BatchNumber, it.StorageBin, it.Observations)).ToList();
		WarehouseMovementDetailDto resultDto = new WarehouseMovementDetailDto(doc.Id, doc.CompanyId, doc.Folio, doc.DocumentType, doc.SourceWarehouseId, doc.SourceWarehouseCode, doc.TargetWarehouseId, doc.TargetWarehouseCode, null, null, string.Empty, null, string.Empty, string.Empty, null, string.Empty, doc.DispatcherEmployeeId, doc.DispatcherEmployeeName, null, string.Empty, doc.DocumentDateUtc, doc.TotalCostMxn, doc.Status, doc.Notes, doc.IntegrityHash, itemsDto);
		return Result<WarehouseMovementDetailDto>.Success(resultDto);
	}

	public async Task<Result<WarehouseMovementDetailDto>> ConfirmTransferReceiptAsync(ConfirmTransferReceiptRequest request, CancellationToken ct = default(CancellationToken))
	{
		WarehouseMovementDocument? doc = await _dbContext.WarehouseMovementDocuments.Include((WarehouseMovementDocument m) => m.Items.Where((WarehouseMovementItem i) => !i.IsDeleted)).FirstOrDefaultAsync((WarehouseMovementDocument m) => m.Id == request.MovementDocumentId && !m.IsDeleted, ct);
		if (doc == null)
		{
			return Result<WarehouseMovementDetailDto>.Failure($"Documento de traspaso ID {request.MovementDocumentId} no encontrado.");
		}
		if (doc.Status != WarehouseMovementStatus.DispatchedInTransit)
		{
			return Result<WarehouseMovementDetailDto>.Failure($"El traspaso {doc.Folio} no se encuentra en tránsito (Estatus actual: {doc.Status}).");
		}
		if (!doc.TargetWarehouseId.HasValue || doc.TargetWarehouseId.Value <= 0)
		{
			return Result<WarehouseMovementDetailDto>.Failure("El traspaso " + doc.Folio + " no especifica un almacén destino válido.");
		}
		long targetWarehouseId = doc.TargetWarehouseId.Value;
		foreach (WarehouseMovementItem item in doc.Items)
		{
			WarehouseStockItem? targetStockItem = await _dbContext.WarehouseStockItems.FirstOrDefaultAsync((WarehouseStockItem s) => s.CompanyId == doc.CompanyId && s.WarehouseStoreId == targetWarehouseId && (s.ProductId == item.ProductId || s.ProductCode == item.ProductCode) && !s.IsDeleted, ct);
			if (targetStockItem == null)
			{
				targetStockItem = new WarehouseStockItem
				{
					CompanyId = doc.CompanyId,
					WarehouseStoreId = targetWarehouseId,
					WarehouseCode = doc.TargetWarehouseCode,
					ProductId = item.ProductId,
					ProductCode = item.ProductCode,
					Description = item.ProductName,
					ProductCategory = "GENERAL",
					UnitOfMeasure = "PZA",
					CurrentPhysicalStock = item.Quantity,
					ReservedStock = 0m,
					AvailableStock = item.Quantity,
					MinimumStock = 5m,
					MaximumStock = 100m,
					ReorderPoint = 10m,
					AverageUnitCost = item.UnitPriceMxn,
					LastPurchaseCost = item.UnitPriceMxn,
					TotalInventoryValue = item.Quantity * item.UnitPriceMxn,
					BinLocation = "RECEPCION",
					IsActive = true,
					LastRestockedAtUtc = DateTime.UtcNow,
					CreatedAtUtc = DateTime.UtcNow,
					CreatedBy = request.ReceiverEmployeeName
				};
				_dbContext.WarehouseStockItems.Add(targetStockItem);
			}
			else
			{
				decimal prevStock = targetStockItem.CurrentPhysicalStock;
				decimal prevCost = targetStockItem.AverageUnitCost;
				decimal newStock = prevStock + item.Quantity;
				if (newStock > 0m)
				{
					targetStockItem.AverageUnitCost = (prevStock * prevCost + item.Quantity * item.UnitPriceMxn) / newStock;
				}
				targetStockItem.CurrentPhysicalStock = newStock;
				targetStockItem.AvailableStock = newStock - targetStockItem.ReservedStock;
				targetStockItem.LastPurchaseCost = item.UnitPriceMxn;
				targetStockItem.TotalInventoryValue = targetStockItem.CurrentPhysicalStock * targetStockItem.AverageUnitCost;
				targetStockItem.LastRestockedAtUtc = DateTime.UtcNow;
				targetStockItem.UpdatedAtUtc = DateTime.UtcNow;
				targetStockItem.UpdatedBy = request.ReceiverEmployeeName;
			}
		}
		doc.Status = WarehouseMovementStatus.CompletedReceived;
		doc.ReceiverEmployeeId = request.ReceiverEmployeeId;
		doc.ReceiverEmployeeName = request.ReceiverEmployeeName;
		if (!string.IsNullOrWhiteSpace(request.ReceptionNotes))
		{
			doc.Notes = (string.IsNullOrWhiteSpace(doc.Notes) ? request.ReceptionNotes : (doc.Notes + " | Recepción: " + request.ReceptionNotes));
		}
		doc.UpdatedAtUtc = DateTime.UtcNow;
		doc.UpdatedBy = request.ReceiverEmployeeName;
		await _dbContext.SaveChangesAsync(ct);
		await LogAuditAsync(doc.CompanyId, "WarehouseMovementDocument", doc.Id, "INTER_WAREHOUSE_TRANSFER_RECEIPT", $"Traspaso {doc.Folio} recibido y confirmado por {request.ReceiverEmployeeName} en {doc.TargetWarehouseCode}.", request.ReceiverEmployeeName, ct);
		WarehouseMovementDetailDto resultDto = new WarehouseMovementDetailDto(Items: doc.Items.Select((WarehouseMovementItem i) => new WarehouseMovementItemDto(i.Id, i.MovementDocumentId, i.MovementFolio, i.ProductId, i.ProductCode, i.ProductName, i.Quantity, i.UnitPriceMxn, i.LineTotalMxn, i.SerialNumber, i.BatchNumber, i.StorageBin, i.Observations)).ToList(), Id: doc.Id, CompanyId: doc.CompanyId, Folio: doc.Folio, DocumentType: doc.DocumentType, SourceWarehouseId: doc.SourceWarehouseId, SourceWarehouseCode: doc.SourceWarehouseCode, TargetWarehouseId: doc.TargetWarehouseId, TargetWarehouseCode: doc.TargetWarehouseCode, WorkOrderId: doc.WorkOrderId, VehicleUnitId: doc.VehicleUnitId, VehicleEcoNumber: doc.VehicleEcoNumber, SupplierId: doc.SupplierId, SupplierInvoiceNumber: doc.SupplierInvoiceNumber, SupplierInvoiceUuid: doc.SupplierInvoiceUuid, RequesterEmployeeId: doc.RequesterEmployeeId, RequesterEmployeeName: doc.RequesterEmployeeName, DispatcherEmployeeId: doc.DispatcherEmployeeId, DispatcherEmployeeName: doc.DispatcherEmployeeName, ReceiverEmployeeId: doc.ReceiverEmployeeId, ReceiverEmployeeName: doc.ReceiverEmployeeName, DocumentDateUtc: doc.DocumentDateUtc, TotalCostMxn: doc.TotalCostMxn, Status: doc.Status, Notes: doc.Notes, IntegrityHash: doc.IntegrityHash);
		return Result<WarehouseMovementDetailDto>.Success(resultDto);
	}

	public async Task<List<InventoryKardexMovementDto>> GetKardexMovementsAsync(int companyId, int? warehouseStoreId, string? productCode, int pageNumber = 1, int pageSize = 50, CancellationToken ct = default(CancellationToken))
	{
		IQueryable<InventoryKardexMovement> query = _dbContext.InventoryKardexMovements.Where((InventoryKardexMovement k) => k.CompanyId == (long)companyId);
		if (warehouseStoreId.HasValue && warehouseStoreId.Value > 0)
		{
			query = query.Where((InventoryKardexMovement k) => k.WarehouseStoreId == (long)((int?)warehouseStoreId).Value);
		}
		if (!string.IsNullOrWhiteSpace(productCode))
		{
			query = query.Where((InventoryKardexMovement k) => k.ProductCode == productCode);
		}
		return await (from k in query.OrderByDescending((InventoryKardexMovement k) => k.MovementDateUtc).Skip((pageNumber - 1) * pageSize).Take(pageSize)
			select new InventoryKardexMovementDto(k.Id, k.CompanyId, k.WarehouseStoreId, k.ProductCode, k.MovementDateUtc, k.MovementFolio, k.MovementType, k.QuantityChange, k.BalanceQuantity, k.UnitCost, k.TotalMovementCost, k.BalanceTotalValue, k.Notes)).ToListAsync(ct);
	}
}
