namespace Vortex.Application.Dtos;

public record ChartOfAccountDto(
    int Id,
    int CompanyId,
    string AccountNumber,
    string AccountName,
    string SatGroupingCode,
    int AccountLevel,
    string Nature,
    string? ParentAccountNumber,
    bool IsAffectable,
    bool IsActive
);

public record CreateChartOfAccountRequest(
    string AccountNumber,
    string AccountName,
    string SatGroupingCode,
    int AccountLevel,
    string Nature,
    string? ParentAccountNumber,
    bool IsAffectable
);

public record TrialBalanceItemDto(
    int Id,
    int TrialBalanceId,
    string AccountNumber,
    string SatGroupingCode,
    string AccountName,
    decimal InitialDebit,
    decimal InitialCredit,
    decimal PeriodDebit,
    decimal PeriodCredit,
    decimal EndingDebit,
    decimal EndingCredit
);

public record TrialBalanceDto(
    int Id,
    int CompanyId,
    int FiscalYear,
    int FiscalMonth,
    string BalanceType,
    DateTime DeliveryDateUtc,
    decimal TotalInitialDebit,
    decimal TotalInitialCredit,
    decimal TotalPeriodDebit,
    decimal TotalPeriodCredit,
    decimal TotalEndingDebit,
    decimal TotalEndingCredit,
    string Status,
    string? SatXmlContent,
    string? ValidationRemarks,
    string? GeneratedBy,
    IReadOnlyList<TrialBalanceItemDto> Items
);

public record GenerateTrialBalanceRequest(
    int FiscalYear,
    int FiscalMonth,
    string BalanceType 
);

public record VoucherFiscalSupportDto(
    int Id,
    int AccountingVoucherEntryId,
    string SupportType,
    string? Uuid,
    string? Rfc,
    decimal Amount,
    string Currency,
    decimal ExchangeRate,
    string? SourceBank,
    string? SourceAccount,
    string? TargetBank,
    string? TargetAccount,
    string? BeneficiaryName,
    DateTime? PaymentDateUtc
);

public record AccountingVoucherEntryDto(
    int Id,
    int AccountingVoucherId,
    int ChartOfAccountId,
    string AccountNumber,
    string AccountName,
    string Concept,
    decimal Debit,
    decimal Credit,
    int EntryOrder,
    IReadOnlyList<VoucherFiscalSupportDto> FiscalSupports
);

public record AccountingVoucherDto(
    int Id,
    int CompanyId,
    string Folio,
    string VoucherType,
    DateTime AccountingDateUtc,
    string Concept,
    decimal TotalDebit,
    decimal TotalCredit,
    bool IsBalanced,
    string Status,
    int? AccountingFiscalPeriodId,
    string? ReferenceOrigin,
    int? ReferenceId,
    IReadOnlyList<AccountingVoucherEntryDto> Entries
);

public record CreateVoucherFiscalSupportRequest(
    string SupportType, 
    string? Uuid,
    string? Rfc,
    decimal Amount,
    string Currency,
    decimal ExchangeRate,
    string? SourceBank,
    string? SourceAccount,
    string? TargetBank,
    string? TargetAccount,
    string? BeneficiaryName,
    DateTime? PaymentDateUtc
);

public record CreateAccountingVoucherEntryRequest(
    int ChartOfAccountId,
    string AccountNumber,
    string AccountName,
    string Concept,
    decimal Debit,
    decimal Credit,
    int EntryOrder,
    List<CreateVoucherFiscalSupportRequest>? FiscalSupports
);

public record CreateAccountingVoucherRequest(
    string VoucherType, 
    DateTime AccountingDateUtc,
    string Concept,
    string? ReferenceOrigin,
    int? ReferenceId,
    List<CreateAccountingVoucherEntryRequest> Entries
);

public record AccountingFiscalPeriodDto(
    int Id,
    int CompanyId,
    int FiscalYear,
    int FiscalMonth,
    string PeriodStatus,
    DateTime? ClosedAtUtc,
    string? ClosedBy,
    string? ReopenedBy,
    DateTime? ReopenedAtUtc
);

public record ClosePeriodRequest(
    int FiscalYear,
    int FiscalMonth,
    bool IsDefinitiveClosure
);

public record ReopenPeriodRequest(
    int FiscalYear,
    int FiscalMonth,
    string Reason
);
