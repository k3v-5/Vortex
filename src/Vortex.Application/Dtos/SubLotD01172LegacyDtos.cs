using System;
using System.Collections.Generic;

namespace Vortex.Application.Dtos;

// =================================================================================================
// Sub-lot D-01.172 DTOs & Requests (PARITY_MATRIX L914-L919)
// =================================================================================================

public record PettyCashReplenishmentRequestLegacyDto(
    int Id,
    int CompanyId,
    string MovementFolio,
    int PettyCashBoxId,
    string PettyCashBoxName,
    string ApplicantName,
    decimal VerifiedAmount,
    DateTime MovementDateUtc,
    string Status,
    string PaymentMethod,
    string RequestToken,
    string RequestedBy,
    DateTime? RequestedAtUtc);

public record PettyCashReplenishmentRequestSummaryLegacyDto(
    DateTime WindowStartUtc,
    DateTime WindowEndUtc,
    decimal TotalVerifiedAmount,
    IReadOnlyList<PettyCashReplenishmentRequestLegacyDto> Items);

public record SavePettyCashReplenishmentRequestLegacyRequest(
    int CompanyId,
    string MovementFolio,
    int PettyCashBoxId,
    string PettyCashBoxName,
    string ApplicantName,
    decimal VerifiedAmount,
    DateTime? MovementDateUtc,
    string Status,
    string? User);

public record SubmitPettyCashReplenishmentRequestsLegacyRequest(
    int CompanyId,
    IReadOnlyList<int> MovementIds,
    string PaymentMethod,
    string? User);

public record PettyCashReplenishmentReleaseLegacyDto(
    int Id,
    int CompanyId,
    string ReplenishmentFolio,
    string PettyCashBoxName,
    string BeneficiaryName,
    decimal Amount,
    DateTime RequestDateUtc,
    string Status,
    string DecisionBy,
    DateTime? DecisionAtUtc,
    bool CanAcceptOrReject,
    bool CanUnauthorize);

public record PettyCashReplenishmentReleaseSummaryLegacyDto(
    DateTime WindowStartUtc,
    DateTime WindowEndUtc,
    decimal TotalAmount,
    IReadOnlyList<PettyCashReplenishmentReleaseLegacyDto> Items);

public record SavePettyCashReplenishmentReleaseLegacyRequest(
    int CompanyId,
    string ReplenishmentFolio,
    string PettyCashBoxName,
    string BeneficiaryName,
    decimal Amount,
    DateTime? RequestDateUtc,
    string Status,
    string? User);

public record BankLedgerMovementLegacyDto(
    int Id,
    int CompanyId,
    string AccountCode,
    string CounterpartyAccount,
    string MovementType,
    int MovementDirection,
    string Concept,
    string BeneficiaryName,
    string ReferenceCode,
    int DepositId,
    DateTime MovementDateUtc,
    decimal WithdrawalAmount,
    decimal DepositAmount,
    decimal RunningBalance,
    string PolicyNumber,
    string PolicyStatus,
    bool IsPolicyCancelledRedAlert,
    bool HasAttachedDocs,
    bool HasPrintablePolicy,
    string StatementPdfFileName);

public record BankLedgerMovementSummaryLegacyDto(
    decimal InitialBalance,
    decimal TotalWithdrawals,
    decimal TotalDeposits,
    decimal EndingBalance,
    bool HasMonthlyStatementPdf,
    string StatementPdfFileName,
    IReadOnlyList<BankLedgerMovementLegacyDto> Items);

public record SaveBankLedgerMovementLegacyRequest(
    int CompanyId,
    string AccountCode,
    string CounterpartyAccount,
    string MovementType,
    int MovementDirection,
    string Concept,
    string BeneficiaryName,
    string ReferenceCode,
    int DepositId,
    DateTime? MovementDateUtc,
    decimal InitialBalance,
    decimal WithdrawalAmount,
    decimal DepositAmount,
    string PolicyNumber,
    string PolicyStatus,
    int AttachedDocCount,
    string? User);

public record AttachBankStatementPdfLegacyRequest(
    int CompanyId,
    string AccountCode,
    DateTime StartDateUtc,
    DateTime EndDateUtc,
    string FileName,
    string? User);

public record InternalYardHostlerMovementLegacyDto(
    int Id,
    int CompanyId,
    string Folio,
    string YardName,
    string TrailerOrContainerCode,
    string OriginSpot,
    string DestinationSpot,
    string HostlerUnitCode,
    string HostlerDriverName,
    string MovementType,
    DateTime RequestedAtUtc,
    string Status,
    string Priority);

public record SaveInternalYardHostlerMovementLegacyRequest(
    int CompanyId,
    string Folio,
    string YardName,
    string TrailerOrContainerCode,
    string OriginSpot,
    string DestinationSpot,
    string HostlerUnitCode,
    string HostlerDriverName,
    string MovementType,
    string Status,
    string Priority,
    string? User);

public record InternationalTransferMovementLegLegacyDto(
    int Id,
    int CompanyId,
    int OrderId,
    string Trailer1Code,
    string Trailer2Code,
    int OriginLocalityId,
    string OriginLocalityName,
    int DestinationLocalityId,
    string DestinationLocalityName,
    int TransferSegmentId,
    string SegmentDescription,
    string SegmentStatus,
    DateTime AssignedAtUtc,
    DateTime? CompletedAtUtc,
    string CompletedBy);

public record SaveInternationalTransferLegLegacyRequest(
    int CompanyId,
    int OrderId,
    string Trailer1Code,
    string Trailer2Code,
    int OriginLocalityId,
    string OriginLocalityName,
    int DestinationLocalityId,
    string DestinationLocalityName,
    int TransferSegmentId,
    string SegmentDescription,
    DateTime? AssignedAtUtc,
    string? User);

public record CompleteInternationalTransferLegLegacyRequest(
    int CompanyId,
    int LegRecordId,
    DateTime CompletedAtUtc,
    string? User);
