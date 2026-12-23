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
    public async Task<Result<IReadOnlyList<ProductWarehouseAssignmentDto>>> ListProductWarehousesLegacyAsync(
        int companyId,
        int productId,
        CancellationToken ct = default)
    {
        if (companyId <= 0 || productId <= 0)
            return Result<IReadOnlyList<ProductWarehouseAssignmentDto>>.Failure("Empresa y producto requeridos.");

        var list = await _dbContext.ProductWarehouseAssignmentRecords
            .AsNoTracking()
            .Where(w => w.CompanyId == companyId && w.ProductId == productId && !w.IsDeleted)
            .OrderBy(w => w.WarehouseName)
            .Select(w => new ProductWarehouseAssignmentDto(w.Id, w.ProductId, w.WarehouseId, w.WarehouseName, w.CurrentStock, w.MinimumStock, w.MaximumStock, w.LocationBin))
            .ToListAsync(ct);

        return Result<IReadOnlyList<ProductWarehouseAssignmentDto>>.Success(list);
    }

    public async Task<Result<ProductWarehouseAssignmentDto>> AssignProductWarehouseLegacyAsync(
        AssignProductWarehouseRequest request,
        CancellationToken ct = default)
    {
        if (request == null || request.CompanyId <= 0 || request.ProductId <= 0 || request.WarehouseId <= 0)
            return Result<ProductWarehouseAssignmentDto>.Failure("Empresa, producto y almacén requeridos.");

        var productExists = await _dbContext.ProductMasterLegacyRecords
            .AnyAsync(p => p.Id == request.ProductId && p.CompanyId == request.CompanyId && !p.IsDeleted, ct);
        if (!productExists)
            return Result<ProductWarehouseAssignmentDto>.Failure("Producto no encontrado.");

        var duplicate = await _dbContext.ProductWarehouseAssignmentRecords
            .AnyAsync(w => w.CompanyId == request.CompanyId && w.ProductId == request.ProductId && w.WarehouseId == request.WarehouseId && !w.IsDeleted, ct);
        if (duplicate)
            return Result<ProductWarehouseAssignmentDto>.Failure("El almacén ya está asignado a este producto.");

        var entity = new ProductWarehouseAssignmentRecord
        {
            CompanyId = request.CompanyId,
            ProductId = request.ProductId,
            WarehouseId = request.WarehouseId,
            WarehouseName = string.IsNullOrWhiteSpace(request.WarehouseName) ? $"Almacen {request.WarehouseId}" : request.WarehouseName.Trim(),
            CurrentStock = request.CurrentStock,
            MinimumStock = request.MinimumStock,
            MaximumStock = request.MaximumStock,
            LocationBin = request.LocationBin?.Trim() ?? string.Empty,
            CreatedAtUtc = DateTime.UtcNow,
            CreatedBy = string.IsNullOrWhiteSpace(request.User) ? "SYSTEM" : request.User.Trim()
        };
        _dbContext.ProductWarehouseAssignmentRecords.Add(entity);
        await _dbContext.SaveChangesAsync(ct);

        return Result<ProductWarehouseAssignmentDto>.Success(
            new ProductWarehouseAssignmentDto(entity.Id, entity.ProductId, entity.WarehouseId, entity.WarehouseName, entity.CurrentStock, entity.MinimumStock, entity.MaximumStock, entity.LocationBin));
    }

    public async Task<Result<string>> UnassignProductWarehouseLegacyAsync(
        int companyId,
        int productId,
        int warehouseId,
        string user,
        CancellationToken ct = default)
    {
        if (companyId <= 0 || productId <= 0 || warehouseId <= 0)
            return Result<string>.Failure("Identificadores inválidos.");

        var link = await _dbContext.ProductWarehouseAssignmentRecords
            .FirstOrDefaultAsync(w => w.CompanyId == companyId && w.ProductId == productId && w.WarehouseId == warehouseId && !w.IsDeleted, ct);
        if (link == null)
            return Result<string>.Failure("Asignación de almacén no encontrada.");

        var hasWarehouseStock = link.CurrentStock > 0m || await _dbContext.WarehouseStockItems
            .AnyAsync(s => s.CompanyId == companyId && s.WarehouseStoreId == warehouseId && s.ProductId == productId && s.CurrentPhysicalStock > 0m && !s.IsDeleted, ct);

        if (hasWarehouseStock)
            return Result<string>.Failure("No se puede desasignar el almacén porque el producto aún tiene existencias.");

        link.IsDeleted = true;
        link.DeletedAtUtc = DateTime.UtcNow;
        link.DeletedBy = string.IsNullOrWhiteSpace(user) ? "SYSTEM" : user.Trim();
        await _dbContext.SaveChangesAsync(ct);
        return Result<string>.Success("Almacén desasignado correctamente.");
    }

    public async Task<Result<IReadOnlyList<ProductBarcodeLegacyDto>>> ListProductBarcodesLegacyAsync(
        int companyId,
        int productId,
        CancellationToken ct = default)
    {
        if (companyId <= 0 || productId <= 0)
            return Result<IReadOnlyList<ProductBarcodeLegacyDto>>.Failure("Empresa y producto requeridos.");

        var list = await _dbContext.ProductBarcodeRecords
            .AsNoTracking()
            .Where(b => b.CompanyId == companyId && b.ProductId == productId && !b.IsDeleted)
            .OrderBy(b => b.Id)
            .Select(b => new ProductBarcodeLegacyDto(b.Id, b.ProductId, b.Barcode, b.IsPrimary))
            .ToListAsync(ct);

        return Result<IReadOnlyList<ProductBarcodeLegacyDto>>.Success(list);
    }

    public async Task<Result<ProductBarcodeLegacyDto>> AddProductBarcodeLegacyAsync(
        AddProductBarcodeLegacyRequest request,
        CancellationToken ct = default)
    {
        if (request == null || request.CompanyId <= 0 || request.ProductId <= 0)
            return Result<ProductBarcodeLegacyDto>.Failure("Empresa y producto requeridos.");
        if (string.IsNullOrWhiteSpace(request.Barcode))
            return Result<ProductBarcodeLegacyDto>.Failure("Código de barras requerido.");

        var productExists = await _dbContext.ProductMasterLegacyRecords
            .AnyAsync(p => p.Id == request.ProductId && p.CompanyId == request.CompanyId && !p.IsDeleted, ct);
        if (!productExists)
            return Result<ProductBarcodeLegacyDto>.Failure("Producto no encontrado.");

        var barcode = request.Barcode.Trim();
        var duplicate = await _dbContext.ProductBarcodeRecords
            .AnyAsync(b => b.CompanyId == request.CompanyId && b.ProductId == request.ProductId && b.Barcode == barcode && !b.IsDeleted, ct);
        if (duplicate)
            return Result<ProductBarcodeLegacyDto>.Failure("El código de barras ya existe para este producto.");

        var entity = new ProductBarcodeRecord
        {
            CompanyId = request.CompanyId,
            ProductId = request.ProductId,
            Barcode = barcode,
            IsPrimary = request.IsPrimary,
            CreatedAtUtc = DateTime.UtcNow,
            CreatedBy = string.IsNullOrWhiteSpace(request.User) ? "SYSTEM" : request.User.Trim()
        };
        _dbContext.ProductBarcodeRecords.Add(entity);
        await _dbContext.SaveChangesAsync(ct);

        return Result<ProductBarcodeLegacyDto>.Success(new ProductBarcodeLegacyDto(entity.Id, entity.ProductId, entity.Barcode, entity.IsPrimary));
    }

    public async Task<Result<string>> DeleteProductBarcodeLegacyAsync(
        int companyId,
        int barcodeId,
        string user,
        CancellationToken ct = default)
    {
        if (companyId <= 0 || barcodeId <= 0)
            return Result<string>.Failure("Identificadores inválidos.");

        var entity = await _dbContext.ProductBarcodeRecords
            .FirstOrDefaultAsync(b => b.Id == barcodeId && b.CompanyId == companyId && !b.IsDeleted, ct);
        if (entity == null)
            return Result<string>.Failure("Código de barras no encontrado.");

        entity.IsDeleted = true;
        entity.DeletedAtUtc = DateTime.UtcNow;
        entity.DeletedBy = string.IsNullOrWhiteSpace(user) ? "SYSTEM" : user.Trim();
        await _dbContext.SaveChangesAsync(ct);
        return Result<string>.Success("Código de barras eliminado.");
    }

    public async Task<Result<IReadOnlyList<ProductTaxAssignmentLegacyDto>>> ListProductTaxesLegacyAsync(
        int companyId,
        int productId,
        CancellationToken ct = default)
    {
        if (companyId <= 0 || productId <= 0)
            return Result<IReadOnlyList<ProductTaxAssignmentLegacyDto>>.Failure("Empresa y producto requeridos.");

        var list = await _dbContext.ProductTaxAssignmentRecords
            .AsNoTracking()
            .Where(t => t.CompanyId == companyId && t.ProductId == productId && !t.IsDeleted)
            .OrderBy(t => t.Id)
            .Select(t => new ProductTaxAssignmentLegacyDto(t.Id, t.ProductId, t.TaxType, t.TaxCatalogId, t.TaxRate, t.TaxName))
            .ToListAsync(ct);

        return Result<IReadOnlyList<ProductTaxAssignmentLegacyDto>>.Success(list);
    }

    public async Task<Result<ProductTaxAssignmentLegacyDto>> AddProductTaxLegacyAsync(
        AddProductTaxAssignmentLegacyRequest request,
        CancellationToken ct = default)
    {
        if (request == null || request.CompanyId <= 0 || request.ProductId <= 0)
            return Result<ProductTaxAssignmentLegacyDto>.Failure("Empresa y producto requeridos.");
        if (string.IsNullOrWhiteSpace(request.TaxType) || string.IsNullOrWhiteSpace(request.TaxName))
            return Result<ProductTaxAssignmentLegacyDto>.Failure("Tipo e impuesto requeridos.");

        var productExists = await _dbContext.ProductMasterLegacyRecords
            .AnyAsync(p => p.Id == request.ProductId && p.CompanyId == request.CompanyId && !p.IsDeleted, ct);
        if (!productExists)
            return Result<ProductTaxAssignmentLegacyDto>.Failure("Producto no encontrado.");

        var taxType = request.TaxType.Trim().ToUpperInvariant();
        var duplicate = await _dbContext.ProductTaxAssignmentRecords
            .AnyAsync(t => t.CompanyId == request.CompanyId && t.ProductId == request.ProductId && t.TaxType == taxType && t.TaxCatalogId == request.TaxCatalogId && !t.IsDeleted, ct);
        if (duplicate)
            return Result<ProductTaxAssignmentLegacyDto>.Failure("El impuesto ya se encuentra asignado al producto.");

        var entity = new ProductTaxAssignmentRecord
        {
            CompanyId = request.CompanyId,
            ProductId = request.ProductId,
            TaxType = taxType,
            TaxCatalogId = request.TaxCatalogId,
            TaxRate = request.TaxRate,
            TaxName = request.TaxName.Trim(),
            CreatedAtUtc = DateTime.UtcNow,
            CreatedBy = string.IsNullOrWhiteSpace(request.User) ? "SYSTEM" : request.User.Trim()
        };
        _dbContext.ProductTaxAssignmentRecords.Add(entity);
        await _dbContext.SaveChangesAsync(ct);

        return Result<ProductTaxAssignmentLegacyDto>.Success(
            new ProductTaxAssignmentLegacyDto(entity.Id, entity.ProductId, entity.TaxType, entity.TaxCatalogId, entity.TaxRate, entity.TaxName));
    }

    public async Task<Result<string>> DeleteProductTaxLegacyAsync(
        int companyId,
        int assignmentId,
        string user,
        CancellationToken ct = default)
    {
        if (companyId <= 0 || assignmentId <= 0)
            return Result<string>.Failure("Identificadores inválidos.");

        var entity = await _dbContext.ProductTaxAssignmentRecords
            .FirstOrDefaultAsync(t => t.Id == assignmentId && t.CompanyId == companyId && !t.IsDeleted, ct);
        if (entity == null)
            return Result<string>.Failure("Asignación de impuesto no encontrada.");

        entity.IsDeleted = true;
        entity.DeletedAtUtc = DateTime.UtcNow;
        entity.DeletedBy = string.IsNullOrWhiteSpace(user) ? "SYSTEM" : user.Trim();
        await _dbContext.SaveChangesAsync(ct);
        return Result<string>.Success("Impuesto eliminado del producto.");
    }
}
