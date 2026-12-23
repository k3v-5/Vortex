using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Vortex.Application.Features.CorporateSecurityAndUserCredentials.DTOs;
using Vortex.Common.Results;
using Vortex.Domain.Entities;

namespace Vortex.Infrastructure.Services;

public partial class CorporateSecurityAndUserCredentialsService
{
    private static readonly HashSet<string> AllowedLogoContentTypes = new(StringComparer.OrdinalIgnoreCase)
    {
        "image/jpg",
        "image/jpeg",
        "image/png"
    };

    public async Task<Result<CompanyLogosLegacyResponseDto>> GetCompanyLogosLegacyAsync(
        int companyId,
        string requestUser,
        CancellationToken ct = default)
    {
        if (companyId <= 0)
            return Result<CompanyLogosLegacyResponseDto>.Failure("Debe especificar una empresa válida.");

        var logos = await _dbContext.CorporateFileRepositoryItems
            .AsNoTracking()
            .Where(f => f.CompanyId == companyId && f.IsCompanyLogo && f.Status == "ACTIVO" && !f.IsDeleted)
            .OrderBy(f => f.LogoSlotIndex)
            .ThenByDescending(f => f.CreatedAtUtc)
            .Select(f => MapToCompanyLogoDto(f))
            .ToListAsync(ct);

        bool canManage = string.Equals(requestUser?.Trim(), "ADMIN", StringComparison.Ordinal);
        return Result<CompanyLogosLegacyResponseDto>.Success(new CompanyLogosLegacyResponseDto(companyId, canManage, logos));
    }

    public async Task<Result<UploadCompanyLogoLegacyResultDto>> UploadCompanyLogoLegacyAsync(
        UploadCompanyLogoLegacyRequest request,
        CancellationToken ct = default)
    {
        if (request.CompanyId <= 0)
            return Result<UploadCompanyLogoLegacyResultDto>.Failure("Debe especificar una empresa válida.");

        if (!string.Equals(request.User?.Trim(), "ADMIN", StringComparison.Ordinal))
            return Result<UploadCompanyLogoLegacyResultDto>.Failure("Solo el usuario ADMIN está autorizado para configurar o eliminar el logotipo.");

        if (request.SlotIndex is < 1 or > 2)
            return Result<UploadCompanyLogoLegacyResultDto>.Failure("El identificador de espacio de logotipo debe ser 1 o 2.");

        if (request.ImageBytes == null || request.ImageBytes.Length <= 2)
            return Result<UploadCompanyLogoLegacyResultDto>.Failure("¡Error no se agrego ningún archivo adjunto, intenta más tarde o llame a Soporte por favor!");

        var mime = (request.ContentType ?? string.Empty).Trim().ToLowerInvariant();
        if (!AllowedLogoContentTypes.Contains(mime))
            return Result<UploadCompanyLogoLegacyResultDto>.Failure("Solo se permiten imágenes en formato JPG, JPEG o PNG.");

        var fileName = string.IsNullOrWhiteSpace(request.FileName) ? $"logo_{request.CompanyId}_{request.SlotIndex}.png" : request.FileName.Trim();
        var (thumbW, thumbH) = CalculateProportionalThumbnailSize(request.OriginalWidthPx, request.OriginalHeightPx, 80, 80);
        var sha256 = Convert.ToHexString(SHA256.HashData(request.ImageBytes)).ToLowerInvariant();

        var existingSlotLogos = await _dbContext.CorporateFileRepositoryItems
            .Where(f => f.CompanyId == request.CompanyId &&
                        f.IsCompanyLogo &&
                        f.LogoSlotIndex == request.SlotIndex &&
                        f.Status == "ACTIVO" &&
                        !f.IsDeleted)
            .ToListAsync(ct);

        foreach (var prior in existingSlotLogos)
        {
            prior.Status = "INACTIVO";
            prior.IsDeleted = true;
            prior.DeletedAtUtc = DateTime.UtcNow;
            prior.DeletedBy = request.User!.Trim();
            prior.UpdatedAtUtc = DateTime.UtcNow;
            prior.UpdatedBy = request.User!.Trim();
        }

        var item = new CorporateFileRepositoryItem
        {
            CompanyId = request.CompanyId,
            FileCode = $"LOGO-{request.CompanyId}-{request.SlotIndex}-{DateTime.UtcNow:yyyyMMddHHmmss}",
            FileName = fileName,
            OriginalFileName = fileName,
            ContentType = mime,
            FileSizeBytes = request.ImageBytes.LongLength,
            StoragePathUri = $"logos/{request.CompanyId}/{request.SlotIndex}/{fileName}",
            Sha256Checksum = sha256,
            DestinationEntity = "Empresas",
            DestinationEntityId = request.CompanyId,
            Category = "LOGO",
            IsCompanyLogo = true,
            LogoSlotIndex = request.SlotIndex,
            ThumbnailWidthPx = thumbW,
            ThumbnailHeightPx = thumbH,
            ThumbnailBase64 = Convert.ToBase64String(request.ImageBytes),
            Status = "ACTIVO",
            CreatedAtUtc = DateTime.UtcNow,
            CreatedBy = request.User!.Trim()
        };

        _dbContext.CorporateFileRepositoryItems.Add(item);
        await _dbContext.SaveChangesAsync(ct);

        return Result<UploadCompanyLogoLegacyResultDto>.Success(
            new UploadCompanyLogoLegacyResultDto(MapToCompanyLogoDto(item), "Se ha agregado Correctamente el archivo adjunto"));
    }

    public async Task<Result<string>> DeleteCompanyLogoLegacyAsync(
        int companyId,
        int id,
        string requestUser,
        CancellationToken ct = default)
    {
        if (companyId <= 0)
            return Result<string>.Failure("Debe especificar una empresa válida.");

        if (!string.Equals(requestUser?.Trim(), "ADMIN", StringComparison.Ordinal))
            return Result<string>.Failure("Solo el usuario ADMIN está autorizado para configurar o eliminar el logotipo.");

        var item = await _dbContext.CorporateFileRepositoryItems
            .FirstOrDefaultAsync(f => f.Id == id && f.CompanyId == companyId && f.IsCompanyLogo && !f.IsDeleted, ct);

        if (item == null)
            return Result<string>.Failure("El registro no fue Eliminado! intente mas tarde o llame a soporte por favor.");

        item.Status = "INACTIVO";
        item.IsDeleted = true;
        item.DeletedAtUtc = DateTime.UtcNow;
        item.DeletedBy = requestUser!.Trim();
        item.UpdatedAtUtc = DateTime.UtcNow;
        item.UpdatedBy = requestUser!.Trim();

        await _dbContext.SaveChangesAsync(ct);
        return Result<string>.Success("¡Logotipo Empresa Eliminado!.");
    }

    private static (int Width, int Height) CalculateProportionalThumbnailSize(int originalWidth, int originalHeight, int maxWidth, int maxHeight)
    {
        if (originalWidth <= 0 || originalHeight <= 0)
            return (maxWidth, maxHeight);

        decimal ratio = (decimal)originalWidth / originalHeight;
        int targetW = maxWidth;
        int targetH = maxHeight;

        if (originalWidth > originalHeight)
            targetH = Math.Max(1, (int)(targetW / ratio));
        else if (originalHeight > originalWidth)
            targetW = Math.Max(1, (int)(targetH * ratio));

        return (targetW, targetH);
    }

    private static CompanyLogoLegacyItemDto MapToCompanyLogoDto(CorporateFileRepositoryItem f) => new(
        f.Id,
        f.CompanyId,
        f.LogoSlotIndex,
        f.FileName,
        f.ContentType,
        f.FileSizeBytes,
        f.StoragePathUri,
        f.Sha256Checksum,
        f.ThumbnailWidthPx,
        f.ThumbnailHeightPx,
        f.ThumbnailBase64,
        f.CreatedAtUtc,
        f.CreatedBy
    );
}
