using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Vortex.Application.Features.ItAssets.DTOs;
using Vortex.Common.Results;
using Vortex.Domain.Entities;
using Vortex.Domain.Policies;

namespace Vortex.Infrastructure.Services;

public partial class ItAssetsService
{
    public async Task<Result<IReadOnlyList<VehicleTechAccessoryDto>>> GetVehicleTechAccessoriesAsync(int companyId, int? unitId = null, CancellationToken ct = default)
    {
        await EnsureSeedDataAsync(companyId, ct);

        var query = _dbContext.VehicleTechAccessories.Where(v => v.CompanyId == companyId && !v.IsDeleted);

        if (unitId.HasValue && unitId.Value > 0)
            query = query.Where(v => v.UnitId == unitId.Value);

        var list = await query.OrderByDescending(v => v.InstallationDate).ToListAsync(ct);

        var dtos = list.Select(v => new VehicleTechAccessoryDto(
            v.Id,
            v.CompanyId,
            v.UnitId,
            v.UnitCode,
            v.AccessoryType,
            v.SerialNumber,
            v.ImeiOrMacAddress,
            v.InstallationDate,
            v.Status,
            v.CreatedAtUtc
        )).ToList();

        return Result<IReadOnlyList<VehicleTechAccessoryDto>>.Success(dtos);
    }

    public async Task<Result<VehicleTechAccessoryDto>> InstallVehicleTechAccessoryAsync(InstallVehicleTechAccessoryRequest request, int companyId, CancellationToken ct = default)
    {
        if (request == null)
            return Result<VehicleTechAccessoryDto>.Failure("La solicitud de instalación vehicular es nula.");

        var acc = new VehicleTechAccessory
        {
            CompanyId = companyId,
            UnitId = request.UnitId,
            UnitCode = request.UnitCode.Trim().ToUpperInvariant(),
            AccessoryType = request.AccessoryType.Trim().ToUpperInvariant(),
            SerialNumber = request.SerialNumber.Trim().ToUpperInvariant(),
            ImeiOrMacAddress = request.ImeiOrMacAddress?.Trim().ToUpperInvariant() ?? string.Empty,
            InstallationDate = DateTime.UtcNow,
            Status = "OPERATIVO",
            CreatedAtUtc = DateTime.UtcNow,
            CreatedBy = "FLEET_TECH"
        };

        _dbContext.VehicleTechAccessories.Add(acc);
        await _dbContext.SaveChangesAsync(ct);

        var dto = new VehicleTechAccessoryDto(
            acc.Id,
            acc.CompanyId,
            acc.UnitId,
            acc.UnitCode,
            acc.AccessoryType,
            acc.SerialNumber,
            acc.ImeiOrMacAddress,
            acc.InstallationDate,
            acc.Status,
            acc.CreatedAtUtc
        );

        return Result<VehicleTechAccessoryDto>.Success(dto);
    }

    public async Task<Result<IReadOnlyList<AssetInvoiceRecordDto>>> GetAssetInvoicesAsync(int companyId, CancellationToken ct = default)
    {
        await EnsureSeedDataAsync(companyId, ct);

        var list = await _dbContext.AssetInvoiceRecords
            .Where(a => a.CompanyId == companyId && !a.IsDeleted)
            .OrderByDescending(a => a.AcquisitionDate)
            .ToListAsync(ct);

        var dtos = list.Select(a => new AssetInvoiceRecordDto(
            a.Id,
            a.CompanyId,
            a.InvoiceFolio,
            a.SatCfdiUuid,
            a.VendorRfc,
            a.VendorName,
            a.TotalAmountMxn,
            a.DepreciationYears,
            a.AcquisitionDate,
            a.Status,
            a.CreatedAtUtc
        )).ToList();

        return Result<IReadOnlyList<AssetInvoiceRecordDto>>.Success(dtos);
    }

    public async Task<Result<AssetInvoiceRecordDto>> CreateAssetInvoiceAsync(CreateAssetInvoiceRecordRequest request, int companyId, CancellationToken ct = default)
    {
        if (request == null)
            return Result<AssetInvoiceRecordDto>.Failure("La solicitud de factura de activo es nula.");

        var policy = _tenantPolicyProvider.GetPolicy<IItAssetsPolicy>(companyId);
        var depYears = request.DepreciationYears > 0 ? request.DepreciationYears : policy.GetStandardDepreciationPeriodYears(companyId);

        var inv = new AssetInvoiceRecord
        {
            CompanyId = companyId,
            InvoiceFolio = request.InvoiceFolio.Trim().ToUpperInvariant(),
            SatCfdiUuid = request.SatCfdiUuid?.Trim().ToUpperInvariant() ?? Guid.NewGuid().ToString().ToUpperInvariant(),
            VendorRfc = request.VendorRfc.Trim().ToUpperInvariant(),
            VendorName = request.VendorName.Trim(),
            TotalAmountMxn = request.TotalAmountMxn,
            DepreciationYears = depYears,
            AcquisitionDate = request.AcquisitionDate,
            Status = "VIGENTE",
            CreatedAtUtc = DateTime.UtcNow,
            CreatedBy = "FIN_ADMIN"
        };

        _dbContext.AssetInvoiceRecords.Add(inv);
        await _dbContext.SaveChangesAsync(ct);

        var dto = new AssetInvoiceRecordDto(
            inv.Id,
            inv.CompanyId,
            inv.InvoiceFolio,
            inv.SatCfdiUuid,
            inv.VendorRfc,
            inv.VendorName,
            inv.TotalAmountMxn,
            inv.DepreciationYears,
            inv.AcquisitionDate,
            inv.Status,
            inv.CreatedAtUtc
        );

        return Result<AssetInvoiceRecordDto>.Success(dto);
    }

    public async Task<Result<IReadOnlyList<DigitalFileVaultItemDto>>> GetVaultFilesAsync(int companyId, string? purpose = null, CancellationToken ct = default)
    {
        await EnsureSeedDataAsync(companyId, ct);

        var query = _dbContext.DigitalFileVaultItems.Where(f => f.CompanyId == companyId && !f.IsDeleted);

        if (!string.IsNullOrWhiteSpace(purpose))
            query = query.Where(f => f.DocumentPurpose == purpose);

        var list = await query.OrderByDescending(f => f.CreatedAtUtc).ToListAsync(ct);

        var dtos = list.Select(f => new DigitalFileVaultItemDto(
            f.Id,
            f.CompanyId,
            f.OriginalFileName,
            f.FileExtension,
            f.MimeType,
            f.FileSizeBytes,
            f.Sha256Checksum,
            f.DocumentPurpose,
            f.StoragePathOrKey,
            f.UploadedBy,
            f.Status,
            f.CreatedAtUtc
        )).ToList();

        return Result<IReadOnlyList<DigitalFileVaultItemDto>>.Success(dtos);
    }

    public async Task<Result<DigitalFileVaultItemDto>> CreateVaultFileAsync(RegisterVaultFileRequest request, int companyId, CancellationToken ct = default)
    {
        if (request == null)
            return Result<DigitalFileVaultItemDto>.Failure("La solicitud de archivo digital es nula.");

        var policy = _tenantPolicyProvider.GetPolicy<IItAssetsPolicy>(companyId);
        if (policy.RequireSha256VerificationForVaultFiles(companyId) && string.IsNullOrWhiteSpace(request.Sha256Checksum))
            return Result<DigitalFileVaultItemDto>.Failure("La política corporativa exige la verificación del hash Integridad para archivos de bóveda.");

        var file = new DigitalFileVaultItem
        {
            CompanyId = companyId,
            OriginalFileName = request.OriginalFileName.Trim(),
            FileExtension = request.FileExtension.Trim().ToLowerInvariant(),
            MimeType = request.MimeType.Trim(),
            FileSizeBytes = request.FileSizeBytes,
            Sha256Checksum = request.Sha256Checksum.Trim().ToLowerInvariant(),
            DocumentPurpose = request.DocumentPurpose.Trim().ToUpperInvariant(),
            StoragePathOrKey = request.StoragePathOrKey.Trim(),
            UploadedBy = "USER_VAULT",
            Status = "ACTIVO",
            CreatedAtUtc = DateTime.UtcNow,
            CreatedBy = "VAULT_SYSTEM"
        };

        _dbContext.DigitalFileVaultItems.Add(file);
        await _dbContext.SaveChangesAsync(ct);

        var dto = new DigitalFileVaultItemDto(
            file.Id,
            file.CompanyId,
            file.OriginalFileName,
            file.FileExtension,
            file.MimeType,
            file.FileSizeBytes,
            file.Sha256Checksum,
            file.DocumentPurpose,
            file.StoragePathOrKey,
            file.UploadedBy,
            file.Status,
            file.CreatedAtUtc
        );

        return Result<DigitalFileVaultItemDto>.Success(dto);
    }

    public async Task<Result<SystemSecurityTokenDto>> GenerateSecurityTokenAsync(GenerateSecurityTokenRequest request, int companyId, CancellationToken ct = default)
    {
        if (request == null)
            return Result<SystemSecurityTokenDto>.Failure("La solicitud de generación de token es nula.");

        var policy = _tenantPolicyProvider.GetPolicy<IItAssetsPolicy>(companyId);
        var minutes = request.ExpirationMinutesOverride.HasValue && request.ExpirationMinutesOverride.Value > 0
            ? request.ExpirationMinutesOverride.Value
            : policy.GetSecurityTokenExpirationMinutes(companyId);

        var now = DateTime.UtcNow;
        var expires = now.AddMinutes(minutes);
        var rawKey = $"VTX-SEC-{companyId}-{request.WorkerId}-{Guid.NewGuid().ToString("N")[..8].ToUpperInvariant()}";

        var signature = Vortex.Common.Security.AuditDigestHelper.ComputeHexUpper($"{rawKey}:{request.Purpose}:{expires.Ticks}");

        var token = new SystemSecurityToken
        {
            CompanyId = companyId,
            TokenKey = rawKey,
            WorkerId = request.WorkerId,
            Purpose = request.Purpose.Trim().ToUpperInvariant(),
            IssuedAtUtc = now,
            ExpiresAtUtc = expires,
            IsRevoked = false,
            HmacSignature = signature,
            CreatedAtUtc = now,
            CreatedBy = "SEC_AUTH_ENGINE"
        };

        _dbContext.SystemSecurityTokens.Add(token);
        await _dbContext.SaveChangesAsync(ct);

        var dto = new SystemSecurityTokenDto(
            token.Id,
            token.CompanyId,
            token.TokenKey,
            token.WorkerId,
            token.Purpose,
            token.IssuedAtUtc,
            token.ExpiresAtUtc,
            token.IsRevoked,
            token.ExpiresAtUtc < DateTime.UtcNow,
            token.HmacSignature,
            token.CreatedAtUtc
        );

        return Result<SystemSecurityTokenDto>.Success(dto);
    }

    public async Task<Result<bool>> ValidateSecurityTokenAsync(ValidateSecurityTokenRequest request, int companyId, CancellationToken ct = default)
    {
        if (request == null || string.IsNullOrWhiteSpace(request.TokenKey))
            return Result<bool>.Failure("El token proporcionado es inválido.");

        var token = await _dbContext.SystemSecurityTokens.FirstOrDefaultAsync(t =>
            t.CompanyId == companyId && t.TokenKey == request.TokenKey && !t.IsDeleted, ct);

        if (token == null)
            return Result<bool>.Failure("El token de seguridad no existe.", "TOKEN_NOT_FOUND");

        if (token.IsRevoked)
            return Result<bool>.Failure("El token de seguridad ha sido revocado.", "TOKEN_REVOKED");

        if (token.ExpiresAtUtc < DateTime.UtcNow)
            return Result<bool>.Failure("El token de seguridad ha expirado.", "TOKEN_EXPIRED");

        if (!string.IsNullOrWhiteSpace(request.Purpose) && !token.Purpose.Equals(request.Purpose.Trim(), StringComparison.OrdinalIgnoreCase))
            return Result<bool>.Failure("El propósito del token no coincide con la operación solicitada.", "TOKEN_PURPOSE_MISMATCH");

        return Result<bool>.Success(true);
    }
}
