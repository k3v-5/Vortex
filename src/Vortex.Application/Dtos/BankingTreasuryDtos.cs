using System;
using System.Collections.Generic;

namespace Vortex.Application.Dtos;

public record BankingTreasuryDashboardSummaryDto(
    int TotalActiveBankAccounts,
    decimal TotalBookBalanceMxn,
    decimal TotalStatementBalanceMxn,
    int PendingMovementsToReconcileCount,
    decimal PendingMovementsAmount,
    int PendingTransfersCount,
    int UnbalancedConciliationsCount,
    int ActiveBeneficiaryAccountsCount,
    int GeneratedLayoutsCount);

public record CompanyBankAccountDto(
    int Id,
    int CompanyId,
    string BankName,
    string AccountNumber,
    string Clabe,
    string Currency,
    string Alias,
    string AccountType,
    decimal CurrentBalance,
    string AccountingAccountCode,
    bool IsActive);

public record BankMovementSummaryDto(
    int Id,
    int CompanyId,
    int BankAccountId,
    string BankAccountAlias,
    string MovementFolio,
    string MovementType,
    string Category,
    decimal Amount,
    string Currency,
    decimal ExchangeRate,
    DateTime MovementDateUtc,
    string Status,
    string Concept,
    string ReferenceNumber,
    string? BeneficiaryOrClientName,
    string? BeneficiaryRfc,
    bool IsReconciled);

public record BankInternalTransferDto(
    int Id,
    int CompanyId,
    string TransferFolio,
    int SourceBankAccountId,
    string SourceAccountNumber,
    string SourceBankName,
    string SourceCurrency,
    string SourceDebitReference,
    int DestinationBankAccountId,
    string DestinationAccountNumber,
    string DestinationBankName,
    string DestinationCurrency,
    string DestinationCreditReference,
    decimal TransferAmount,
    decimal ExchangeRate,
    decimal DestinationCreditedAmount,
    bool IsCurrencyExchange,
    DateTime TransferDateUtc,
    string SpeiTrackingKey,
    string Concept,
    string PurposeCategory,
    string Status,
    bool RequiresDualApproval,
    bool DualApprovalGranted,
    string? AuthorizedByUsername,
    DateTime? AuthorizedAtUtc,
    string? AccountingJournalEntryFolio,
    string? Notes,
    DateTime CreatedAtUtc);

public record CreateBankInternalTransferRequest(
    int CompanyId,
    int SourceBankAccountId,
    int DestinationBankAccountId,
    decimal TransferAmount,
    decimal ExchangeRate,
    string Concept,
    string PurposeCategory,
    string SpeiTrackingKey,
    bool DualApprovalGranted,
    string? AuthorizedByUsername,
    string? Notes);

public record BankElectronicStatementBatchDto(
    int Id,
    int CompanyId,
    string BatchFolio,
    int BankAccountId,
    string BankAccountAlias,
    string BankName,
    string AccountNumber,
    int PeriodYear,
    int PeriodMonth,
    DateTime CutoffDateUtc,
    string SourceFileName,
    string FileFormat,
    decimal StatementOpeningBalance,
    decimal TotalDebitsAmount,
    decimal TotalCreditsAmount,
    decimal StatementClosingBalance,
    int TotalItemsCount,
    int AutomaticallyReconciledCount,
    int ManuallyReconciledCount,
    int UnreconciledItemsCount,
    string Status,
    string? ProcessingSummary,
    DateTime CreatedAtUtc);

public record ImportBankStatementRequest(
    int CompanyId,
    int BankAccountId,
    int PeriodYear,
    int PeriodMonth,
    DateTime CutoffDateUtc,
    string SourceFileName,
    string FileFormat,
    decimal StatementOpeningBalance,
    decimal StatementClosingBalance,
    List<StatementRawItemDto> Items);

public record StatementRawItemDto(
    DateTime OperationDateUtc,
    DateTime ValueDateUtc,
    string BankReference,
    string SpeiTrackingKey,
    string MovementType, 
    string Concept,
    string CounterpartyName,
    string CounterpartyRfc,
    decimal Amount,
    decimal RunningBalance);

public record BankBeneficiaryAccountDto(
    int Id,
    int CompanyId,
    int? BeneficiaryId,
    string BeneficiaryType,
    string BeneficiaryName,
    string BeneficiaryRfc,
    string InstitutionCodeSat,
    string InstitutionName,
    string AccountNumber,
    string Clabe18Digits,
    string Currency,
    string BranchOffice,
    string AccountAlias,
    bool IsDefault,
    bool IsActive,
    bool IsValidatedWithBanxicoCep,
    string? ContactEmail,
    string? ContactPhone,
    string? Notes);

public record RegisterBankBeneficiaryAccountRequest(
    int CompanyId,
    int? BeneficiaryId,
    string BeneficiaryType,
    string BeneficiaryName,
    string BeneficiaryRfc,
    string InstitutionCodeSat,
    string InstitutionName,
    string AccountNumber,
    string Clabe18Digits,
    string Currency,
    string BranchOffice,
    string AccountAlias,
    string? ContactEmail,
    string? ContactPhone,
    string? Notes);

public record BankDisbursementLayoutDto(
    int Id,
    int CompanyId,
    string LayoutFolio,
    int SourceBankAccountId,
    string SourceAccountNumber,
    string BankFormatCode,
    string TargetPurpose,
    DateTime ExecutionDateUtc,
    int TotalOperationsCount,
    decimal TotalAmount,
    string Currency,
    string Status,
    string? BankAckTrackingFolio,
    string? Notes,
    DateTime CreatedAtUtc);

public record GenerateDisbursementLayoutRequest(
    int CompanyId,
    int SourceBankAccountId,
    string BankFormatCode,
    string TargetPurpose,
    DateTime ExecutionDateUtc,
    List<int> BeneficiaryAccountIds,
    List<decimal> OperationAmounts,
    List<string> ConceptReferences);

public record CloseBankConciliationRequest(
    int CompanyId,
    int BankAccountId,
    string PeriodCode, 
    decimal StatementClosingBalance,
    decimal BookClosingBalance,
    decimal DepositsInTransit,
    decimal OutstandingChecksInTransit,
    string ClosedByUsername,
    string? AuditComments);

public record BankConciliationAuditRecordDto(
    int Id,
    int CompanyId,
    string ConciliationFolio,
    int BankAccountId,
    string BankAccountAlias,
    string PeriodCode,
    decimal StatementClosingBalance,
    decimal BookClosingBalance,
    decimal DepositsInTransit,
    decimal OutstandingChecksInTransit,
    decimal AdjustedStatementBalance,
    decimal VarianceAmount,
    bool IsBalancedSquare,
    int TotalReconciledItems,
    string DigitalSealSha256,
    string ClosedByUsername,
    DateTime ClosedAtUtc,
    string AuditComments);

public record AutoReconcileStatementRequest(
    int CompanyId,
    int BankAccountId,
    int StatementBatchId);

public record AutoReconcileResultDto(
    int StatementBatchId,
    int TotalProcessed,
    int SuccessfullyMatchedCount,
    int RemainingUnmatchedCount,
    decimal ReconciledTotalAmount,
    List<string> ReconciledReferences);
