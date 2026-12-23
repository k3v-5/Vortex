using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Vortex.Application.Dtos;
using Vortex.Application.Validators;
using Vortex.Common.Results;
using Vortex.Domain.Entities;

namespace Vortex.Infrastructure.Services;

public partial class WarehouseInventoryService
{
    public async Task<Result<IReadOnlyList<ReorderPointItemLegacyDto>>> QueryReorderPointReportLegacyAsync(
        int companyId,
        string? productFilter = null,
        decimal? maxCurrentStock = null,
        bool onlyNegativeStock = false,
        CancellationToken ct = default)
    {
        if (companyId <= 0)
            return Result<IReadOnlyList<ReorderPointItemLegacyDto>>.Failure("CompanyId debe ser mayor a 0.", "VALIDATION_ERROR");

        var query = _dbContext.WarehouseStockItems
            .AsNoTracking()
            .Where(x => !x.IsDeleted && x.CompanyId == companyId && x.IsActive);

        if (onlyNegativeStock)
            query = query.Where(x => x.CurrentPhysicalStock < 0m);
        else
            query = query.Where(x => x.CurrentPhysicalStock <= x.ReorderPoint);

        if (maxCurrentStock.HasValue)
            query = query.Where(x => x.CurrentPhysicalStock <= maxCurrentStock.Value);

        if (!string.IsNullOrWhiteSpace(productFilter))
        {
            var term = productFilter.Trim();
            query = query.Where(x => x.ProductCode.Contains(term) || x.Description.Contains(term));
        }

        var items = await query
            .OrderBy(x => x.CurrentPhysicalStock)
            .ThenBy(x => x.ProductCode)
            .Select(x => new ReorderPointItemLegacyDto(
                x.Id,
                x.WarehouseStoreId,
                x.WarehouseCode,
                x.ProductId,
                x.ProductCode,
                x.Description,
                x.UnitOfMeasure,
                x.CurrentPhysicalStock,
                x.MinimumStock,
                x.MaximumStock,
                x.ReorderPoint,
                x.MaximumStock > x.CurrentPhysicalStock ? x.MaximumStock - x.CurrentPhysicalStock : 0m,
                x.LastPurchaseCost))
            .ToListAsync(ct);

        return Result<IReadOnlyList<ReorderPointItemLegacyDto>>.Success(items);
    }

    public async Task<Result<GenerateReorderRequisitionResultLegacyDto>> GenerateReorderRequisitionLegacyAsync(
        GenerateReorderRequisitionLegacyRequest request,
        CancellationToken ct = default)
    {
        var validation = await new GenerateReorderRequisitionLegacyRequestValidator().ValidateAsync(request, ct);
        if (!validation.IsValid)
            return Result<GenerateReorderRequisitionResultLegacyDto>.Failure(validation.Errors[0].ErrorMessage, "VALIDATION_ERROR");

        var lineMap = request.Lines
            .Where(l => l.StockItemId > 0)
            .GroupBy(l => l.StockItemId)
            .ToDictionary(g => g.Key, g => g.Sum(x => x.Quantity));

        var stockIds = lineMap.Keys.ToList();
        var stockItems = await _dbContext.WarehouseStockItems
            .AsNoTracking()
            .Where(x => !x.IsDeleted && x.CompanyId == request.CompanyId && stockIds.Contains(x.Id))
            .ToListAsync(ct);

        if (stockItems.Count == 0)
            return Result<GenerateReorderRequisitionResultLegacyDto>.Failure("No se encontraron artículos válidos.", "NOT_FOUND");

        var validLines = new List<(WarehouseStockItem Item, decimal Qty)>();
        foreach (var stock in stockItems)
        {
            var qty = lineMap[stock.Id];
            if (qty <= 0m)
                continue;
            // Legacy guard (brwReportedeReorden.aspx.cs L121): (cantidad + Existencia) <= Maximo
            if (stock.MaximumStock > 0m && (qty + stock.CurrentPhysicalStock) > stock.MaximumStock)
                continue;
            validLines.Add((stock, qty));
        }

        if (validLines.Count == 0)
        {
            return Result<GenerateReorderRequisitionResultLegacyDto>.Failure(
                "sin articulos, revise la cantidad de articulos a requerir.",
                "NO_VALID_LINES");
        }

        var nowUtc = DateTime.UtcNow;
        var actor = string.IsNullOrWhiteSpace(request.PerformedBy) ? "SYSTEM" : request.PerformedBy.Trim();
        var destType = Enum.TryParse<PurchaseDestinationType>(request.DestinationType, true, out var parsedDest)
            ? parsedDest
            : PurchaseDestinationType.Almacen;

        var subtotal = validLines.Sum(l => decimal.Round(l.Qty * l.Item.LastPurchaseCost, 2, MidpointRounding.AwayFromZero));
        var tax = decimal.Round(subtotal * 0.16m, 2, MidpointRounding.AwayFromZero);

        var requisition = new PurchaseRequisition
        {
            CompanyId = request.CompanyId,
            Folio = $"REQ-{nowUtc:yyyyMMdd}-{Guid.NewGuid().ToString("N")[..6].ToUpperInvariant()}",
            RequestedByEmployeeId = request.RequesterId,
            RequestedByEmployeeName = request.RequesterName.Trim(),
            Department = request.ChargeToOperator ? "OPERADORES" : "ALMACEN",
            DestinationType = destType,
            TargetUnitNumber = request.CostCenterOrUnit.Trim(),
            RequestDateUtc = nowUtc,
            RequiredDateUtc = nowUtc.AddDays(3),
            Justification = string.IsNullOrWhiteSpace(request.Observations) ? "Reorden automático" : request.Observations.Trim().ToUpperInvariant(),
            Status = RequisitionStatus.Solicitada,
            EstimatedSubtotal = subtotal,
            EstimatedTax = tax,
            EstimatedTotal = subtotal + tax,
            CreatedAtUtc = nowUtc,
            CreatedBy = actor,
            Items = validLines.Select(l => new PurchaseRequisitionItem
            {
                CompanyId = request.CompanyId,
                ItemCode = l.Item.ProductCode,
                Description = l.Item.Description,
                UnitOfMeasure = l.Item.UnitOfMeasure,
                QuantityRequested = l.Qty,
                EstimatedUnitPrice = l.Item.LastPurchaseCost,
                EstimatedTotal = decimal.Round(l.Qty * l.Item.LastPurchaseCost, 2, MidpointRounding.AwayFromZero),
                CreatedAtUtc = nowUtc,
                CreatedBy = actor
            }).ToList()
        };

        _dbContext.PurchaseRequisitions.Add(requisition);
        await _dbContext.SaveChangesAsync(ct);

        var codes = validLines.Select(l => l.Item.ProductCode).ToList();
        return Result<GenerateReorderRequisitionResultLegacyDto>.Success(
            new GenerateReorderRequisitionResultLegacyDto(
                requisition.Id,
                requisition.Folio,
                validLines.Count,
                codes,
                $"Requisición {requisition.Id} generada, articulos: {string.Join(", ", codes)}"));
    }
}
