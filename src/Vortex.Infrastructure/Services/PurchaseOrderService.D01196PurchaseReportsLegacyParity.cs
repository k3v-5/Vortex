using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Vortex.Application.Dtos;
using Vortex.Common.Results;

namespace Vortex.Infrastructure.Services;

public partial class PurchaseOrderService
{
    public async Task<Result<PurchaseMasterReportResultLegacyDto>> QueryPurchaseMasterReportLegacyAsync(
        int companyId,
        DateTime? startDateUtc = null,
        DateTime? endDateUtc = null,
        string? timeInterval = null,
        string? groupBy = null,
        string? supplierFilter = null,
        string? excludeSupplierFilter = null,
        string? productFilter = null,
        string? excludeProductFilter = null,
        string? requesterFilter = null,
        string? excludeRequesterFilter = null,
        CancellationToken ct = default)
    {
        if (companyId <= 0)
            return Result<PurchaseMasterReportResultLegacyDto>.Failure("CompanyId debe ser mayor a 0.", "VALIDATION_ERROR");

        // Legacy default window (brwReporteComprasMaster.aspx.cs L28-29): Month-start .. Today+1
        var today = DateTime.UtcNow.Date;
        var start = DateTime.SpecifyKind((startDateUtc ?? new DateTime(today.Year, today.Month, 1)).Date, DateTimeKind.Utc);
        var rawEnd = endDateUtc ?? today.AddDays(1);
        var end = DateTime.SpecifyKind(rawEnd.TimeOfDay == TimeSpan.Zero ? rawEnd.Date.AddDays(1).AddTicks(-1) : rawEnd, DateTimeKind.Utc);

        var intervalMode = string.IsNullOrWhiteSpace(timeInterval) ? "MES" : timeInterval.Trim().ToUpperInvariant();
        var groupMode = string.IsNullOrWhiteSpace(groupBy) ? "PROVEEDOR" : groupBy.Trim().ToUpperInvariant();

        var orders = await _dbContext.PurchaseOrders
            .AsNoTracking()
            .Include(o => o.Totals)
            .Include(o => o.Items)
            .Where(o => !o.IsDeleted
                && o.CompanyId == companyId
                && o.Status != "CANCELADA"
                && o.OrderDateUtc >= start
                && o.OrderDateUtc <= end)
            .ToListAsync(ct);

        IEnumerable<Domain.Entities.PurchaseOrder> filteredOrders = orders;

        if (!string.IsNullOrWhiteSpace(supplierFilter))
        {
            var term = supplierFilter.Trim();
            filteredOrders = filteredOrders.Where(o => o.SupplierName.Contains(term, StringComparison.OrdinalIgnoreCase));
        }
        if (!string.IsNullOrWhiteSpace(excludeSupplierFilter))
        {
            var term = excludeSupplierFilter.Trim();
            filteredOrders = filteredOrders.Where(o => !o.SupplierName.Contains(term, StringComparison.OrdinalIgnoreCase));
        }
        if (!string.IsNullOrWhiteSpace(requesterFilter))
        {
            var term = requesterFilter.Trim();
            filteredOrders = filteredOrders.Where(o => o.RequesterName.Contains(term, StringComparison.OrdinalIgnoreCase));
        }
        if (!string.IsNullOrWhiteSpace(excludeRequesterFilter))
        {
            var term = excludeRequesterFilter.Trim();
            filteredOrders = filteredOrders.Where(o => !o.RequesterName.Contains(term, StringComparison.OrdinalIgnoreCase));
        }

        string FormatBucket(DateTime dt) => intervalMode switch
        {
            "DIA" => dt.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture),
            "SEMANA" => $"{dt.Year}-W{ISOWeek.GetWeekOfYear(dt):D2}",
            "ANIO" => dt.ToString("yyyy", CultureInfo.InvariantCulture),
            _ => dt.ToString("yyyy-MM", CultureInfo.InvariantCulture)
        };

        var flatEntries = new List<(string GroupKey, string Bucket, int OrderId, decimal Subtotal, decimal Tax, decimal Total)>();
        foreach (var order in filteredOrders)
        {
            var bucket = FormatBucket(order.OrderDateUtc);
            if (order.Items.Count == 0 && groupMode != "PRODUCTO")
            {
                var gk = groupMode switch
                {
                    "SOLICITO" => string.IsNullOrWhiteSpace(order.RequesterName) ? "SIN_SOLICITANTE" : order.RequesterName,
                    "ALMACEN" => string.IsNullOrWhiteSpace(order.WarehouseName) ? "SIN_ALMACEN" : order.WarehouseName,
                    _ => string.IsNullOrWhiteSpace(order.SupplierName) ? "SIN_PROVEEDOR" : order.SupplierName
                };
                var sub = order.Totals?.Subtotal ?? 0m;
                var tax = order.Totals?.Tax ?? 0m;
                var tot = order.Totals?.Total ?? 0m;
                if (string.IsNullOrWhiteSpace(productFilter))
                    flatEntries.Add((gk, bucket, order.Id, sub, tax, tot));
                continue;
            }

            foreach (var item in order.Items)
            {
                if (!string.IsNullOrWhiteSpace(productFilter) &&
                    !item.Description.Contains(productFilter.Trim(), StringComparison.OrdinalIgnoreCase) &&
                    !item.ProductCode.Contains(productFilter.Trim(), StringComparison.OrdinalIgnoreCase))
                    continue;

                if (!string.IsNullOrWhiteSpace(excludeProductFilter) &&
                    (item.Description.Contains(excludeProductFilter.Trim(), StringComparison.OrdinalIgnoreCase) ||
                     item.ProductCode.Contains(excludeProductFilter.Trim(), StringComparison.OrdinalIgnoreCase)))
                    continue;

                var gk = groupMode switch
                {
                    "PRODUCTO" => string.IsNullOrWhiteSpace(item.Description) ? item.ProductCode : item.Description,
                    "SOLICITO" => string.IsNullOrWhiteSpace(order.RequesterName) ? "SIN_SOLICITANTE" : order.RequesterName,
                    "ALMACEN" => string.IsNullOrWhiteSpace(order.WarehouseName) ? "SIN_ALMACEN" : order.WarehouseName,
                    _ => string.IsNullOrWhiteSpace(order.SupplierName) ? "SIN_PROVEEDOR" : order.SupplierName
                };

                flatEntries.Add((gk, bucket, order.Id, item.Subtotal, item.Tax, item.Total));
            }
        }

        var rows = flatEntries
            .GroupBy(e => new { e.GroupKey, e.Bucket })
            .OrderBy(g => g.Key.GroupKey)
            .ThenBy(g => g.Key.Bucket)
            .Select(g => new PurchaseMasterReportRowLegacyDto(
                g.Key.GroupKey,
                g.Key.Bucket,
                g.Sum(x => x.Subtotal),
                g.Sum(x => x.Tax),
                g.Sum(x => x.Total),
                g.Select(x => x.OrderId).Distinct().Count(),
                g.Count()))
            .ToList();

        return Result<PurchaseMasterReportResultLegacyDto>.Success(
            new PurchaseMasterReportResultLegacyDto(
                companyId,
                start,
                end,
                intervalMode,
                groupMode,
                rows.Select(r => r.GroupKey).Distinct().Count(),
                rows.Sum(r => r.Subtotal),
                rows.Sum(r => r.Tax),
                rows.Sum(r => r.Total),
                rows));
    }

    public async Task<Result<SupplierPurchaseReportResultLegacyDto>> QuerySupplierPurchasesReportLegacyAsync(
        int companyId,
        DateTime? startDateUtc = null,
        DateTime? endDateUtc = null,
        int? supplierId = null,
        string? supplierName = null,
        CancellationToken ct = default)
    {
        if (companyId <= 0)
            return Result<SupplierPurchaseReportResultLegacyDto>.Failure("CompanyId debe ser mayor a 0.", "VALIDATION_ERROR");

        // Legacy default window (brwReporteComprasProveedor.aspx.cs L19-20): Today-7d .. Today
        var endBase = (endDateUtc ?? DateTime.UtcNow).Date;
        var start = DateTime.SpecifyKind((startDateUtc ?? endBase.AddDays(-7)).Date, DateTimeKind.Utc);
        var rawEnd = endDateUtc ?? endBase;
        var end = DateTime.SpecifyKind(rawEnd.TimeOfDay == TimeSpan.Zero ? rawEnd.Date.AddDays(1).AddTicks(-1) : rawEnd, DateTimeKind.Utc);

        var query = _dbContext.PurchaseOrders
            .AsNoTracking()
            .Include(o => o.Totals)
            .Include(o => o.Items)
            .Where(o => !o.IsDeleted
                && o.CompanyId == companyId
                && o.OrderDateUtc >= start
                && o.OrderDateUtc <= end);

        if (supplierId is > 0)
            query = query.Where(o => o.SupplierId == supplierId.Value);

        if (!string.IsNullOrWhiteSpace(supplierName))
        {
            var term = supplierName.Trim();
            query = query.Where(o => o.SupplierName.Contains(term));
        }

        var items = await query
            .OrderByDescending(o => o.OrderDateUtc)
            .ThenByDescending(o => o.Id)
            .Select(o => new SupplierPurchaseReportItemLegacyDto(
                o.Id,
                o.Folio,
                o.OrderDateUtc,
                o.SupplierId,
                o.SupplierName,
                o.RequesterName,
                o.WarehouseName,
                o.Currency,
                o.Totals != null ? o.Totals.Subtotal : 0m,
                o.Totals != null ? o.Totals.Tax : 0m,
                o.Totals != null ? o.Totals.Total : 0m,
                o.Status,
                o.Items.Count))
            .ToListAsync(ct);

        return Result<SupplierPurchaseReportResultLegacyDto>.Success(
            new SupplierPurchaseReportResultLegacyDto(
                companyId,
                start,
                end,
                supplierId,
                items.Count,
                items.Sum(i => i.Subtotal),
                items.Sum(i => i.Total),
                items));
    }
}
