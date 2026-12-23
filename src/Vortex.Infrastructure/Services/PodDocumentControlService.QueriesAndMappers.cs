using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Vortex.Application.Features.PodDocumentControl.Dtos;
using Vortex.Common.Results;
using Vortex.Domain.Entities;

namespace Vortex.Infrastructure.Services;

public partial class PodDocumentControlService
{
    public async Task<Result<IReadOnlyList<TripDocumentPackageDto>>> GetPackagesAsync(DocumentPackageStatus? status = null, int? clientId = null, CancellationToken ct = default)
    {
        int companyId = GetCurrentCompanyId();
        var query = _dbContext.TripDocumentPackages
            .Where(p => p.CompanyId == companyId && !p.IsDeleted);

        if (status.HasValue)
        {
            query = query.Where(p => p.Status == status.Value);
        }

        if (clientId.HasValue)
        {
            query = query.Where(p => p.ClientId == clientId.Value);
        }

        var list = await query
            .OrderByDescending(p => p.CreatedAtUtc)
            .Take(100)
            .ToListAsync(ct);

        return Result<IReadOnlyList<TripDocumentPackageDto>>.Success(list.Select(MapToDto).ToList());
    }

    public async Task<Result<TripDocumentPackageDetailDto>> GetPackageDetailAsync(int packageId, CancellationToken ct = default)
    {
        int companyId = GetCurrentCompanyId();
        var package = await _dbContext.TripDocumentPackages
            .Include(p => p.ProofDocuments)
            .Include(p => p.AuditRecords)
            .FirstOrDefaultAsync(p => p.Id == packageId && p.CompanyId == companyId, ct);

        if (package == null)
        {
            return Result<TripDocumentPackageDetailDto>.Failure("No se encontró el expediente documental de viaje especificado.");
        }

        var clientRequirements = await _dbContext.ClientDocumentRequirements
            .Where(r => r.CompanyId == companyId && r.ClientId == package.ClientId && r.IsActive)
            .ToListAsync(ct);

        var detail = new TripDocumentPackageDetailDto(
            MapToDto(package),
            package.ProofDocuments.Where(p => !p.IsDeleted).Select(MapToProofDto).ToList(),
            clientRequirements.Select(MapToReqDto).ToList(),
            package.AuditRecords.OrderByDescending(a => a.EventTimestampUtc).Select(MapToAuditDto).ToList()
        );

        return Result<TripDocumentPackageDetailDto>.Success(detail);
    }

    public async Task<Result<IReadOnlyList<ClientDocumentRequirementDto>>> GetClientRequirementsAsync(int? clientId = null, CancellationToken ct = default)
    {
        int companyId = GetCurrentCompanyId();
        var query = _dbContext.ClientDocumentRequirements
            .Where(r => r.CompanyId == companyId && !r.IsDeleted);

        if (clientId.HasValue)
        {
            query = query.Where(r => r.ClientId == clientId.Value);
        }

        var list = await query
            .OrderBy(r => r.ClientName)
            .ThenBy(r => r.RequirementName)
            .ToListAsync(ct);

        return Result<IReadOnlyList<ClientDocumentRequirementDto>>.Success(list.Select(MapToReqDto).ToList());
    }

    public async Task<Result<IReadOnlyList<DocumentAttachmentGroupDto>>> GetAttachmentGroupsAsync(CancellationToken ct = default)
    {
        int companyId = GetCurrentCompanyId();
        var list = await _dbContext.DocumentAttachmentGroups
            .Where(g => g.CompanyId == companyId && !g.IsDeleted)
            .OrderBy(g => g.GroupName)
            .ToListAsync(ct);

        return Result<IReadOnlyList<DocumentAttachmentGroupDto>>.Success(list.Select(MapToGroupDto).ToList());
    }

    public async Task<Result<PodDocumentSummaryDto>> GetSummaryAsync(CancellationToken ct = default)
    {
        int companyId = GetCurrentCompanyId();

        var packages = await _dbContext.TripDocumentPackages
            .Where(p => p.CompanyId == companyId && !p.IsDeleted)
            .ToListAsync(ct);

        var proofs = await _dbContext.DeliveryProofDocuments
            .Where(d => d.CompanyId == companyId && !d.IsDeleted)
            .ToListAsync(ct);

        int totalPackages = packages.Count;
        int pendingValidation = packages.Count(p => p.Status == DocumentPackageStatus.PENDIENTE || p.Status == DocumentPackageStatus.EN_REVISION);
        int approved = packages.Count(p => p.Status == DocumentPackageStatus.APROBADO_PARA_FACTURAR);
        int rejected = packages.Count(p => p.Status == DocumentPackageStatus.RECHAZADO || p.Status == DocumentPackageStatus.INCOMPLETO);
        int releasedForBilling = packages.Count(p => p.Status == DocumentPackageStatus.LIBERADO_MESA_CONTROL || p.IsReleasedForBilling);

        int totalProofs = proofs.Count;
        var today = DateTime.UtcNow.Date;
        int validatedToday = proofs.Count(p => p.ValidatedAtUtc.HasValue && p.ValidatedAtUtc.Value.Date == today);
        int pendingProofs = proofs.Count(p => p.Status == DocumentValidationStatus.PENDIENTE);

        decimal complianceRate = 0;
        if (totalPackages > 0)
        {
            int compliantPackages = approved + releasedForBilling;
            complianceRate = Math.Round(((decimal)compliantPackages / totalPackages) * 100m, 2);
        }

        var summary = new PodDocumentSummaryDto(
            totalPackages,
            pendingValidation,
            approved,
            rejected,
            releasedForBilling,
            totalProofs,
            validatedToday,
            pendingProofs,
            complianceRate
        );

        return Result<PodDocumentSummaryDto>.Success(summary);
    }

    private static TripDocumentPackageDto MapToDto(TripDocumentPackage p) => new(
        p.Id,
        p.CompanyId,
        p.Folio,
        p.TripFolio,
        p.AssignmentOrderFolio,
        p.ClientId,
        p.ClientName,
        p.Origin,
        p.Destination,
        p.DriverName,
        p.TractorNumber,
        p.Status,
        p.DeliveryDateUtc,
        p.TotalRequiredDocuments,
        p.UploadedDocumentsCount,
        p.ValidatedDocumentsCount,
        p.RejectionReason,
        p.IsReleasedForBilling,
        p.ReleasedAtUtc,
        p.ReleasedBy,
        p.BillingFolio,
        p.Notes,
        p.CreatedAtUtc
    );

    private static DeliveryProofDocumentDto MapToProofDto(DeliveryProofDocument d) => new(
        d.Id,
        d.CompanyId,
        d.TripDocumentPackageId,
        d.DocumentType,
        d.CustomDocumentTypeName,
        d.FileName,
        d.FileExtension,
        d.FileSizeBytes,
        d.StorageUri,
        d.Sha256Checksum,
        d.Status,
        d.HasCustomerStamp,
        d.HasCustomerSignature,
        d.HasPhysicalDocumentReceived,
        d.PhysicalReceptionDateUtc,
        d.DiscrepancyNotes,
        d.ValidatedAtUtc,
        d.ValidatedBy,
        d.CreatedAtUtc
    );

    private static ClientDocumentRequirementDto MapToReqDto(ClientDocumentRequirement r) => new(
        r.Id,
        r.CompanyId,
        r.ClientId,
        r.ClientName,
        r.AgreementFolio,
        r.DocumentType,
        r.RequirementName,
        r.IsMandatoryForBilling,
        r.RequiresOriginalPhysicalCopy,
        r.PhysicalCopiesCount,
        r.MaxDeliveryWindowHours,
        r.RequiresCustomerSeal,
        r.RequiresSignature,
        r.IsActive
    );

    private static DocumentAttachmentGroupDto MapToGroupDto(DocumentAttachmentGroup g) => new(
        g.Id,
        g.CompanyId,
        g.GroupCode,
        g.GroupName,
        g.Description,
        g.AppliesTo,
        g.IsActive
    );

    private static DocumentAuditRecordDto MapToAuditDto(DocumentAuditRecord a) => new(
        a.Id,
        a.CompanyId,
        a.TripDocumentPackageId,
        a.DeliveryProofDocumentId,
        a.Action,
        a.PerformedBy,
        a.Comments,
        a.PreviousStatus,
        a.NewStatus,
        a.EventTimestampUtc
    );
}
