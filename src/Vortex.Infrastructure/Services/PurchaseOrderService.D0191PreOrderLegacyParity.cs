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

public partial class PurchaseOrderService
{
    public async Task<Result<IReadOnlyList<PurchasePreOrderLegacyDto>>> ListPurchasePreOrdersLegacyAsync(
        int companyId,
        string? search = null,
        CancellationToken ct = default)
    {
        if (companyId <= 0)
            return Result<IReadOnlyList<PurchasePreOrderLegacyDto>>.Failure("Empresa requerida.");

        var query = _dbContext.PurchasePreOrders
            .AsNoTracking()
            .Include(p => p.Items.Where(i => !i.IsDeleted && !i.IsCancelled))
            .Where(p => p.CompanyId == companyId && !p.IsDeleted);

        if (!string.IsNullOrWhiteSpace(search))
        {
            var term = search.Trim().ToUpperInvariant();
            query = query.Where(p =>
                p.Folio.ToUpper().Contains(term) ||
                p.SupplierName.ToUpper().Contains(term) ||
                p.WarehouseName.ToUpper().Contains(term));
        }

        var list = await query.OrderByDescending(p => p.Id).ToListAsync(ct);
        return Result<IReadOnlyList<PurchasePreOrderLegacyDto>>.Success(list.Select(MapPreOrderDto).ToList());
    }

    public async Task<Result<PurchasePreOrderLegacyDto>> GetPurchasePreOrderLegacyByIdAsync(
        int companyId,
        int id,
        CancellationToken ct = default)
    {
        if (companyId <= 0)
            return Result<PurchasePreOrderLegacyDto>.Failure("Empresa requerida.");

        var entity = await _dbContext.PurchasePreOrders
            .AsNoTracking()
            .Include(p => p.Items.Where(i => !i.IsDeleted && !i.IsCancelled))
            .FirstOrDefaultAsync(p => p.Id == id && p.CompanyId == companyId && !p.IsDeleted, ct);

        if (entity == null)
            return Result<PurchasePreOrderLegacyDto>.Failure("Preorden de compra no encontrada.");

        return Result<PurchasePreOrderLegacyDto>.Success(MapPreOrderDto(entity));
    }

    public async Task<Result<PurchasePreOrderOperationResultDto>> SavePurchasePreOrderHeaderLegacyAsync(
        int companyId,
        SavePurchasePreOrderHeaderLegacyRequest request,
        string user,
        CancellationToken ct = default)
    {
        if (companyId <= 0)
            return Result<PurchasePreOrderOperationResultDto>.Failure("Empresa requerida.");

        if (request.SupplierId <= 0)
            return Result<PurchasePreOrderOperationResultDto>.Failure("El proveedor es requerido.");

        if (request.WarehouseId <= 0)
            return Result<PurchasePreOrderOperationResultDto>.Failure("El almacén es requerido.");

        var actor = string.IsNullOrWhiteSpace(user) ? "SYSTEM" : user.Trim();
        var now = DateTime.UtcNow;
        PurchasePreOrder? entity;

        if (request.Id > 0)
        {
            entity = await _dbContext.PurchasePreOrders
                .Include(p => p.Items.Where(i => !i.IsDeleted && !i.IsCancelled))
                .FirstOrDefaultAsync(p => p.Id == request.Id && p.CompanyId == companyId && !p.IsDeleted, ct);

            if (entity == null)
                return Result<PurchasePreOrderOperationResultDto>.Failure("Preorden de compra no encontrada.");

            if (entity.IsAuthorized || entity.AuthorizedDetailCount > 0)
                return Result<PurchasePreOrderOperationResultDto>.Failure("La Preorden de Compra fue autorizada, favor de revisar", "PREORDER_AUTHORIZED");

            if (entity.WarehouseEntryCount > 0)
                return Result<PurchasePreOrderOperationResultDto>.Failure("La Preorden de Compra ya cuenta con entradas de almacén.");

            entity.SupplierId = request.SupplierId;
            entity.SupplierName = request.SupplierName.Trim();
            entity.BaseId = request.BaseId;
            entity.WarehouseId = request.WarehouseId;
            entity.WarehouseName = request.WarehouseName.Trim();
            entity.Currency = string.IsNullOrWhiteSpace(request.Currency) ? "MXN" : request.Currency.Trim().ToUpperInvariant();
            entity.ExchangeRate = request.ExchangeRate > 0 ? request.ExchangeRate : 1m;
            entity.Notes = request.Notes?.Trim() ?? string.Empty;
            entity.UpdatedAtUtc = now;
            entity.UpdatedBy = actor;
        }
        else
        {
            var folio = string.IsNullOrWhiteSpace(request.Folio)
                ? $"PREOC-{now:yyyyMMdd}-{Guid.NewGuid().ToString("N")[..6].ToUpperInvariant()}"
                : request.Folio.Trim().ToUpperInvariant();

            var folioExists = await _dbContext.PurchasePreOrders
                .AnyAsync(p => p.CompanyId == companyId && !p.IsDeleted && p.Folio == folio, ct);

            if (folioExists)
                return Result<PurchasePreOrderOperationResultDto>.Failure($"El folio de preorden '{folio}' ya existe.");

            entity = new PurchasePreOrder
            {
                CompanyId = companyId,
                Folio = folio,
                SupplierId = request.SupplierId,
                SupplierName = request.SupplierName.Trim(),
                BaseId = request.BaseId,
                WarehouseId = request.WarehouseId,
                WarehouseName = request.WarehouseName.Trim(),
                Currency = string.IsNullOrWhiteSpace(request.Currency) ? "MXN" : request.Currency.Trim().ToUpperInvariant(),
                ExchangeRate = request.ExchangeRate > 0 ? request.ExchangeRate : 1m,
                Notes = request.Notes?.Trim() ?? string.Empty,
                Status = "BORRADOR",
                CreatedAtUtc = now,
                CreatedBy = actor
            };
            _dbContext.PurchasePreOrders.Add(entity);
        }

        await _dbContext.SaveChangesAsync(ct);

        var dto = MapPreOrderDto(entity);
        return Result<PurchasePreOrderOperationResultDto>.Success(
            new PurchasePreOrderOperationResultDto(entity.Id, $"Preorden de Compra {entity.Id} guardada", dto));
    }

    public async Task<Result<PurchasePreOrderOperationResultDto>> DeletePurchasePreOrderLegacyAsync(
        int companyId,
        int id,
        string user,
        CancellationToken ct = default)
    {
        if (companyId <= 0)
            return Result<PurchasePreOrderOperationResultDto>.Failure("Empresa requerida.");

        var entity = await _dbContext.PurchasePreOrders
            .Include(p => p.Items.Where(i => !i.IsDeleted && !i.IsCancelled))
            .FirstOrDefaultAsync(p => p.Id == id && p.CompanyId == companyId && !p.IsDeleted, ct);

        if (entity == null)
            return Result<PurchasePreOrderOperationResultDto>.Failure("Preorden de compra no encontrada.");

        if (entity.WarehouseEntryCount > 0 || entity.Items.Any(i => i.WarehouseEntryQuantity > 0))
            return Result<PurchasePreOrderOperationResultDto>.Failure("No se Puede eliminar la preorden de compra, ya se entregaron articulos", "HAS_WAREHOUSE_ENTRIES");

        var actor = string.IsNullOrWhiteSpace(user) ? "SYSTEM" : user.Trim();
        var now = DateTime.UtcNow;
        entity.Status = "CANCELADA";
        entity.IsDeleted = true;
        entity.DeletedAtUtc = now;
        entity.DeletedBy = actor;
        entity.UpdatedAtUtc = now;
        entity.UpdatedBy = actor;

        await _dbContext.SaveChangesAsync(ct);

        return Result<PurchasePreOrderOperationResultDto>.Success(
            new PurchasePreOrderOperationResultDto(id, $"El registro {id} fue Cancelado", null));
    }

    private static PurchasePreOrderLegacyDto MapPreOrderDto(PurchasePreOrder entity)
    {
        var activeItems = entity.Items
            .Where(i => !i.IsDeleted && !i.IsCancelled)
            .OrderBy(i => i.Id)
            .Select(i => new PurchasePreOrderLegacyItemDto(
                i.Id,
                i.PurchasePreOrderId,
                i.ProductId,
                i.ProductCode,
                i.Description,
                i.PurchaseUnitId,
                i.PurchaseUnitName,
                i.Quantity,
                i.UnitPrice,
                i.TaxPercentage,
                i.Subtotal,
                i.Tax,
                i.Total,
                i.QuotationValidUntilUtc,
                i.HasValidityDaysCaptured,
                i.IsAuthorized,
                i.IsCancelled,
                i.WarehouseEntryQuantity))
            .ToList();

        return new PurchasePreOrderLegacyDto(
            entity.Id,
            entity.CompanyId,
            entity.Folio,
            entity.SupplierId,
            entity.SupplierName,
            entity.BaseId,
            entity.WarehouseId,
            entity.WarehouseName,
            entity.Currency,
            entity.ExchangeRate,
            entity.Notes,
            entity.Status,
            entity.IsAuthorized,
            entity.WarehouseEntryCount,
            entity.AuthorizedDetailCount,
            entity.ConvertedPurchaseOrderId,
            entity.ConvertedPurchaseOrderFolio,
            entity.IsAuthorized || entity.AuthorizedDetailCount > 0,
            entity.WarehouseEntryCount > 0,
            activeItems.Sum(i => i.Subtotal),
            activeItems.Sum(i => i.Tax),
            activeItems.Sum(i => i.Total),
            activeItems);
    }
}
