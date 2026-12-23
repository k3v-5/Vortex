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

public partial class IsoQualityDocumentService
{
    public async Task<Result<IsoQualityDocumentDto>> SaveIsoDocumentLegacyAsync(SaveIsoDocumentLegacyRequest request, CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrWhiteSpace(request.DocumentCode))
        {
            return Result<IsoQualityDocumentDto>.Failure("El código del documento es requerido.");
        }

        if (string.IsNullOrWhiteSpace(request.Title))
        {
            return Result<IsoQualityDocumentDto>.Failure("El título del documento es requerido.");
        }

        IsoQualityDocument? doc;
        if (request.Id.HasValue && request.Id.Value > 0)
        {
            doc = await _db.IsoQualityDocuments
                .FirstOrDefaultAsync(d => d.Id == request.Id.Value && d.CompanyId == request.CompanyId, cancellationToken);

            if (doc == null)
            {
                return Result<IsoQualityDocumentDto>.Failure($"Documento ISO con ID {request.Id.Value} no encontrado.");
            }

            doc.DocumentCode = request.DocumentCode.Trim().ToUpperInvariant();
            doc.Title = request.Title.Trim();
            doc.HierarchyLevel = request.HierarchyLevel.Trim();
            doc.DocumentTypeId = request.DocumentTypeId;
            doc.DocumentTypeName = request.DocumentTypeName.Trim();
            doc.ResponsibleDepartmentId = request.ResponsibleDepartmentId;
            doc.DepartmentName = request.DepartmentName.Trim();
            doc.ResponsibleAuthor = request.ResponsibleAuthor?.Trim() ?? string.Empty;
            doc.ResponsibleReviewer = request.ResponsibleReviewer?.Trim() ?? string.Empty;
            doc.ResponsibleApprover = request.ResponsibleApprover?.Trim() ?? string.Empty;
            doc.RevisionNumber = request.RevisionNumber;
            doc.EffectiveDate = request.EffectiveDate;
            doc.UpdatedAtUtc = DateTime.UtcNow;
            doc.UpdatedBy = request.User ?? "SYSTEM";
        }
        else
        {
            doc = new IsoQualityDocument
            {
                CompanyId = request.CompanyId,
                DocumentCode = request.DocumentCode.Trim().ToUpperInvariant(),
                Title = request.Title.Trim(),
                HierarchyLevel = request.HierarchyLevel.Trim(),
                DocumentTypeId = request.DocumentTypeId,
                DocumentTypeName = request.DocumentTypeName.Trim(),
                ResponsibleDepartmentId = request.ResponsibleDepartmentId,
                DepartmentName = request.DepartmentName.Trim(),
                ResponsibleAuthor = request.ResponsibleAuthor?.Trim() ?? string.Empty,
                ResponsibleReviewer = request.ResponsibleReviewer?.Trim() ?? string.Empty,
                ResponsibleApprover = request.ResponsibleApprover?.Trim() ?? string.Empty,
                RevisionNumber = request.RevisionNumber,
                EffectiveDate = request.EffectiveDate,
                CreatedAtUtc = DateTime.UtcNow,
                CreatedBy = request.User ?? "SYSTEM"
            };
            _db.IsoQualityDocuments.Add(doc);
        }

        await _db.SaveChangesAsync(cancellationToken);

        var dto = new IsoQualityDocumentDto(
            doc.Id,
            doc.CompanyId,
            doc.DocumentCode,
            doc.Title,
            doc.HierarchyLevel,
            doc.DocumentTypeId,
            doc.DocumentTypeName,
            doc.ResponsibleDepartmentId,
            doc.DepartmentName,
            doc.ResponsibleAuthor,
            doc.ResponsibleReviewer,
            doc.ResponsibleApprover,
            doc.RevisionNumber,
            doc.ReleaseDate,
            doc.EffectiveDate,
            doc.ExpirationDate,
            doc.NextReviewDate,
            doc.LocationArea,
            doc.RetentionPolicyId,
            doc.RetentionPolicyName,
            doc.FileName,
            doc.FileExtension,
            doc.FilePath,
            doc.FileSizeBytes,
            doc.FileHashSha256,
            doc.Status
        );

        return Result<IsoQualityDocumentDto>.Success(dto);
    }

    public async Task<Result<string>> DeleteIsoDocumentLegacyAsync(int companyId, int id, string user, CancellationToken cancellationToken = default)
    {
        var doc = await _db.IsoQualityDocuments
            .FirstOrDefaultAsync(d => d.Id == id && d.CompanyId == companyId, cancellationToken);

        if (doc == null)
        {
            return Result<string>.Failure($"Documento ISO {id} no encontrado.");
        }

        doc.IsDeleted = true;
        doc.DeletedAtUtc = DateTime.UtcNow;
        doc.DeletedBy = user;

        await _db.SaveChangesAsync(cancellationToken);

        return Result<string>.Success($"El registro {id} fue eliminado correctamente.");
    }

    public async Task<Result<IsoDocumentArchiveLocationDto>> SaveArchiveLocationLegacyAsync(SaveIsoArchiveLocationLegacyRequest request, CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrWhiteSpace(request.Nombre))
        {
            return Result<IsoDocumentArchiveLocationDto>.Failure("El nombre de la ubicación de archivo es requerido.");
        }

        IsoDocumentArchiveLocation? location;
        if (request.Id.HasValue && request.Id.Value > 0)
        {
            location = await _db.IsoDocumentArchiveLocations
                .FirstOrDefaultAsync(l => l.Id == request.Id.Value && l.CompanyId == request.CompanyId, cancellationToken);

            if (location == null)
            {
                return Result<IsoDocumentArchiveLocationDto>.Failure($"Ubicación de archivo con ID {request.Id.Value} no encontrada.");
            }

            location.LocationName = request.Nombre.Trim().ToUpperInvariant();
            location.Description = request.Descripcion.Trim().ToUpperInvariant();
            location.UpdatedAtUtc = DateTime.UtcNow;
            location.UpdatedBy = request.User ?? "SYSTEM";
        }
        else
        {
            location = new IsoDocumentArchiveLocation
            {
                CompanyId = request.CompanyId,
                LocationCode = $"LOC-{(DateTime.UtcNow.Ticks % 100000):D5}",
                LocationName = request.Nombre.Trim().ToUpperInvariant(),
                Description = request.Descripcion.Trim().ToUpperInvariant(),
                Status = "ACTIVO",
                CreatedAtUtc = DateTime.UtcNow,
                CreatedBy = request.User ?? "SYSTEM"
            };
            _db.IsoDocumentArchiveLocations.Add(location);
        }

        await _db.SaveChangesAsync(cancellationToken);

        var dto = new IsoDocumentArchiveLocationDto(
            location.Id,
            location.CompanyId,
            location.LocationCode,
            location.LocationName,
            location.Description,
            location.Status,
            location.CreatedAtUtc,
            location.CreatedBy
        );

        return Result<IsoDocumentArchiveLocationDto>.Success(dto);
    }

    public async Task<Result<string>> DeleteArchiveLocationLegacyAsync(int companyId, int id, string user, CancellationToken cancellationToken = default)
    {
        var location = await _db.IsoDocumentArchiveLocations
            .FirstOrDefaultAsync(l => l.Id == id && l.CompanyId == companyId, cancellationToken);

        if (location == null)
        {
            return Result<string>.Failure($"Ubicación de archivo {id} no encontrada.");
        }

        location.IsDeleted = true;
        location.DeletedAtUtc = DateTime.UtcNow;
        location.DeletedBy = user;

        await _db.SaveChangesAsync(cancellationToken);

        return Result<string>.Success($"El registro <b>{id}</b> fue Eliminado!.");
    }

    public async Task<Result<IsoDocumentArchiveLocationDto>> GetArchiveLocationByIdLegacyAsync(int companyId, int id, CancellationToken cancellationToken = default)
    {
        var location = await _db.IsoDocumentArchiveLocations
            .AsNoTracking()
            .FirstOrDefaultAsync(l => l.Id == id && l.CompanyId == companyId, cancellationToken);

        if (location == null)
        {
            return Result<IsoDocumentArchiveLocationDto>.Failure($"Ubicación de archivo {id} no encontrada.");
        }

        var dto = new IsoDocumentArchiveLocationDto(
            location.Id,
            location.CompanyId,
            location.LocationCode,
            location.LocationName,
            location.Description,
            location.Status,
            location.CreatedAtUtc,
            location.CreatedBy
        );

        return Result<IsoDocumentArchiveLocationDto>.Success(dto);
    }

    public async Task<Result<IReadOnlyList<IsoDocumentArchiveLocationDto>>> GetArchiveLocationsLegacyAsync(int companyId, CancellationToken cancellationToken = default)
    {
        var list = await _db.IsoDocumentArchiveLocations
            .AsNoTracking()
            .Where(l => l.CompanyId == companyId)
            .OrderBy(l => l.LocationName)
            .Select(location => new IsoDocumentArchiveLocationDto(
                location.Id,
                location.CompanyId,
                location.LocationCode,
                location.LocationName,
                location.Description,
                location.Status,
                location.CreatedAtUtc,
                location.CreatedBy
            ))
            .ToListAsync(cancellationToken);

        return Result<IReadOnlyList<IsoDocumentArchiveLocationDto>>.Success(list);
    }
}
