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
    // =========================================================================
    // L699: brwcargadearchivosmetadata.aspx (FileMetadataVaultUploadRecords)
    // =========================================================================

    public async Task<Result<List<FileMetadataVaultItemLegacyDto>>> GetFileMetadataVaultListAsync(
        int companyId,
        string? category = null,
        string? status = null,
        CancellationToken ct = default)
    {
        try
        {
            var query = _dbContext.FileMetadataVaultUploadRecords
                .AsNoTracking()
                .Where(x => !x.IsDeleted && x.CompanyId == companyId);

            if (!string.IsNullOrWhiteSpace(category))
            {
                var term = category.Trim().ToUpperInvariant();
                query = query.Where(x => x.Category.ToUpper() == term);
            }

            if (!string.IsNullOrWhiteSpace(status))
            {
                var term = status.Trim().ToUpperInvariant();
                query = query.Where(x => x.Status.ToUpper() == term);
            }

            var list = await query
                .OrderByDescending(x => x.CreatedAtUtc)
                .Select(x => new FileMetadataVaultItemLegacyDto(
                    x.Id,
                    x.CompanyId,
                    x.FileName,
                    x.OriginalFileName,
                    x.FileExtension,
                    x.ContentType,
                    x.FileSizeBytes,
                    x.ChecksumSha256,
                    x.VaultStoragePath,
                    x.Category,
                    x.Status,
                    x.Notes,
                    x.CreatedAtUtc,
                    x.CreatedBy))
                .ToListAsync(ct);

            return Result<List<FileMetadataVaultItemLegacyDto>>.Success(list);
        }
        catch (Exception ex)
        {
            return Result<List<FileMetadataVaultItemLegacyDto>>.Failure($"Error al consultar metadatos de archivos de bóveda: {ex.Message}", "INTERNAL_ERROR");
        }
    }

    public async Task<Result<FileMetadataVaultItemLegacyDto>> UploadFileMetadataVaultAsync(
        UploadFileMetadataVaultLegacyRequest request,
        CancellationToken ct = default)
    {
        try
        {
            var validator = new UploadFileMetadataVaultLegacyRequestValidator();
            var valResult = await validator.ValidateAsync(request, ct);
            if (!valResult.IsValid)
            {
                return Result<FileMetadataVaultItemLegacyDto>.Failure(valResult.Errors[0].ErrorMessage, "VALIDATION_ERROR");
            }

            var entity = new FileMetadataVaultUploadRecord
            {
                CompanyId = request.CompanyId,
                FileName = request.FileName.Trim(),
                OriginalFileName = request.OriginalFileName.Trim(),
                FileExtension = request.FileExtension.Trim().ToLowerInvariant(),
                ContentType = request.ContentType.Trim(),
                FileSizeBytes = request.FileSizeBytes,
                ChecksumSha256 = request.ChecksumSha256.Trim(),
                VaultStoragePath = request.VaultStoragePath.Trim(),
                Category = request.Category.Trim().ToUpperInvariant(),
                Status = "ACTIVO",
                Notes = request.Notes?.Trim(),
                CreatedAtUtc = DateTime.UtcNow,
                CreatedBy = request.User.Trim()
            };

            _dbContext.FileMetadataVaultUploadRecords.Add(entity);
            await _dbContext.SaveChangesAsync(ct);

            var dto = new FileMetadataVaultItemLegacyDto(
                entity.Id,
                entity.CompanyId,
                entity.FileName,
                entity.OriginalFileName,
                entity.FileExtension,
                entity.ContentType,
                entity.FileSizeBytes,
                entity.ChecksumSha256,
                entity.VaultStoragePath,
                entity.Category,
                entity.Status,
                entity.Notes,
                entity.CreatedAtUtc,
                entity.CreatedBy);

            return Result<FileMetadataVaultItemLegacyDto>.Success(dto);
        }
        catch (Exception ex)
        {
            return Result<FileMetadataVaultItemLegacyDto>.Failure($"Error al registrar metadatos de archivo en bóveda: {ex.Message}", "INTERNAL_ERROR");
        }
    }

    public async Task<Result<bool>> DeleteFileMetadataVaultAsync(
        DeleteFileMetadataVaultLegacyRequest request,
        CancellationToken ct = default)
    {
        try
        {
            var validator = new DeleteFileMetadataVaultLegacyRequestValidator();
            var valResult = await validator.ValidateAsync(request, ct);
            if (!valResult.IsValid)
            {
                return Result<bool>.Failure(valResult.Errors[0].ErrorMessage, "VALIDATION_ERROR");
            }

            var file = await _dbContext.FileMetadataVaultUploadRecords
                .FirstOrDefaultAsync(x => !x.IsDeleted && x.CompanyId == request.CompanyId && x.Id == request.Id, ct);

            if (file == null)
            {
                return Result<bool>.Failure("Archivo no encontrado o ya eliminado.", "NOT_FOUND");
            }

            file.IsDeleted = true;
            file.Status = "ELIMINADO";
            file.DeletedAtUtc = DateTime.UtcNow;
            file.DeletedBy = request.User.Trim();
            file.Notes = $"Eliminado: {request.Justification.Trim()}";

            await _dbContext.SaveChangesAsync(ct);
            return Result<bool>.Success(true);
        }
        catch (Exception ex)
        {
            return Result<bool>.Failure($"Error al eliminar archivo de bóveda: {ex.Message}", "INTERNAL_ERROR");
        }
    }
}
