using System;
using System.Collections.Generic;

namespace Vortex.Application.Dtos;

// =================================================================================================
// Sub-lot D-01.171 DTOs & Requests (PARITY_MATRIX L908-L913)
// =================================================================================================

public record PettyCashMovementAuthLegacyDto(
    int Id,
    int CompanyId,
    string MovementFolio,
    string PettyCashBoxName,
    string ApplicantName,
    string ConceptName,
    decimal Amount,
    DateTime MovementDateUtc,
    string Status,
    string Observations,
    string DecisionBy,
    DateTime? DecisionAtUtc,
    bool CanModifyDecision);

public record SavePettyCashMovementAuthLegacyRequest(
    int CompanyId,
    string MovementFolio,
    string PettyCashBoxName,
    string ApplicantName,
    string ConceptName,
    decimal Amount,
    DateTime? MovementDateUtc,
    string Status,
    string Observations,
    string? User);

public record BatchPettyCashDecisionLegacyRequest(
    int CompanyId,
    IReadOnlyList<int> MovementIds,
    bool Authorize,
    string? User);

public record PettyCashVoucherClearanceLegacyDto(
    int Id,
    int CompanyId,
    string MovementFolio,
    int PettyCashBoxId,
    string PettyCashBoxName,
    string ApplicantName,
    string ConceptName,
    decimal RequestedAmount,
    decimal VerifiedAmount,
    decimal PendingBalance,
    DateTime MovementDateUtc,
    DateTime? DeliveryDateUtc,
    DateTime? ReplenishmentDateUtc,
    string Status,
    string PayrollAdjustmentType,
    string PolicyNumber,
    string ClearanceActionNote);

public record PettyCashVoucherSummaryLegacyDto(
    DateTime WindowStartUtc,
    DateTime WindowEndUtc,
    decimal TotalRequestedAmount,
    decimal TotalVerifiedAmount,
    decimal TotalPendingBalance,
    decimal TotalDeliveredVouchers,
    decimal TotalReplenishedAmount,
    IReadOnlyList<PettyCashVoucherClearanceLegacyDto> Items);

public record SavePettyCashVoucherClearanceLegacyRequest(
    int CompanyId,
    string MovementFolio,
    int PettyCashBoxId,
    string PettyCashBoxName,
    string ApplicantName,
    string ConceptName,
    decimal RequestedAmount,
    decimal VerifiedAmount,
    DateTime? MovementDateUtc,
    DateTime? DeliveryDateUtc,
    DateTime? ReplenishmentDateUtc,
    string Status,
    string PolicyNumber,
    string? User);

public record ExecutePettyCashClearanceActionLegacyRequest(
    int CompanyId,
    int RecordId,
    string ActionName,
    string? User);

public record PettyCashDeliveryConfirmationLegacyDto(
    int Id,
    int CompanyId,
    string MovementFolio,
    string PettyCashBoxName,
    string BeneficiaryName,
    string ConceptName,
    decimal Amount,
    DateTime MovementDateUtc,
    string DeliveryStatus,
    string ConfirmedBy,
    DateTime? ConfirmedAtUtc,
    bool CanAcceptOrReject);

public record PettyCashDeliveryConfirmationSummaryLegacyDto(
    DateTime WindowStartUtc,
    DateTime WindowEndUtc,
    decimal TotalAmount,
    IReadOnlyList<PettyCashDeliveryConfirmationLegacyDto> Items);

public record SavePettyCashDeliveryConfirmationLegacyRequest(
    int CompanyId,
    string MovementFolio,
    string PettyCashBoxName,
    string BeneficiaryName,
    string ConceptName,
    decimal Amount,
    DateTime? MovementDateUtc,
    string DeliveryStatus,
    string? User);

public record DecidePettyCashDeliveryLegacyRequest(
    int CompanyId,
    int RecordId,
    bool Deliver,
    string? User);

public record PettyCashReplenishmentHistoryLegacyDto(
    int Id,
    int CompanyId,
    string MovementFolio,
    string PettyCashBoxName,
    string ReplenishmentBatchFolio,
    string BeneficiaryName,
    decimal Amount,
    DateTime MovementDateUtc,
    string ReplenishmentStatus,
    string DecisionBy,
    DateTime? DecisionAtUtc);

public record SavePettyCashReplenishmentHistoryLegacyRequest(
    int CompanyId,
    string MovementFolio,
    string PettyCashBoxName,
    string ReplenishmentBatchFolio,
    string BeneficiaryName,
    decimal Amount,
    DateTime? MovementDateUtc,
    string ReplenishmentStatus,
    string? User);

public record PettyCashReplenishmentQueueLegacyDto(
    int Id,
    int CompanyId,
    string MovementFolio,
    string PettyCashBoxName,
    string BeneficiaryName,
    string ConceptName,
    decimal Amount,
    DateTime MovementDateUtc,
    string AuthorizationStatus,
    bool IsReplenished,
    string ReplenishmentMode,
    string ReplenishmentBatchFolio,
    string ReplenishedBy,
    DateTime? ReplenishedAtUtc);

public record SavePettyCashReplenishmentQueueLegacyRequest(
    int CompanyId,
    string MovementFolio,
    string PettyCashBoxName,
    string BeneficiaryName,
    string ConceptName,
    decimal Amount,
    DateTime? MovementDateUtc,
    string AuthorizationStatus,
    string? User);

public record GeneratePettyCashReplenishmentBatchLegacyRequest(
    int CompanyId,
    IReadOnlyList<int> MovementIds,
    bool WithoutReplenishment,
    string? User);

public record PettyCashReplenishmentBatchResultLegacyDto(
    string BatchFolio,
    string ReplenishmentMode,
    int ProcessedCount,
    decimal TotalBatchAmount,
    IReadOnlyList<PettyCashReplenishmentQueueLegacyDto> Items);
