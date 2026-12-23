using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Vortex.Application.Features.IndustrialFormulasWarehouse.Dtos;
using Vortex.Domain.Entities;
using Vortex.Domain.Policies;

namespace Vortex.Infrastructure.Services;

public partial class IndustrialFormulasWarehouseService
{
    #region Assembly Product Kits

    public async Task<IReadOnlyList<ProductKitMasterDto>> GetKitsAsync(int companyId, string? search = null, CancellationToken ct = default)
    {
        var query = _dbContext.ProductKitMasters
            .Include(k => k.Items)
            .Where(k => k.CompanyId == companyId && !k.IsDeleted)
            .AsNoTracking();

        if (!string.IsNullOrWhiteSpace(search))
        {
            var s = search.Trim().ToLower();
            query = query.Where(k => k.KitCode.ToLower().Contains(s) || k.Name.ToLower().Contains(s) || k.Description.ToLower().Contains(s));
        }

        var list = await query.OrderBy(k => k.Name).ToListAsync(ct);
        return list.Select(MapToKitDto).ToList();
    }

    public async Task<ProductKitMasterDto?> GetKitByIdAsync(int id, CancellationToken ct = default)
    {
        var entity = await _dbContext.ProductKitMasters
            .Include(k => k.Items)
            .FirstOrDefaultAsync(k => k.Id == id && !k.IsDeleted, ct);

        return entity is null ? null : MapToKitDto(entity);
    }

    public async Task<ProductKitMasterDto> CreateKitAsync(int companyId, CreateProductKitMasterRequest request, string createdBy, CancellationToken ct = default)
    {
        var estimatedCost = request.Items.Sum(i => i.Quantity * i.UnitCost);

        var kit = new ProductKitMaster
        {
            KitCode = request.KitCode.Trim().ToUpperInvariant(),
            Name = request.Name.Trim(),
            Description = request.Description.Trim(),
            EstimatedTotalCost = estimatedCost,
            Status = "ACTIVO",
            CompanyId = companyId,
            CreatedAtUtc = DateTime.UtcNow,
            CreatedBy = createdBy
        };

        foreach (var item in request.Items)
        {
            kit.Items.Add(new ProductKitItem
            {
                ProductId = item.ProductId,
                ProductCode = item.ProductCode.Trim().ToUpperInvariant(),
                ProductName = item.ProductName.Trim(),
                Quantity = item.Quantity,
                MeasurementUnitId = item.MeasurementUnitId,
                MeasurementUnitCode = item.MeasurementUnitCode.Trim().ToUpperInvariant(),
                UnitCost = item.UnitCost,
                IsRequired = item.IsRequired,
                Status = "ACTIVO",
                CreatedAtUtc = DateTime.UtcNow,
                CreatedBy = createdBy
            });
        }

        _dbContext.ProductKitMasters.Add(kit);
        await _dbContext.SaveChangesAsync(ct);

        return MapToKitDto(kit);
    }

    public async Task<ProductKitItemDto> AddKitItemAsync(int kitId, AddKitItemRequest request, string createdBy, CancellationToken ct = default)
    {
        var kit = await _dbContext.ProductKitMasters
            .Include(k => k.Items)
            .FirstOrDefaultAsync(k => k.Id == kitId && !k.IsDeleted, ct)
            ?? throw new KeyNotFoundException($"Kit con ID {kitId} no existe.");

        var item = new ProductKitItem
        {
            KitId = kitId,
            ProductId = request.ProductId,
            ProductCode = request.ProductCode.Trim().ToUpperInvariant(),
            ProductName = request.ProductName.Trim(),
            Quantity = request.Quantity,
            MeasurementUnitId = request.MeasurementUnitId,
            MeasurementUnitCode = request.MeasurementUnitCode.Trim().ToUpperInvariant(),
            UnitCost = request.UnitCost,
            IsRequired = request.IsRequired,
            Status = "ACTIVO",
            CreatedAtUtc = DateTime.UtcNow,
            CreatedBy = createdBy
        };

        _dbContext.ProductKitItems.Add(item);

        kit.EstimatedTotalCost += (request.Quantity * request.UnitCost);
        kit.UpdatedAtUtc = DateTime.UtcNow;
        kit.UpdatedBy = createdBy;

        await _dbContext.SaveChangesAsync(ct);
        return MapToKitItemDto(item);
    }

    public async Task<bool> RemoveKitItemAsync(int kitId, int itemId, CancellationToken ct = default)
    {
        var item = await _dbContext.ProductKitItems.FirstOrDefaultAsync(i => i.Id == itemId && i.KitId == kitId, ct);
        if (item is null) return false;

        var kit = await _dbContext.ProductKitMasters.FirstOrDefaultAsync(k => k.Id == kitId, ct);
        if (kit is not null)
        {
            kit.EstimatedTotalCost -= (item.Quantity * item.UnitCost);
            if (kit.EstimatedTotalCost < 0) kit.EstimatedTotalCost = 0;
            kit.UpdatedAtUtc = DateTime.UtcNow;
        }

        _dbContext.ProductKitItems.Remove(item);
        await _dbContext.SaveChangesAsync(ct);
        return true;
    }

    #endregion

    #region Warranty Cards CGI

    public async Task<IReadOnlyList<WarrantyCardCgiDto>> GetCgiCardsAsync(int companyId, string? search = null, string? status = null, CancellationToken ct = default)
    {
        var query = _dbContext.WarrantyCardsCgi
            .Where(c => c.CompanyId == companyId && !c.IsDeleted)
            .AsNoTracking();

        if (!string.IsNullOrWhiteSpace(search))
        {
            var s = search.Trim().ToLower();
            query = query.Where(c => c.CardNumber.ToLower().Contains(s) || c.AssociatedProductName.ToLower().Contains(s) || c.SupplierOrVendor.ToLower().Contains(s));
        }

        if (!string.IsNullOrWhiteSpace(status))
        {
            query = query.Where(c => c.Status == status);
        }

        var list = await query.OrderByDescending(c => c.ActivationDate).ToListAsync(ct);
        return list.Select(MapToCgiDto).ToList();
    }

    public async Task<WarrantyCardCgiDto> CreateCgiCardAsync(int companyId, CreateWarrantyCardCgiRequest request, string createdBy, CancellationToken ct = default)
    {
        var policy = _tenantPolicyProvider.GetPolicy<IIndustrialFormulasWarehousePolicy>(companyId);
        var validityMonths = policy.GetDefaultCgiValidityMonths(companyId);

        var expDate = request.ActivationDate.AddMonths(validityMonths);

        var card = new WarrantyCardCgi
        {
            CardNumber = request.CardNumber.Trim().ToUpperInvariant(),
            ActivationDate = request.ActivationDate,
            ExpirationDate = expDate,
            AssociatedProductId = request.AssociatedProductId,
            AssociatedProductCode = request.AssociatedProductCode.Trim().ToUpperInvariant(),
            AssociatedProductName = request.AssociatedProductName.Trim(),
            SupplierOrVendor = request.SupplierOrVendor.Trim(),
            Comments = request.Comments.Trim(),
            Status = "ACTIVA",
            CompanyId = companyId,
            CreatedAtUtc = DateTime.UtcNow,
            CreatedBy = createdBy
        };

        _dbContext.WarrantyCardsCgi.Add(card);
        await _dbContext.SaveChangesAsync(ct);

        return MapToCgiDto(card);
    }

    public async Task<WarrantyCardCgiDto> UpdateCgiCardStatusAsync(int id, UpdateWarrantyCardCgiStatusRequest request, string updatedBy, CancellationToken ct = default)
    {
        var card = await _dbContext.WarrantyCardsCgi.FirstOrDefaultAsync(c => c.Id == id && !c.IsDeleted, ct)
            ?? throw new KeyNotFoundException($"Tarjeta CGI con ID {id} no encontrada.");

        card.Status = request.Status;
        if (!string.IsNullOrWhiteSpace(request.Comments))
        {
            card.Comments = $"{card.Comments} | {DateTime.UtcNow:yyyy-MM-dd}: {request.Comments.Trim()}";
        }
        card.UpdatedAtUtc = DateTime.UtcNow;
        card.UpdatedBy = updatedBy;

        await _dbContext.SaveChangesAsync(ct);
        return MapToCgiDto(card);
    }

    #endregion
}
