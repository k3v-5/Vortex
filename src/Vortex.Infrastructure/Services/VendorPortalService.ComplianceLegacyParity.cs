using System;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Vortex.Application.Dtos;
using Vortex.Common.Results;
using Vortex.Domain.Entities;

namespace Vortex.Infrastructure.Services;

public partial class VendorPortalService
{
    public async Task<Result<LegacyVendorComplianceDocumentDto>> SaveLegacyComplianceDocumentAsync(
        LegacyVendorComplianceDocumentSaveRequest request,
        CancellationToken ct = default)
    {
        if (request.CompanyId <= 0)
        {
            return Result<LegacyVendorComplianceDocumentDto>.Failure("El identificador de empresa debe ser mayor a 0.");
        }

        if (request.VendorId <= 0)
        {
            return Result<LegacyVendorComplianceDocumentDto>.Failure("El identificador de proveedor debe ser mayor a 0.");
        }

        if (string.IsNullOrWhiteSpace(request.DocumentType))
        {
            return Result<LegacyVendorComplianceDocumentDto>.Failure("El tipo de documento es requerido.");
        }

        if (string.IsNullOrWhiteSpace(request.DocumentName))
        {
            return Result<LegacyVendorComplianceDocumentDto>.Failure("El nombre del documento es requerido.");
        }

        var docType = request.DocumentType.Trim().ToUpperInvariant();
        var docName = request.DocumentName.Trim();
        var fileUrl = string.IsNullOrWhiteSpace(request.StoragePath) ? $"/storage/vendors/{request.VendorId}/{docName}" : request.StoragePath.Trim();

        VendorComplianceDocument? entity;
        if (request.Id.HasValue && request.Id.Value > 0)
        {
            entity = await _context.VendorComplianceDocuments
                .FirstOrDefaultAsync(d => d.Id == request.Id.Value && d.CompanyId == request.CompanyId && !d.IsDeleted, ct);

            if (entity == null)
            {
                return Result<LegacyVendorComplianceDocumentDto>.Failure($"No se encontró el documento de expediente con ID {request.Id.Value}.");
            }

            entity.DocumentType = docType;
            entity.FileName = docName;
            entity.FileUrl = fileUrl;
            entity.ExpiryDate = request.ExpirationDateUtc;
            entity.RejectionReason = string.IsNullOrWhiteSpace(request.Comments) ? entity.RejectionReason : request.Comments.Trim();
            entity.UpdatedAtUtc = DateTime.UtcNow;
            entity.UpdatedBy = string.IsNullOrWhiteSpace(request.User) ? "LEGACY_USER" : request.User.Trim();
        }
        else
        {
            entity = new VendorComplianceDocument
            {
                CompanyId = request.CompanyId,
                VendorId = request.VendorId,
                DocumentType = docType,
                DocumentFolio = $"EXP-{DateTime.UtcNow:yyyyMM}-{request.VendorId:D4}",
                FileName = docName,
                FileExtension = System.IO.Path.GetExtension(docName) is { Length: > 0 } ext ? ext : ".pdf",
                FileUrl = fileUrl,
                IssueDate = DateTime.UtcNow,
                ExpiryDate = request.ExpirationDateUtc,
                VerificationStatus = "PENDIENTE",
                RejectionReason = request.Comments,
                CreatedAtUtc = DateTime.UtcNow,
                CreatedBy = string.IsNullOrWhiteSpace(request.User) ? "LEGACY_USER" : request.User.Trim()
            };
            _context.VendorComplianceDocuments.Add(entity);
        }

        await _context.SaveChangesAsync(ct);

        return Result<LegacyVendorComplianceDocumentDto>.Success(new LegacyVendorComplianceDocumentDto(
            entity.Id,
            entity.CompanyId,
            entity.VendorId,
            entity.DocumentType,
            entity.FileName,
            entity.VerificationStatus,
            entity.ExpiryDate,
            entity.RejectionReason ?? string.Empty,
            "Expediente documental registrado correctamente."
        ));
    }

    public async Task<Result<string>> DeleteLegacyComplianceDocumentAsync(int companyId, int id, string user, CancellationToken ct = default)
    {
        if (id <= 0)
        {
            return Result<string>.Failure("Identificador de documento inválido.");
        }

        var entity = await _context.VendorComplianceDocuments
            .FirstOrDefaultAsync(d => d.Id == id && d.CompanyId == companyId && !d.IsDeleted, ct);

        if (entity == null)
        {
            return Result<string>.Failure("El documento no existe o ya fue eliminado.");
        }

        entity.IsDeleted = true;
        entity.DeletedAtUtc = DateTime.UtcNow;
        entity.DeletedBy = string.IsNullOrWhiteSpace(user) ? "LEGACY_USER" : user.Trim();

        await _context.SaveChangesAsync(ct);
        return Result<string>.Success("Expediente documental eliminado correctamente.");
    }

    public async Task<Result<LegacyVendorComplianceDocumentDto>> GetLegacyComplianceDocumentByIdAsync(int companyId, int id, CancellationToken ct = default)
    {
        var entity = await _context.VendorComplianceDocuments
            .AsNoTracking()
            .FirstOrDefaultAsync(d => d.Id == id && d.CompanyId == companyId && !d.IsDeleted, ct);

        if (entity == null)
        {
            return Result<LegacyVendorComplianceDocumentDto>.Failure($"No se encontró el documento con ID {id}.");
        }

        return Result<LegacyVendorComplianceDocumentDto>.Success(new LegacyVendorComplianceDocumentDto(
            entity.Id,
            entity.CompanyId,
            entity.VendorId,
            entity.DocumentType,
            entity.FileName,
            entity.VerificationStatus,
            entity.ExpiryDate,
            entity.RejectionReason ?? string.Empty,
            "Consulta exitosa."
        ));
    }
}
