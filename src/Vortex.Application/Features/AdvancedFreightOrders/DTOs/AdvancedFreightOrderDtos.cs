using System;
using System.Collections.Generic;
using Vortex.Domain.Entities;

namespace Vortex.Application.Features.AdvancedFreightOrders.DTOs;

public record EdiTransactionBatchDto(
    int Id,
    int CompanyId,
    string BatchFolio,
    string TradingPartnerCode,
    string TradingPartnerName,
    EdiTransactionType TransactionType,
    string OriginalFileName,
    string StorageUrl,
    string FileSha256Checksum,
    int TotalRecordsCount,
    int SuccessfulOrdersGeneratedCount,
    int ErrorRecordsCount,
    EdiBatchStatus Status,
    string? ProcessingSummary,
    DateTime IngestionTimestampUtc,
    DateTime? ProcessedAtUtc,
    DateTime CreatedAtUtc
);

public record EdiTransactionErrorDto(
    int Id,
    int CompanyId,
    int EdiBatchId,
    int RecordLineNumber,
    string SegmentIdentifier,
    string ErrorCode,
    string ErrorDescription,
    string? RawSegmentContent,
    bool IsResolved,
    string? ResolutionNotes,
    DateTime? ResolvedAtUtc,
    DateTime CreatedAtUtc
);

public record FreightOrderPlanHeaderDto(
    int Id,
    int CompanyId,
    string PlanFolio,
    string PlanName,
    int CommercialAccountId,
    string CommercialAccountName,
    string OriginHubName,
    string DestinationHubName,
    DateTime ProgrammedStartDateUtc,
    DateTime ProgrammedEndDateUtc,
    int TotalTargetShipments,
    int GeneratedOrdersCount,
    decimal EstimatedTotalWeightTons,
    decimal EstimatedTotalFreightRevenue,
    FreightOrderPlanStatus Status,
    string? SpecialOperatingInstructions,
    DateTime CreatedAtUtc,
    List<FreightOrderPlanItemDto> Items
);

public record FreightOrderPlanItemDto(
    int Id,
    int CompanyId,
    int PlanHeaderId,
    int SequenceOrder,
    string ProductDescription,
    string ProductSkuCode,
    decimal CargoWeightKg,
    int PackageCount,
    string PackagingType,
    DateTime RequiredDeliveryAppointmentUtc,
    string CustomerPurchaseOrderNumber,
    string? GeneratedFreightOrderFolio,
    bool IsOrderGenerated,
    DateTime CreatedAtUtc
);

public record FreightOrderAdditionalChargeRequestDto(
    int Id,
    int CompanyId,
    string Folio,
    string FreightOrderFolio,
    int CommercialAccountId,
    string CommercialAccountName,
    string ChargeConceptCode,
    string ChargeConceptName,
    decimal RequestedAmount,
    string Currency,
    string JustificationReason,
    string RequestedBy,
    AdditionalChargeStatus Status,
    string? AuthorizedBy,
    DateTime? AuthorizedAtUtc,
    string? ManagerComments,
    string? GeneratedInvoiceFolio,
    DateTime CreatedAtUtc
);

public record FreightOrderDispatchAuditItemDto(
    int Id,
    int CompanyId,
    string FreightOrderFolio,
    string AuditCategory,
    int CommercialAccountId,
    string CommercialAccountName,
    string DispatchTractorUnitNumber,
    string OperatorFullName,
    decimal FreightTotalAmount,
    string Currency,
    DateTime DispatchTimestampUtc,
    string RiskLevel,
    string DetectionFindings,
    bool IsRegularized,
    string? RegularizationNotes,
    DateTime? RegularizedAtUtc,
    DateTime CreatedAtUtc
);

public record AdvancedFreightOrdersKpiDto(
    int TotalEdiBatchesReceived,
    int TotalPendingLoadPlans,
    int PendingAdditionalChargesCount,
    decimal TotalAdditionalChargesAmount,
    int HighRiskUnbilledDispatchesCount
);

public record UploadEdiBatchRequest(
    string TradingPartnerCode,
    string TradingPartnerName,
    EdiTransactionType TransactionType,
    string OriginalFileName,
    string StorageUrl,
    string FileSha256Checksum,
    int TotalRecordsCount,
    int SuccessfulOrdersGeneratedCount,
    int ErrorRecordsCount,
    string? ProcessingSummary,
    List<CreateEdiErrorRequest>? ErrorRecords
);

public record CreateEdiErrorRequest(
    int RecordLineNumber,
    string SegmentIdentifier,
    string ErrorCode,
    string ErrorDescription,
    string? RawSegmentContent
);

public record ResolveEdiErrorRequest(
    string ResolutionNotes,
    string ResolvedBy
);

public record CreateFreightOrderPlanRequest(
    string PlanName,
    int CommercialAccountId,
    string CommercialAccountName,
    string OriginHubName,
    string DestinationHubName,
    DateTime ProgrammedStartDateUtc,
    DateTime ProgrammedEndDateUtc,
    string? SpecialOperatingInstructions,
    List<CreateFreightOrderPlanItemRequest> Items
);

public record CreateFreightOrderPlanItemRequest(
    int SequenceOrder,
    string ProductDescription,
    string ProductSkuCode,
    decimal CargoWeightKg,
    int PackageCount,
    string PackagingType,
    DateTime RequiredDeliveryAppointmentUtc,
    string CustomerPurchaseOrderNumber
);

public record ExecuteFreightOrderPlanRequest(
    int PlanHeaderId,
    string ExecutedBy
);

public record CreateAdditionalChargeRequest(
    string FreightOrderFolio,
    int CommercialAccountId,
    string CommercialAccountName,
    string ChargeConceptCode,
    string ChargeConceptName,
    decimal RequestedAmount,
    string Currency,
    string JustificationReason,
    string RequestedBy
);

public record EvaluateAdditionalChargeDecisionRequest(
    bool Approved,
    string DecisionBy,
    string? Comments,
    string? GeneratedInvoiceFolio
);

public record RegisterDispatchAuditItemRequest(
    string FreightOrderFolio,
    string AuditCategory,
    int CommercialAccountId,
    string CommercialAccountName,
    string DispatchTractorUnitNumber,
    string OperatorFullName,
    decimal FreightTotalAmount,
    string Currency,
    DateTime DispatchTimestampUtc,
    string RiskLevel,
    string DetectionFindings
);

public record RegularizeDispatchAuditItemRequest(
    string RegularizationNotes,
    string RegularizedBy
);
