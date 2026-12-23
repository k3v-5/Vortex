using System;
using System.Collections.Generic;

namespace Vortex.Application.Features.ExtraordinaryExpensesAudit.Dtos;

public record ExtraordinaryExpenseAuditKpisDto(
    int ActiveReceiptsCount,
    int PendingApprovalCount,
    decimal TotalExpensesReceiptMonthMxn,
    int CancellationsMonthCount,
    int ActiveReplenishmentsCount
);

public record ExtraordinaryExpenseReceiptDetailDto(
    int Id,
    int ReceiptMasterId,
    int CompanyId,
    int ExpenseConceptId,
    string ConceptCode,
    string ConceptName,
    decimal AmountMxn,
    decimal TaxAmountMxn,
    string? TicketOrInvoiceRef,
    string? FiscalUuid,
    string? ProviderName,
    string? Justification
);

public record ExtraordinaryExpenseReceiptDto(
    int Id,
    int CompanyId,
    string ReceiptFolio,
    DateTime ReceiptDateUtc,
    int DriverEmployeeId,
    string DriverFullName,
    string TractorUnitCode,
    string? TrailerCode,
    int? TripAssignmentId,
    string? TripFolio,
    decimal SubtotalAmountMxn,
    decimal TaxesAmountMxn,
    decimal TotalAmountMxn,
    string Status,
    string? AuthorizedBy,
    DateTime? AuthorizedAtUtc,
    string? RejectionReason,
    string? Notes,
    string? DigitalSignatureSha256,
    IReadOnlyList<ExtraordinaryExpenseReceiptDetailDto> Details
);

public record CreateExtraordinaryExpenseReceiptDetailRequest(
    int ExpenseConceptId,
    string ConceptCode,
    string ConceptName,
    decimal AmountMxn,
    decimal TaxAmountMxn,
    string? TicketOrInvoiceRef,
    string? FiscalUuid,
    string? ProviderName,
    string? Justification
);

public record CreateExtraordinaryExpenseReceiptRequest(
    int CompanyId,
    int DriverEmployeeId,
    string DriverFullName,
    string TractorUnitCode,
    string? TrailerCode,
    int? TripAssignmentId,
    string? TripFolio,
    string? Notes,
    List<CreateExtraordinaryExpenseReceiptDetailRequest> Details
);

public record AuthorizeExpenseReceiptRequest(
    int ReceiptId,
    bool Approved,
    string? RejectionReason,
    string AuthorizedByUser
);

public record TripSettlementAuditLogDto(
    int Id,
    int CompanyId,
    string AuditFolio,
    int TripAssignmentId,
    string TripFolio,
    int DriverEmployeeId,
    string DriverFullName,
    string EventType,
    string PreviousStatus,
    string NewStatus,
    decimal NetSettlementAmountMxn,
    string PerformedByUser,
    DateTime PerformedAtUtc,
    string JustificationReason,
    string? HashValidationSha256
);

public record CreateTripSettlementAuditLogRequest(
    int CompanyId,
    int TripAssignmentId,
    string TripFolio,
    int DriverEmployeeId,
    string DriverFullName,
    string EventType,
    string PreviousStatus,
    string NewStatus,
    decimal NetSettlementAmountMxn,
    string PerformedByUser,
    string JustificationReason
);

public record TripSettlementCommentDto(
    int Id,
    int CompanyId,
    int TripAssignmentId,
    string TripFolio,
    string AuthorUserName,
    string Category,
    string CommentText,
    bool RequiresSupervisorResolution,
    bool IsResolved,
    string? ResolvedBy,
    DateTime? ResolvedAtUtc,
    DateTime CreatedAtUtc
);

public record CreateTripSettlementCommentRequest(
    int CompanyId,
    int TripAssignmentId,
    string TripFolio,
    string AuthorUserName,
    string Category,
    string CommentText,
    bool RequiresSupervisorResolution
);

public record OperationCancellationReasonDto(
    int Id,
    int CompanyId,
    string Code,
    string Name,
    string ModuleCategory,
    bool RequiresSupervisorAuthorization,
    bool IsActive,
    string? Description
);

public record CreateOperationCancellationReasonRequest(
    int CompanyId,
    string Code,
    string Name,
    string ModuleCategory,
    bool RequiresSupervisorAuthorization,
    string? Description
);

public record ReasonToExpenseConceptMappingDto(
    int Id,
    int CompanyId,
    int CancellationReasonId,
    string ReasonCode,
    string ReasonName,
    int ExpenseConceptId,
    string ConceptCode,
    string ConceptName,
    bool IsDeductible,
    string? Notes
);

public record CreateReasonToExpenseConceptMappingRequest(
    int CompanyId,
    int CancellationReasonId,
    string ReasonCode,
    string ReasonName,
    int ExpenseConceptId,
    string ConceptCode,
    string ConceptName,
    bool IsDeductible,
    string? Notes
);

public record OperationalStatusAuditLogDto(
    int Id,
    int CompanyId,
    string EntityType,
    int EntityId,
    string EntityFolio,
    string PreviousStatus,
    string NewStatus,
    string ChangedByUser,
    DateTime ChangedAtUtc,
    int? CancellationReasonId,
    string? ReasonDescription,
    bool IsAccidentOrCasualty,
    string? Notes
);

public record CreateOperationalStatusAuditLogRequest(
    int CompanyId,
    string EntityType,
    int EntityId,
    string EntityFolio,
    string PreviousStatus,
    string NewStatus,
    string ChangedByUser,
    int? CancellationReasonId,
    string? ReasonDescription,
    bool IsAccidentOrCasualty,
    string? Notes
);

public record OperationalMovementCatalogTypeDto(
    int Id,
    int CompanyId,
    string Code,
    string Name,
    string SignNature,
    bool AffectsCashBalance,
    bool IsActive,
    string? Notes
);

public record CreateOperationalMovementCatalogTypeRequest(
    int CompanyId,
    string Code,
    string Name,
    string SignNature,
    bool AffectsCashBalance,
    string? Notes
);

public record OperationalAccountMovementDto(
    int Id,
    int CompanyId,
    string MovementFolio,
    int MovementTypeId,
    string MovementTypeCode,
    string MovementTypeName,
    DateTime MovementDateUtc,
    string ReferenceFolio,
    decimal AmountMxn,
    string SignNature,
    string Status,
    string BeneficiaryOrSubject,
    string Notes
);

public record CreateOperationalAccountMovementRequest(
    int CompanyId,
    int MovementTypeId,
    string MovementTypeCode,
    string MovementTypeName,
    string ReferenceFolio,
    decimal AmountMxn,
    string SignNature,
    string BeneficiaryOrSubject,
    string Notes
);

public record AutomaticReplenishmentMovementDto(
    int Id,
    int CompanyId,
    string ReplenishmentFolio,
    int CashFundId,
    string CashFundName,
    int CustodianEmployeeId,
    string CustodianFullName,
    decimal RequestedAmountMxn,
    decimal ApprovedAmountMxn,
    string Status,
    string? AuthorizedBy,
    DateTime? AuthorizedAtUtc,
    string? DisapprovedBy,
    DateTime? DisapprovedAtUtc,
    string? DisapprovalReason,
    string? Notes
);

public record CreateAutomaticReplenishmentMovementRequest(
    int CompanyId,
    int CashFundId,
    string CashFundName,
    int CustodianEmployeeId,
    string CustodianFullName,
    decimal RequestedAmountMxn,
    string? Notes
);

public record DisapproveReplenishmentRequest(
    int ReplenishmentId,
    string DisapprovedByUser,
    string DisapprovalReason
);
