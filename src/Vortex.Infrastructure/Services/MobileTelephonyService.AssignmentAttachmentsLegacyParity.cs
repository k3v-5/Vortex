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

public partial class MobileTelephonyService
{
    public async Task<Result<IReadOnlyList<MobileTelephonyAssignmentAccessoryDto>>> GetAssignmentAccessoriesLegacyAsync(
        int companyId,
        int assignmentId,
        CancellationToken cancellationToken = default)
    {
        if (companyId <= 0 || assignmentId <= 0)
            return Result<IReadOnlyList<MobileTelephonyAssignmentAccessoryDto>>.Failure("Empresa y asignación son obligatorios.");

        var list = await (from link in _dbContext.MobileTelephonyAssignmentAccessories.AsNoTracking()
                          join acc in _dbContext.MobileTelephonyAccessories.AsNoTracking() on link.AccessoryId equals acc.Id
                          where link.CompanyId == companyId && link.AssignmentId == assignmentId && !link.IsDeleted && link.Status == "ACTIVO"
                          orderby link.Id descending
                          select new MobileTelephonyAssignmentAccessoryDto(
                              link.Id, link.CompanyId, link.AssignmentId, link.AccessoryId,
                              acc.AccessoryType, acc.Brand, acc.SerialNumber, acc.CommercialValue,
                              link.Status, link.CreatedAtUtc))
            .ToListAsync(cancellationToken);

        return Result<IReadOnlyList<MobileTelephonyAssignmentAccessoryDto>>.Success(list);
    }

    public async Task<Result<MobileTelephonyAssignmentAccessoryDto>> AddAccessoryToAssignmentLegacyAsync(
        AddAssignmentAccessoryLegacyRequest request,
        CancellationToken cancellationToken = default)
    {
        if (request.CompanyId <= 0 || request.AssignmentId <= 0 || request.AccessoryId <= 0)
            return Result<MobileTelephonyAssignmentAccessoryDto>.Failure("Empresa, asignación y accesorio son obligatorios.");

        var assignmentExists = await _dbContext.MobileTelephonyAssignments.AsNoTracking()
            .AnyAsync(a => a.Id == request.AssignmentId && a.CompanyId == request.CompanyId && !a.IsDeleted, cancellationToken);
        if (!assignmentExists)
            return Result<MobileTelephonyAssignmentAccessoryDto>.Failure($"Asignación {request.AssignmentId} no encontrada.");

        var accessory = await _dbContext.MobileTelephonyAccessories
            .FirstOrDefaultAsync(a => a.Id == request.AccessoryId && a.CompanyId == request.CompanyId && !a.IsDeleted, cancellationToken);
        if (accessory is null)
            return Result<MobileTelephonyAssignmentAccessoryDto>.Failure($"Accesorio {request.AccessoryId} no encontrado.");

        if (string.Equals(accessory.Status, "ASIGNADO", StringComparison.OrdinalIgnoreCase))
            return Result<MobileTelephonyAssignmentAccessoryDto>.Failure($"El accesorio {accessory.Brand} ya se encuentra asignado.");

        var actor = string.IsNullOrWhiteSpace(request.User) ? "SYSTEM" : request.User.Trim();
        var now = DateTime.UtcNow;
        var link = new MobileTelephonyAssignmentAccessory
        {
            CompanyId = request.CompanyId,
            AssignmentId = request.AssignmentId,
            AccessoryId = request.AccessoryId,
            Status = "ACTIVO",
            CreatedBy = actor,
            CreatedAtUtc = now
        };
        _dbContext.MobileTelephonyAssignmentAccessories.Add(link);

        accessory.Status = "ASIGNADO";
        accessory.CurrentAssignmentId = request.AssignmentId;
        accessory.UpdatedBy = actor;
        accessory.UpdatedAtUtc = now;

        await _dbContext.SaveChangesAsync(cancellationToken);
        return Result<MobileTelephonyAssignmentAccessoryDto>.Success(new MobileTelephonyAssignmentAccessoryDto(
            link.Id, link.CompanyId, link.AssignmentId, link.AccessoryId,
            accessory.AccessoryType, accessory.Brand, accessory.SerialNumber, accessory.CommercialValue,
            link.Status, link.CreatedAtUtc));
    }

    public async Task<Result<string>> RemoveAccessoryFromAssignmentLegacyAsync(
        int companyId,
        int assignmentId,
        int linkId,
        string? user = null,
        CancellationToken cancellationToken = default)
    {
        if (companyId <= 0 || assignmentId <= 0 || linkId <= 0)
            return Result<string>.Failure("Empresa, asignación y vínculo son obligatorios.");

        var link = await _dbContext.MobileTelephonyAssignmentAccessories
            .FirstOrDefaultAsync(l => l.Id == linkId && l.AssignmentId == assignmentId && l.CompanyId == companyId && !l.IsDeleted, cancellationToken);
        if (link is null)
            return Result<string>.Failure($"Vínculo de accesorio {linkId} no encontrado.");

        var actor = string.IsNullOrWhiteSpace(user) ? "SYSTEM" : user.Trim();
        var now = DateTime.UtcNow;
        link.Status = "ELIMINADO";
        link.IsDeleted = true;
        link.DeletedBy = actor;
        link.DeletedAtUtc = now;

        var accessory = await _dbContext.MobileTelephonyAccessories
            .FirstOrDefaultAsync(a => a.Id == link.AccessoryId && a.CompanyId == companyId && !a.IsDeleted, cancellationToken);
        if (accessory is not null)
        {
            accessory.Status = "DISPONIBLE";
            accessory.CurrentAssignmentId = null;
            accessory.UpdatedBy = actor;
            accessory.UpdatedAtUtc = now;
        }

        await _dbContext.SaveChangesAsync(cancellationToken);
        return Result<string>.Success("Accesorio desvinculado de la asignación y marcado como DISPONIBLE.");
    }

    public async Task<Result<IReadOnlyList<MobileTelephonyAssignmentDocumentDto>>> GetAssignmentDocumentsLegacyAsync(
        int companyId,
        int assignmentId,
        CancellationToken cancellationToken = default)
    {
        if (companyId <= 0 || assignmentId <= 0)
            return Result<IReadOnlyList<MobileTelephonyAssignmentDocumentDto>>.Failure("Empresa y asignación son obligatorios.");

        var docs = await _dbContext.MobileTelephonyAssignmentDocuments.AsNoTracking()
            .Where(d => d.CompanyId == companyId && d.AssignmentId == assignmentId && !d.IsDeleted && d.Status == "ACTIVO")
            .OrderByDescending(d => d.Id)
            .Select(d => new MobileTelephonyAssignmentDocumentDto(
                d.Id, d.CompanyId, d.AssignmentId, d.FileType, d.FileName, d.FileContent.Length, d.Status, d.CreatedAtUtc))
            .ToListAsync(cancellationToken);

        return Result<IReadOnlyList<MobileTelephonyAssignmentDocumentDto>>.Success(docs);
    }

    public async Task<Result<MobileTelephonyAssignmentDocumentDto>> UploadAssignmentDocumentLegacyAsync(
        UploadAssignmentDocumentLegacyRequest request,
        CancellationToken cancellationToken = default)
    {
        var validation = await new UploadAssignmentDocumentLegacyRequestValidator().ValidateAsync(request, cancellationToken);
        if (!validation.IsValid)
            return Result<MobileTelephonyAssignmentDocumentDto>.Failure(string.Join("; ", validation.Errors.Select(e => e.ErrorMessage)));

        var assignmentExists = await _dbContext.MobileTelephonyAssignments.AsNoTracking()
            .AnyAsync(a => a.Id == request.AssignmentId && a.CompanyId == request.CompanyId && !a.IsDeleted, cancellationToken);
        if (!assignmentExists)
            return Result<MobileTelephonyAssignmentDocumentDto>.Failure($"Asignación {request.AssignmentId} no encontrada.");

        byte[] bytes;
        try
        {
            bytes = Convert.FromBase64String(request.Base64Content.Trim());
        }
        catch (FormatException)
        {
            return Result<MobileTelephonyAssignmentDocumentDto>.Failure("El contenido del archivo adjunto debe codificarse en Base64 válido.");
        }

        if (bytes.Length <= 2)
            return Result<MobileTelephonyAssignmentDocumentDto>.Failure("El archivo adjunto debe contener información válida (> 2 bytes).");

        var actor = string.IsNullOrWhiteSpace(request.User) ? "SYSTEM" : request.User.Trim();
        var doc = new MobileTelephonyAssignmentDocument
        {
            CompanyId = request.CompanyId,
            AssignmentId = request.AssignmentId,
            FileType = request.FileType.Trim().ToUpperInvariant(),
            FileName = request.FileName.Trim(),
            FileContent = bytes,
            Status = "ACTIVO",
            CreatedBy = actor,
            CreatedAtUtc = DateTime.UtcNow
        };
        _dbContext.MobileTelephonyAssignmentDocuments.Add(doc);
        await _dbContext.SaveChangesAsync(cancellationToken);

        return Result<MobileTelephonyAssignmentDocumentDto>.Success(new MobileTelephonyAssignmentDocumentDto(
            doc.Id, doc.CompanyId, doc.AssignmentId, doc.FileType, doc.FileName, doc.FileContent.Length, doc.Status, doc.CreatedAtUtc));
    }

    public async Task<Result<MobileTelephonyAssignmentDocumentDownloadDto>> DownloadAssignmentDocumentLegacyAsync(
        int companyId,
        int assignmentId,
        int documentId,
        CancellationToken cancellationToken = default)
    {
        if (companyId <= 0 || assignmentId <= 0 || documentId <= 0)
            return Result<MobileTelephonyAssignmentDocumentDownloadDto>.Failure("Parámetros inválidos.");

        var doc = await _dbContext.MobileTelephonyAssignmentDocuments.AsNoTracking()
            .FirstOrDefaultAsync(d => d.Id == documentId && d.AssignmentId == assignmentId && d.CompanyId == companyId && !d.IsDeleted, cancellationToken);

        return doc is null
            ? Result<MobileTelephonyAssignmentDocumentDownloadDto>.Failure($"Documento {documentId} no encontrado.")
            : Result<MobileTelephonyAssignmentDocumentDownloadDto>.Success(new MobileTelephonyAssignmentDocumentDownloadDto(doc.Id, doc.FileType, doc.FileName, doc.FileContent));
    }

    public async Task<Result<string>> DeleteAssignmentDocumentLegacyAsync(
        int companyId,
        int assignmentId,
        int documentId,
        string? user = null,
        CancellationToken cancellationToken = default)
    {
        if (companyId <= 0 || assignmentId <= 0 || documentId <= 0)
            return Result<string>.Failure("Parámetros inválidos.");

        var doc = await _dbContext.MobileTelephonyAssignmentDocuments
            .FirstOrDefaultAsync(d => d.Id == documentId && d.AssignmentId == assignmentId && d.CompanyId == companyId && !d.IsDeleted, cancellationToken);
        if (doc is null)
            return Result<string>.Failure($"Documento {documentId} no encontrado.");

        var actor = string.IsNullOrWhiteSpace(user) ? "SYSTEM" : user.Trim();
        doc.Status = "ELIMINADO";
        doc.IsDeleted = true;
        doc.DeletedBy = actor;
        doc.DeletedAtUtc = DateTime.UtcNow;
        doc.UpdatedBy = actor;
        doc.UpdatedAtUtc = doc.DeletedAtUtc;

        await _dbContext.SaveChangesAsync(cancellationToken);
        return Result<string>.Success("Documento eliminado de la asignación.");
    }
}
