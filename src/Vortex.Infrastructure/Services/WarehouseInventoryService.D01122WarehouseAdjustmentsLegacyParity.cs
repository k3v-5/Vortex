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
    public async Task<Result<IReadOnlyList<WarehouseAdjustmentProductRowDto>>> ListWarehouseAdjustmentProductsLegacyAsync(
        int companyId,
        string? code = null,
        string? name = null,
        CancellationToken ct = default)
    {
        if (companyId <= 0)
            return Result<IReadOnlyList<WarehouseAdjustmentProductRowDto>>.Failure("Empresa requerida.");

        var query = _dbContext.ProductMasterLegacyRecords
            .AsNoTracking()
            .Where(p => p.CompanyId == companyId && !p.IsDeleted);

        if (!string.IsNullOrWhiteSpace(code))
        {
            string cleanCode = code.Trim();
            query = query.Where(p => p.Code.Contains(cleanCode));
        }

        if (!string.IsNullOrWhiteSpace(name))
        {
            string cleanName = name.Trim();
            query = query.Where(p => p.Description.Contains(cleanName));
        }

        var items = await query
            .OrderBy(p => p.Code)
            .ThenBy(p => p.Description)
            .Select(p => new WarehouseAdjustmentProductRowDto(
                p.Id,
                p.CompanyId,
                p.Code,
                p.Description,
                p.UnitOfMeasure,
                p.CurrencyCode,
                p.UnitPrice,
                p.IsAuthorized,
                p.AuthorizerName,
                p.IsActive))
            .ToListAsync(ct);

        return Result<IReadOnlyList<WarehouseAdjustmentProductRowDto>>.Success(items);
    }

    public async Task<Result<WarehouseProductAuthorizationResultDto>> AuthorizeWarehouseAdjustmentProductLegacyAsync(
        int companyId,
        int productId,
        string actor,
        CancellationToken ct = default)
    {
        if (companyId <= 0)
            return Result<WarehouseProductAuthorizationResultDto>.Failure("Empresa requerida.");

        long cidLong = companyId;
        bool hasOpenPhysical = await _dbContext.PhysicalInventoryAudits
            .AnyAsync(a => a.CompanyId == cidLong && !a.IsDeleted
                && a.Status != PhysicalAuditStatus.ConciliadoAjustado
                && a.Status != PhysicalAuditStatus.Cancelado, ct);

        bool hasOpenCyclic = await _dbContext.WarehouseCyclicAudits
            .AnyAsync(a => a.CompanyId == cidLong && !a.IsDeleted
                && a.Status != WarehouseCyclicAuditStatus.ReconciledClosed
                && a.Status != WarehouseCyclicAuditStatus.Cancelled, ct);

        if (hasOpenPhysical || hasOpenCyclic)
        {
            return Result<WarehouseProductAuthorizationResultDto>.Failure(
                "Error al actualizar. Verifique que el inventario no este abierto o contacte a soporte.",
                "INVENTORY_OPEN");
        }

        var product = await _dbContext.ProductMasterLegacyRecords
            .FirstOrDefaultAsync(p => p.CompanyId == companyId && p.Id == productId && !p.IsDeleted, ct);
        if (product is null)
            return Result<WarehouseProductAuthorizationResultDto>.Failure("Artículo no encontrado.", "NOT_FOUND");

        string cleanActor = string.IsNullOrWhiteSpace(actor) ? "SYSTEM" : actor.Trim();
        product.IsAuthorized = true;
        product.IsActive = true;
        product.AuthorizerName = cleanActor;
        product.UpdatedBy = cleanActor;
        product.UpdatedAtUtc = DateTime.UtcNow;

        await _dbContext.SaveChangesAsync(ct);

        return Result<WarehouseProductAuthorizationResultDto>.Success(new WarehouseProductAuthorizationResultDto(
            product.Id,
            product.Code,
            product.IsAuthorized,
            product.AuthorizerName,
            $"Articulo {product.Id} autorizado."));
    }

    public async Task<Result<WarehouseProductAuthorizationResultDto>> RejectWarehouseAdjustmentProductLegacyAsync(
        int companyId,
        int productId,
        string actor,
        CancellationToken ct = default)
    {
        if (companyId <= 0)
            return Result<WarehouseProductAuthorizationResultDto>.Failure("Empresa requerida.");

        var product = await _dbContext.ProductMasterLegacyRecords
            .FirstOrDefaultAsync(p => p.CompanyId == companyId && p.Id == productId && !p.IsDeleted, ct);
        if (product is null)
            return Result<WarehouseProductAuthorizationResultDto>.Failure("Artículo no encontrado.", "NOT_FOUND");

        string cleanActor = string.IsNullOrWhiteSpace(actor) ? "SYSTEM" : actor.Trim();
        product.IsAuthorized = false;
        product.AuthorizerName = cleanActor;
        product.UpdatedBy = cleanActor;
        product.UpdatedAtUtc = DateTime.UtcNow;

        await _dbContext.SaveChangesAsync(ct);

        return Result<WarehouseProductAuthorizationResultDto>.Success(new WarehouseProductAuthorizationResultDto(
            product.Id,
            product.Code,
            product.IsAuthorized,
            product.AuthorizerName,
            $"Articulo {product.Id} rechazado."));
    }
}
