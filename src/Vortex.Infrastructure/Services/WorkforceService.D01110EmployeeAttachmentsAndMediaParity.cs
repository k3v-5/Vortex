using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Vortex.Application.Dtos;
using Vortex.Common.Results;
using Vortex.Common.Security;
using Vortex.Domain.Entities;

namespace Vortex.Infrastructure.Services;

public partial class WorkforceService
{
    public async Task<Result<IReadOnlyList<EmployeeDocumentAttachmentLegacyDto>>> ListEmployeeAttachmentsLegacyAsync(
        int companyId,
        int employeeId,
        CancellationToken cancellationToken = default)
    {
        if (companyId <= 0)
            return Result<IReadOnlyList<EmployeeDocumentAttachmentLegacyDto>>.Failure("Empresa requerida.", "VALIDATION_ERROR");

        var items = await _dbContext.EmployeeDocumentAttachments
            .AsNoTracking()
            .IgnoreQueryFilters()
            .Where(d => d.CompanyId == companyId && d.EmployeeId == employeeId && !d.IsDeleted && d.Status == "ACTIVO")
            .OrderByDescending(d => d.CreatedAtUtc)
            .ToListAsync(cancellationToken);

        return Result<IReadOnlyList<EmployeeDocumentAttachmentLegacyDto>>.Success(items.Select(MapAttachmentDto).ToList());
    }

    public async Task<Result<EmployeeDocumentAttachmentLegacyDto>> AddEmployeeAttachmentLegacyAsync(
        SaveEmployeeDocumentAttachmentRequest request,
        string user,
        CancellationToken cancellationToken = default)
    {
        if (request.CompanyId <= 0)
            return Result<EmployeeDocumentAttachmentLegacyDto>.Failure("Empresa requerida.", "VALIDATION_ERROR");

        if (string.IsNullOrWhiteSpace(request.DocumentName))
            return Result<EmployeeDocumentAttachmentLegacyDto>.Failure("El nombre del documento adjunto es requerido.", "VALIDATION_ERROR");

        var employeeExists = await _dbContext.EmployeeMasters
            .AsNoTracking()
            .IgnoreQueryFilters()
            .AnyAsync(e => e.CompanyId == request.CompanyId && e.Id == request.EmployeeId && !e.IsDeleted, cancellationToken);

        if (!employeeExists)
            return Result<EmployeeDocumentAttachmentLegacyDto>.Failure("Trabajador no encontrado.", "NOT_FOUND");

        var sanitizedName = SecurityHelper.SanitizeFileName(request.DocumentName.Trim());
        var token = string.IsNullOrWhiteSpace(request.FileToken)
            ? $"DOC-{request.CompanyId}-{request.EmployeeId}-{Guid.NewGuid():N}"[..36]
            : SecurityHelper.SanitizeFileName(request.FileToken.Trim());

        var entity = new EmployeeDocumentAttachmentRecord
        {
            CompanyId = request.CompanyId,
            EmployeeId = request.EmployeeId,
            AttachmentTypeId = request.AttachmentTypeId,
            DocumentName = sanitizedName,
            FileToken = token,
            ExpirationDateUtc = request.ExpirationDateUtc,
            Status = "ACTIVO",
            CreatedBy = string.IsNullOrWhiteSpace(user) ? "SYSTEM" : user.Trim(),
            CreatedAtUtc = DateTime.UtcNow
        };
        _dbContext.EmployeeDocumentAttachments.Add(entity);
        await _dbContext.SaveChangesAsync(cancellationToken);

        return Result<EmployeeDocumentAttachmentLegacyDto>.Success(MapAttachmentDto(entity));
    }

    public async Task<Result<string>> DeleteEmployeeAttachmentLegacyAsync(
        int companyId,
        int attachmentId,
        string user,
        CancellationToken cancellationToken = default)
    {
        if (companyId <= 0)
            return Result<string>.Failure("Empresa requerida.", "VALIDATION_ERROR");

        var entity = await _dbContext.EmployeeDocumentAttachments
            .IgnoreQueryFilters()
            .FirstOrDefaultAsync(d => d.CompanyId == companyId && d.Id == attachmentId && !d.IsDeleted, cancellationToken);

        if (entity is null)
            return Result<string>.Failure("Documento adjunto no encontrado.", "NOT_FOUND");

        entity.Status = "ELIMINADO";
        entity.IsDeleted = true;
        entity.DeletedBy = string.IsNullOrWhiteSpace(user) ? "SYSTEM" : user.Trim();
        entity.DeletedAtUtc = DateTime.UtcNow;

        await _dbContext.SaveChangesAsync(cancellationToken);
        return Result<string>.Success("Adjunto eliminado correctamente.");
    }

    public async Task<Result<string>> ClearEmployeeMediaAssetLegacyAsync(
        int companyId,
        int employeeId,
        string assetKind,
        string user,
        CancellationToken cancellationToken = default)
    {
        if (companyId <= 0)
            return Result<string>.Failure("Empresa requerida.", "VALIDATION_ERROR");

        var profile = await _dbContext.EmployeeLegacyProfiles
            .IgnoreQueryFilters()
            .FirstOrDefaultAsync(p => p.CompanyId == companyId && p.EmployeeId == employeeId && !p.IsDeleted, cancellationToken);

        if (profile is null)
            return Result<string>.Failure("Perfil extendido de trabajador no encontrado.", "NOT_FOUND");

        var kind = (assetKind ?? string.Empty).Trim().ToUpperInvariant();
        switch (kind)
        {
            case "PHOTO":
                profile.HasPhoto = false;
                break;
            case "PERSONAL_PHOTO":
                profile.HasPersonalPhoto = false;
                break;
            case "IDENTIFICATION_PDF":
                profile.HasIdentificationPdf = false;
                profile.IdentificationPdfName = null;
                break;
            case "LICENSE_PHOTO":
                profile.HasLicensePhoto = false;
                break;
            case "LICENSE_PDF":
                profile.HasLicensePdf = false;
                profile.LicensePdfName = null;
                break;
            default:
                return Result<string>.Failure("Tipo de archivo de imagen/PDF no reconocido.", "VALIDATION_ERROR");
        }

        profile.UpdatedBy = string.IsNullOrWhiteSpace(user) ? "SYSTEM" : user.Trim();
        profile.UpdatedAtUtc = DateTime.UtcNow;
        await _dbContext.SaveChangesAsync(cancellationToken);

        return Result<string>.Success("Recurso visual limpiado correctamente.");
    }

    private static EmployeeDocumentAttachmentLegacyDto MapAttachmentDto(EmployeeDocumentAttachmentRecord d) =>
        new(d.Id, d.CompanyId, d.EmployeeId, d.AttachmentTypeId, d.DocumentName, d.FileToken, d.ExpirationDateUtc, d.Status);
}
