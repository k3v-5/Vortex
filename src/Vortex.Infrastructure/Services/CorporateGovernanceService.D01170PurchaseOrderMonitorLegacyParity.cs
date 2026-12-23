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

public partial class CorporateGovernanceService
{
    public async Task<Result<List<PurchaseOrderProductMonitorLegacyDto>>> QueryPurchaseOrderMonitorLegacyAsync(
        int companyId,
        string? productCode = null,
        string? productName = null,
        string? orderFolio = null,
        string? supplierName = null,
        string? requesterName = null,
        CancellationToken ct = default)
    {
        if (companyId <= 0)
            return Result<List<PurchaseOrderProductMonitorLegacyDto>>.Failure("CompanyId es obligatorio.", "VALIDATION_ERROR");

        var query = _dbContext.PurchaseOrderProductMonitorRecords
            .AsNoTracking()
            .Where(x => !x.IsDeleted && x.CompanyId == companyId);

        if (!string.IsNullOrWhiteSpace(productCode))
            query = query.Where(x => x.ProductCode.Contains(productCode.Trim(), StringComparison.OrdinalIgnoreCase));
        if (!string.IsNullOrWhiteSpace(productName))
            query = query.Where(x => x.ProductName.Contains(productName.Trim(), StringComparison.OrdinalIgnoreCase));
        if (!string.IsNullOrWhiteSpace(orderFolio))
            query = query.Where(x => x.PurchaseOrderFolio.Contains(orderFolio.Trim(), StringComparison.OrdinalIgnoreCase));
        if (!string.IsNullOrWhiteSpace(supplierName))
            query = query.Where(x => x.SupplierName.Contains(supplierName.Trim(), StringComparison.OrdinalIgnoreCase));
        if (!string.IsNullOrWhiteSpace(requesterName))
            query = query.Where(x => x.RequesterName.Contains(requesterName.Trim(), StringComparison.OrdinalIgnoreCase));

        var rows = await query.OrderBy(x => x.SupplierName).ThenBy(x => x.PurchaseOrderFolio).ThenBy(x => x.ProductCode).ToListAsync(ct);

        // Legacy brwMonitoreoOrdenCompra.aspx.cs gvDatos_RowDataBound toggles stripe group when Proveedor changes.
        var results = new List<PurchaseOrderProductMonitorLegacyDto>(rows.Count);
        var currentSupplier = string.Empty;
        var colorGroup = 0;
        foreach (var row in rows)
        {
            if (!string.Equals(row.SupplierName, currentSupplier, StringComparison.OrdinalIgnoreCase))
            {
                colorGroup = colorGroup == 0 ? 1 : 0;
                currentSupplier = row.SupplierName;
            }
            results.Add(MapPurchaseOrderDto(row, colorGroup));
        }

        return Result<List<PurchaseOrderProductMonitorLegacyDto>>.Success(results);
    }

    public async Task<Result<PurchaseOrderProductMonitorLegacyDto>> SavePurchaseOrderMonitorLegacyAsync(
        SavePurchaseOrderMonitorLegacyRequest request,
        CancellationToken ct = default)
    {
        var val = await new SavePurchaseOrderMonitorLegacyRequestValidator().ValidateAsync(request, ct);
        if (!val.IsValid)
            return Result<PurchaseOrderProductMonitorLegacyDto>.Failure(string.Join("; ", val.Errors.Select(e => e.ErrorMessage)), "VALIDATION_ERROR");

        var folio = request.PurchaseOrderFolio.Trim().ToUpperInvariant();
        var code = request.ProductCode.Trim().ToUpperInvariant();
        var total = Math.Round(request.OrderedQuantity * request.UnitCostAmount, 4);
        var actor = string.IsNullOrWhiteSpace(request.User) ? "SYSTEM" : request.User.Trim();

        var entity = await _dbContext.PurchaseOrderProductMonitorRecords
            .FirstOrDefaultAsync(x => !x.IsDeleted && x.CompanyId == request.CompanyId && x.PurchaseOrderFolio == folio && x.ProductCode == code, ct);

        if (entity == null)
        {
            entity = new PurchaseOrderProductMonitorRecord
            {
                CompanyId = request.CompanyId,
                PurchaseOrderFolio = folio,
                ProductCode = code,
                ProductName = request.ProductName.Trim(),
                SupplierName = request.SupplierName.Trim(),
                RequesterName = request.RequesterName.Trim(),
                OrderedQuantity = request.OrderedQuantity,
                ReceivedQuantity = request.ReceivedQuantity,
                UnitCostAmount = request.UnitCostAmount,
                TotalCostAmount = total,
                OrderItemStatus = string.IsNullOrWhiteSpace(request.OrderItemStatus) ? "PENDIENTE" : request.OrderItemStatus.Trim().ToUpperInvariant(),
                CreatedAtUtc = DateTime.UtcNow,
                CreatedBy = actor
            };
            _dbContext.PurchaseOrderProductMonitorRecords.Add(entity);
        }
        else
        {
            entity.ProductName = request.ProductName.Trim();
            entity.SupplierName = request.SupplierName.Trim();
            entity.RequesterName = request.RequesterName.Trim();
            entity.OrderedQuantity = request.OrderedQuantity;
            entity.ReceivedQuantity = request.ReceivedQuantity;
            entity.UnitCostAmount = request.UnitCostAmount;
            entity.TotalCostAmount = total;
            entity.OrderItemStatus = string.IsNullOrWhiteSpace(request.OrderItemStatus) ? entity.OrderItemStatus : request.OrderItemStatus.Trim().ToUpperInvariant();
            entity.UpdatedAtUtc = DateTime.UtcNow;
            entity.UpdatedBy = actor;
        }

        await _dbContext.SaveChangesAsync(ct);
        return Result<PurchaseOrderProductMonitorLegacyDto>.Success(MapPurchaseOrderDto(entity, 1));
    }

    public async Task<Result<PurchaseOrderProductMonitorLegacyDto>> AuthorizePurchaseOrderItemLegacyAsync(
        int companyId,
        int recordId,
        string? user = null,
        CancellationToken ct = default)
    {
        if (companyId <= 0 || recordId <= 0)
            return Result<PurchaseOrderProductMonitorLegacyDto>.Failure("CompanyId y RecordId son obligatorios.", "VALIDATION_ERROR");

        var entity = await _dbContext.PurchaseOrderProductMonitorRecords
            .FirstOrDefaultAsync(x => !x.IsDeleted && x.CompanyId == companyId && x.Id == recordId, ct);
        if (entity == null)
            return Result<PurchaseOrderProductMonitorLegacyDto>.Failure("No se encontró la partida de orden de compra.", "NOT_FOUND");

        var actor = string.IsNullOrWhiteSpace(user) ? "SYSTEM" : user.Trim();
        var now = DateTime.UtcNow;
        entity.IsAuthorized = true;
        entity.OrderItemStatus = "AUTORIZADO";
        entity.AuthorizedBy = actor;
        entity.AuthorizedAtUtc = now;
        entity.UpdatedAtUtc = now;
        entity.UpdatedBy = actor;

        await _dbContext.SaveChangesAsync(ct);
        return Result<PurchaseOrderProductMonitorLegacyDto>.Success(MapPurchaseOrderDto(entity, 1));
    }

    public async Task<Result<bool>> DeletePurchaseOrderItemLegacyAsync(
        int companyId,
        int recordId,
        string? user = null,
        CancellationToken ct = default)
    {
        if (companyId <= 0 || recordId <= 0)
            return Result<bool>.Failure("CompanyId y RecordId son obligatorios.", "VALIDATION_ERROR");

        var entity = await _dbContext.PurchaseOrderProductMonitorRecords
            .FirstOrDefaultAsync(x => !x.IsDeleted && x.CompanyId == companyId && x.Id == recordId, ct);
        if (entity == null)
            return Result<bool>.Failure("No se encontró el artículo de orden de compra.", "NOT_FOUND");
        if (entity.IsAuthorized)
            return Result<bool>.Failure("No se puede eliminar un artículo ya autorizado.", "CANNOT_DELETE_AUTHORIZED_ITEM");

        entity.IsDeleted = true;
        entity.DeletedAtUtc = DateTime.UtcNow;
        entity.DeletedBy = string.IsNullOrWhiteSpace(user) ? "SYSTEM" : user.Trim();
        await _dbContext.SaveChangesAsync(ct);
        return Result<bool>.Success(true);
    }

    private static PurchaseOrderProductMonitorLegacyDto MapPurchaseOrderDto(PurchaseOrderProductMonitorRecord e, int supplierColorGroup) =>
        new(
            e.Id,
            e.CompanyId,
            e.PurchaseOrderFolio,
            e.ProductCode,
            e.ProductName,
            e.SupplierName,
            e.RequesterName,
            e.OrderedQuantity,
            e.ReceivedQuantity,
            Math.Max(0m, e.OrderedQuantity - e.ReceivedQuantity),
            e.UnitCostAmount,
            e.TotalCostAmount,
            e.OrderItemStatus,
            e.IsAuthorized,
            e.AuthorizedBy,
            e.AuthorizedAtUtc,
            supplierColorGroup);
}
