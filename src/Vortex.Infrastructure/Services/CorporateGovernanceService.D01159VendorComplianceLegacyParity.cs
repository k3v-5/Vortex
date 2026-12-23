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
    public async Task<Result<List<VendorComplianceDocumentLegacyDto>>> ListVendorComplianceDocumentsLegacyAsync(
        int companyId,
        string? filtro = null,
        string? documentType = null,
        string? verificationStatus = null,
        bool onlyExpiringOrExpired = false,
        CancellationToken ct = default)
    {
        if (companyId <= 0)
            return Result<List<VendorComplianceDocumentLegacyDto>>.Failure("CompanyId es obligatorio.", "VALIDATION_ERROR");

        var query = _dbContext.VendorComplianceDocumentRecords
            .AsNoTracking()
            .Where(x => !x.IsDeleted && x.CompanyId == companyId);

        if (!string.IsNullOrWhiteSpace(filtro))
        {
            var term = filtro.Trim();
            query = query.Where(x =>
                x.VendorName.Contains(term)
                || x.VendorRfc.Contains(term)
                || x.DocumentFolio.Contains(term)
                || x.FileName.Contains(term));
        }

        if (!string.IsNullOrWhiteSpace(documentType) && !string.Equals(documentType, "TODOS", StringComparison.OrdinalIgnoreCase))
        {
            var docNorm = documentType.Trim().ToUpperInvariant();
            query = query.Where(x => x.DocumentType == docNorm);
        }

        if (!string.IsNullOrWhiteSpace(verificationStatus) && !string.Equals(verificationStatus, "TODOS", StringComparison.OrdinalIgnoreCase))
        {
            var statusNorm = verificationStatus.Trim().ToUpperInvariant();
            query = query.Where(x => x.VerificationStatus == statusNorm);
        }

        var now = DateTime.UtcNow;
        if (onlyExpiringOrExpired)
        {
            var cutoff = now.AddDays(30);
            query = query.Where(x => x.ExpiryDateUtc <= cutoff);
        }

        var rows = await query
            .OrderBy(x => x.ExpiryDateUtc)
            .ThenBy(x => x.VendorName)
            .ToListAsync(ct);

        return Result<List<VendorComplianceDocumentLegacyDto>>.Success(rows.Select(r => MapVendorComplianceDto(r, now)).ToList());
    }

    public async Task<Result<VendorComplianceDocumentLegacyDto>> UpsertVendorComplianceDocumentLegacyAsync(
        UpsertVendorComplianceDocumentLegacyRequest request,
        CancellationToken ct = default)
    {
        var val = await new UpsertVendorComplianceDocumentLegacyRequestValidator().ValidateAsync(request, ct);
        if (!val.IsValid)
            return Result<VendorComplianceDocumentLegacyDto>.Failure(string.Join("; ", val.Errors.Select(e => e.ErrorMessage)), "VALIDATION_ERROR");

        VendorComplianceDocumentRecord entity;
        if (request.Id > 0)
        {
            var existing = await _dbContext.VendorComplianceDocumentRecords
                .FirstOrDefaultAsync(x => x.Id == request.Id && x.CompanyId == request.CompanyId && !x.IsDeleted, ct);
            if (existing == null)
                return Result<VendorComplianceDocumentLegacyDto>.Failure($"Documento de proveedor #{request.Id} no encontrado.", "NOT_FOUND");
            entity = existing;
        }
        else
        {
            entity = new VendorComplianceDocumentRecord
            {
                CompanyId = request.CompanyId,
                VerificationStatus = "PENDIENTE",
                CreatedBy = string.IsNullOrWhiteSpace(request.User) ? "SYSTEM" : request.User.Trim()
            };
            _dbContext.VendorComplianceDocumentRecords.Add(entity);
        }

        entity.VendorId = request.VendorId;
        entity.VendorName = request.VendorName.Trim();
        entity.VendorRfc = request.VendorRfc.Trim().ToUpperInvariant();
        entity.DocumentType = request.DocumentType.Trim().ToUpperInvariant();
        entity.DocumentFolio = request.DocumentFolio.Trim();
        entity.FileName = request.FileName.Trim();
        entity.Sha256Hash = (request.Sha256Hash ?? string.Empty).Trim().ToUpperInvariant();
        entity.IssueDateUtc = request.IssueDateUtc;
        entity.ExpiryDateUtc = request.ExpiryDateUtc;
        entity.ComplianceNotes = string.IsNullOrWhiteSpace(request.ComplianceNotes) ? null : request.ComplianceNotes.Trim();
        entity.UpdatedBy = string.IsNullOrWhiteSpace(request.User) ? "SYSTEM" : request.User.Trim();

        await _dbContext.SaveChangesAsync(ct);
        return Result<VendorComplianceDocumentLegacyDto>.Success(MapVendorComplianceDto(entity, DateTime.UtcNow));
    }

    public async Task<Result<VendorComplianceDocumentLegacyDto>> VerifyVendorComplianceDocumentLegacyAsync(
        VerifyVendorComplianceDocumentLegacyRequest request,
        CancellationToken ct = default)
    {
        var val = await new VerifyVendorComplianceDocumentLegacyRequestValidator().ValidateAsync(request, ct);
        if (!val.IsValid)
            return Result<VendorComplianceDocumentLegacyDto>.Failure(string.Join("; ", val.Errors.Select(e => e.ErrorMessage)), "VALIDATION_ERROR");

        var entity = await _dbContext.VendorComplianceDocumentRecords
            .FirstOrDefaultAsync(x => x.Id == request.DocumentId && x.CompanyId == request.CompanyId && !x.IsDeleted, ct);
        if (entity == null)
            return Result<VendorComplianceDocumentLegacyDto>.Failure($"Documento de proveedor #{request.DocumentId} no encontrado.", "NOT_FOUND");

        entity.VerificationStatus = request.Approved ? "VALIDADO" : "RECHAZADO";
        entity.VerifiedBy = request.VerifiedBy.Trim();
        if (!string.IsNullOrWhiteSpace(request.ComplianceNotes))
            entity.ComplianceNotes = request.ComplianceNotes.Trim();
        entity.UpdatedBy = entity.VerifiedBy;

        await _dbContext.SaveChangesAsync(ct);
        return Result<VendorComplianceDocumentLegacyDto>.Success(MapVendorComplianceDto(entity, DateTime.UtcNow));
    }

    private static VendorComplianceDocumentLegacyDto MapVendorComplianceDto(VendorComplianceDocumentRecord r, DateTime utcNow) => new(
        r.Id,
        r.CompanyId,
        r.VendorId,
        r.VendorName,
        r.VendorRfc,
        r.DocumentType,
        r.DocumentFolio,
        r.FileName,
        r.Sha256Hash,
        r.IssueDateUtc,
        r.ExpiryDateUtc,
        r.ExpiryDateUtc < utcNow,
        r.VerificationStatus,
        r.VerifiedBy,
        r.ComplianceNotes);
}
