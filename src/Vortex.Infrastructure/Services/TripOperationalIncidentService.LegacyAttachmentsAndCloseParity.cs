using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Vortex.Application.Dtos;
using Vortex.Common.Results;
using Vortex.Common.Security;
using Vortex.Domain.Entities;

namespace Vortex.Infrastructure.Services;

public partial class TripOperationalIncidentService
{
    private static readonly HashSet<string> AllowedIncidentExtensions = new(StringComparer.OrdinalIgnoreCase)
    {
        ".pdf", ".jpg", ".jpeg", ".png"
    };

    public async Task<Result<IReadOnlyList<IncidentDocumentAttachmentDto>>> GetLegacyIncidentAttachmentsAsync(
        int companyId,
        int incidentId,
        CancellationToken ct = default)
    {
        if (companyId <= 0)
            return Result<IReadOnlyList<IncidentDocumentAttachmentDto>>.Failure("Empresa requerida.");

        var list = await _dbContext.TripIncidentDocumentAttachments.IgnoreQueryFilters().AsNoTracking()
            .Where(d => !d.IsDeleted && d.CompanyId == companyId && d.TripOperationalIncidentId == incidentId)
            .OrderByDescending(d => d.Id)
            .Select(d => new IncidentDocumentAttachmentDto(
                d.Id, d.CompanyId, d.TripOperationalIncidentId, d.FileName,
                d.FileExtension, d.ContentType, d.FileSizeBytes, d.ContentSha256, d.CreatedAtUtc, null))
            .ToListAsync(ct);

        return Result<IReadOnlyList<IncidentDocumentAttachmentDto>>.Success(list);
    }

    public async Task<Result<IncidentDocumentAttachmentDto>> UploadLegacyIncidentAttachmentAsync(
        int companyId,
        int incidentId,
        UploadIncidentDocumentAttachmentRequest request,
        string user,
        CancellationToken ct = default)
    {
        if (companyId <= 0)
            return Result<IncidentDocumentAttachmentDto>.Failure("Empresa requerida.");

        var incidentExists = await _dbContext.TripOperationalIncidents.IgnoreQueryFilters().AsNoTracking()
            .AnyAsync(i => !i.IsDeleted && i.CompanyId == companyId && i.Id == incidentId, ct);
        if (!incidentExists)
            return Result<IncidentDocumentAttachmentDto>.Failure("Favor de seleccionar una incidencia");

        if (string.IsNullOrWhiteSpace(request.FileName))
            return Result<IncidentDocumentAttachmentDto>.Failure("Favor de seleccionar un archivo");

        var safeFileName = Path.GetFileName(request.FileName.Trim());
        var extension = Path.GetExtension(safeFileName);
        if (string.IsNullOrWhiteSpace(extension) || !AllowedIncidentExtensions.Contains(extension))
        {
            return Result<IncidentDocumentAttachmentDto>.Failure(
                "Solo se permiten archivos PDF o imágenes (JPG, JPEG, PNG).");
        }

        var actor = string.IsNullOrWhiteSpace(user) ? "SYSTEM" : user.Trim();
        var now = DateTime.UtcNow;
        var hashInput = $"{companyId}|{incidentId}|{safeFileName}|{request.FileSizeBytes}|{now.Ticks}";

        var doc = new TripIncidentDocumentAttachment
        {
            CompanyId = companyId,
            TripOperationalIncidentId = incidentId,
            FileName = safeFileName,
            FileExtension = extension.ToLowerInvariant(),
            ContentType = string.IsNullOrWhiteSpace(request.ContentType) ? "application/octet-stream" : request.ContentType.Trim(),
            FileSizeBytes = request.FileSizeBytes,
            ContentSha256 = SecurityHelper.ComputeSha256Hash(hashInput),
            Status = "ACTIVO",
            CreatedAtUtc = now,
            CreatedBy = actor
        };

        await _dbContext.TripIncidentDocumentAttachments.AddAsync(doc, ct);
        await _dbContext.SaveChangesAsync(ct);

        return Result<IncidentDocumentAttachmentDto>.Success(new IncidentDocumentAttachmentDto(
            doc.Id, doc.CompanyId, doc.TripOperationalIncidentId, doc.FileName,
            doc.FileExtension, doc.ContentType, doc.FileSizeBytes, doc.ContentSha256,
            doc.CreatedAtUtc, "Archivo cargado correctamente."));
    }

    public async Task<Result<string>> DeleteLegacyIncidentAttachmentAsync(
        int companyId,
        int incidentId,
        int attachmentId,
        string user,
        CancellationToken ct = default)
    {
        if (companyId <= 0)
            return Result<string>.Failure("Empresa requerida.");

        var doc = await _dbContext.TripIncidentDocumentAttachments.IgnoreQueryFilters()
            .FirstOrDefaultAsync(d => !d.IsDeleted && d.CompanyId == companyId && d.TripOperationalIncidentId == incidentId && d.Id == attachmentId, ct);

        if (doc is null)
            return Result<string>.Failure("Documento no encontrado.");

        doc.IsDeleted = true;
        doc.Status = "INACTIVO";
        doc.DeletedAtUtc = DateTime.UtcNow;
        doc.DeletedBy = string.IsNullOrWhiteSpace(user) ? "SYSTEM" : user.Trim();

        await _dbContext.SaveChangesAsync(ct);
        return Result<string>.Success("Archivo eliminado correctamente.");
    }

    public async Task<Result<IncidentClosingCommentDto>> GetIncidentClosingCommentsAsync(
        int companyId,
        int incidentId,
        CancellationToken ct = default)
    {
        if (companyId <= 0)
            return Result<IncidentClosingCommentDto>.Failure("Empresa requerida.");

        var ext = await _dbContext.TripIncidentLegacyExtensions.IgnoreQueryFilters().AsNoTracking()
            .FirstOrDefaultAsync(e => !e.IsDeleted && e.CompanyId == companyId && e.TripOperationalIncidentId == incidentId, ct);

        var comment = ext?.ClosingComments ?? string.Empty;
        var hasComment = !string.IsNullOrWhiteSpace(comment);
        var message = hasComment ? "La incidencia seleccionada ya tiene comentarios de cierre." : null;

        return Result<IncidentClosingCommentDto>.Success(
            new IncidentClosingCommentDto(incidentId, comment, hasComment, ext?.ClosedAtUtc, ext?.ClosedByUser, message));
    }

    public async Task<Result<IncidentClosingCommentDto>> SaveIncidentClosingCommentsAsync(
        int companyId,
        int incidentId,
        SaveIncidentClosingCommentRequest request,
        string user,
        CancellationToken ct = default)
    {
        if (companyId <= 0)
            return Result<IncidentClosingCommentDto>.Failure("Empresa requerida.");
        if (string.IsNullOrWhiteSpace(request.ClosingComments))
            return Result<IncidentClosingCommentDto>.Failure("Favor de capturar el comentario.");

        var incident = await _dbContext.TripOperationalIncidents.IgnoreQueryFilters()
            .FirstOrDefaultAsync(i => !i.IsDeleted && i.CompanyId == companyId && i.Id == incidentId, ct);
        if (incident is null)
            return Result<IncidentClosingCommentDto>.Failure("Incidencia no encontrada.");

        var actor = string.IsNullOrWhiteSpace(user) ? "SYSTEM" : user.Trim();
        var now = DateTime.UtcNow;
        var cleanComment = request.ClosingComments.Trim();

        var ext = await _dbContext.TripIncidentLegacyExtensions.IgnoreQueryFilters()
            .FirstOrDefaultAsync(e => !e.IsDeleted && e.CompanyId == companyId && e.TripOperationalIncidentId == incidentId, ct);
        if (ext is null)
        {
            ext = new TripIncidentLegacyExtension
            {
                CompanyId = companyId,
                TripOperationalIncidentId = incidentId,
                CreatedAtUtc = now,
                CreatedBy = actor
            };
            await _dbContext.TripIncidentLegacyExtensions.AddAsync(ext, ct);
        }

        ext.ClosingComments = cleanComment;
        ext.ClosedAtUtc = now;
        ext.ClosedByUser = actor;
        ext.UpdatedAtUtc = now;
        ext.UpdatedBy = actor;

        incident.IsResolved = true;
        incident.Status = "CERRADA";
        incident.ResolvedDateUtc = now;
        incident.ResolutionSummary = cleanComment;
        incident.UpdatedAtUtc = now;
        incident.UpdatedBy = actor;

        await _dbContext.SaveChangesAsync(ct);

        return Result<IncidentClosingCommentDto>.Success(
            new IncidentClosingCommentDto(incidentId, ext.ClosingComments, true, ext.ClosedAtUtc, ext.ClosedByUser, "Comentarios Guardados."));
    }
}
