using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Vortex.Application.Features.FinalMonolithCompletion.Dtos;
using Vortex.Common;
using Vortex.Common.Results;
using Vortex.Domain.Entities;
using Vortex.Domain.Policies;

namespace Vortex.Infrastructure.Services;

public partial class FinalMonolithCompletionService
{
    public async Task<IReadOnlyList<DigitalEvidenceAttachmentDto>> GetEvidenceAttachmentsAsync(string moduleName, string recordFolio, CancellationToken ct = default)
    {
        return await _db.DigitalEvidenceAttachments
            .AsNoTracking()
            .Where(x => x.ModuleName == moduleName && x.AssociatedRecordFolio == recordFolio)
            .OrderByDescending(x => x.CreatedAtUtc)
            .Select(x => new DigitalEvidenceAttachmentDto(
                x.Id,
                x.CompanyId,
                x.ModuleName,
                x.AssociatedRecordFolio,
                x.FileName,
                x.FileExtension,
                x.FileSizeBytes,
                x.MimeType,
                x.StorageRelativePath,
                x.Sha256Hash,
                x.DocumentCategory,
                x.UploadedByUserId,
                x.Status,
                x.CreatedAtUtc
            ))
            .ToListAsync(ct);
    }

    public async Task<Result<DigitalEvidenceAttachmentDto>> UploadEvidenceAsync(UploadEvidenceAttachmentRequest request, CancellationToken ct = default)
    {
        var companyId = _tenantContext.CurrentCompanyId;
        var policy = _policyProvider.GetPolicy<IFinalMonolithCompletionPolicy>(companyId);

        if (request.FileSizeBytes > policy.MaxDigitalEvidenceFileSizeBytes)
        {
            return Result<DigitalEvidenceAttachmentDto>.Failure(
                $"El tamaño del archivo ({request.FileSizeBytes / (1024 * 1024)} MB) excede el límite permitido por la política corporativa ({policy.MaxDigitalEvidenceFileSizeBytes / (1024 * 1024)} MB).");
        }

        var evidence = new DigitalEvidenceAttachment
        {
            CompanyId = companyId,
            ModuleName = request.ModuleName,
            AssociatedRecordFolio = request.AssociatedRecordFolio,
            FileName = request.FileName,
            FileExtension = request.FileExtension,
            FileSizeBytes = request.FileSizeBytes,
            MimeType = request.MimeType,
            StorageRelativePath = request.StorageRelativePath,
            Sha256Hash = request.Sha256Hash,
            DocumentCategory = request.DocumentCategory,
            UploadedByUserId = _tenantContext.CurrentUser,
            Status = "VIGENTE"
        };

        _db.DigitalEvidenceAttachments.Add(evidence);
        await _db.SaveChangesAsync(ct);

        return Result<DigitalEvidenceAttachmentDto>.Success(new DigitalEvidenceAttachmentDto(
            evidence.Id,
            evidence.CompanyId,
            evidence.ModuleName,
            evidence.AssociatedRecordFolio,
            evidence.FileName,
            evidence.FileExtension,
            evidence.FileSizeBytes,
            evidence.MimeType,
            evidence.StorageRelativePath,
            evidence.Sha256Hash,
            evidence.DocumentCategory,
            evidence.UploadedByUserId,
            evidence.Status,
            evidence.CreatedAtUtc
        ));
    }

    public async Task<IReadOnlyList<UnitOfMeasurementSatDto>> GetSatUnitsOfMeasurementAsync(CancellationToken ct = default)
    {
        return await _db.UnitOfMeasurementSats
            .AsNoTracking()
            .OrderBy(x => x.SatCode)
            .Select(x => new UnitOfMeasurementSatDto(
                x.Id,
                x.CompanyId,
                x.SatCode,
                x.UnitName,
                x.Description,
                x.Symbol,
                x.IsActiveForCartaPorte
            ))
            .ToListAsync(ct);
    }

    public async Task<IReadOnlyList<HazmatPackagingSatCatalogDto>> GetHazmatPackagingCatalogAsync(CancellationToken ct = default)
    {
        return await _db.HazmatPackagingSatCatalogs
            .AsNoTracking()
            .OrderBy(x => x.SatHazmatCode)
            .Select(x => new HazmatPackagingSatCatalogDto(
                x.Id,
                x.CompanyId,
                x.SatHazmatCode,
                x.HazmatName,
                x.HazardClassNumber,
                x.PackagingGroupCode,
                x.PackagingTypeCode,
                x.RequiresSpecialAuthorizationSct,
                x.Status
            ))
            .ToListAsync(ct);
    }
}
