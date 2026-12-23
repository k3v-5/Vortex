using System;
using System.Collections.Generic;

namespace Vortex.Application.Dtos;

public record BankingInstitutionDto(
    int Id,
    int CompanyId,
    string BankCode,
    string Name,
    string BusinessName,
    string Rfc,
    string TaxName,
    string FiscalCodeXml,
    string Status,
    bool ShowInCatalogList,
    string Comments
);

public record UpsertBankingInstitutionDto(
    string BankCode,
    string Name,
    string BusinessName,
    string Rfc,
    string? TaxName,
    string? FiscalCodeXml,
    string? Comments
);

public record CorporateBankAccountDto(
    int Id,
    int CompanyId,
    int BankId,
    string BankCode,
    string BankName,
    string AccountNumber,
    string Clabe,
    string Currency,
    string Alias,
    string AccountType,
    string AccountingAccount,
    string ComplementaryAccountingAccount,
    decimal InitialBalance,
    decimal CurrentBalance,
    decimal LedgerBalance,
    string ContactName,
    string ContactPhone,
    string AffinityGroup,
    string Status,
    bool VisibleInMobile,
    bool VisibleInPayrollFiscal,
    bool VisibleInPayables,
    string Comments
);

public record UpsertCorporateBankAccountDto(
    int BankId,
    string AccountNumber,
    string Clabe,
    string Currency,
    string Alias,
    string AccountType,
    string AccountingAccount,
    string? ComplementaryAccountingAccount,
    decimal InitialBalance,
    string? ContactName,
    string? ContactPhone,
    string? AffinityGroup,
    bool VisibleInMobile,
    bool VisibleInPayrollFiscal,
    bool VisibleInPayables,
    string? Comments
);

public record BeneficiaryBankAccountDto(
    int Id,
    int CompanyId,
    string BeneficiaryType,
    int BeneficiaryId,
    string BeneficiaryName,
    int BankId,
    string BankName,
    string AccountNumber,
    string Clabe,
    string Currency,
    string Branch,
    string Contact,
    string Phone,
    string Email,
    string Reference,
    string Concept,
    string Alias,
    string Status
);

public record UpsertBeneficiaryBankAccountDto(
    string BeneficiaryType,
    int BeneficiaryId,
    string BeneficiaryName,
    int BankId,
    string AccountNumber,
    string Clabe,
    string Currency,
    string? Branch,
    string? Contact,
    string? Phone,
    string? Email,
    string? Reference,
    string? Concept,
    string? Alias
);

public record TreasuryMovementDto(
    int Id,
    int CompanyId,
    int BankAccountId,
    string AccountAlias,
    string AccountNumber,
    string Folio,
    DateTime MovementDate,
    DateTime OperationDate,
    string MovementType,
    decimal Amount,
    string Currency,
    decimal ExchangeRate,
    decimal AmountInPesos,
    string Reference,
    string Concept,
    int? CheckNumber,
    string BeneficiaryRfc,
    string BeneficiaryName,
    bool IsReconciled,
    DateTime? ReconciledAtUtc,
    string? ReconciledBy,
    string ReconciliationNotes,
    string Status,
    string PolicyToken,
    string UuidCfdi,
    string SatStatus
);

public record RegisterTreasuryMovementDto(
    int BankAccountId,
    DateTime OperationDate,
    string MovementType,
    decimal Amount,
    string Currency,
    decimal ExchangeRate,
    string? Reference,
    string Concept,
    int? CheckNumber,
    string? BeneficiaryRfc,
    string? BeneficiaryName
);

public record InterbankTransferDto(
    int Id,
    int CompanyId,
    string TransferFolio,
    DateTime TransferDate,
    int SourceBankAccountId,
    string SourceAccountAlias,
    string SourceAccountNumber,
    int TargetBankAccountId,
    string TargetAccountAlias,
    string TargetAccountNumber,
    decimal SourceAmount,
    string SourceCurrency,
    decimal TargetAmount,
    string TargetCurrency,
    decimal ExchangeRate,
    decimal BankFee,
    decimal BankFeeVat,
    string Reference,
    string Concept,
    string Status,
    string ConfirmedBy,
    DateTime? ConfirmedAtUtc,
    int? SourceMovementId,
    int? TargetMovementId
);

public record ExecuteInterbankTransferDto(
    int SourceBankAccountId,
    int TargetBankAccountId,
    decimal Amount,
    string Currency,
    decimal ExchangeRate,
    decimal BankFee,
    string? Reference,
    string Concept
);

public record BankReconciliationPeriodDto(
    int Id,
    int CompanyId,
    int BankAccountId,
    string AccountAlias,
    string AccountNumber,
    int Year,
    int Month,
    DateTime PeriodStartDate,
    DateTime PeriodEndDate,
    decimal StatementOpeningBalance,
    decimal StatementClosingBalance,
    decimal LedgerOpeningBalance,
    decimal LedgerClosingBalance,
    decimal TotalDepositsInTransit,
    decimal TotalOutstandingChecks,
    decimal TotalBankFees,
    decimal ReconciliationDiscrepancy,
    string ReconciliationType,
    string Status,
    string ClosedBy,
    DateTime? ClosedAtUtc,
    string SupervisorApprovalToken
);

public record OpenBankReconciliationPeriodDto(
    int BankAccountId,
    int Year,
    int Month,
    decimal StatementOpeningBalance,
    decimal StatementClosingBalance,
    decimal LedgerOpeningBalance,
    decimal LedgerClosingBalance
);

public record CloseBankReconciliationPeriodDto(
    int PeriodId,
    string? SupervisorToken
);

public record BankStatementImportItemDto(
    int Id,
    int CompanyId,
    int ReconciliationPeriodId,
    int BankAccountId,
    DateTime OperationDate,
    DateTime? ValueDate,
    string Reference,
    string TransactionCode,
    string Description,
    decimal DebitAmount,
    decimal CreditAmount,
    decimal Balance,
    string MovementType,
    bool IsReconciled,
    int? MatchedMovementId,
    decimal MatchScorePercent,
    string MatchToken
);

public record BankStatementRowDto(
    DateTime OperationDate,
    string? Reference,
    string? TransactionCode,
    string Description,
    decimal DebitAmount,
    decimal CreditAmount,
    decimal Balance
);

public record ImportBankStatementRequestDto(
    int PeriodId,
    int BankAccountId,
    List<BankStatementRowDto> Rows
);

public record ManualReconcileMatchDto(
    int PeriodId,
    int StatementItemId,
    int TreasuryMovementId,
    string? Notes
);

public record AutoReconciliationExecutionResultDto(
    int TotalImportedItems,
    int TotalMatchedItems,
    int TotalRemainingUnmatched,
    decimal MatchedVolumeAmount,
    decimal DiscrepancyRemaining,
    string SummaryMessage
);

public record BankingKpiSummaryDto(
    int TotalInstitutions,
    int TotalActiveAccounts,
    decimal TotalLiquidityMxn,
    decimal TotalLiquidityUsd,
    int PendingTransfersCount,
    int ActiveReconciliationsCount,
    int UnreconciledMovementsCount
);
