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
    public async Task<Result<WarehouseInboundReportResultLegacyDto>> QueryWarehouseInboundReportLegacyAsync(
        int companyId,
        DateTime? startDateUtc = null,
        DateTime? endDateUtc = null,
        long? receiptId = null,
        string? purchaseOrderFolio = null,
        string? supplierName = null,
        string? productCode = null,
        string? partDescription = null,
        long? warehouseStoreId = null,
        CancellationToken ct = default)
    {
        if (companyId <= 0)
            return Result<WarehouseInboundReportResultLegacyDto>.Failure("CompanyId debe ser mayor a 0.", "VALIDATION_ERROR");

        // Legacy default range (brwReporteEntradaAlmacen.aspx.cs L26-27): 01/MM/yyyy .. Today
        var nowUtc = DateTime.UtcNow;
        var defaultStart = new DateTime(nowUtc.Year, nowUtc.Month, 1, 0, 0, 0, DateTimeKind.Utc);
        var start = DateTime.SpecifyKind((startDateUtc ?? defaultStart).Date, DateTimeKind.Utc);
        var rawEnd = endDateUtc ?? nowUtc.Date;
        var end = DateTime.SpecifyKind(
            rawEnd.TimeOfDay == TimeSpan.Zero ? rawEnd.Date.AddDays(1).AddTicks(-1) : rawEnd,
            DateTimeKind.Utc);

        var query = _dbContext.WarehouseInboundReceipts
            .AsNoTracking()
            .Include(r => r.Items.Where(i => !i.IsDeleted))
            .Where(r => !r.IsDeleted
                && r.CompanyId == companyId
                && r.ReceiptDateUtc >= start
                && r.ReceiptDateUtc <= end);

        if (receiptId is > 0)
            query = query.Where(r => r.Id == receiptId.Value);

        if (warehouseStoreId is > 0)
            query = query.Where(r => r.WarehouseStoreId == warehouseStoreId.Value);

        if (!string.IsNullOrWhiteSpace(purchaseOrderFolio))
        {
            var term = purchaseOrderFolio.Trim();
            query = query.Where(r => r.PurchaseOrderFolio.Contains(term));
        }

        if (!string.IsNullOrWhiteSpace(supplierName))
        {
            var term = supplierName.Trim();
            query = query.Where(r => r.SupplierName.Contains(term) || r.SupplierRfc.Contains(term));
        }

        var receipts = await query
            .OrderByDescending(r => r.ReceiptDateUtc)
            .ThenByDescending(r => r.Id)
            .ToListAsync(ct);

        var items = new List<WarehouseInboundReportItemLegacyDto>();
        foreach (var r in receipts)
        {
            var matchedItems = r.Items.AsEnumerable();
            if (!string.IsNullOrWhiteSpace(productCode))
            {
                var term = productCode.Trim();
                matchedItems = matchedItems.Where(i => i.ProductCode.Contains(term, StringComparison.OrdinalIgnoreCase));
            }
            if (!string.IsNullOrWhiteSpace(partDescription))
            {
                var term = partDescription.Trim();
                matchedItems = matchedItems.Where(i => i.Description.Contains(term, StringComparison.OrdinalIgnoreCase));
            }

            var filteredLines = matchedItems.ToList();
            if ((!string.IsNullOrWhiteSpace(productCode) || !string.IsNullOrWhiteSpace(partDescription)) && filteredLines.Count == 0)
                continue;

            items.Add(new WarehouseInboundReportItemLegacyDto(
                r.Id,
                r.ReceiptFolio,
                r.PurchaseOrderId,
                r.PurchaseOrderFolio,
                r.SupplierName,
                r.SupplierRfc,
                r.SupplierInvoiceOrRemision,
                r.ReceiptDateUtc,
                r.ReceivedByEmployeeName,
                r.Currency,
                r.ExchangeRate,
                r.SubtotalAmount,
                r.VatAmount,
                r.TotalAmount,
                r.Status.ToString(),
                filteredLines.Select(i => i.ProductCode).ToList(),
                filteredLines.Sum(i => i.TotalCost)));
        }

        return Result<WarehouseInboundReportResultLegacyDto>.Success(
            new WarehouseInboundReportResultLegacyDto(
                companyId,
                start,
                end,
                items.Count,
                items.Sum(i => i.TotalAmount),
                items));
    }

    public async Task<Result<WarehouseStockByWarehouseReportResultLegacyDto>> QueryWarehouseStockByWarehouseReportLegacyAsync(
        int companyId,
        string? productDescription = null,
        string? productCode = null,
        string? warehouseCode = null,
        string? binLocation = null,
        string? aisle = null,
        string? rack = null,
        string? shelf = null,
        string? familyCategory = null,
        CancellationToken ct = default)
    {
        if (companyId <= 0)
            return Result<WarehouseStockByWarehouseReportResultLegacyDto>.Failure("CompanyId debe ser mayor a 0.", "VALIDATION_ERROR");

        var baseQuery = _dbContext.WarehouseStockItems
            .AsNoTracking()
            .Where(x => !x.IsDeleted && x.CompanyId == companyId && x.IsActive);

        var warehouses = await baseQuery
            .Where(x => x.WarehouseCode != string.Empty)
            .Select(x => x.WarehouseCode)
            .Distinct()
            .OrderBy(w => w)
            .ToListAsync(ct);

        var query = baseQuery;

        if (!string.IsNullOrWhiteSpace(productDescription))
        {
            var term = productDescription.Trim();
            query = query.Where(x => x.Description.Contains(term));
        }

        if (!string.IsNullOrWhiteSpace(productCode))
        {
            var term = productCode.Trim();
            query = query.Where(x => x.ProductCode.Contains(term));
        }

        if (!string.IsNullOrWhiteSpace(warehouseCode))
        {
            var term = warehouseCode.Trim();
            query = query.Where(x => x.WarehouseCode.Contains(term));
        }

        if (!string.IsNullOrWhiteSpace(binLocation))
        {
            var term = binLocation.Trim();
            query = query.Where(x => x.BinLocation.Contains(term));
        }

        if (!string.IsNullOrWhiteSpace(aisle))
        {
            var term = aisle.Trim();
            query = query.Where(x => x.Aisle.Contains(term));
        }

        if (!string.IsNullOrWhiteSpace(rack))
        {
            var term = rack.Trim();
            query = query.Where(x => x.Rack.Contains(term));
        }

        if (!string.IsNullOrWhiteSpace(shelf))
        {
            var term = shelf.Trim();
            query = query.Where(x => x.Shelf.Contains(term));
        }

        if (!string.IsNullOrWhiteSpace(familyCategory))
        {
            var term = familyCategory.Trim();
            query = query.Where(x => x.ProductCategory.Contains(term));
        }

        var items = await query
            .OrderBy(x => x.WarehouseCode)
            .ThenBy(x => x.ProductCode)
            .Select(x => new WarehouseStockReportItemLegacyDto(
                x.Id,
                x.WarehouseStoreId,
                x.WarehouseCode,
                x.ProductId,
                x.ProductCode,
                x.Description,
                x.ProductCategory,
                x.BinLocation,
                x.Aisle,
                x.Rack,
                x.Shelf,
                x.UnitOfMeasure,
                x.CurrentPhysicalStock,
                x.MinimumStock,
                x.MaximumStock,
                x.ReorderPoint,
                x.AverageUnitCost,
                x.TotalInventoryValue > 0m ? x.TotalInventoryValue : x.CurrentPhysicalStock * x.AverageUnitCost))
            .ToListAsync(ct);

        return Result<WarehouseStockByWarehouseReportResultLegacyDto>.Success(
            new WarehouseStockByWarehouseReportResultLegacyDto(
                companyId,
                warehouses,
                items.Count,
                items.Sum(i => i.CurrentPhysicalStock),
                items.Sum(i => i.TotalInventoryValue),
                items));
    }
}
