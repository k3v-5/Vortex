using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using Vortex.Application.Dtos;
using Vortex.Application.Services;
using Vortex.Application.Tenancy;
using Vortex.Common.Results;
using Vortex.Domain.Entities;
using Vortex.Domain.Policies;
using Vortex.Infrastructure.Data;
using Vortex.Infrastructure.Tenancy;

namespace Vortex.Infrastructure.Services;

public partial class IsoQualityDocumentService : IIsoQualityDocumentService
{
    private readonly VortexDbContext _db;
    private readonly IEnumerable<IIsoDocumentManagementPolicy> _policies;
    private readonly ILogger<IsoQualityDocumentService> _logger;
    private readonly ITenantPolicyProvider? _policyProvider;

    public IsoQualityDocumentService(
        VortexDbContext db,
        IEnumerable<IIsoDocumentManagementPolicy> policies,
        ILogger<IsoQualityDocumentService> logger,
        ITenantPolicyProvider? policyProvider = null)
    {
        _db = db;
        _policies = policies;
        _logger = logger;
        _policyProvider = policyProvider;
    }

    private IIsoDocumentManagementPolicy GetPolicy(int companyId)
    {
        var resolved = _policyProvider?.GetPolicy<IIsoDocumentManagementPolicy>(companyId);
        if (resolved != null) return resolved;

        bool isSpecialized = TenantPolicyProvider.ResolveIsStrictFromDb<IIsoDocumentManagementPolicy>(_db, companyId);
        return TenantPolicyDefaults.ResolveFromCollection(_policies, companyId, p => p.CompanyId, isSpecialized)
               ?? new DefaultIsoDocumentPolicy();
    }

    public async Task<Result<IsoQualityKpisDto>> GetKpisAsync(int? companyId = null, CancellationToken ct = default)
    {
        try
        {
            var queryDocs = _db.IsoQualityDocuments.AsNoTracking();
            var queryCopies = _db.IsoUncontrolledCopyLogs.AsNoTracking();
            var queryTripDocs = _db.TripDocumentRecords.AsNoTracking();

            if (companyId.HasValue && companyId.Value > 0)
            {
                queryDocs = queryDocs.Where(d => d.CompanyId == companyId.Value);
                queryCopies = queryCopies.Where(c => c.CompanyId == companyId.Value);
                queryTripDocs = queryTripDocs.Where(t => t.CompanyId == companyId.Value);
            }

            var totalActive = await queryDocs.CountAsync(d => d.Status == "Vigente" || d.Status == "Aprobado", ct);
            var pendingReviews = await queryDocs.CountAsync(
                d => d.NextReviewDate.HasValue && d.NextReviewDate.Value <= DateTime.UtcNow.AddDays(30), ct);
            var obsoleteCount = await queryDocs.CountAsync(d => d.Status == "Obsoleto", ct);
            var copiesCount = await queryCopies.CountAsync(ct);

            var today = DateTime.UtcNow.Date;
            var validatedToday = await queryTripDocs.CountAsync(
                t => t.IsValidated && t.ValidationDate.HasValue && t.ValidationDate.Value >= today, ct);
            var blockedDispatch = await queryTripDocs.CountAsync(t => t.IsRequiredForDispatch && !t.IsValidated, ct);

            var totalDocs = totalActive + obsoleteCount;
            var complianceRate = totalDocs > 0
                ? Math.Round(((decimal)totalActive / totalDocs) * 100m, 2)
                : 100.00m;

            var kpis = new IsoQualityKpisDto(
                TotalActiveDocuments: totalActive,
                PendingReviewsCount: pendingReviews,
                ObsoleteDocumentsCount: obsoleteCount,
                UncontrolledCopiesIssued: copiesCount,
                ValidatedTripDocumentsToday: validatedToday,
                BlockedDispatchCount: blockedDispatch,
                DocumentComplianceRatePercentage: complianceRate
            );

            return Result<IsoQualityKpisDto>.Success(kpis);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error calculando KPIs de Gestión Documental ISO");
            return Result<IsoQualityKpisDto>.Failure($"Error al calcular KPIs: {ex.Message}");
        }
    }

    public async Task<Result<IReadOnlyList<IsoQualityDocumentDto>>> GetDocumentsAsync(
        int? companyId = null, string? status = null, string? search = null, CancellationToken ct = default)
    {
        try
        {
            var query = _db.IsoQualityDocuments.AsNoTracking();

            if (companyId.HasValue && companyId.Value > 0)
                query = query.Where(d => d.CompanyId == companyId.Value);

            if (!string.IsNullOrWhiteSpace(status))
                query = query.Where(d => d.Status == status);

            if (!string.IsNullOrWhiteSpace(search))
            {
                var term = search.Trim().ToLower();
                query = query.Where(d =>
                    d.DocumentCode.ToLower().Contains(term) ||
                    d.Title.ToLower().Contains(term) ||
                    d.DocumentTypeName.ToLower().Contains(term));
            }

            var list = await query
                .OrderBy(d => d.DocumentCode)
                .Select(d => new IsoQualityDocumentDto(
                    d.Id,
                    d.CompanyId,
                    d.DocumentCode,
                    d.Title,
                    d.HierarchyLevel,
                    d.DocumentTypeId,
                    d.DocumentTypeName,
                    d.ResponsibleDepartmentId,
                    d.DepartmentName,
                    d.ResponsibleAuthor,
                    d.ResponsibleReviewer,
                    d.ResponsibleApprover,
                    d.RevisionNumber,
                    d.ReleaseDate,
                    d.EffectiveDate,
                    d.ExpirationDate,
                    d.NextReviewDate,
                    d.LocationArea,
                    d.RetentionPolicyId,
                    d.RetentionPolicyName,
                    d.FileName,
                    d.FileExtension,
                    d.FilePath,
                    d.FileSizeBytes,
                    d.FileHashSha256,
                    d.Status
                ))
                .ToListAsync(ct);

            return Result<IReadOnlyList<IsoQualityDocumentDto>>.Success(list);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error consultando documentos ISO");
            return Result<IReadOnlyList<IsoQualityDocumentDto>>.Failure($"Error consultando documentos: {ex.Message}");
        }
    }

    public async Task<Result<IsoQualityDocumentDto>> GetDocumentByIdAsync(int id, CancellationToken ct = default)
    {
        try
        {
            var d = await _db.IsoQualityDocuments.AsNoTracking().FirstOrDefaultAsync(x => x.Id == id, ct);
            if (d == null) return Result<IsoQualityDocumentDto>.Failure("Documento ISO no encontrado.");

            var dto = new IsoQualityDocumentDto(
                d.Id,
                d.CompanyId,
                d.DocumentCode,
                d.Title,
                d.HierarchyLevel,
                d.DocumentTypeId,
                d.DocumentTypeName,
                d.ResponsibleDepartmentId,
                d.DepartmentName,
                d.ResponsibleAuthor,
                d.ResponsibleReviewer,
                d.ResponsibleApprover,
                d.RevisionNumber,
                d.ReleaseDate,
                d.EffectiveDate,
                d.ExpirationDate,
                d.NextReviewDate,
                d.LocationArea,
                d.RetentionPolicyId,
                d.RetentionPolicyName,
                d.FileName,
                d.FileExtension,
                d.FilePath,
                d.FileSizeBytes,
                d.FileHashSha256,
                d.Status
            );

            return Result<IsoQualityDocumentDto>.Success(dto);
        }
        catch (Exception ex)
        {
            return Result<IsoQualityDocumentDto>.Failure($"Error obteniendo documento: {ex.Message}");
        }
    }
}
