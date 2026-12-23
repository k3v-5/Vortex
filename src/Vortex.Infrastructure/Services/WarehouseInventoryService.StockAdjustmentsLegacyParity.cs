using System;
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
    public async Task<Result<LegacyWarehouseStockAdjustmentDto>> SaveWarehouseStockAdjustmentLegacyAsync(LegacyWarehouseStockAdjustmentRequest request, CancellationToken ct = default)
    {
        if (request.CompanyId <= 0)
        {
            return Result<LegacyWarehouseStockAdjustmentDto>.Failure("El identificador de empresa debe ser mayor a 0.");
        }

        if (request.WarehouseStoreId <= 0)
        {
            return Result<LegacyWarehouseStockAdjustmentDto>.Failure("Debe seleccionar un almacén destino válido.");
        }

        if (request.ProductId <= 0)
        {
            return Result<LegacyWarehouseStockAdjustmentDto>.Failure("Debe seleccionar un producto válido para el ajuste.");
        }

        if (request.StockQuantity < 0)
        {
            return Result<LegacyWarehouseStockAdjustmentDto>.Failure("La existencia no puede ser menor a cero.");
        }

        var adjustmentDate = request.AdjustmentDateUtc == default ? DateTime.UtcNow : request.AdjustmentDateUtc;
        var periodClosed = await _dbContext.ErpAccountingPeriods.AnyAsync(p =>
                               p.CompanyId == request.CompanyId && p.FiscalYear == adjustmentDate.Year && p.PeriodMonth == adjustmentDate.Month && p.IsClosed && !p.IsDeleted, ct)
                           || await _dbContext.AccountingFiscalPeriods.AnyAsync(p =>
                               p.CompanyId == request.CompanyId && p.FiscalYear == adjustmentDate.Year && p.FiscalMonth == adjustmentDate.Month && p.PeriodStatus == "CERRADO" && !p.IsDeleted, ct)
                           || await _dbContext.AccountingPeriods.AnyAsync(p =>
                               p.CompanyId == request.CompanyId && p.FiscalYear == adjustmentDate.Year && p.PeriodNumber == adjustmentDate.Month && p.Status == "CERRADO", ct);

        if (periodClosed)
        {
            return Result<LegacyWarehouseStockAdjustmentDto>.Failure("No se puede realizar un ajuste con fecha de periodo contable cerrado, favor de abrir el periodo o ajustar una fecha en un periodo abierto.");
        }

        var zeroPriceRule = await _dbContext.WorkflowActiveValidationRules
            .AsNoTracking()
            .FirstOrDefaultAsync(r =>
                r.CompanyId == request.CompanyId &&
                r.ValidationRuleCode == "VALIDA_PRECIO_MODIFICACION_EXISTENCIAS_POR_ALMACEN" &&
                !r.IsDeleted, ct);

        var blockZeroPrice = zeroPriceRule == null || zeroPriceRule.IsActiveForCompany;
        if (request.UnitPrice < 0 || (blockZeroPrice && request.UnitPrice <= 0))
        {
            return Result<LegacyWarehouseStockAdjustmentDto>.Failure("No se puede realizar un ajuste con el precio menor o igual a 0, favor de poner un precio válido.");
        }

        var totalValue = request.StockQuantity * request.UnitPrice;
        var pCode = string.IsNullOrWhiteSpace(request.ProductCode) ? $"SKU-{request.ProductId:D6}" : request.ProductCode.Trim();
        var pName = string.IsNullOrWhiteSpace(request.ProductName) ? $"Producto General {request.ProductId}" : request.ProductName.Trim();

        WarehouseStockAdjustmentRecord? entity;
        if (request.Id.HasValue && request.Id.Value > 0)
        {
            entity = await _dbContext.WarehouseStockAdjustmentRecords
                .FirstOrDefaultAsync(w => w.Id == request.Id.Value && w.CompanyId == request.CompanyId && !w.IsDeleted, ct);

            if (entity == null)
            {
                return Result<LegacyWarehouseStockAdjustmentDto>.Failure($"No se encontró el registro de ajuste de existencia con ID {request.Id.Value}.");
            }

            entity.AdjustedStockQuantity = request.StockQuantity;
            entity.UnitPrice = request.UnitPrice;
            entity.MinimumStock = request.MinimumStock;
            entity.MaximumStock = request.MaximumStock;
            entity.RequiresReorder = request.RequiresReorder;
            entity.AdjustmentReason = string.IsNullOrWhiteSpace(request.Motivo) ? "AJUSTE DE INVENTARIO FISICO" : request.Motivo.Trim();
            entity.AdjustmentDateUtc = adjustmentDate;
            entity.ExchangeRate = request.ExchangeRate > 0 ? request.ExchangeRate : 1.0m;
            entity.UpdatedAtUtc = DateTime.UtcNow;
            entity.UpdatedBy = string.IsNullOrWhiteSpace(request.User) ? "LEGACY_USER" : request.User.Trim();
        }
        else
        {
            entity = new WarehouseStockAdjustmentRecord
            {
                CompanyId = request.CompanyId,
                WarehouseStoreId = request.WarehouseStoreId,
                ProductId = request.ProductId,
                ProductCode = pCode,
                ProductName = pName,
                AdjustedStockQuantity = request.StockQuantity,
                UnitOfMeasureId = request.UnitOfMeasureId > 0 ? request.UnitOfMeasureId : 1,
                UnitOfMeasureCode = "PZA",
                UnitPrice = request.UnitPrice,
                MinimumStock = request.MinimumStock,
                MaximumStock = request.MaximumStock,
                RequiresReorder = request.RequiresReorder,
                AdjustmentReason = string.IsNullOrWhiteSpace(request.Motivo) ? "AJUSTE DE INVENTARIO FISICO" : request.Motivo.Trim(),
                AuthorizedByEmployeeId = request.AuthorizedByEmployeeId,
                AdjustmentDateUtc = adjustmentDate,
                CurrencyCode = string.IsNullOrWhiteSpace(request.CurrencyCode) ? "MXN" : request.CurrencyCode.Trim().ToUpperInvariant(),
                ExchangeRate = request.ExchangeRate > 0 ? request.ExchangeRate : 1.0m,
                Status = "APLICADO",
                CreatedAtUtc = DateTime.UtcNow,
                CreatedBy = string.IsNullOrWhiteSpace(request.User) ? "LEGACY_USER" : request.User.Trim()
            };
            _dbContext.WarehouseStockAdjustmentRecords.Add(entity);
        }

        // También sincronizar existencia física en WarehouseStockItems si existe
        var stockItem = await _dbContext.WarehouseStockItems
            .FirstOrDefaultAsync(s => s.CompanyId == request.CompanyId && s.WarehouseStoreId == request.WarehouseStoreId && s.ProductId == request.ProductId && !s.IsDeleted, ct);

        if (stockItem != null)
        {
            stockItem.CurrentPhysicalStock = request.StockQuantity;
            stockItem.AvailableStock = request.StockQuantity;
            stockItem.AverageUnitCost = request.UnitPrice;
            stockItem.LastPurchaseCost = request.UnitPrice;
            stockItem.TotalInventoryValue = totalValue;
            stockItem.MinimumStock = request.MinimumStock;
            stockItem.MaximumStock = request.MaximumStock;
            stockItem.UpdatedAtUtc = DateTime.UtcNow;
        }

        await _dbContext.SaveChangesAsync(ct);

        return Result<LegacyWarehouseStockAdjustmentDto>.Success(new LegacyWarehouseStockAdjustmentDto(
            entity.Id,
            entity.CompanyId,
            entity.WarehouseStoreId,
            entity.ProductId,
            entity.AdjustedStockQuantity,
            entity.UnitPrice,
            totalValue,
            entity.Status,
            "Se Guardo Correctamente."
        ));
    }

    public async Task<Result<LegacyProductExchangeRateDto>> GetProductExchangeRateLegacyAsync(int companyId, int productId, CancellationToken ct = default)
    {
        if (productId <= 0)
        {
            return Result<LegacyProductExchangeRateDto>.Failure("El identificador del producto es inválido.");
        }

        // Paridad con stp_OrdenCompra_Producto_UltimoTipoCambioAutorizado_Get
        var latestAuthorizedRate = await _dbContext.PurchaseOrderItems
            .AsNoTracking()
            .Where(i =>
                i.ProductId == productId &&
                i.PurchaseOrder.CompanyId == companyId &&
                !i.PurchaseOrder.IsDeleted &&
                (i.PurchaseOrder.Status == "AUTORIZADA" || i.PurchaseOrder.Status == "RECIBIDA"))
            .OrderByDescending(i => i.PurchaseOrder.OrderDateUtc)
            .ThenByDescending(i => i.PurchaseOrder.Id)
            .Select(i => (decimal?)i.PurchaseOrder.ExchangeRate)
            .FirstOrDefaultAsync(ct);

        if (latestAuthorizedRate.HasValue)
        {
            return Result<LegacyProductExchangeRateDto>.Success(new LegacyProductExchangeRateDto(
                productId,
                HasPurchaseOrder: 1,
                ExchangeRate: latestAuthorizedRate.Value > 0 ? latestAuthorizedRate.Value : 1.0m
            ));
        }

        return Result<LegacyProductExchangeRateDto>.Success(new LegacyProductExchangeRateDto(
            productId,
            HasPurchaseOrder: 0,
            ExchangeRate: 1.0m
        ));
    }

    public async Task<Result<LegacyWarehouseStockAdjustmentDto>> GetWarehouseStockAdjustmentByIdLegacyAsync(int companyId, long id, CancellationToken ct = default)
    {
        var entity = await _dbContext.WarehouseStockAdjustmentRecords
            .AsNoTracking()
            .FirstOrDefaultAsync(w => w.Id == id && w.CompanyId == companyId && !w.IsDeleted, ct);

        if (entity == null)
        {
            return Result<LegacyWarehouseStockAdjustmentDto>.Failure($"No se encontró el registro de ajuste de existencia con ID {id}.");
        }

        var total = entity.AdjustedStockQuantity * entity.UnitPrice;
        return Result<LegacyWarehouseStockAdjustmentDto>.Success(new LegacyWarehouseStockAdjustmentDto(
            entity.Id,
            entity.CompanyId,
            entity.WarehouseStoreId,
            entity.ProductId,
            entity.AdjustedStockQuantity,
            entity.UnitPrice,
            total,
            entity.Status,
            "Consulta exitosa."
        ));
    }
}
