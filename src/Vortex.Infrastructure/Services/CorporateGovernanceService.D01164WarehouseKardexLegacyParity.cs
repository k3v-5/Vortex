using System;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Vortex.Application.Dtos;
using Vortex.Application.Validators;
using Vortex.Common.Results;
using Vortex.Domain.Entities;

namespace Vortex.Infrastructure.Services;

public partial class CorporateGovernanceService
{
    public async Task<Result<WarehouseProductKardexSummaryLegacyDto>> QueryWarehouseProductKardexLegacyAsync(
        int companyId,
        int? warehouseId = null,
        int? productId = null,
        string? movementType = null,
        DateTime? startDateUtc = null,
        DateTime? endDateUtc = null,
        CancellationToken ct = default)
    {
        if (companyId <= 0)
            return Result<WarehouseProductKardexSummaryLegacyDto>.Failure("CompanyId es obligatorio.", "VALIDATION_ERROR");

        var query = _dbContext.WarehouseProductKardexRecords
            .AsNoTracking()
            .Where(x => !x.IsDeleted && x.CompanyId == companyId);

        if (warehouseId is > 0)
            query = query.Where(x => x.WarehouseId == warehouseId.Value);

        if (productId is > 0)
            query = query.Where(x => x.ProductId == productId.Value);

        if (!string.IsNullOrWhiteSpace(movementType) && !string.Equals(movementType, "TODOS", StringComparison.OrdinalIgnoreCase))
            query = query.Where(x => x.MovementType == movementType.Trim().ToUpperInvariant());

        if (startDateUtc.HasValue)
            query = query.Where(x => x.MovementDateUtc >= startDateUtc.Value);

        if (endDateUtc.HasValue)
            query = query.Where(x => x.MovementDateUtc <= endDateUtc.Value);

        var rows = await query.OrderBy(x => x.MovementDateUtc).ThenBy(x => x.Id).ToListAsync(ct);
        var items = rows.Select(MapKardexDto).ToList();

        return Result<WarehouseProductKardexSummaryLegacyDto>.Success(new WarehouseProductKardexSummaryLegacyDto(
            items.Count,
            items.Where(i => i.MovementType == "ENTRADA").Sum(i => i.QuantityDelta),
            items.Where(i => i.MovementType == "SALIDA").Sum(i => i.QuantityDelta),
            items.Where(i => i.MovementType == "INVENTARIO").Sum(i => i.QuantityDelta),
            $"KardexProducto_{DateTime.UtcNow:yyyyMMddHHmm}.xlsx",
            items));
    }

    public async Task<Result<WarehouseProductKardexLegacyDto>> RecordWarehouseProductKardexMovementLegacyAsync(
        RecordWarehouseProductKardexLegacyRequest request,
        CancellationToken ct = default)
    {
        var val = await new RecordWarehouseProductKardexLegacyRequestValidator().ValidateAsync(request, ct);
        if (!val.IsValid)
            return Result<WarehouseProductKardexLegacyDto>.Failure(string.Join("; ", val.Errors.Select(e => e.ErrorMessage)), "VALIDATION_ERROR");

        var movType = request.MovementType.Trim().ToUpperInvariant();
        if (movType == "SALIDA" && request.StockBefore < request.QuantityDelta)
            return Result<WarehouseProductKardexLegacyDto>.Failure("Existencia insuficiente para registrar salida de almacén.", "INSUFFICIENT_STOCK");

        var actor = string.IsNullOrWhiteSpace(request.User) ? "SYSTEM" : request.User.Trim();
        var stockAfter = movType == "SALIDA"
            ? request.StockBefore - request.QuantityDelta
            : (movType == "INVENTARIO" ? request.QuantityDelta : request.StockBefore + request.QuantityDelta);

        var entity = new WarehouseProductKardexRecord
        {
            CompanyId = request.CompanyId,
            WarehouseId = request.WarehouseId,
            WarehouseName = request.WarehouseName.Trim(),
            ProductId = request.ProductId,
            ProductCode = request.ProductCode.Trim().ToUpperInvariant(),
            ProductName = request.ProductName.Trim(),
            MovementType = movType,
            MovementDateUtc = request.MovementDateUtc,
            StockBefore = request.StockBefore,
            QuantityDelta = request.QuantityDelta,
            StockAfter = stockAfter,
            UnitCost = request.UnitCost,
            ReferenceFolio = request.ReferenceFolio.Trim(),
            CreatedBy = actor,
            UpdatedAtUtc = DateTime.UtcNow,
            UpdatedBy = actor
        };

        _dbContext.WarehouseProductKardexRecords.Add(entity);
        await _dbContext.SaveChangesAsync(ct);

        return Result<WarehouseProductKardexLegacyDto>.Success(MapKardexDto(entity));
    }

    private static WarehouseProductKardexLegacyDto MapKardexDto(WarehouseProductKardexRecord x) => new(
        x.Id, x.CompanyId, x.WarehouseId, x.WarehouseName, x.ProductId, x.ProductCode,
        x.ProductName, x.MovementType, x.MovementDateUtc, x.StockBefore, x.QuantityDelta,
        x.StockAfter, x.UnitCost, x.ReferenceFolio);
}
