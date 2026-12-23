namespace Vortex.Application.Features.ElectronicAccounting.Dtos;

public record CreateAccountingAccountRequest(
    int CompanyId,
    int? ParentAccountId,
    string AccountNumber,
    string AccountName,
    string AccountType, 
    string AccountSubtype, 
    int Level, 
    string Nature, 
    bool IsAffectable,
    int? SatGroupingCodeId,
    string? SatGroupingCode,
    string Currency = "MXN"
);

public record CreateJournalVoucherItemRequest(
    int LineNumber,
    int AccountId,
    string AccountNumber,
    string AccountName,
    string MovementType, 
    decimal DebitAmount,
    decimal CreditAmount,
    string Concept,
    string? Reference,
    string? FiscalUuid,
    string? CostCenter
);

public record CreateJournalVoucherRequest(
    int CompanyId,
    int FiscalYear,
    int PeriodNumber,
    string VoucherType, 
    string Series,
    int Folio,
    string Concept,
    DateTime VoucherDateUtc,
    string? Beneficiary,
    string? BeneficiaryType,
    string SourceModule,
    List<CreateJournalVoucherItemRequest> Items
);

public record ChangeAccountingPeriodStatusRequest(
    int CompanyId,
    int FiscalYear,
    int PeriodNumber,
    string TargetStatus, 
    string User
);

public record GenerateSatXmlRequest(
    int CompanyId,
    int FiscalYear,
    int PeriodNumber,
    string XmlType, 
    string Rfc
);

public record AccountingAccountDto(
    int Id,
    int CompanyId,
    int? ParentAccountId,
    string AccountNumber,
    string AccountName,
    string AccountType,
    string AccountSubtype,
    int Level,
    string Nature,
    bool IsAffectable,
    string Status,
    int? SatGroupingCodeId,
    string SatGroupingCode,
    string Currency,
    decimal CurrentBalance
);

public record JournalVoucherItemDto(
    int Id,
    int JournalVoucherId,
    int LineNumber,
    int AccountId,
    string AccountNumber,
    string AccountName,
    string MovementType,
    decimal DebitAmount,
    decimal CreditAmount,
    string Concept,
    string? Reference,
    string? FiscalUuid,
    string? CostCenter
);

public record JournalVoucherDto(
    int Id,
    int CompanyId,
    int FiscalYear,
    int PeriodNumber,
    string VoucherType,
    string Series,
    int Folio,
    string Concept,
    DateTime VoucherDateUtc,
    decimal TotalDebits,
    decimal TotalCredits,
    bool IsBalanced,
    string Status,
    string? Beneficiary,
    string? BeneficiaryType,
    Guid VoucherGuid,
    string SourceModule,
    List<JournalVoucherItemDto> Items
);

public record AccountingPeriodDto(
    int Id,
    int CompanyId,
    int FiscalYear,
    int PeriodNumber,
    DateTime StartDateUtc,
    DateTime EndDateUtc,
    string Status,
    int JournalVoucherCount,
    int IncomeVoucherCount,
    int ExpenseVoucherCount,
    int ClosingVoucherCount,
    DateTime? ClosedAtUtc,
    string? ClosedBy
);

public record TrialBalanceEntryDto(
    int AccountId,
    string AccountNumber,
    string AccountName,
    string SatGroupingCode,
    int Level,
    string Nature,
    decimal InitialBalance,
    decimal TotalDebits,
    decimal TotalCredits,
    decimal FinalBalance
);

public record TrialBalanceReportDto(
    int CompanyId,
    int FiscalYear,
    int PeriodNumber,
    decimal SumInitialDebits,
    decimal SumInitialCredits,
    decimal SumTotalDebits,
    decimal SumTotalCredits,
    decimal SumFinalDebits,
    decimal SumFinalCredits,
    bool IsBalanced,
    List<TrialBalanceEntryDto> Entries
);

public record SatXmlBatchDto(
    int Id,
    int CompanyId,
    int FiscalYear,
    int PeriodNumber,
    string XmlType,
    string Rfc,
    string Version,
    string GeneratedXmlContent,
    int TotalAccountsOrVouchers,
    decimal TotalDebits,
    decimal TotalCredits,
    string Status,
    DateTime GeneratedAtUtc
);

public record ElectronicAccountingSummaryDto(
    int TotalAccounts,
    int AffectableAccounts,
    int TotalVouchers,
    decimal TotalDebitsYear,
    decimal TotalCreditsYear,
    int OpenPeriods,
    int ClosedPeriods,
    int XmlBatchesGenerated
);
