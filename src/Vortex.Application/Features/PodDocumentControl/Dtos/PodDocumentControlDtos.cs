using System;
using System.Collections.Generic;
using Vortex.Domain.Entities;

namespace Vortex.Application.Features.PodDocumentControl.Dtos;

public record TripDocumentPackageDto(
    int Id,
    int CompanyId,
    string Folio,
    string TripFolio,
    string AssignmentOrderFolio,
    int ClientId,
    string ClientName,
    string Origin,
    string Destination,
    string DriverName,
    string TractorNumber,
    DocumentPackageStatus Status,
    DateTime? DeliveryDateUtc,
    int TotalRequiredDocuments,
    int UploadedDocumentsCount,
    int ValidatedDocumentsCount,
    string? RejectionReason,
    bool IsReleasedForBilling,
    DateTime? ReleasedAtUtc,
    string? ReleasedBy,
    string? BillingFolio,
    string? Notes,
    DateTime CreatedAtUtc
);

public record DeliveryProofDocumentDto(
    int Id,
    int CompanyId,
    int TripDocumentPackageId,
    DeliveryProofType DocumentType,
    string CustomDocumentTypeName,
    string FileName,
    string FileExtension,
    long FileSizeBytes,
    string StorageUri,
    string Sha256Checksum,
    DocumentValidationStatus Status,
    bool HasCustomerStamp,
    bool HasCustomerSignature,
    bool HasPhysicalDocumentReceived,
    DateTime? PhysicalReceptionDateUtc,
    string? DiscrepancyNotes,
    DateTime? ValidatedAtUtc,
    string? ValidatedBy,
    DateTime CreatedAtUtc
);

public record ClientDocumentRequirementDto(
    int Id,
    int CompanyId,
    int ClientId,
    string ClientName,
    string? AgreementFolio,
    DeliveryProofType DocumentType,
    string RequirementName,
    bool IsMandatoryForBilling,
    bool RequiresOriginalPhysicalCopy,
    int PhysicalCopiesCount,
    int MaxDeliveryWindowHours,
    bool RequiresCustomerSeal,
    bool RequiresSignature,
    bool IsActive
);

public record DocumentAttachmentGroupDto(
    int Id,
    int CompanyId,
    string GroupCode,
    string GroupName,
    string Description,
    string AppliesTo,
    bool IsActive
);

public record DocumentAuditRecordDto(
    int Id,
    int CompanyId,
    int TripDocumentPackageId,
    int? DeliveryProofDocumentId,
    string Action,
    string PerformedBy,
    string Comments,
    string PreviousStatus,
    string NewStatus,
    DateTime EventTimestampUtc
);

public record PodDocumentSummaryDto(
    int TotalPackages,
    int PendingValidationPackages,
    int ApprovedPackages,
    int RejectedPackages,
    int ReleasedForBillingPackages,
    int TotalUploadedProofs,
    int ValidatedProofsToday,
    int PendingProofsCount,
    decimal ComplianceRatePercentage
);

public record TripDocumentPackageDetailDto(
    TripDocumentPackageDto Package,
    IReadOnlyList<DeliveryProofDocumentDto> ProofDocuments,
    IReadOnlyList<ClientDocumentRequirementDto> ClientRequirements,
    IReadOnlyList<DocumentAuditRecordDto> AuditTrail
);

public record CreateOrUpdatePackagePayload(
    string TripFolio,
    string AssignmentOrderFolio,
    int ClientId,
    string ClientName,
    string Origin,
    string Destination,
    string DriverName,
    string TractorNumber,
    DateTime? DeliveryDateUtc,
    string? Notes
);

public record UploadProofDocumentPayload(
    DeliveryProofType DocumentType,
    string CustomDocumentTypeName,
    string FileName,
    string FileExtension,
    long FileSizeBytes,
    string StorageUri,
    string Sha256Checksum,
    bool HasCustomerStamp,
    bool HasCustomerSignature,
    bool HasPhysicalDocumentReceived
);

public record ValidateProofDocumentPayload(
    DocumentValidationStatus Status,
    bool HasCustomerStamp,
    bool HasCustomerSignature,
    bool HasPhysicalDocumentReceived,
    string? DiscrepancyNotes,
    string ValidatedBy
);

public record ReleasePackageForBillingPayload(
    string ReleasedBy,
    string? BillingFolio,
    string? Notes
);

public record ConfigureClientRequirementPayload(
    int ClientId,
    string ClientName,
    string? AgreementFolio,
    DeliveryProofType DocumentType,
    string RequirementName,
    bool IsMandatoryForBilling,
    bool RequiresOriginalPhysicalCopy,
    int PhysicalCopiesCount,
    int MaxDeliveryWindowHours,
    bool RequiresCustomerSeal,
    bool RequiresSignature,
    bool IsActive
);

public record ManageAttachmentGroupPayload(
    string GroupCode,
    string GroupName,
    string Description,
    string AppliesTo,
    bool IsActive
);
