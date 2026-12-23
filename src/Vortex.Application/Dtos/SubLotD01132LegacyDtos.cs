using System;
using System.Collections.Generic;

namespace Vortex.Application.Dtos;

// 1. Balance General (L674)
public record GeneralBalanceSheetFilterRequest(
    int CompanyId,
    int FiscalYear,
    int? MonthNumber = null,
    string? Search = null);

public record GeneralBalanceSheetItemDto(
    int Id,
    int CompanyId,
    string AccountNumber,
    string AccountName,
    decimal PreviousMonthBalance,
    decimal CurrentMonthBalance,
    decimal DifferenceAmount,
    string PreviousMonthName,
    string CurrentMonthName,
    string Group1,
    string Group2,
    string Group3,
    int Order,
    string Status);

public record GeneralBalanceSheetReportResponse(
    int CompanyId,
    int FiscalYear,
    int MonthNumber,
    decimal TotalAssets,
    decimal TotalLiabilities,
    decimal TotalEquity,
    decimal NetDifference,
    IReadOnlyList<GeneralBalanceSheetItemDto> Items);

// 2. Control de Períodos Balance General (L675)
public record GeneralBalanceSheetPeriodFilterRequest(
    int CompanyId,
    int? FiscalYear = null,
    string? Status = null);

public record GeneralBalanceSheetPeriodDto(
    int Id,
    int CompanyId,
    int PeriodNumber,
    int FiscalYear,
    string PeriodName,
    DateTime StartDate,
    DateTime EndDate,
    decimal TotalAssets,
    decimal TotalLiabilities,
    decimal TotalEquity,
    decimal CalculatedResult,
    string Status,
    bool IsClosed,
    DateTime? ClosedAt,
    string? ClosedBy);

public record CloseBalanceSheetPeriodRequest(
    int CompanyId,
    int PeriodId,
    string ClosedBy);

// 3. Balanza de Comprobación SAT (L676)
public record SatTrialBalanceFilterRequest(
    int CompanyId,
    int FiscalYear,
    int MonthNumber,
    string? SatGroupingCode = null,
    string? AccountType = null);

public record SatTrialBalanceItemDto(
    int Id,
    int CompanyId,
    string AccountType,
    string AccountSubType,
    string SatGroupingCode,
    string AccountName,
    int AccountLevel,
    decimal InitialBalance,
    decimal DebitAmount,
    decimal CreditAmount,
    decimal FinalBalance,
    string Status);

public record SatTrialBalanceReportResponse(
    int CompanyId,
    int FiscalYear,
    int MonthNumber,
    decimal TotalInitialBalance,
    decimal TotalDebits,
    decimal TotalCredits,
    decimal TotalFinalBalance,
    bool IsBalanced,
    IReadOnlyList<SatTrialBalanceItemDto> Accounts);

// 4. Catálogo Cuentas Bancarias (L677)
public record TreasuryBankAccountFilterRequest(
    int CompanyId,
    int? BankId = null,
    string? Status = null,
    string? Search = null);

public record TreasuryBankAccountDto(
    int Id,
    int CompanyId,
    int BankId,
    string AccountNumber,
    string Clabe,
    string Currency,
    string BankContactName,
    string ContactPhone,
    string Comments,
    string Status,
    string AccountAlias,
    string AccountType,
    string GeneralLedgerAccount,
    string ComplementaryLedgerAccount,
    decimal InitialBalance,
    decimal CurrentBalance,
    DateTime? InitialBalanceDate,
    bool IsActiveForTreasury,
    bool GeneratesDepositVoucher,
    string AssignedBankClientNumber);

public record CreateTreasuryBankAccountRequest(
    int CompanyId,
    int BankId,
    string AccountNumber,
    string Clabe,
    string Currency,
    string? BankContactName,
    string? ContactPhone,
    string? Comments,
    string? AccountAlias,
    string? AccountType,
    string? GeneralLedgerAccount,
    string? ComplementaryLedgerAccount,
    decimal InitialBalance,
    string? AssignedBankClientNumber);

public record UpdateTreasuryBankAccountRequest(
    string? BankContactName,
    string? ContactPhone,
    string? Comments,
    string? Status,
    string? AccountAlias,
    string? GeneralLedgerAccount,
    string? ComplementaryLedgerAccount,
    bool? IsActiveForTreasury,
    bool? GeneratesDepositVoucher);

// 5. Estado de Cuenta Bancario (L678)
public record TreasuryBankStatementFilterRequest(
    int CompanyId,
    string? BankAccountNumber = null,
    DateTime? StartDate = null,
    DateTime? EndDate = null,
    string? Reference = null);

public record TreasuryBankStatementItemDto(
    int Id,
    int CompanyId,
    int? BankReconciliationId,
    int? MovementId,
    string BankAccountNumber,
    DateTime StatementDate,
    DateTime? ValueDate,
    string Reference,
    decimal Amount,
    int MovementType,
    string Comments,
    string Token,
    string OperationDescription,
    string DetailedDescription,
    string TransactionCode,
    string BranchCode,
    decimal StatementBalance,
    string MovementName,
    string CheckNumber);

public record TreasuryImportBankStatementBatchRequest(
    int CompanyId,
    string BankAccountNumber,
    DateTime StatementDate,
    IReadOnlyList<TreasuryImportBankStatementItemDto> Items);

public record TreasuryImportBankStatementItemDto(
    string Reference,
    decimal Amount,
    int MovementType,
    DateTime? ValueDate,
    string? OperationDescription,
    string? DetailedDescription,
    string? TransactionCode,
    string? BranchCode,
    decimal StatementBalance,
    string? CheckNumber);

// 6. Movimientos de Cuentas Bancarias (L679)
public record TreasuryBankTransactionFilterRequest(
    int CompanyId,
    string? OwnBankAccount = null,
    DateTime? StartDate = null,
    DateTime? EndDate = null,
    string? Status = null,
    string? Search = null);

public record TreasuryBankTransactionDto(
    int Id,
    int CompanyId,
    decimal Amount,
    string Concept,
    DateTime TransactionDate,
    DateTime? BankDate,
    int? WorkerId,
    int? BeneficiaryId,
    string BeneficiaryName,
    int MovementType,
    string Status,
    string MovementReason,
    string OwnBankAccount,
    string ThirdPartyAccount,
    int? OwnBankAccountId,
    int? ThirdPartyAccountId,
    string Reference,
    decimal RunningBalance,
    decimal CommissionAmount,
    decimal ExchangeRate,
    bool IsConciliated,
    DateTime? ConciliationDate,
    int? AccountingVoucherId);

public record CreateTreasuryBankTransactionRequest(
    int CompanyId,
    decimal Amount,
    string Concept,
    DateTime TransactionDate,
    string OwnBankAccount,
    int MovementType,
    string MovementReason,
    string? ThirdPartyAccount,
    int? WorkerId,
    int? BeneficiaryId,
    string? BeneficiaryName,
    string? Reference,
    decimal? CommissionAmount,
    decimal? ExchangeRate,
    int? AccountingVoucherId);

public record ConciliateBankTransactionRequest(
    int CompanyId,
    int TransactionId,
    string ReconciliationNotes,
    string ConciliatedBy);
