using System;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using FluentValidation;
using Microsoft.EntityFrameworkCore;
using Vortex.Application.Features.PodDocumentControl.Dtos;
using Vortex.Application.Features.PodDocumentControl.Services;
using Vortex.Application.Tenancy;
using Vortex.Common.Results;
using Vortex.Domain.Entities;
using Vortex.Domain.Policies;
using Vortex.Infrastructure.Data;

namespace Vortex.Infrastructure.Services;

public partial class PodDocumentControlService : IPodDocumentControlService
{
    private readonly VortexDbContext _dbContext;
    private readonly ITenantContext _tenantContext;
    private readonly ITenantPolicyProvider _policyProvider;
    private readonly IValidator<CreateOrUpdatePackagePayload> _packageValidator;
    private readonly IValidator<UploadProofDocumentPayload> _uploadValidator;
    private readonly IValidator<ValidateProofDocumentPayload> _validateValidator;
    private readonly IValidator<ReleasePackageForBillingPayload> _releaseValidator;
    private readonly IValidator<ConfigureClientRequirementPayload> _clientReqValidator;
    private readonly IValidator<ManageAttachmentGroupPayload> _groupValidator;

    public PodDocumentControlService(
        VortexDbContext dbContext,
        ITenantContext tenantContext,
        ITenantPolicyProvider policyProvider,
        IValidator<CreateOrUpdatePackagePayload> packageValidator,
        IValidator<UploadProofDocumentPayload> uploadValidator,
        IValidator<ValidateProofDocumentPayload> validateValidator,
        IValidator<ReleasePackageForBillingPayload> releaseValidator,
        IValidator<ConfigureClientRequirementPayload> clientReqValidator,
        IValidator<ManageAttachmentGroupPayload> groupValidator)
    {
        _dbContext = dbContext;
        _tenantContext = tenantContext;
        _policyProvider = policyProvider;
        _packageValidator = packageValidator;
        _uploadValidator = uploadValidator;
        _validateValidator = validateValidator;
        _releaseValidator = releaseValidator;
        _clientReqValidator = clientReqValidator;
        _groupValidator = groupValidator;
    }

    private int GetCurrentCompanyId() => _tenantContext.CurrentCompanyId > 0 ? _tenantContext.CurrentCompanyId : 1;

    public async Task<Result<TripDocumentPackageDto>> CreateOrUpdatePackageAsync(CreateOrUpdatePackagePayload payload, CancellationToken ct = default)
    {
        var validation = await _packageValidator.ValidateAsync(payload, ct);
        if (!validation.IsValid)
        {
            return Result<TripDocumentPackageDto>.Failure(string.Join("; ", validation.Errors.Select(e => e.ErrorMessage)));
        }

        int companyId = GetCurrentCompanyId();

        var existing = await _dbContext.TripDocumentPackages
            .FirstOrDefaultAsync(p => p.CompanyId == companyId && p.TripFolio == payload.TripFolio, ct);

        if (existing != null)
        {
            existing.AssignmentOrderFolio = payload.AssignmentOrderFolio;
            existing.ClientId = payload.ClientId;
            existing.ClientName = payload.ClientName;
            existing.Origin = payload.Origin;
            existing.Destination = payload.Destination;
            existing.DriverName = payload.DriverName;
            existing.TractorNumber = payload.TractorNumber;
            existing.DeliveryDateUtc = payload.DeliveryDateUtc ?? existing.DeliveryDateUtc;
            existing.Notes = payload.Notes;
            existing.UpdatedAtUtc = DateTime.UtcNow;

            await _dbContext.SaveChangesAsync(ct);
            return Result<TripDocumentPackageDto>.Success(MapToDto(existing));
        }

        int reqCount = await _dbContext.ClientDocumentRequirements
            .CountAsync(r => r.CompanyId == companyId && r.ClientId == payload.ClientId && r.IsActive && r.IsMandatoryForBilling, ct);

        int totalRequired = reqCount > 0 ? reqCount : 2; 
        int packageCount = await _dbContext.TripDocumentPackages.CountAsync(p => p.CompanyId == companyId, ct);
        string folio = $"EXP-{DateTime.UtcNow:yyyyMMdd}-{(packageCount + 1):D4}";

        var package = new TripDocumentPackage
        {
            CompanyId = companyId,
            Folio = folio,
            TripFolio = payload.TripFolio,
            AssignmentOrderFolio = payload.AssignmentOrderFolio,
            ClientId = payload.ClientId,
            ClientName = payload.ClientName,
            Origin = payload.Origin,
            Destination = payload.Destination,
            DriverName = payload.DriverName,
            TractorNumber = payload.TractorNumber,
            Status = DocumentPackageStatus.PENDIENTE,
            DeliveryDateUtc = payload.DeliveryDateUtc ?? DateTime.UtcNow,
            TotalRequiredDocuments = totalRequired,
            UploadedDocumentsCount = 0,
            ValidatedDocumentsCount = 0,
            Notes = payload.Notes,
            CreatedAtUtc = DateTime.UtcNow,
            CreatedBy = "system"
        };

        _dbContext.TripDocumentPackages.Add(package);
        await _dbContext.SaveChangesAsync(ct);

        var audit = new DocumentAuditRecord
        {
            CompanyId = companyId,
            TripDocumentPackageId = package.Id,
            Action = "APERTURA_EXPEDIENTE",
            PerformedBy = "system",
            Comments = $"Apertura de expediente digital {folio} para bitácora {payload.TripFolio}.",
            PreviousStatus = "N/A",
            NewStatus = DocumentPackageStatus.PENDIENTE.ToString(),
            EventTimestampUtc = DateTime.UtcNow
        };
        _dbContext.DocumentAuditRecords.Add(audit);
        await _dbContext.SaveChangesAsync(ct);

        return Result<TripDocumentPackageDto>.Success(MapToDto(package));
    }

    public async Task<Result<DeliveryProofDocumentDto>> UploadProofDocumentAsync(int packageId, UploadProofDocumentPayload payload, CancellationToken ct = default)
    {
        var validation = await _uploadValidator.ValidateAsync(payload, ct);
        if (!validation.IsValid)
        {
            return Result<DeliveryProofDocumentDto>.Failure(string.Join("; ", validation.Errors.Select(e => e.ErrorMessage)));
        }

        int companyId = GetCurrentCompanyId();
        var package = await _dbContext.TripDocumentPackages
            .FirstOrDefaultAsync(p => p.Id == packageId && p.CompanyId == companyId, ct);

        if (package == null)
        {
            return Result<DeliveryProofDocumentDto>.Failure("No se encontró el expediente documental de viaje especificado.");
        }

        var proof = new DeliveryProofDocument
        {
            CompanyId = companyId,
            TripDocumentPackageId = packageId,
            DocumentType = payload.DocumentType,
            CustomDocumentTypeName = payload.CustomDocumentTypeName,
            FileName = payload.FileName,
            FileExtension = payload.FileExtension,
            FileSizeBytes = payload.FileSizeBytes,
            StorageUri = payload.StorageUri,
            Sha256Checksum = payload.Sha256Checksum,
            Status = DocumentValidationStatus.PENDIENTE,
            HasCustomerStamp = payload.HasCustomerStamp,
            HasCustomerSignature = payload.HasCustomerSignature,
            HasPhysicalDocumentReceived = payload.HasPhysicalDocumentReceived,
            PhysicalReceptionDateUtc = payload.HasPhysicalDocumentReceived ? DateTime.UtcNow : null,
            CreatedAtUtc = DateTime.UtcNow,
            CreatedBy = "system"
        };

        _dbContext.DeliveryProofDocuments.Add(proof);
        await _dbContext.SaveChangesAsync(ct);

        int uploadedCount = await _dbContext.DeliveryProofDocuments
            .CountAsync(d => d.TripDocumentPackageId == packageId && !d.IsDeleted, ct);

        package.UploadedDocumentsCount = uploadedCount;
        if (package.Status == DocumentPackageStatus.PENDIENTE)
        {
            package.Status = DocumentPackageStatus.EN_REVISION;
        }
        package.UpdatedAtUtc = DateTime.UtcNow;

        var audit = new DocumentAuditRecord
        {
            CompanyId = companyId,
            TripDocumentPackageId = packageId,
            DeliveryProofDocumentId = proof.Id,
            Action = "CARGA_EVIDENCIA",
            PerformedBy = "system",
            Comments = $"Evidencia {payload.FileName} ({payload.DocumentType}) subida con Integridad {payload.Sha256Checksum[..8]}...",
            PreviousStatus = DocumentPackageStatus.PENDIENTE.ToString(),
            NewStatus = package.Status.ToString(),
            EventTimestampUtc = DateTime.UtcNow
        };
        _dbContext.DocumentAuditRecords.Add(audit);

        await _dbContext.SaveChangesAsync(ct);
        return Result<DeliveryProofDocumentDto>.Success(MapToProofDto(proof));
    }

    public async Task<Result<DeliveryProofDocumentDto>> ValidateProofDocumentAsync(int proofId, ValidateProofDocumentPayload payload, CancellationToken ct = default)
    {
        var validation = await _validateValidator.ValidateAsync(payload, ct);
        if (!validation.IsValid)
        {
            return Result<DeliveryProofDocumentDto>.Failure(string.Join("; ", validation.Errors.Select(e => e.ErrorMessage)));
        }

        int companyId = GetCurrentCompanyId();
        var proof = await _dbContext.DeliveryProofDocuments
            .Include(d => d.TripDocumentPackage)
            .FirstOrDefaultAsync(d => d.Id == proofId && d.CompanyId == companyId, ct);

        if (proof == null)
        {
            return Result<DeliveryProofDocumentDto>.Failure("No se encontró el documento de soporte especificado.");
        }

        var prevStatus = proof.Status;
        proof.Status = payload.Status;
        proof.HasCustomerStamp = payload.HasCustomerStamp;
        proof.HasCustomerSignature = payload.HasCustomerSignature;
        proof.HasPhysicalDocumentReceived = payload.HasPhysicalDocumentReceived;
        if (payload.HasPhysicalDocumentReceived && proof.PhysicalReceptionDateUtc == null)
        {
            proof.PhysicalReceptionDateUtc = DateTime.UtcNow;
        }
        proof.DiscrepancyNotes = payload.DiscrepancyNotes;
        proof.ValidatedAtUtc = DateTime.UtcNow;
        proof.ValidatedBy = payload.ValidatedBy;
        proof.UpdatedAtUtc = DateTime.UtcNow;

        var package = proof.TripDocumentPackage;
        if (package != null)
        {
            var allProofs = await _dbContext.DeliveryProofDocuments
                .Where(d => d.TripDocumentPackageId == package.Id && !d.IsDeleted)
                .ToListAsync(ct);

            int validatedCount = allProofs.Count(p => p.Status == DocumentValidationStatus.VALIDADO);
            package.ValidatedDocumentsCount = validatedCount;

            if (payload.Status == DocumentValidationStatus.RECHAZADO || payload.Status == DocumentValidationStatus.CON_DISCREPANCIA)
            {
                package.Status = DocumentPackageStatus.RECHAZADO;
                package.RejectionReason = payload.DiscrepancyNotes ?? "Documento dictaminado con discrepancia o rechazado.";
            }
            else if (validatedCount >= package.TotalRequiredDocuments && !allProofs.Any(p => p.Status == DocumentValidationStatus.RECHAZADO))
            {
                package.Status = DocumentPackageStatus.APROBADO_PARA_FACTURAR;
                package.RejectionReason = null;
            }
            package.UpdatedAtUtc = DateTime.UtcNow;
        }

        var audit = new DocumentAuditRecord
        {
            CompanyId = companyId,
            TripDocumentPackageId = proof.TripDocumentPackageId,
            DeliveryProofDocumentId = proof.Id,
            Action = payload.Status == DocumentValidationStatus.VALIDADO ? "DICTAMEN_APROBADO" : "DICTAMEN_RECHAZADO",
            PerformedBy = payload.ValidatedBy,
            Comments = $"Documento {proof.FileName} evaluado a estatus {payload.Status}. Notas: {payload.DiscrepancyNotes ?? "Ninguna"}",
            PreviousStatus = prevStatus.ToString(),
            NewStatus = payload.Status.ToString(),
            EventTimestampUtc = DateTime.UtcNow
        };
        _dbContext.DocumentAuditRecords.Add(audit);

        await _dbContext.SaveChangesAsync(ct);
        return Result<DeliveryProofDocumentDto>.Success(MapToProofDto(proof));
    }
}
