using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Vortex.Application.Features.WarehousePartsRequisition.Dtos;
using Vortex.Domain.Entities;
using Vortex.Domain.Policies;
using Microsoft.EntityFrameworkCore;

namespace Vortex.Infrastructure.Services;

public partial class WarehousePartsRequisitionService
{
    public async Task<IReadOnlyList<WarehouseLocationDto>> GetWarehouseLocationsAsync(int companyId, CancellationToken ct = default)
    {
        await EnsureSeedDataAsync(companyId, ct);
        var list = await _dbContext.WarehouseLocations
            .AsNoTracking()
            .Where(w => w.CompanyId == companyId)
            .OrderBy(w => w.WarehouseCode)
            .ToListAsync(ct);

        return list.Select(w => new WarehouseLocationDto(
            w.Id,
            w.CompanyId,
            w.WarehouseCode,
            w.WarehouseName,
            w.WarehouseType,
            w.Address,
            w.City,
            w.State,
            w.IsWorkshop,
            w.IsConsignment,
            w.IsTransitTransfer,
            w.IsDieselDispenser,
            w.IsUreaDispenser,
            w.Status
        )).ToList();
    }

    public async Task<WarehouseLocationDto> CreateWarehouseLocationAsync(int companyId, CreateWarehouseLocationRequest request, CancellationToken ct = default)
    {
        var entity = new WarehouseLocation
        {
            CompanyId = companyId,
            WarehouseCode = request.WarehouseCode.Trim().ToUpperInvariant(),
            WarehouseName = request.WarehouseName.Trim(),
            WarehouseType = request.WarehouseType.Trim().ToUpperInvariant(),
            Address = request.Address.Trim(),
            City = request.City.Trim(),
            State = request.State.Trim(),
            IsWorkshop = request.IsWorkshop,
            IsConsignment = request.IsConsignment,
            IsTransitTransfer = request.IsTransitTransfer,
            IsDieselDispenser = request.IsDieselDispenser,
            IsUreaDispenser = request.IsUreaDispenser,
            Status = "ACTIVE",
            CreatedAtUtc = DateTime.UtcNow,
            CreatedBy = "SYSTEM"
        };

        _dbContext.WarehouseLocations.Add(entity);
        await _dbContext.SaveChangesAsync(ct);

        return new WarehouseLocationDto(
            entity.Id,
            entity.CompanyId,
            entity.WarehouseCode,
            entity.WarehouseName,
            entity.WarehouseType,
            entity.Address,
            entity.City,
            entity.State,
            entity.IsWorkshop,
            entity.IsConsignment,
            entity.IsTransitTransfer,
            entity.IsDieselDispenser,
            entity.IsUreaDispenser,
            entity.Status
        );
    }

    public async Task<IReadOnlyList<WarehousePartItemDto>> GetPartItemsAsync(int companyId, int? warehouseId = null, string? search = null, CancellationToken ct = default)
    {
        await EnsureSeedDataAsync(companyId, ct);
        var policy = _policyProvider.GetPolicy<IWarehousePartsRequisitionPolicy>(companyId);

        var query = _dbContext.WarehousePartItems
            .AsNoTracking()
            .Where(p => p.CompanyId == companyId);

        if (warehouseId.HasValue && warehouseId.Value > 0)
        {
            query = query.Where(p => p.WarehouseId == warehouseId.Value);
        }

        if (!string.IsNullOrWhiteSpace(search))
        {
            var term = search.Trim().ToLowerInvariant();
            query = query.Where(p => p.PartNumber.ToLower().Contains(term) || p.Description.ToLower().Contains(term));
        }

        var list = await query.OrderBy(p => p.PartNumber).ToListAsync(ct);

        return list.Select(p => new WarehousePartItemDto(
            p.Id,
            p.CompanyId,
            p.WarehouseId,
            p.WarehouseCode,
            p.PartNumber,
            p.Description,
            p.Category,
            p.CurrentStock,
            p.MinimumStock,
            p.MaximumStock,
            p.ReorderPoint,
            p.AverageUnitCost,
            p.LastPurchasePrice,
            p.Currency,
            p.BinLocation,
            p.UnitOfMeasure,
            p.IsConsignment,
            p.ConsignmentVendorId,
            p.ConsignmentVendorName,
            p.RequiresSerialNumberTracking,
            policy.IsStockBelowMinimumAlert(p.CurrentStock, p.MinimumStock)
        )).ToList();
    }

    public async Task<WarehousePartItemDto> CreatePartItemAsync(int companyId, CreatePartItemRequest request, CancellationToken ct = default)
    {
        var policy = _policyProvider.GetPolicy<IWarehousePartsRequisitionPolicy>(companyId);

        var entity = new WarehousePartItem
        {
            CompanyId = companyId,
            WarehouseId = request.WarehouseId,
            WarehouseCode = request.WarehouseCode.Trim().ToUpperInvariant(),
            PartNumber = request.PartNumber.Trim().ToUpperInvariant(),
            Description = request.Description.Trim(),
            Category = request.Category.Trim().ToUpperInvariant(),
            CurrentStock = request.CurrentStock,
            MinimumStock = request.MinimumStock,
            MaximumStock = request.MaximumStock,
            ReorderPoint = request.ReorderPoint,
            AverageUnitCost = request.AverageUnitCost,
            LastPurchasePrice = request.LastPurchasePrice,
            Currency = request.Currency.Trim().ToUpperInvariant(),
            BinLocation = request.BinLocation.Trim(),
            UnitOfMeasure = request.UnitOfMeasure.Trim().ToUpperInvariant(),
            IsConsignment = request.IsConsignment,
            ConsignmentVendorId = request.ConsignmentVendorId,
            ConsignmentVendorName = request.ConsignmentVendorName?.Trim(),
            RequiresSerialNumberTracking = request.RequiresSerialNumberTracking,
            CreatedAtUtc = DateTime.UtcNow,
            CreatedBy = "SYSTEM"
        };

        _dbContext.WarehousePartItems.Add(entity);
        await _dbContext.SaveChangesAsync(ct);

        return new WarehousePartItemDto(
            entity.Id,
            entity.CompanyId,
            entity.WarehouseId,
            entity.WarehouseCode,
            entity.PartNumber,
            entity.Description,
            entity.Category,
            entity.CurrentStock,
            entity.MinimumStock,
            entity.MaximumStock,
            entity.ReorderPoint,
            entity.AverageUnitCost,
            entity.LastPurchasePrice,
            entity.Currency,
            entity.BinLocation,
            entity.UnitOfMeasure,
            entity.IsConsignment,
            entity.ConsignmentVendorId,
            entity.ConsignmentVendorName,
            entity.RequiresSerialNumberTracking,
            policy.IsStockBelowMinimumAlert(entity.CurrentStock, entity.MinimumStock)
        );
    }
}
