using System;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Vortex.Application.Features.PodDocumentControl.Dtos;
using Vortex.Common.Results;
using Vortex.Domain.Entities;
using Vortex.Domain.Policies;

namespace Vortex.Infrastructure.Services;

public partial class PodDocumentControlService
{
    public async Task<Result<TripDocumentPackageDto>> ReleasePackageForBillingAsync(int packageId, ReleasePackageForBillingPayload payload, CancellationToken ct = default)
    {
        var validation = await _releaseValidator.ValidateAsync(payload, ct);
        if (!validation.IsValid)
        {
            return Result<TripDocumentPackageDto>.Failure(string.Join("; ", validation.Errors.Select(e => e.ErrorMessage)));
        }

        int companyId = GetCurrentCompanyId();
        var package = await _dbContext.TripDocumentPackages
            .Include(p => p.ProofDocuments)
            .FirstOrDefaultAsync(p => p.Id == packageId && p.CompanyId == companyId, ct);

        if (package == null)
        {
            return Result<TripDocumentPackageDto>.Failure("No se encontró el expediente documental de viaje especificado.");
        }

        var proofs = package.ProofDocuments.Where(p => !p.IsDeleted).ToList();
        var requirements = await _dbContext.ClientDocumentRequirements
            .Where(r => r.CompanyId == companyId && r.ClientId == package.ClientId && r.IsActive)
            .ToListAsync(ct);

        var policy = _policyProvider.GetPolicy<IPodDocumentControlPolicy>(companyId);
        var releaseEvaluation = policy.CanReleaseForBilling(package, proofs, requirements);

        if (!releaseEvaluation.CanRelease)
        {
            return Result<TripDocumentPackageDto>.Failure($"[Rechazo de Mesa de Control] {releaseEvaluation.Reason}");
        }

        package.Status = DocumentPackageStatus.LIBERADO_MESA_CONTROL;
        package.IsReleasedForBilling = true;
        package.ReleasedAtUtc = DateTime.UtcNow;
        package.ReleasedBy = payload.ReleasedBy;
        package.BillingFolio = payload.BillingFolio;
        if (!string.IsNullOrEmpty(payload.Notes))
        {
            package.Notes = string.IsNullOrEmpty(package.Notes) ? payload.Notes : $"{package.Notes} | {payload.Notes}";
        }
        package.UpdatedAtUtc = DateTime.UtcNow;

        var audit = new DocumentAuditRecord
        {
            CompanyId = companyId,
            TripDocumentPackageId = package.Id,
            Action = "LIBERADO_FACTURACION",
            PerformedBy = payload.ReleasedBy,
            Comments = $"Expediente liberado formalmente para facturación y cuentas por cobrar. Folio Factura: {payload.BillingFolio ?? "PENDIENTE"}. {releaseEvaluation.Reason}",
            PreviousStatus = DocumentPackageStatus.APROBADO_PARA_FACTURAR.ToString(),
            NewStatus = DocumentPackageStatus.LIBERADO_MESA_CONTROL.ToString(),
            EventTimestampUtc = DateTime.UtcNow
        };
        _dbContext.DocumentAuditRecords.Add(audit);

        await _dbContext.SaveChangesAsync(ct);
        return Result<TripDocumentPackageDto>.Success(MapToDto(package));
    }

    public async Task<Result<ClientDocumentRequirementDto>> ConfigureClientRequirementAsync(ConfigureClientRequirementPayload payload, CancellationToken ct = default)
    {
        var validation = await _clientReqValidator.ValidateAsync(payload, ct);
        if (!validation.IsValid)
        {
            return Result<ClientDocumentRequirementDto>.Failure(string.Join("; ", validation.Errors.Select(e => e.ErrorMessage)));
        }

        int companyId = GetCurrentCompanyId();
        var existing = await _dbContext.ClientDocumentRequirements
            .FirstOrDefaultAsync(r => r.CompanyId == companyId && r.ClientId == payload.ClientId && r.DocumentType == payload.DocumentType, ct);

        if (existing != null)
        {
            existing.ClientName = payload.ClientName;
            existing.AgreementFolio = payload.AgreementFolio;
            existing.RequirementName = payload.RequirementName;
            existing.IsMandatoryForBilling = payload.IsMandatoryForBilling;
            existing.RequiresOriginalPhysicalCopy = payload.RequiresOriginalPhysicalCopy;
            existing.PhysicalCopiesCount = payload.PhysicalCopiesCount;
            existing.MaxDeliveryWindowHours = payload.MaxDeliveryWindowHours;
            existing.RequiresCustomerSeal = payload.RequiresCustomerSeal;
            existing.RequiresSignature = payload.RequiresSignature;
            existing.IsActive = payload.IsActive;
            existing.UpdatedAtUtc = DateTime.UtcNow;

            await _dbContext.SaveChangesAsync(ct);
            return Result<ClientDocumentRequirementDto>.Success(MapToReqDto(existing));
        }

        var req = new ClientDocumentRequirement
        {
            CompanyId = companyId,
            ClientId = payload.ClientId,
            ClientName = payload.ClientName,
            AgreementFolio = payload.AgreementFolio,
            DocumentType = payload.DocumentType,
            RequirementName = payload.RequirementName,
            IsMandatoryForBilling = payload.IsMandatoryForBilling,
            RequiresOriginalPhysicalCopy = payload.RequiresOriginalPhysicalCopy,
            PhysicalCopiesCount = payload.PhysicalCopiesCount,
            MaxDeliveryWindowHours = payload.MaxDeliveryWindowHours,
            RequiresCustomerSeal = payload.RequiresCustomerSeal,
            RequiresSignature = payload.RequiresSignature,
            IsActive = payload.IsActive,
            CreatedAtUtc = DateTime.UtcNow,
            CreatedBy = "system"
        };

        _dbContext.ClientDocumentRequirements.Add(req);
        await _dbContext.SaveChangesAsync(ct);
        return Result<ClientDocumentRequirementDto>.Success(MapToReqDto(req));
    }

    public async Task<Result<DocumentAttachmentGroupDto>> ManageAttachmentGroupAsync(ManageAttachmentGroupPayload payload, CancellationToken ct = default)
    {
        var validation = await _groupValidator.ValidateAsync(payload, ct);
        if (!validation.IsValid)
        {
            return Result<DocumentAttachmentGroupDto>.Failure(string.Join("; ", validation.Errors.Select(e => e.ErrorMessage)));
        }

        int companyId = GetCurrentCompanyId();
        var existing = await _dbContext.DocumentAttachmentGroups
            .FirstOrDefaultAsync(g => g.CompanyId == companyId && g.GroupCode == payload.GroupCode, ct);

        if (existing != null)
        {
            existing.GroupName = payload.GroupName;
            existing.Description = payload.Description;
            existing.AppliesTo = payload.AppliesTo;
            existing.IsActive = payload.IsActive;
            existing.UpdatedAtUtc = DateTime.UtcNow;

            await _dbContext.SaveChangesAsync(ct);
            return Result<DocumentAttachmentGroupDto>.Success(MapToGroupDto(existing));
        }

        var group = new DocumentAttachmentGroup
        {
            CompanyId = companyId,
            GroupCode = payload.GroupCode,
            GroupName = payload.GroupName,
            Description = payload.Description,
            AppliesTo = payload.AppliesTo,
            IsActive = payload.IsActive,
            CreatedAtUtc = DateTime.UtcNow,
            CreatedBy = "system"
        };

        _dbContext.DocumentAttachmentGroups.Add(group);
        await _dbContext.SaveChangesAsync(ct);
        return Result<DocumentAttachmentGroupDto>.Success(MapToGroupDto(group));
    }
}
