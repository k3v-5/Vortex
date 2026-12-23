using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Vortex.Application.Dtos;
using Vortex.Common.Results;

namespace Vortex.Infrastructure.Services;

public partial class WarehouseInventoryService
{
    public async Task<Result<IReadOnlyList<ProductFamilyOptionLegacyDto>>> ListProductBarcodeFamiliesLegacyAsync(
        int companyId, CancellationToken ct = default)
    {
        if (companyId <= 0)
            return Result<IReadOnlyList<ProductFamilyOptionLegacyDto>>.Failure("CompanyId es obligatorio.", "VALIDATION_ERROR");

        var rows = await _dbContext.ProductFamilies
            .AsNoTracking()
            .Where(f => f.CompanyId == companyId && f.IsActive && !f.IsDeleted)
            .OrderBy(f => f.Name)
            .Select(f => new ProductFamilyOptionLegacyDto(f.Id, f.Code, f.Name))
            .ToListAsync(ct);

        return Result<IReadOnlyList<ProductFamilyOptionLegacyDto>>.Success(rows);
    }

    public async Task<Result<IReadOnlyList<ProductBarcodeSearchItemLegacyDto>>> SearchProductBarcodesLegacyAsync(
        int companyId,
        string? code = null,
        string? partNo = null,
        string? description = null,
        string? familyName = null,
        CancellationToken ct = default)
    {
        if (companyId <= 0)
            return Result<IReadOnlyList<ProductBarcodeSearchItemLegacyDto>>.Failure("CompanyId es obligatorio.", "VALIDATION_ERROR");

        var products = await _dbContext.ProductMasterLegacyRecords
            .AsNoTracking()
            .Include(p => p.Barcodes)
            .Include(p => p.WarehouseAssignments)
            .Where(p => p.CompanyId == companyId && !p.IsDeleted && p.IsActive)
            .ToListAsync(ct);

        var familyMap = await _dbContext.ProductFamilies
            .AsNoTracking()
            .Where(f => f.CompanyId == companyId && !f.IsDeleted)
            .ToDictionaryAsync(f => f.Id, f => f.Name, ct);

        IEnumerable<Domain.Entities.ProductMasterLegacyRecord> filtered = products;
        if (!string.IsNullOrWhiteSpace(code))
        {
            var c = code.Trim().ToUpperInvariant();
            filtered = filtered.Where(p => p.Code.ToUpperInvariant().Contains(c));
        }
        if (!string.IsNullOrWhiteSpace(partNo))
        {
            var pn = partNo.Trim().ToUpperInvariant();
            filtered = filtered.Where(p => p.Barcodes.Any(b => !b.IsDeleted && b.Barcode.ToUpperInvariant().Contains(pn)));
        }
        if (!string.IsNullOrWhiteSpace(description))
        {
            var d = description.Trim().ToUpperInvariant();
            filtered = filtered.Where(p => p.Description.ToUpperInvariant().Contains(d));
        }
        if (!string.IsNullOrWhiteSpace(familyName))
        {
            var fn = familyName.Trim().ToUpperInvariant();
            filtered = filtered.Where(p => familyMap.TryGetValue(p.FamilyId, out var name) && name.ToUpperInvariant().Contains(fn));
        }

        var rows = filtered
            .OrderBy(p => p.Code)
            .Select(p =>
            {
                var primaryBarcode = p.Barcodes.Where(b => !b.IsDeleted).OrderByDescending(b => b.IsPrimary).Select(b => b.Barcode).FirstOrDefault() ?? p.Code;
                var primaryWh = p.WarehouseAssignments.FirstOrDefault(w => !w.IsDeleted);
                var fam = familyMap.TryGetValue(p.FamilyId, out var fname) ? fname : string.Empty;
                return new ProductBarcodeSearchItemLegacyDto(
                    p.Id, p.Code, primaryBarcode, p.Description, fam, p.UnitOfMeasure,
                    primaryWh?.WarehouseName ?? string.Empty, primaryWh?.LocationBin ?? string.Empty);
            })
            .ToList();

        return Result<IReadOnlyList<ProductBarcodeSearchItemLegacyDto>>.Success(rows);
    }

    public async Task<Result<IReadOnlyList<ProductBarcodeLabelItemLegacyDto>>> GenerateProductBarcodeLabelsLegacyAsync(
        int companyId, IReadOnlyList<int> productIds, CancellationToken ct = default)
    {
        if (companyId <= 0)
            return Result<IReadOnlyList<ProductBarcodeLabelItemLegacyDto>>.Failure("CompanyId es obligatorio.", "VALIDATION_ERROR");
        if (productIds is null || productIds.Count == 0)
            return Result<IReadOnlyList<ProductBarcodeLabelItemLegacyDto>>.Failure("No se encontro informacion para generar el reporte", "NO_PRODUCTS_FOUND");

        var idSet = productIds.Distinct().ToList();
        var products = await _dbContext.ProductMasterLegacyRecords
            .AsNoTracking()
            .Include(p => p.Barcodes)
            .Include(p => p.WarehouseAssignments)
            .Where(p => p.CompanyId == companyId && !p.IsDeleted && idSet.Contains(p.Id))
            .OrderBy(p => p.Code)
            .ToListAsync(ct);

        if (products.Count == 0)
            return Result<IReadOnlyList<ProductBarcodeLabelItemLegacyDto>>.Failure("No se encontro informacion para generar el reporte", "NO_PRODUCTS_FOUND");

        var labels = products.Select((p, idx) =>
        {
            var code128 = p.Barcodes.Where(b => !b.IsDeleted).OrderByDescending(b => b.IsPrimary).Select(b => b.Barcode).FirstOrDefault() ?? p.Code;
            var wh = p.WarehouseAssignments.FirstOrDefault(w => !w.IsDeleted);
            return new ProductBarcodeLabelItemLegacyDto(
                idx + 1, p.Id, code128, p.Code, p.Description,
                wh?.WarehouseName ?? string.Empty, wh?.LocationBin ?? string.Empty);
        }).ToList();

        return Result<IReadOnlyList<ProductBarcodeLabelItemLegacyDto>>.Success(labels);
    }

    public async Task<Result<IReadOnlyList<GeneralWarehouseStockItemLegacyDto>>> QueryGeneralWarehouseStockLegacyAsync(
        int companyId,
        int? productId = null,
        int? warehouseId = null,
        string? warehouseName = null,
        CancellationToken ct = default)
    {
        if (companyId <= 0)
            return Result<IReadOnlyList<GeneralWarehouseStockItemLegacyDto>>.Failure("CompanyId es obligatorio.", "VALIDATION_ERROR");

        bool hasFilter = (productId.HasValue && productId.Value > 0)
                         || (warehouseId.HasValue && warehouseId.Value > 0)
                         || !string.IsNullOrWhiteSpace(warehouseName);
        if (!hasFilter)
            return Result<IReadOnlyList<GeneralWarehouseStockItemLegacyDto>>.Failure("Debe Proporcionar al Menos un Filtro", "MISSING_FILTER");

        var query =
            from a in _dbContext.ProductWarehouseAssignmentRecords.AsNoTracking()
            join p in _dbContext.ProductMasterLegacyRecords.AsNoTracking() on a.ProductId equals p.Id
            where a.CompanyId == companyId && !a.IsDeleted && !p.IsDeleted
            select new GeneralWarehouseStockItemLegacyDto(
                a.Id, a.CompanyId, a.ProductId, p.Code, p.Description,
                a.WarehouseId, a.WarehouseName, a.LocationBin,
                a.CurrentStock, a.MinimumStock, a.MaximumStock);

        if (productId.HasValue && productId.Value > 0)
            query = query.Where(x => x.ProductId == productId.Value);
        if (warehouseId.HasValue && warehouseId.Value > 0)
            query = query.Where(x => x.WarehouseId == warehouseId.Value);
        if (!string.IsNullOrWhiteSpace(warehouseName))
        {
            var wh = warehouseName.Trim().ToUpperInvariant();
            query = query.Where(x => x.WarehouseName.ToUpper().Contains(wh));
        }

        var rows = await query.OrderBy(x => x.WarehouseName).ThenBy(x => x.ProductCode).ToListAsync(ct);
        return Result<IReadOnlyList<GeneralWarehouseStockItemLegacyDto>>.Success(rows);
    }
}
