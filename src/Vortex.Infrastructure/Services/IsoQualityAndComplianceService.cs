using System.Text;
using Microsoft.EntityFrameworkCore;
using Vortex.Application.Features.IsoQualityAndCompliance.DTOs;
using Vortex.Application.Features.IsoQualityAndCompliance.Services;
using Vortex.Application.Features.IsoQualityAndCompliance.Validators;
using Vortex.Application.Tenancy;
using Vortex.Common.Results;
using Vortex.Domain.Entities;
using Vortex.Domain.Policies;
using Vortex.Infrastructure.Data;

namespace Vortex.Infrastructure.Services;

public partial class IsoQualityAndComplianceService : IIsoQualityAndComplianceService
{
    private readonly VortexDbContext _context;
    private readonly ITenantPolicyProvider _tenantPolicyProvider;
    private readonly CreateArchiveLocationRequestValidator _archiveLocationValidator;
    private readonly GrantDocumentPermissionRequestValidator _permissionValidator;
    private readonly EstimateDeliveryDateRequestValidator _deliveryDateValidator;
    private readonly CreateVolumetricParameterRequestValidator _volumetricValidator;
    private readonly SaveDynamicControlConfigRequestValidator _dynamicControlValidator;
    private readonly CreateDeliveryLocationQualityRequestValidator _deliveryLocationValidator;
    private readonly IssueUncontrolledPrintedCopyRequestValidator _uncontrolledCopyValidator;

    public IsoQualityAndComplianceService(
        VortexDbContext context,
        ITenantPolicyProvider tenantPolicyProvider)
    {
        _context = context;
        _tenantPolicyProvider = tenantPolicyProvider;
        _archiveLocationValidator = new CreateArchiveLocationRequestValidator();
        _permissionValidator = new GrantDocumentPermissionRequestValidator();
        _deliveryDateValidator = new EstimateDeliveryDateRequestValidator();
        _volumetricValidator = new CreateVolumetricParameterRequestValidator();
        _dynamicControlValidator = new SaveDynamicControlConfigRequestValidator();
        _deliveryLocationValidator = new CreateDeliveryLocationQualityRequestValidator();
        _uncontrolledCopyValidator = new IssueUncontrolledPrintedCopyRequestValidator();
    }

    public async Task<Result<IsoUncontrolledCopyLogDto>> IssueUncontrolledCopyAsync(
        IssueUncontrolledPrintedCopyRequest request,
        string authorizedBy,
        CancellationToken ct = default)
    {
        var validation = await _uncontrolledCopyValidator.ValidateAsync(request, ct);
        if (!validation.IsValid)
            return Result<IsoUncontrolledCopyLogDto>.Failure(string.Join("; ", validation.Errors.Select(e => e.ErrorMessage)));

        var policy = _tenantPolicyProvider.GetPolicy<IIsoQualityAndCompliancePolicy>(request.CompanyId);
        string watermark = policy.IsWatermarkMandatoryForUncontrolledCopies(request.CompanyId)
            ? $"COPIA NO CONTROLADA - USO EXCLUSIVO DE {request.RequesterName.ToUpperInvariant()} - EXPEDIDA: {DateTime.UtcNow:yyyy-MM-dd HH:mm:ss} UTC"
            : "COPIA NO CONTROLADA - VORTEX ERP SGC";

        string rawHash = $"{request.IsoDocumentId}|{request.DocumentCode}|{request.RequesterName}|{DateTime.UtcNow.Ticks}";
        string sha256;
        sha256 = Vortex.Common.Security.AuditDigestHelper.ComputeHexUpper(rawHash);

        var copy = new IsoUncontrolledCopyLog
        {
            CompanyId = request.CompanyId,
            IsoDocumentId = request.IsoDocumentId,
            DocumentCode = request.DocumentCode,
            DocumentTitle = request.DocumentTitle,
            RequesterName = request.RequesterName,
            DepartmentName = request.DepartmentName,
            PurposeReason = request.PurposeReason,
            IssueDate = DateTime.UtcNow,
            WatermarkText = watermark,
            CopiesIssued = request.CopiesIssued,
            AuthorizedBy = string.IsNullOrWhiteSpace(authorizedBy) ? "SISTEMA_CALIDAD_VORTEX" : authorizedBy,
            DigitalSignatureHash = sha256,
            Status = "EMITIDA"
        };

        _context.IsoUncontrolledCopyLogs.Add(copy);
        await _context.SaveChangesAsync(ct);

        return Result<IsoUncontrolledCopyLogDto>.Success(new IsoUncontrolledCopyLogDto(
            copy.Id,
            copy.CompanyId,
            copy.IsoDocumentId,
            copy.DocumentCode,
            copy.DocumentTitle,
            copy.RequesterName,
            copy.DepartmentName,
            copy.PurposeReason,
            copy.IssueDate,
            copy.WatermarkText,
            copy.CopiesIssued,
            copy.AuthorizedBy,
            copy.DigitalSignatureHash,
            copy.Status
        ));
    }

    public async Task<Result<PagedResult<IsoUncontrolledCopyLogDto>>> GetUncontrolledCopiesPagedAsync(
        int companyId,
        int? documentId,
        int pageNumber = 1,
        int pageSize = 20,
        CancellationToken ct = default)
    {
        var query = _context.IsoUncontrolledCopyLogs
            .AsNoTracking()
            .Where(c => companyId == 0 || c.CompanyId == companyId);

        if (documentId.HasValue && documentId.Value > 0)
            query = query.Where(c => c.IsoDocumentId == documentId.Value);

        var totalItems = await query.CountAsync(ct);
        var items = await query
            .OrderByDescending(c => c.IssueDate)
            .Skip((pageNumber - 1) * pageSize)
            .Take(pageSize)
            .Select(c => new IsoUncontrolledCopyLogDto(
                c.Id,
                c.CompanyId,
                c.IsoDocumentId,
                c.DocumentCode,
                c.DocumentTitle,
                c.RequesterName,
                c.DepartmentName,
                c.PurposeReason,
                c.IssueDate,
                c.WatermarkText,
                c.CopiesIssued,
                c.AuthorizedBy,
                c.DigitalSignatureHash,
                c.Status
            ))
            .ToListAsync(ct);

        return Result<PagedResult<IsoUncontrolledCopyLogDto>>.Success(
            new PagedResult<IsoUncontrolledCopyLogDto>(items, totalItems, pageNumber, pageSize));
    }

    public async Task<Result<IsoQualitySummaryKpiDto>> GetIsoQualitySummaryKpiAsync(
        int companyId,
        CancellationToken ct = default)
    {
        int controlledDocs = await _context.IsoQualityDocuments
            .AsNoTracking()
            .Where(d => companyId == 0 || d.CompanyId == companyId)
            .CountAsync(ct);

        int archiveLocations = await _context.IsoDocumentArchiveLocations
            .AsNoTracking()
            .Where(l => companyId == 0 || l.CompanyId == companyId)
            .CountAsync(ct);

        int uncontrolledCopies = await _context.IsoUncontrolledCopyLogs
            .AsNoTracking()
            .Where(c => companyId == 0 || c.CompanyId == companyId)
            .CountAsync(ct);

        var deliveryQuery = _context.QualityDeliveryDateEstimates
            .AsNoTracking()
            .Where(e => companyId == 0 || e.CompanyId == companyId);

        int totalDeliveries = await deliveryQuery.CountAsync(ct);
        int slaCompliantDeliveries = await deliveryQuery.CountAsync(e => e.IsSlaCompliant, ct);
        decimal complianceRate = totalDeliveries > 0
            ? Math.Round((decimal)slaCompliantDeliveries / totalDeliveries * 100m, 2)
            : 100.0m;

        int calibratedTanks = await _context.VolumetricControlParameters
            .AsNoTracking()
            .Where(v => (companyId == 0 || v.CompanyId == companyId) && v.Status == "ACTIVO")
            .CountAsync(ct);

        return Result<IsoQualitySummaryKpiDto>.Success(new IsoQualitySummaryKpiDto(
            controlledDocs,
            archiveLocations,
            uncontrolledCopies,
            slaCompliantDeliveries,
            complianceRate,
            calibratedTanks
        ));
    }
}
