using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Vortex.Application.Dtos;
using Vortex.Application.Interfaces;
using Vortex.Common.Results;
using Vortex.Domain.Entities;
using FluentValidation.Results;
using Microsoft.EntityFrameworkCore;

namespace Vortex.Infrastructure.Services;

public partial class WarehouseInventoryService
{
	public async Task<List<WarehouseStockItemDto>> GetStockItemsAsync(int companyId, int? warehouseStoreId, string? search, bool? belowReorderPoint, int pageNumber = 1, int pageSize = 20, CancellationToken ct = default(CancellationToken))
	{
		IQueryable<WarehouseStockItem> query = _dbContext.WarehouseStockItems.Where((WarehouseStockItem s) => s.CompanyId == (long)companyId && !s.IsDeleted);
		if (warehouseStoreId.HasValue && warehouseStoreId.Value > 0)
		{
			query = query.Where((WarehouseStockItem s) => s.WarehouseStoreId == (long)((int?)warehouseStoreId).Value);
		}
		if (belowReorderPoint.HasValue && belowReorderPoint.Value)
		{
			query = query.Where((WarehouseStockItem s) => s.CurrentPhysicalStock <= s.ReorderPoint);
		}
		if (!string.IsNullOrWhiteSpace(search))
		{
			string term = search.Trim().ToLowerInvariant();
			query = query.Where((WarehouseStockItem s) => s.ProductCode.ToLower().Contains(term) || s.Description.ToLower().Contains(term));
		}
		return await (from s in query.OrderBy((WarehouseStockItem s) => s.ProductCode).Skip((pageNumber - 1) * pageSize).Take(pageSize)
			select new WarehouseStockItemDto(s.Id, s.CompanyId, s.WarehouseStoreId, s.WarehouseCode, s.ProductId, s.ProductCode, s.Description, s.ProductCategory, s.UnitOfMeasure, s.CurrentPhysicalStock, s.ReservedStock, s.AvailableStock, s.MinimumStock, s.MaximumStock, s.ReorderPoint, s.AverageUnitCost, s.LastPurchaseCost, s.BinLocation, s.IsActive, s.LastRestockedAtUtc)).ToListAsync(ct);
	}

	public async Task<WarehouseStockItemDto> CreateOrUpdateStockItemAsync(CreateWarehouseStockItemDto request, CancellationToken ct = default(CancellationToken))
	{
		WarehouseStockItem? item = await _dbContext.WarehouseStockItems.FirstOrDefaultAsync((WarehouseStockItem s) => s.CompanyId == request.CompanyId && s.WarehouseStoreId == request.WarehouseStoreId && s.ProductCode == request.ProductCode && !s.IsDeleted, ct);
		if (item == null)
		{
			item = new WarehouseStockItem
			{
				CompanyId = request.CompanyId,
				WarehouseStoreId = request.WarehouseStoreId,
				ProductCode = request.ProductCode.Trim().ToUpperInvariant(),
				Description = request.Description.Trim(),
				ProductCategory = (request.ProductCategory?.Trim() ?? string.Empty),
				UnitOfMeasure = (string.IsNullOrWhiteSpace(request.UnitOfMeasure) ? "PZA" : request.UnitOfMeasure.Trim().ToUpperInvariant()),
				Aisle = (request.Aisle?.Trim() ?? string.Empty),
				Rack = (request.Rack?.Trim() ?? string.Empty),
				Shelf = (request.Shelf?.Trim() ?? string.Empty),
				BinLocation = (request.BinLocation?.Trim() ?? string.Empty),
				CurrentPhysicalStock = request.InitialStock,
				ReservedStock = 0m,
				AvailableStock = request.InitialStock,
				MinimumStock = request.MinimumStock,
				MaximumStock = request.MaximumStock,
				ReorderPoint = request.ReorderPoint,
				AverageUnitCost = request.UnitCost,
				LastPurchaseCost = request.UnitCost,
				TotalInventoryValue = request.InitialStock * request.UnitCost,
				IsActive = true,
				CreatedAtUtc = DateTime.UtcNow,
				CreatedBy = "SYSTEM"
			};
			_dbContext.WarehouseStockItems.Add(item);
			if (request.InitialStock > 0m)
			{
				InventoryKardexMovement kardex = new InventoryKardexMovement
				{
					CompanyId = request.CompanyId,
					WarehouseStoreId = request.WarehouseStoreId,
					ProductCode = request.ProductCode,
					MovementDateUtc = DateTime.UtcNow,
					MovementFolio = $"INI-{DateTime.UtcNow:yyyyMMddHHmmss}",
					MovementType = KardexMovementType.AjusteFisicoAlta,
					QuantityChange = request.InitialStock,
					BalanceQuantity = request.InitialStock,
					UnitCost = request.UnitCost,
					TotalMovementCost = request.InitialStock * request.UnitCost,
					BalanceTotalValue = request.InitialStock * request.UnitCost,
					ReferenceWorkOrderOrInvoice = "STOCK_INICIAL",
					Notes = "Alta de inventario inicial"
				};
				_dbContext.InventoryKardexMovements.Add(kardex);
			}
		}
		else
		{
			item.Description = request.Description.Trim();
			item.ProductCategory = request.ProductCategory?.Trim() ?? string.Empty;
			item.MinimumStock = request.MinimumStock;
			item.MaximumStock = request.MaximumStock;
			item.ReorderPoint = request.ReorderPoint;
			item.Aisle = request.Aisle?.Trim() ?? item.Aisle;
			item.Rack = request.Rack?.Trim() ?? item.Rack;
			item.Shelf = request.Shelf?.Trim() ?? item.Shelf;
			item.BinLocation = request.BinLocation?.Trim() ?? item.BinLocation;
			item.UpdatedAtUtc = DateTime.UtcNow;
			item.UpdatedBy = "SYSTEM";
		}
		await _dbContext.SaveChangesAsync(ct);
		return new WarehouseStockItemDto(item.Id, item.CompanyId, item.WarehouseStoreId, item.WarehouseCode, item.ProductId, item.ProductCode, item.Description, item.ProductCategory, item.UnitOfMeasure, item.CurrentPhysicalStock, item.ReservedStock, item.AvailableStock, item.MinimumStock, item.MaximumStock, item.ReorderPoint, item.AverageUnitCost, item.LastPurchaseCost, item.BinLocation, item.IsActive, item.LastRestockedAtUtc);
	}

	public async Task<Result<IReadOnlyList<WarehouseStockItemDto>>> GetStockItemsAsync(long companyId, long? warehouseId = null, string? search = null, CancellationToken ct = default(CancellationToken))
	{
		IQueryable<WarehouseStockItem> query = _dbContext.WarehouseStockItems.Where((WarehouseStockItem s) => s.CompanyId == companyId && !s.IsDeleted);
		if (warehouseId.HasValue && warehouseId.Value > 0)
		{
			query = query.Where((WarehouseStockItem s) => s.WarehouseStoreId == ((long?)warehouseId).Value);
		}
		if (!string.IsNullOrWhiteSpace(search))
		{
			string term = search.Trim().ToLowerInvariant();
			query = query.Where((WarehouseStockItem s) => s.ProductCode.ToLower().Contains(term) || s.Description.ToLower().Contains(term) || s.ProductCategory.ToLower().Contains(term) || s.BinLocation.ToLower().Contains(term));
		}
		return Result<IReadOnlyList<WarehouseStockItemDto>>.Success(await (from s in query
			orderby s.ProductCode
			select new WarehouseStockItemDto(s.Id, s.CompanyId, s.WarehouseStoreId, s.WarehouseCode, s.ProductId, s.ProductCode, s.Description, s.ProductCategory, s.UnitOfMeasure, s.CurrentPhysicalStock, s.ReservedStock, s.AvailableStock, s.MinimumStock, s.MaximumStock, s.ReorderPoint, s.AverageUnitCost, s.LastPurchaseCost, s.BinLocation, s.IsActive, s.LastRestockedAtUtc)).ToListAsync(ct));
	}

	public async Task<Result<WarehouseStockItemDto>> GetStockItemDetailAsync(long stockItemId, CancellationToken ct = default(CancellationToken))
	{
		WarehouseStockItem? s = await _dbContext.WarehouseStockItems.FirstOrDefaultAsync((WarehouseStockItem x) => x.Id == stockItemId && !x.IsDeleted, ct);
		if (s == null)
		{
			return Result<WarehouseStockItemDto>.Failure($"Artículo de inventario ID {stockItemId} no encontrado.");
		}
		WarehouseStockItemDto dto = new WarehouseStockItemDto(s.Id, s.CompanyId, s.WarehouseStoreId, s.WarehouseCode, s.ProductId, s.ProductCode, s.Description, s.ProductCategory, s.UnitOfMeasure, s.CurrentPhysicalStock, s.ReservedStock, s.AvailableStock, s.MinimumStock, s.MaximumStock, s.ReorderPoint, s.AverageUnitCost, s.LastPurchaseCost, s.BinLocation, s.IsActive, s.LastRestockedAtUtc);
		return Result<WarehouseStockItemDto>.Success(dto);
	}

	public async Task<Result<WarehouseStockItemDto>> CreateOrUpdateStockItemAsync(CreateOrUpdateStockItemRequest request, CancellationToken ct = default(CancellationToken))
	{
		if (_stockItemValidator != null)
		{
			ValidationResult validation = await _stockItemValidator.ValidateAsync(request, ct);
			if (!validation.IsValid)
			{
				return Result<WarehouseStockItemDto>.Failure(string.Join("; ", validation.Errors.Select((ValidationFailure e) => e.ErrorMessage)));
			}
		}
		WarehouseStockItem? item = await _dbContext.WarehouseStockItems.FirstOrDefaultAsync((WarehouseStockItem s) => s.CompanyId == request.CompanyId && s.WarehouseStoreId == request.WarehouseId && s.ProductCode == request.ProductCode && !s.IsDeleted, ct);
		if (item == null)
		{
			item = new WarehouseStockItem
			{
				CompanyId = request.CompanyId,
				WarehouseStoreId = request.WarehouseId,
				WarehouseCode = request.WarehouseCode.Trim().ToUpperInvariant(),
				ProductId = request.ProductId,
				ProductCode = request.ProductCode.Trim().ToUpperInvariant(),
				Description = request.ProductName.Trim(),
				ProductCategory = request.FamilyCategory.Trim(),
				UnitOfMeasure = (string.IsNullOrWhiteSpace(request.UnitOfMeasure) ? "PZA" : request.UnitOfMeasure.Trim().ToUpperInvariant()),
				CurrentPhysicalStock = request.CurrentStock,
				ReservedStock = 0m,
				AvailableStock = request.CurrentStock,
				MinimumStock = request.MinStock,
				MaximumStock = request.MaxStock,
				ReorderPoint = request.ReorderPoint,
				AverageUnitCost = request.AverageCostMxn,
				LastPurchaseCost = request.AverageCostMxn,
				BinLocation = request.StorageBinLocation.Trim(),
				TotalInventoryValue = request.CurrentStock * request.AverageCostMxn,
				IsActive = true,
				LastRestockedAtUtc = DateTime.UtcNow,
				CreatedAtUtc = DateTime.UtcNow,
				CreatedBy = "SYSTEM"
			};
			_dbContext.WarehouseStockItems.Add(item);
		}
		else
		{
			item.Description = request.ProductName.Trim();
			item.ProductCategory = request.FamilyCategory.Trim();
			item.MinimumStock = request.MinStock;
			item.MaximumStock = request.MaxStock;
			item.ReorderPoint = request.ReorderPoint;
			item.AverageUnitCost = request.AverageCostMxn;
			item.BinLocation = request.StorageBinLocation.Trim();
			item.AvailableStock = item.CurrentPhysicalStock - item.ReservedStock;
			item.TotalInventoryValue = item.CurrentPhysicalStock * item.AverageUnitCost;
			item.UpdatedAtUtc = DateTime.UtcNow;
			item.UpdatedBy = "SYSTEM";
		}
		await _dbContext.SaveChangesAsync(ct);
		WarehouseStockItemDto dto = new WarehouseStockItemDto(item.Id, item.CompanyId, item.WarehouseStoreId, item.WarehouseCode, item.ProductId, item.ProductCode, item.Description, item.ProductCategory, item.UnitOfMeasure, item.CurrentPhysicalStock, item.ReservedStock, item.AvailableStock, item.MinimumStock, item.MaximumStock, item.ReorderPoint, item.AverageUnitCost, item.LastPurchaseCost, item.BinLocation, item.IsActive, item.LastRestockedAtUtc);
		return Result<WarehouseStockItemDto>.Success(dto);
	}
}
