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
    public async Task<Result<WarehousePurchaseEntryQuerySummaryLegacyDto>> QueryWarehousePurchaseEntriesLegacyAsync(
        int companyId,
        string? purchaseOrderFolio = null,
        string? supplierName = null,
        string? productCode = null,
        string? destinationUnit = null,
        string? partDescription = null,
        int? warehouseId = null,
        bool onlyPending = false,
        string? invoiceFolio = null,
        CancellationToken ct = default)
    {
        if (companyId <= 0)
            return Result<WarehousePurchaseEntryQuerySummaryLegacyDto>.Failure("CompanyId es obligatorio.", "VALIDATION_ERROR");

        var query = _dbContext.WarehousePurchaseEntryMonitorRecords
            .AsNoTracking()
            .Where(x => !x.IsDeleted && x.CompanyId == companyId);

        if (!string.IsNullOrWhiteSpace(purchaseOrderFolio))
            query = query.Where(x => x.PurchaseOrderFolio.Contains(purchaseOrderFolio.Trim()));
        if (!string.IsNullOrWhiteSpace(supplierName))
            query = query.Where(x => x.SupplierName.Contains(supplierName.Trim()));
        if (!string.IsNullOrWhiteSpace(productCode))
            query = query.Where(x => x.ProductCode.Contains(productCode.Trim()));
        if (!string.IsNullOrWhiteSpace(destinationUnit))
            query = query.Where(x => x.DestinationUnit != null && x.DestinationUnit.Contains(destinationUnit.Trim()));
        if (!string.IsNullOrWhiteSpace(partDescription))
            query = query.Where(x => x.PartDescription.Contains(partDescription.Trim()));
        if (warehouseId.HasValue && warehouseId.Value > 0)
            query = query.Where(x => x.WarehouseId == warehouseId.Value);
        if (onlyPending)
            query = query.Where(x => x.PendingDiffQty > 0m);
        if (!string.IsNullOrWhiteSpace(invoiceFolio))
            query = query.Where(x => x.InvoiceFolio != null && x.InvoiceFolio.Contains(invoiceFolio.Trim()));

        var rows = await query.OrderBy(x => x.PurchaseOrderFolio).ThenBy(x => x.ProductCode).ToListAsync(ct);
        int uniqueOrders = rows.Select(r => r.PurchaseOrderFolio).Distinct(StringComparer.OrdinalIgnoreCase).Count();

        return Result<WarehousePurchaseEntryQuerySummaryLegacyDto>.Success(
            new WarehousePurchaseEntryQuerySummaryLegacyDto(uniqueOrders, rows.Select(MapWarehouseEntryDto).ToList()));
    }

    public async Task<Result<WarehousePurchaseEntryMonitorLegacyDto>> UpsertWarehousePurchaseEntryLegacyAsync(
        UpsertWarehousePurchaseEntryLegacyRequest request,
        CancellationToken ct = default)
    {
        var val = await new UpsertWarehousePurchaseEntryLegacyRequestValidator().ValidateAsync(request, ct);
        if (!val.IsValid)
            return Result<WarehousePurchaseEntryMonitorLegacyDto>.Failure(val.Errors[0].ErrorMessage, "VALIDATION_ERROR");

        var nowUtc = DateTime.UtcNow;
        var poFolio = request.PurchaseOrderFolio.Trim().ToUpperInvariant();
        var prodCode = request.ProductCode.Trim().ToUpperInvariant();

        var entity = await _dbContext.WarehousePurchaseEntryMonitorRecords
            .FirstOrDefaultAsync(x => !x.IsDeleted && x.CompanyId == request.CompanyId
                && x.PurchaseOrderFolio == poFolio && x.ProductCode == prodCode, ct);

        if (entity == null)
        {
            entity = new WarehousePurchaseEntryMonitorRecord
            {
                CompanyId = request.CompanyId,
                PurchaseOrderFolio = poFolio,
                ProductCode = prodCode,
                CreatedBy = request.User.Trim(),
                CreatedAtUtc = nowUtc
            };
            _dbContext.WarehousePurchaseEntryMonitorRecords.Add(entity);
        }

        entity.SupplierName = request.SupplierName.Trim();
        entity.PartDescription = request.PartDescription.Trim();
        entity.DestinationUnit = request.DestinationUnit?.Trim();
        entity.WarehouseId = request.WarehouseId;
        entity.WarehouseName = request.WarehouseName.Trim();
        entity.InvoiceFolio = request.InvoiceFolio?.Trim();
        entity.EntryDateUtc = request.EntryDateUtc;
        entity.OrderedQty = request.OrderedQty;
        entity.ReceivedQty = request.ReceivedQty;
        entity.PendingDiffQty = Math.Max(0m, request.OrderedQty - request.ReceivedQty);
        entity.EntryStatus = request.EntryStatus.Trim().ToUpperInvariant();
        entity.CxPPolicyApplied = request.CxPPolicyApplied;
        entity.UpdatedBy = request.User.Trim();
        entity.UpdatedAtUtc = nowUtc;

        await _dbContext.SaveChangesAsync(ct);
        return Result<WarehousePurchaseEntryMonitorLegacyDto>.Success(MapWarehouseEntryDto(entity));
    }

    public async Task<Result<WarehousePurchaseEntryMonitorLegacyDto>> ReturnWarehouseEntryToPendingLegacyAsync(
        int companyId,
        int entryId,
        string user,
        CancellationToken ct = default)
    {
        if (companyId <= 0 || entryId <= 0 || string.IsNullOrWhiteSpace(user))
            return Result<WarehousePurchaseEntryMonitorLegacyDto>.Failure("CompanyId, EntryId y User son obligatorios.", "VALIDATION_ERROR");

        var entity = await _dbContext.WarehousePurchaseEntryMonitorRecords
            .FirstOrDefaultAsync(x => !x.IsDeleted && x.CompanyId == companyId && x.Id == entryId, ct);

        if (entity == null)
            return Result<WarehousePurchaseEntryMonitorLegacyDto>.Failure("Entrada de almacén no encontrada.", "NOT_FOUND");

        if (entity.CxPPolicyApplied)
            return Result<WarehousePurchaseEntryMonitorLegacyDto>.Failure(
                "La Póliza de CxP Relacionada a la entrada se encuentra aplicada, favor de abrir la póliza.",
                "CXP_POLICY_APPLIED");

        entity.ReceivedQty = 0m;
        entity.PendingDiffQty = entity.OrderedQty;
        entity.EntryStatus = "AUTORIZADA";
        entity.EntryDateUtc = null;
        entity.UpdatedBy = user.Trim();
        entity.UpdatedAtUtc = DateTime.UtcNow;

        await _dbContext.SaveChangesAsync(ct);
        return Result<WarehousePurchaseEntryMonitorLegacyDto>.Success(MapWarehouseEntryDto(entity));
    }

    private static WarehousePurchaseEntryMonitorLegacyDto MapWarehouseEntryDto(WarehousePurchaseEntryMonitorRecord x)
    {
        return new WarehousePurchaseEntryMonitorLegacyDto(
            x.Id, x.CompanyId, x.PurchaseOrderFolio, x.SupplierName, x.ProductCode,
            x.PartDescription, x.DestinationUnit, x.WarehouseId, x.WarehouseName,
            x.InvoiceFolio, x.EntryDateUtc, x.OrderedQty, x.ReceivedQty,
            x.PendingDiffQty, x.EntryStatus, x.CxPPolicyApplied);
    }
}
