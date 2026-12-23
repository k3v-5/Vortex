using System;
using System.Collections.Generic;
using Vortex.Domain.Entities;

namespace Vortex.Application.Dtos;

public record PodTripMasterDto(
    int Id,
    int CompanyId,
    string Folio,
    int AssignmentOrderId,
    string AssignmentOrderFolio,
    string TripTrackingFolio,
    int CustomerId,
    string CustomerCode,
    string CustomerName,
    string DeliveryDestinationCity,
    string DeliveryAddress,
    DateTime PlannedDeliveryUtc,
    DateTime? ActualDeliveryUtc,
    PodAuditStatus Status,
    bool HasDiscrepancy,
    bool IsLiberatedForBilling,
    DateTime? LiberatedForBillingAtUtc,
    string LiberatedByUsername,
    string DualSupervisorApprover,
    DateTime? DualApprovedAtUtc,
    string RejectionReason,
    string DigitalSealSha256,
    string Notes,
    DateTime CreatedAtUtc,
    List<PodDocumentFileDto> Files,
    List<PodDeliveryDiscrepancyDto> Discrepancies
);

public record PodDocumentFileDto(
    int Id,
    int CompanyId,
    int PodTripMasterId,
    PodDocumentType DocumentType,
    string DocumentTypeName,
    string FileName,
    string FileExtension,
    string FileStorageUri,
    long FileSizeBytes,
    string FileHashSha256,
    bool IsLegible,
    bool HasOfficialStamp,
    bool HasRecipientSignature,
    string RecipientFullName,
    string RecipientIdNumber,
    PodAuditStatus AuditStatus,
    string AuditNotes,
    string AuditedByUsername,
    DateTime? AuditedAtUtc,
    DateTime CreatedAtUtc
);

public record PodDeliveryDiscrepancyDto(
    int Id,
    int CompanyId,
    int PodTripMasterId,
    DeliveryDiscrepancyType DiscrepancyType,
    string ProductSku,
    string ProductDescription,
    decimal ExpectedQuantity,
    decimal DeliveredQuantity,
    decimal ShortageQuantity,
    decimal EstimatedLossAmount,
    string UnitOfMeasure,
    string DiscrepancyNotes,
    bool IsResolved,
    string ResolutionNotes,
    string ResolvedByUsername,
    DateTime? ResolvedAtUtc
);

public record CreatePodTripMasterRequest(
    int CompanyId,
    int AssignmentOrderId,
    string AssignmentOrderFolio,
    string TripTrackingFolio,
    int CustomerId,
    string CustomerCode,
    string CustomerName,
    string DeliveryDestinationCity,
    string DeliveryAddress,
    DateTime PlannedDeliveryUtc,
    DateTime? ActualDeliveryUtc,
    string Notes
);

public record UploadPodDocumentFileRequest(
    int PodTripMasterId,
    PodDocumentType DocumentType,
    string FileName,
    string FileExtension,
    string FileStorageUri,
    long FileSizeBytes,
    string FileHashSha256,
    string RecipientFullName,
    string RecipientIdNumber,
    string UploadedByUsername
);

public record AuditPodDocumentFileRequest(
    int DocumentFileId,
    bool IsApproved,
    bool IsLegible,
    bool HasOfficialStamp,
    bool HasRecipientSignature,
    string AuditNotes,
    string AuditedByUsername
);

public record RegisterPodDiscrepancyRequest(
    int PodTripMasterId,
    DeliveryDiscrepancyType DiscrepancyType,
    string ProductSku,
    string ProductDescription,
    decimal ExpectedQuantity,
    decimal DeliveredQuantity,
    decimal EstimatedLossAmount,
    string UnitOfMeasure,
    string DiscrepancyNotes,
    string ReportedByUsername
);

public record ResolvePodDiscrepancyRequest(
    int DiscrepancyId,
    string ResolutionNotes,
    string ResolvedByUsername
);

public record LiberatePodForBillingRequest(
    int PodTripMasterId,
    string AuditorUsername,
    string? SupervisorUsername,
    string ApprovalNotes
);

public record PodDashboardSummaryDto(
    int TotalPendingReception,
    int TotalInAudit,
    int TotalApprovedForBilling,
    int TotalWithDiscrepancies,
    int TotalRejectedLegibility,
    decimal OnTimePodUploadSlaPercentage,
    decimal BillingLiberationRatePercentage
);
