using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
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
    public async Task<Result<List<WarehouseCriticalStockItemLegacyDto>>> QueryWarehouseCriticalStockLegacyAsync(
        int companyId,
        string warehouseCode,
        string? productCode = null,
        string? productName = null,
        string? productFamily = null,
        decimal? maxStockFilter = null,
        string? statusFilter = null,
        CancellationToken ct = default)
    {
        if (companyId <= 0)
            return Result<List<WarehouseCriticalStockItemLegacyDto>>.Failure("CompanyId es obligatorio.", "VALIDATION_ERROR");

        // Legacy parity (brwCriticosdeAlmacen.aspx.cs L105-113): warehouse selection is mandatory
        if (string.IsNullOrWhiteSpace(warehouseCode))
            return Result<List<WarehouseCriticalStockItemLegacyDto>>.Failure("Seleccione un almacen para filtrar la informacion.", "WAREHOUSE_REQUIRED");

        var code = warehouseCode.Trim().ToUpperInvariant();
        var query = _dbContext.WarehouseCriticalStockItemRecords
            .AsNoTracking()
            .Where(x => !x.IsDeleted && x.CompanyId == companyId && x.WarehouseCode == code);

        if (!string.IsNullOrWhiteSpace(productCode))
            query = query.Where(x => x.ProductCode.Contains(productCode.Trim()));

        if (!string.IsNullOrWhiteSpace(productName))
            query = query.Where(x => x.ProductName.Contains(productName.Trim()));

        if (!string.IsNullOrWhiteSpace(productFamily))
            query = query.Where(x => x.ProductFamily == productFamily.Trim());

        if (maxStockFilter.HasValue)
            query = query.Where(x => x.CurrentStock <= maxStockFilter.Value);

        var rows = await query.OrderBy(x => x.ProductCode).ToListAsync(ct);
        var mapped = rows.Select(MapWarehouseCriticalStockDto).ToList();

        if (!string.IsNullOrWhiteSpace(statusFilter))
        {
            var normalizedFilter = statusFilter.Trim().ToUpperInvariant();
            if (normalizedFilter == "DENTRO")
                mapped = mapped.Where(x => x.StockStatus == "DENTRO").ToList();
            else if (normalizedFilter == "PUNTO")
                mapped = mapped.Where(x => x.StockStatus == "PUNTO_REORDEN").ToList();
        }

        return Result<List<WarehouseCriticalStockItemLegacyDto>>.Success(mapped);
    }

    public async Task<Result<WarehouseCriticalStockItemLegacyDto>> UpsertWarehouseCriticalStockItemLegacyAsync(
        UpsertWarehouseCriticalStockItemLegacyRequest request,
        CancellationToken ct = default)
    {
        var val = await new UpsertWarehouseCriticalStockItemLegacyRequestValidator().ValidateAsync(request, ct);
        if (!val.IsValid)
            return Result<WarehouseCriticalStockItemLegacyDto>.Failure(val.Errors[0].ErrorMessage, "VALIDATION_ERROR");

        var warehouseCode = request.WarehouseCode.Trim().ToUpperInvariant();
        var productCode = request.ProductCode.Trim().ToUpperInvariant();
        var actor = request.User.Trim();
        var nowUtc = DateTime.UtcNow;

        var entity = await _dbContext.WarehouseCriticalStockItemRecords
            .FirstOrDefaultAsync(x => !x.IsDeleted && x.CompanyId == request.CompanyId && x.WarehouseCode == warehouseCode && x.ProductCode == productCode, ct);

        if (entity == null)
        {
            entity = new WarehouseCriticalStockItemRecord
            {
                CompanyId = request.CompanyId,
                WarehouseCode = warehouseCode,
                WarehouseName = request.WarehouseName.Trim(),
                ManagerName = request.ManagerName?.Trim() ?? string.Empty,
                BaseName = request.BaseName?.Trim() ?? string.Empty,
                ProductFamily = request.ProductFamily.Trim(),
                ProductCode = productCode,
                ProductName = request.ProductName.Trim(),
                CurrentStock = request.CurrentStock,
                MinStock = request.MinStock,
                MaxStock = request.MaxStock,
                LocationCode = string.IsNullOrWhiteSpace(request.LocationCode) ? null : request.LocationCode.Trim(),
                ShelfCode = string.IsNullOrWhiteSpace(request.ShelfCode) ? null : request.ShelfCode.Trim(),
                BinCode = string.IsNullOrWhiteSpace(request.BinCode) ? null : request.BinCode.Trim(),
                CreatedAtUtc = nowUtc,
                CreatedBy = actor
            };
            _dbContext.WarehouseCriticalStockItemRecords.Add(entity);
        }
        else
        {
            entity.WarehouseName = request.WarehouseName.Trim();
            entity.ManagerName = request.ManagerName?.Trim() ?? string.Empty;
            entity.BaseName = request.BaseName?.Trim() ?? string.Empty;
            entity.ProductFamily = request.ProductFamily.Trim();
            entity.ProductName = request.ProductName.Trim();
            entity.CurrentStock = request.CurrentStock;
            entity.MinStock = request.MinStock;
            entity.MaxStock = request.MaxStock;
            entity.LocationCode = string.IsNullOrWhiteSpace(request.LocationCode) ? null : request.LocationCode.Trim();
            entity.ShelfCode = string.IsNullOrWhiteSpace(request.ShelfCode) ? null : request.ShelfCode.Trim();
            entity.BinCode = string.IsNullOrWhiteSpace(request.BinCode) ? null : request.BinCode.Trim();
            entity.UpdatedAtUtc = nowUtc;
            entity.UpdatedBy = actor;
        }

        await _dbContext.SaveChangesAsync(ct);
        return Result<WarehouseCriticalStockItemLegacyDto>.Success(MapWarehouseCriticalStockDto(entity));
    }

    public async Task<Result<List<VendorPortalAccountLegacyDto>>> ListVendorPortalAccountsLegacyAsync(
        int companyId,
        string? supplierFilter = null,
        string? usernameFilter = null,
        CancellationToken ct = default)
    {
        if (companyId <= 0)
            return Result<List<VendorPortalAccountLegacyDto>>.Failure("CompanyId es obligatorio.", "VALIDATION_ERROR");

        var query = _dbContext.VendorPortalAccountRecords
            .AsNoTracking()
            .Where(x => !x.IsDeleted && x.CompanyId == companyId);

        if (!string.IsNullOrWhiteSpace(supplierFilter))
            query = query.Where(x => x.SupplierName.Contains(supplierFilter.Trim()));

        if (!string.IsNullOrWhiteSpace(usernameFilter))
            query = query.Where(x => x.PortalUsername.Contains(usernameFilter.Trim()));

        var rows = await query.OrderBy(x => x.SupplierName).ToListAsync(ct);
        return Result<List<VendorPortalAccountLegacyDto>>.Success(rows.Select(MapVendorPortalAccountDto).ToList());
    }

    public async Task<Result<VendorPortalAccountLegacyDto>> UpsertVendorPortalAccountLegacyAsync(
        UpsertVendorPortalAccountLegacyRequest request,
        CancellationToken ct = default)
    {
        var val = await new UpsertVendorPortalAccountLegacyRequestValidator().ValidateAsync(request, ct);
        if (!val.IsValid)
            return Result<VendorPortalAccountLegacyDto>.Failure(val.Errors[0].ErrorMessage, "VALIDATION_ERROR");

        var username = request.PortalUsername.Trim();
        var duplicate = await _dbContext.VendorPortalAccountRecords
            .AsNoTracking()
            .AnyAsync(x => !x.IsDeleted && x.CompanyId == request.CompanyId && x.PortalUsername == username && x.Id != (request.AccountId ?? 0), ct);

        if (duplicate)
            return Result<VendorPortalAccountLegacyDto>.Failure("El usuario del portal ya se encuentra registrado.", "DUPLICATE_PORTAL_USER");

        var hashBytes = SHA256.HashData(Encoding.UTF8.GetBytes(request.Password));
        var passwordHash = Convert.ToHexString(hashBytes);
        var actor = request.User.Trim();
        var nowUtc = DateTime.UtcNow;

        VendorPortalAccountRecord? entity = null;
        if (request.AccountId is > 0)
        {
            entity = await _dbContext.VendorPortalAccountRecords
                .FirstOrDefaultAsync(x => !x.IsDeleted && x.CompanyId == request.CompanyId && x.Id == request.AccountId.Value, ct);
        }

        if (entity == null)
        {
            entity = new VendorPortalAccountRecord
            {
                CompanyId = request.CompanyId,
                SupplierId = request.SupplierId,
                SupplierName = request.SupplierName.Trim(),
                PortalUsername = username,
                PasswordHash = passwordHash,
                IsActive = request.IsActive,
                CreatedAtUtc = nowUtc,
                CreatedBy = actor
            };
            _dbContext.VendorPortalAccountRecords.Add(entity);
        }
        else
        {
            entity.SupplierId = request.SupplierId;
            entity.SupplierName = request.SupplierName.Trim();
            entity.PortalUsername = username;
            entity.PasswordHash = passwordHash;
            entity.IsActive = request.IsActive;
            entity.UpdatedAtUtc = nowUtc;
            entity.UpdatedBy = actor;
        }

        await _dbContext.SaveChangesAsync(ct);
        return Result<VendorPortalAccountLegacyDto>.Success(MapVendorPortalAccountDto(entity));
    }

    public async Task<Result<bool>> DeleteVendorPortalAccountLegacyAsync(
        int companyId,
        int accountId,
        string user,
        CancellationToken ct = default)
    {
        var entity = await _dbContext.VendorPortalAccountRecords
            .FirstOrDefaultAsync(x => !x.IsDeleted && x.CompanyId == companyId && x.Id == accountId, ct);

        if (entity == null)
            return Result<bool>.Failure("Cuenta de portal no encontrada.", "NOT_FOUND");

        var actor = string.IsNullOrWhiteSpace(user) ? "SYSTEM" : user.Trim();
        var nowUtc = DateTime.UtcNow;
        entity.IsActive = false;
        entity.IsDeleted = true;
        entity.DeletedAtUtc = nowUtc;
        entity.DeletedBy = actor;
        entity.UpdatedAtUtc = nowUtc;
        entity.UpdatedBy = actor;

        await _dbContext.SaveChangesAsync(ct);
        return Result<bool>.Success(true);
    }

    private static WarehouseCriticalStockItemLegacyDto MapWarehouseCriticalStockDto(WarehouseCriticalStockItemRecord x)
    {
        string status;
        string colorHex;
        if (x.CurrentStock <= x.MinStock)
        {
            status = "PUNTO_REORDEN";
            colorHex = "#DC2626";
        }
        else if (x.CurrentStock <= x.MaxStock)
        {
            status = "DENTRO";
            colorHex = "#16A34A";
        }
        else
        {
            status = "SOBRE_MAXIMO";
            colorHex = "#D97706";
        }

        return new WarehouseCriticalStockItemLegacyDto(
            x.Id, x.CompanyId, x.WarehouseCode, x.WarehouseName, x.ManagerName, x.BaseName,
            x.ProductFamily, x.ProductCode, x.ProductName, x.CurrentStock, x.MinStock, x.MaxStock,
            status, colorHex, x.LocationCode, x.ShelfCode, x.BinCode);
    }

    private static VendorPortalAccountLegacyDto MapVendorPortalAccountDto(VendorPortalAccountRecord x) =>
        new(x.Id, x.CompanyId, x.SupplierId, x.SupplierName, x.PortalUsername, !string.IsNullOrEmpty(x.PasswordHash), x.IsActive);
}
