using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Vortex.Application.Dtos;
using Vortex.Common.Results;
using Vortex.Domain.Entities;
using Vortex.Domain.Policies;
using Microsoft.EntityFrameworkCore;

namespace Vortex.Infrastructure.Services;

public partial class WarehouseInventoryService
{
	public async Task<List<WarehouseInboundReceiptDto>> GetInboundReceiptsAsync(int companyId, int? warehouseStoreId, WarehouseInboundStatus? status, string? search, int pageNumber = 1, int pageSize = 20, CancellationToken ct = default(CancellationToken))
	{
		IQueryable<WarehouseInboundReceipt> query = from r in _dbContext.WarehouseInboundReceipts.Include((WarehouseInboundReceipt r) => r.Items.Where((WarehouseInboundItem i) => !i.IsDeleted))
			where r.CompanyId == (long)companyId && !r.IsDeleted
			select r;
		if (warehouseStoreId.HasValue && warehouseStoreId.Value > 0)
		{
			query = query.Where((WarehouseInboundReceipt r) => r.WarehouseStoreId == (long)((int?)warehouseStoreId).Value);
		}
		if (status.HasValue)
		{
			query = query.Where((WarehouseInboundReceipt r) => (int)r.Status == (int)((WarehouseInboundStatus?)status).Value);
		}
		if (!string.IsNullOrWhiteSpace(search))
		{
			string term = search.Trim().ToLowerInvariant();
			query = query.Where((WarehouseInboundReceipt r) => r.ReceiptFolio.ToLower().Contains(term) || r.SupplierName.ToLower().Contains(term));
		}
		return await (from r in query.OrderByDescending((WarehouseInboundReceipt r) => r.ReceiptDateUtc).Skip((pageNumber - 1) * pageSize).Take(pageSize)
			select new WarehouseInboundReceiptDto(r.Id, r.CompanyId, r.WarehouseStoreId, r.ReceiptFolio, r.PurchaseOrderFolio, r.SupplierName, r.ReceiptDateUtc, r.ReceivedByEmployeeName, r.TotalAmount, r.Status, r.Notes, r.Items.Select((WarehouseInboundItem i) => new WarehouseInboundItemDto(i.Id, i.WarehouseInboundReceiptId, i.ProductCode, i.Description, i.UnitOfMeasure, i.QuantityReceived, i.UnitCost, i.TotalCost, i.BatchNumber, i.SerialNumber, i.TargetShelfLocation)).ToList())).ToListAsync(ct);
	}

	public async Task<WarehouseInboundReceiptDto> GetInboundReceiptByIdAsync(long id, CancellationToken ct = default(CancellationToken))
	{
		WarehouseInboundReceipt? r = await _dbContext.WarehouseInboundReceipts.Include((WarehouseInboundReceipt x) => x.Items.Where((WarehouseInboundItem i) => !i.IsDeleted)).FirstOrDefaultAsync((WarehouseInboundReceipt x) => x.Id == id && !x.IsDeleted, ct);
		if (r == null)
		{
			throw new KeyNotFoundException($"Recepción con ID {id} no encontrada.");
		}
		return new WarehouseInboundReceiptDto(r.Id, r.CompanyId, r.WarehouseStoreId, r.ReceiptFolio, r.PurchaseOrderFolio, r.SupplierName, r.ReceiptDateUtc, r.ReceivedByEmployeeName, r.TotalAmount, r.Status, r.Notes, r.Items.Select((WarehouseInboundItem i) => new WarehouseInboundItemDto(i.Id, i.WarehouseInboundReceiptId, i.ProductCode, i.Description, i.UnitOfMeasure, i.QuantityReceived, i.UnitCost, i.TotalCost, i.BatchNumber, i.SerialNumber, i.TargetShelfLocation)).ToList());
	}

	public async Task<WarehouseInboundReceiptDto> CreateInboundReceiptAsync(CreateWarehouseInboundReceiptDto request, CancellationToken ct = default(CancellationToken))
	{
		decimal total = request.Items.Sum((AddInboundItemDto i) => i.QuantityReceived * i.UnitCost);
		WarehouseInboundReceipt receipt = new WarehouseInboundReceipt
		{
			CompanyId = request.CompanyId,
			WarehouseStoreId = request.WarehouseStoreId,
			ReceiptFolio = request.ReceiptFolio.Trim().ToUpperInvariant(),
			PurchaseOrderId = request.PurchaseOrderId,
			PurchaseOrderFolio = (request.PurchaseOrderFolio ?? string.Empty),
			SupplierId = request.SupplierId,
			SupplierRfc = (request.SupplierRfc ?? string.Empty),
			SupplierName = (request.SupplierName ?? string.Empty),
			SupplierInvoiceOrRemision = (request.SupplierInvoiceOrRemision ?? string.Empty),
			ReceiptDateUtc = DateTime.UtcNow,
			ReceivedByEmployeeName = request.ReceivedByEmployeeName,
			Currency = (request.Currency ?? "MXN"),
			ExchangeRate = ((request.ExchangeRate > 0m) ? request.ExchangeRate : 1.0m),
			SubtotalAmount = total,
			TotalAmount = total,
			Status = WarehouseInboundStatus.Pendiente,
			Notes = (request.Notes ?? string.Empty),
			CreatedAtUtc = DateTime.UtcNow,
			CreatedBy = request.ReceivedByEmployeeName
		};
		foreach (AddInboundItemDto item in request.Items)
		{
			receipt.Items.Add(new WarehouseInboundItem
			{
				ProductCode = item.ProductCode,
				Description = item.Description,
				UnitOfMeasure = (item.UnitOfMeasure ?? "PZA"),
				QuantityReceived = item.QuantityReceived,
				UnitCost = item.UnitCost,
				TotalCost = item.QuantityReceived * item.UnitCost,
				BatchNumber = (item.BatchNumber ?? string.Empty),
				SerialNumber = (item.SerialNumber ?? string.Empty),
				TargetShelfLocation = (item.TargetShelfLocation ?? string.Empty)
			});
		}
		_dbContext.WarehouseInboundReceipts.Add(receipt);
		await _dbContext.SaveChangesAsync(ct);
		return await GetInboundReceiptByIdAsync(receipt.Id, ct);
	}

	public async Task<WarehouseInboundReceiptDto> ReceiveAndStockInboundReceiptAsync(long id, string inspectedBy, CancellationToken ct = default(CancellationToken))
	{
		WarehouseInboundReceipt? receipt = await _dbContext.WarehouseInboundReceipts.Include((WarehouseInboundReceipt r) => r.Items.Where((WarehouseInboundItem i) => !i.IsDeleted)).FirstOrDefaultAsync((WarehouseInboundReceipt r) => r.Id == id && !r.IsDeleted, ct);
		if (receipt == null)
		{
			throw new KeyNotFoundException($"Recepción con ID {id} no encontrada.");
		}
		foreach (WarehouseInboundItem item in receipt.Items)
		{
			WarehouseStockItem? stockItem = await _dbContext.WarehouseStockItems.FirstOrDefaultAsync((WarehouseStockItem s) => s.CompanyId == receipt.CompanyId && s.WarehouseStoreId == receipt.WarehouseStoreId && s.ProductCode == item.ProductCode && !s.IsDeleted, ct);
			if (stockItem == null)
			{
				stockItem = new WarehouseStockItem
				{
					CompanyId = receipt.CompanyId,
					WarehouseStoreId = receipt.WarehouseStoreId,
					ProductCode = item.ProductCode,
					Description = item.Description,
					UnitOfMeasure = item.UnitOfMeasure,
					CurrentPhysicalStock = item.QuantityReceived,
					AvailableStock = item.QuantityReceived,
					AverageUnitCost = item.UnitCost,
					LastPurchaseCost = item.UnitCost,
					TotalInventoryValue = item.QuantityReceived * item.UnitCost,
					BinLocation = item.TargetShelfLocation,
					IsActive = true,
					CreatedAtUtc = DateTime.UtcNow,
					CreatedBy = inspectedBy
				};
				_dbContext.WarehouseStockItems.Add(stockItem);
			}
			else
			{
				decimal prevStock = stockItem.CurrentPhysicalStock;
				decimal prevCost = stockItem.AverageUnitCost;
				decimal newStock = prevStock + item.QuantityReceived;
				if (newStock > 0m)
				{
					stockItem.AverageUnitCost = (prevStock * prevCost + item.QuantityReceived * item.UnitCost) / newStock;
				}
				stockItem.CurrentPhysicalStock = newStock;
				stockItem.AvailableStock = newStock - stockItem.ReservedStock;
				stockItem.LastPurchaseCost = item.UnitCost;
				stockItem.TotalInventoryValue = stockItem.CurrentPhysicalStock * stockItem.AverageUnitCost;
				stockItem.UpdatedAtUtc = DateTime.UtcNow;
				stockItem.UpdatedBy = inspectedBy;
			}
			InventoryKardexMovement kardex = new InventoryKardexMovement
			{
				CompanyId = receipt.CompanyId,
				WarehouseStoreId = receipt.WarehouseStoreId,
				ProductCode = item.ProductCode,
				MovementDateUtc = DateTime.UtcNow,
				MovementFolio = receipt.ReceiptFolio,
				MovementType = KardexMovementType.EntradaCompra,
				QuantityChange = item.QuantityReceived,
				BalanceQuantity = stockItem.CurrentPhysicalStock,
				UnitCost = item.UnitCost,
				TotalMovementCost = item.QuantityReceived * item.UnitCost,
				BalanceTotalValue = stockItem.TotalInventoryValue,
				ReferenceWorkOrderOrInvoice = receipt.ReceiptFolio,
				Notes = "Entrada por recepción " + receipt.ReceiptFolio,
				CreatedBy = inspectedBy
			};
			_dbContext.InventoryKardexMovements.Add(kardex);
		}
		receipt.Status = WarehouseInboundStatus.Recibido;
		receipt.QualityInspectionNotes = "Inspección aprobada por " + inspectedBy;
		receipt.UpdatedAtUtc = DateTime.UtcNow;
		receipt.UpdatedBy = inspectedBy;
		await _dbContext.SaveChangesAsync(ct);
		return await GetInboundReceiptByIdAsync((int)receipt.Id, ct);
	}

	public async Task<Result<WarehouseMovementDetailDto>> CreateReceiptPurchaseOrderAsync(RegisterReceiptPurchaseOrderRequest request, CancellationToken ct = default(CancellationToken))
	{
		if (request.Items == null || request.Items.Count == 0)
		{
			return Result<WarehouseMovementDetailDto>.Failure("Debe incluir al menos un producto a ingresar.");
		}
		IWarehouseInventoryPolicy policy = _tenantPolicyProvider.GetPolicy<IWarehouseInventoryPolicy>((int)request.CompanyId);
		decimal totalReceiptAmount = request.Items.Sum((MovementItemInputDto i) => i.Quantity * i.UnitPriceMxn);
		int receiptCount = await _dbContext.WarehouseMovementDocuments.CountAsync((WarehouseMovementDocument m) => m.CompanyId == request.CompanyId && (int)m.DocumentType == 1, ct);
		string folio = $"REC-{DateTime.UtcNow:yyyyMMdd}-{receiptCount + 1:D4}";
		string movementHash = policy.GenerateMovementHash(request.CompanyId, folio, request.WarehouseCode, WarehouseMovementDocumentType.ReceiptPurchaseOrder.ToString(), totalReceiptAmount, request.ReceiverEmployeeName);
		WarehouseMovementDocument doc = new WarehouseMovementDocument
		{
			CompanyId = request.CompanyId,
			Folio = folio,
			DocumentType = WarehouseMovementDocumentType.ReceiptPurchaseOrder,
			SourceWarehouseId = request.WarehouseId,
			SourceWarehouseCode = request.WarehouseCode,
			SupplierId = request.SupplierId,
			SupplierInvoiceNumber = (request.SupplierInvoiceNumber ?? string.Empty),
			SupplierInvoiceUuid = (request.SupplierInvoiceUuid ?? string.Empty),
			ReceiverEmployeeId = request.ReceiverEmployeeId,
			ReceiverEmployeeName = request.ReceiverEmployeeName,
			DocumentDateUtc = DateTime.UtcNow,
			TotalCostMxn = totalReceiptAmount,
			Status = WarehouseMovementStatus.CompletedReceived,
			Notes = (request.Notes ?? string.Empty),
			IntegrityHash = movementHash,
			CreatedAtUtc = DateTime.UtcNow,
			CreatedBy = request.ReceiverEmployeeName
		};
		foreach (MovementItemInputDto itemInput in request.Items)
		{
			WarehouseStockItem? stockItem = await _dbContext.WarehouseStockItems.FirstOrDefaultAsync((WarehouseStockItem s) => s.CompanyId == request.CompanyId && s.WarehouseStoreId == request.WarehouseId && (s.ProductId == itemInput.ProductId || s.ProductCode == itemInput.ProductCode) && !s.IsDeleted, ct);
			if (stockItem == null)
			{
				stockItem = new WarehouseStockItem
				{
					CompanyId = request.CompanyId,
					WarehouseStoreId = request.WarehouseId,
					WarehouseCode = request.WarehouseCode,
					ProductId = itemInput.ProductId,
					ProductCode = itemInput.ProductCode,
					Description = itemInput.ProductName,
					ProductCategory = "GENERAL",
					UnitOfMeasure = "PZA",
					CurrentPhysicalStock = itemInput.Quantity,
					ReservedStock = 0m,
					AvailableStock = itemInput.Quantity,
					MinimumStock = 5m,
					MaximumStock = 100m,
					ReorderPoint = 10m,
					AverageUnitCost = itemInput.UnitPriceMxn,
					LastPurchaseCost = itemInput.UnitPriceMxn,
					TotalInventoryValue = itemInput.Quantity * itemInput.UnitPriceMxn,
					BinLocation = (string.IsNullOrWhiteSpace(itemInput.StorageBin) ? "RECEPCION" : itemInput.StorageBin),
					IsActive = true,
					LastRestockedAtUtc = DateTime.UtcNow,
					CreatedAtUtc = DateTime.UtcNow,
					CreatedBy = request.ReceiverEmployeeName
				};
				_dbContext.WarehouseStockItems.Add(stockItem);
			}
			else
			{
				decimal prevStock = stockItem.CurrentPhysicalStock;
				decimal prevCost = stockItem.AverageUnitCost;
				decimal newStock = prevStock + itemInput.Quantity;
				if (newStock > 0m)
				{
					stockItem.AverageUnitCost = (prevStock * prevCost + itemInput.Quantity * itemInput.UnitPriceMxn) / newStock;
				}
				stockItem.CurrentPhysicalStock = newStock;
				stockItem.AvailableStock = newStock - stockItem.ReservedStock;
				stockItem.LastPurchaseCost = itemInput.UnitPriceMxn;
				stockItem.TotalInventoryValue = stockItem.CurrentPhysicalStock * stockItem.AverageUnitCost;
				stockItem.LastRestockedAtUtc = DateTime.UtcNow;
				stockItem.UpdatedAtUtc = DateTime.UtcNow;
				stockItem.UpdatedBy = request.ReceiverEmployeeName;
			}
			WarehouseMovementItem lineItem = new WarehouseMovementItem
			{
				CompanyId = request.CompanyId,
				MovementFolio = folio,
				ProductId = itemInput.ProductId,
				ProductCode = itemInput.ProductCode,
				ProductName = itemInput.ProductName,
				Quantity = itemInput.Quantity,
				UnitPriceMxn = itemInput.UnitPriceMxn,
				LineTotalMxn = itemInput.Quantity * itemInput.UnitPriceMxn,
				SerialNumber = (itemInput.SerialNumber ?? string.Empty),
				BatchNumber = (itemInput.BatchNumber ?? string.Empty),
				StorageBin = (string.IsNullOrWhiteSpace(itemInput.StorageBin) ? stockItem.BinLocation : itemInput.StorageBin),
				Observations = (itemInput.Observations ?? string.Empty),
				CreatedAtUtc = DateTime.UtcNow,
				CreatedBy = request.ReceiverEmployeeName
			};
			doc.Items.Add(lineItem);
		}
		_dbContext.WarehouseMovementDocuments.Add(doc);
		await _dbContext.SaveChangesAsync(ct);
		await LogAuditAsync(request.CompanyId, "WarehouseMovementDocument", doc.Id, "PURCHASE_RECEIPT", $"Recepción de OC {folio} ingresada. Factura: {request.SupplierInvoiceNumber}. Total: ${totalReceiptAmount:N2} MXN.", request.ReceiverEmployeeName, ct);
		List<WarehouseMovementItemDto> itemsDto = doc.Items.Select((WarehouseMovementItem it) => new WarehouseMovementItemDto(it.Id, doc.Id, folio, it.ProductId, it.ProductCode, it.ProductName, it.Quantity, it.UnitPriceMxn, it.LineTotalMxn, it.SerialNumber, it.BatchNumber, it.StorageBin, it.Observations)).ToList();
		WarehouseMovementDetailDto resultDto = new WarehouseMovementDetailDto(doc.Id, doc.CompanyId, doc.Folio, doc.DocumentType, doc.SourceWarehouseId, doc.SourceWarehouseCode, null, string.Empty, null, null, string.Empty, doc.SupplierId, doc.SupplierInvoiceNumber, doc.SupplierInvoiceUuid, null, string.Empty, null, string.Empty, doc.ReceiverEmployeeId, doc.ReceiverEmployeeName, doc.DocumentDateUtc, doc.TotalCostMxn, doc.Status, doc.Notes, doc.IntegrityHash, itemsDto);
		return Result<WarehouseMovementDetailDto>.Success(resultDto);
	}
}
