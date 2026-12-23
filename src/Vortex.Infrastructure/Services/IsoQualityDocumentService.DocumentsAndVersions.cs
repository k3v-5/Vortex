using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.Json;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using Vortex.Application.Dtos;
using Vortex.Common.Results;
using Vortex.Domain.Entities;

namespace Vortex.Infrastructure.Services;

public partial class IsoQualityDocumentService
{
    public async Task<Result<IsoQualityDocumentDto>> CreateDocumentAsync(
        CreateIsoQualityDocumentRequest request, int companyId, string user, CancellationToken ct = default)
    {
        try
        {
            var policy = GetPolicy(companyId);
            var release = request.ReleaseDate ?? DateTime.UtcNow;
            var nextReview = policy.CalculateNextReviewDate(release, request.DocumentTypeName);
            var hash = policy.ComputeDocumentIntegrityHash($"{companyId}|{request.DocumentCode}|{request.Title}|rev1|{release:O}");

            var doc = new IsoQualityDocument
            {
                CompanyId = companyId,
                DocumentCode = request.DocumentCode,
                Title = request.Title,
                HierarchyLevel = request.HierarchyLevel,
                DocumentTypeId = request.DocumentTypeId,
                DocumentTypeName = request.DocumentTypeName,
                ResponsibleDepartmentId = request.ResponsibleDepartmentId,
                DepartmentName = request.DepartmentName,
                ResponsibleAuthor = request.ResponsibleAuthor,
                ResponsibleReviewer = request.ResponsibleReviewer,
                ResponsibleApprover = request.ResponsibleApprover,
                RevisionNumber = 1,
                ReleaseDate = release,
                EffectiveDate = release,
                NextReviewDate = nextReview,
                LocationArea = request.LocationArea,
                RetentionPolicyId = request.RetentionPolicyId,
                RetentionPolicyName = request.RetentionPolicyName,
                FileName = request.FileName,
                FileExtension = request.FileExtension,
                FilePath = $"/vault/iso/{companyId}/{request.DocumentCode}_rev1{request.FileExtension}",
                FileSizeBytes = 1048576,
                FileHashSha256 = hash,
                Status = "Vigente",
                CreatedBy = user,
                CreatedAtUtc = DateTime.UtcNow
            };

            _db.IsoQualityDocuments.Add(doc);

            var audit = new IsoQualityAuditLog
            {
                CompanyId = companyId,
                ActionType = "EMISION",
                EntityName = nameof(IsoQualityDocument),
                EntityKey = request.DocumentCode,
                PerformedBy = user,
                DetailsJson = JsonSerializer.Serialize(new { request.DocumentCode, request.Title, Revision = 1, nextReview }),
                IntegrityHash = hash
            };
            _db.IsoQualityAuditLogs.Add(audit);

            await _db.SaveChangesAsync(ct);

            return await GetDocumentByIdAsync(doc.Id, ct);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error creando documento ISO");
            return Result<IsoQualityDocumentDto>.Failure($"Error al crear documento ISO: {ex.Message}");
        }
    }

    public async Task<Result<IsoQualityDocumentDto>> ReviseDocumentAsync(
        int id, int newRevision, string user, CancellationToken ct = default)
    {
        try
        {
            var doc = await _db.IsoQualityDocuments.FirstOrDefaultAsync(x => x.Id == id, ct);
            if (doc == null) return Result<IsoQualityDocumentDto>.Failure("Documento no encontrado.");

            var policy = GetPolicy(doc.CompanyId);
            doc.RevisionNumber = newRevision;
            doc.EffectiveDate = DateTime.UtcNow;
            doc.NextReviewDate = policy.CalculateNextReviewDate(DateTime.UtcNow, doc.DocumentTypeName);
            doc.UpdatedAtUtc = DateTime.UtcNow;
            doc.UpdatedBy = user;
            doc.FileHashSha256 = policy.ComputeDocumentIntegrityHash($"{doc.CompanyId}|{doc.DocumentCode}|rev{newRevision}|{DateTime.UtcNow:O}");

            var audit = new IsoQualityAuditLog
            {
                CompanyId = doc.CompanyId,
                ActionType = "REVISION",
                EntityName = nameof(IsoQualityDocument),
                EntityKey = doc.DocumentCode,
                PerformedBy = user,
                DetailsJson = JsonSerializer.Serialize(new { doc.DocumentCode, NewRevision = newRevision, doc.NextReviewDate }),
                IntegrityHash = doc.FileHashSha256
            };
            _db.IsoQualityAuditLogs.Add(audit);

            await _db.SaveChangesAsync(ct);

            return await GetDocumentByIdAsync(doc.Id, ct);
        }
        catch (Exception ex)
        {
            return Result<IsoQualityDocumentDto>.Failure($"Error al revisar documento: {ex.Message}");
        }
    }

    public async Task<Result<IReadOnlyList<IsoRetentionPolicyDto>>> GetRetentionPoliciesAsync(int? companyId = null, CancellationToken ct = default)
    {
        try
        {
            var query = _db.IsoDocumentRetentionPolicies.AsNoTracking();
            if (companyId.HasValue && companyId.Value > 0)
                query = query.Where(p => p.CompanyId == companyId.Value);

            var list = await query
                .OrderBy(p => p.PolicyCode)
                .Select(p => new IsoRetentionPolicyDto(
                    p.Id, p.CompanyId, p.PolicyCode, p.PolicyName, p.Description,
                    p.ActiveArchiveYears, p.InactiveArchiveYears, p.FinalDispositionMethod, p.LegalBasis, p.Status))
                .ToListAsync(ct);

            return Result<IReadOnlyList<IsoRetentionPolicyDto>>.Success(list);
        }
        catch (Exception ex)
        {
            return Result<IReadOnlyList<IsoRetentionPolicyDto>>.Failure($"Error: {ex.Message}");
        }
    }

    public async Task<Result<IsoRetentionPolicyDto>> CreateRetentionPolicyAsync(
        CreateRetentionPolicyRequest request, int companyId, string user, CancellationToken ct = default)
    {
        try
        {
            var policy = new IsoDocumentRetentionPolicy
            {
                CompanyId = companyId,
                PolicyCode = request.PolicyCode,
                PolicyName = request.PolicyName,
                Description = request.Description,
                ActiveArchiveYears = request.ActiveArchiveYears,
                InactiveArchiveYears = request.InactiveArchiveYears,
                FinalDispositionMethod = request.FinalDispositionMethod,
                LegalBasis = request.LegalBasis,
                Status = "Activo",
                CreatedBy = user,
                CreatedAtUtc = DateTime.UtcNow
            };

            _db.IsoDocumentRetentionPolicies.Add(policy);
            await _db.SaveChangesAsync(ct);

            var dto = new IsoRetentionPolicyDto(
                policy.Id, policy.CompanyId, policy.PolicyCode, policy.PolicyName, policy.Description,
                policy.ActiveArchiveYears, policy.InactiveArchiveYears, policy.FinalDispositionMethod, policy.LegalBasis, policy.Status);

            return Result<IsoRetentionPolicyDto>.Success(dto);
        }
        catch (Exception ex)
        {
            return Result<IsoRetentionPolicyDto>.Failure($"Error al crear política de retención: {ex.Message}");
        }
    }

    public async Task<Result<IReadOnlyList<IsoDocumentTypeDto>>> GetDocumentTypesAsync(int? companyId = null, CancellationToken ct = default)
    {
        try
        {
            var query = _db.IsoDocumentTypeCatalogs.AsNoTracking();
            if (companyId.HasValue && companyId.Value > 0)
                query = query.Where(t => t.CompanyId == companyId.Value);

            var list = await query
                .OrderBy(t => t.HierarchyRank)
                .Select(t => new IsoDocumentTypeDto(
                    t.Id, t.CompanyId, t.TypeCode, t.TypeName, t.Description, t.HierarchyRank, t.MandatoryApprovalFlow, t.Status))
                .ToListAsync(ct);

            return Result<IReadOnlyList<IsoDocumentTypeDto>>.Success(list);
        }
        catch (Exception ex)
        {
            return Result<IReadOnlyList<IsoDocumentTypeDto>>.Failure($"Error: {ex.Message}");
        }
    }

    public async Task<Result<IsoDocumentTypeDto>> CreateDocumentTypeAsync(
        CreateIsoDocumentTypeRequest request, int companyId, string user, CancellationToken ct = default)
    {
        try
        {
            var type = new IsoDocumentTypeCatalog
            {
                CompanyId = companyId,
                TypeCode = request.TypeCode,
                TypeName = request.TypeName,
                Description = request.Description,
                HierarchyRank = request.HierarchyRank,
                MandatoryApprovalFlow = request.MandatoryApprovalFlow,
                Status = "Activo",
                CreatedBy = user,
                CreatedAtUtc = DateTime.UtcNow
            };

            _db.IsoDocumentTypeCatalogs.Add(type);
            await _db.SaveChangesAsync(ct);

            var dto = new IsoDocumentTypeDto(
                type.Id, type.CompanyId, type.TypeCode, type.TypeName, type.Description, type.HierarchyRank, type.MandatoryApprovalFlow, type.Status);

            return Result<IsoDocumentTypeDto>.Success(dto);
        }
        catch (Exception ex)
        {
            return Result<IsoDocumentTypeDto>.Failure($"Error al crear tipo de documento: {ex.Message}");
        }
    }

    public async Task<Result<IReadOnlyList<IsoHierarchyDto>>> GetHierarchiesAsync(int? companyId = null, CancellationToken ct = default)
    {
        try
        {
            var query = _db.IsoDocumentHierarchies.AsNoTracking();
            if (companyId.HasValue && companyId.Value > 0)
                query = query.Where(h => h.CompanyId == companyId.Value);

            var list = await query
                .OrderBy(h => h.HierarchyCode)
                .Select(h => new IsoHierarchyDto(
                    h.Id, h.CompanyId, h.HierarchyCode, h.LevelName, h.Description, h.ProcessArea, h.Status))
                .ToListAsync(ct);

            return Result<IReadOnlyList<IsoHierarchyDto>>.Success(list);
        }
        catch (Exception ex)
        {
            return Result<IReadOnlyList<IsoHierarchyDto>>.Failure($"Error: {ex.Message}");
        }
    }

    public async Task<Result<IsoHierarchyDto>> CreateHierarchyAsync(
        CreateHierarchyRequest request, int companyId, string user, CancellationToken ct = default)
    {
        try
        {
            var h = new IsoDocumentHierarchy
            {
                CompanyId = companyId,
                HierarchyCode = request.HierarchyCode,
                LevelName = request.LevelName,
                Description = request.Description,
                ProcessArea = request.ProcessArea,
                Status = "Activo",
                CreatedBy = user,
                CreatedAtUtc = DateTime.UtcNow
            };

            _db.IsoDocumentHierarchies.Add(h);
            await _db.SaveChangesAsync(ct);

            var dto = new IsoHierarchyDto(h.Id, h.CompanyId, h.HierarchyCode, h.LevelName, h.Description, h.ProcessArea, h.Status);
            return Result<IsoHierarchyDto>.Success(dto);
        }
        catch (Exception ex)
        {
            return Result<IsoHierarchyDto>.Failure($"Error: {ex.Message}");
        }
    }
}
