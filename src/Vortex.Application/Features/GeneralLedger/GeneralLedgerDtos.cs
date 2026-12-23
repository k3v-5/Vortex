using System;
using System.Collections.Generic;
using Vortex.Domain.Entities;

namespace Vortex.Application.Features.GeneralLedger;

public record JournalEntrySummaryDto(
    int Id,
    int CompanyId,
    string Folio,
    string Series,
    JournalEntryType EntryType,
    DateTime EntryDateUtc,
    int FiscalYear,
    int FiscalMonth,
    string Concept,
    decimal TotalDebits,
    decimal TotalCredits,
    bool IsBalanced,
    JournalEntryStatus Status,
    string? SourceModule,
    string? BeneficiaryName,
    string CryptographicHash
);

public record JournalEntryItemDto(
    int Id,
    int LineNumber,
    string AccountCode,
    string AccountName,
    string? CostCenterCode,
    decimal Debit,
    decimal Credit,
    string Reference,
    string LineConcept
);

public record JournalEntryVoucherDto(
    int Id,
    string FiscalUuid,
    string IssuerRfc,
    string ReceiverRfc,
    decimal Amount,
    DateTime VoucherDateUtc,
    string? PaymentMethodSat
);

public record JournalEntryDetailDto(
    JournalEntrySummaryDto Summary,
    IReadOnlyList<JournalEntryItemDto> Items,
    IReadOnlyList<JournalEntryVoucherDto> Vouchers
);

public record CreateJournalEntryItemRequest(
    int LineNumber,
    string AccountCode,
    string AccountName,
    string? CostCenterCode,
    decimal Debit,
    decimal Credit,
    string Reference,
    string LineConcept
);

public record CreateJournalEntryVoucherRequest(
    string FiscalUuid,
    string IssuerRfc,
    string ReceiverRfc,
    decimal Amount,
    DateTime VoucherDateUtc,
    string? PaymentMethodSat
);

public record CreateJournalEntryCommand(
    int CompanyId,
    string Series,
    JournalEntryType EntryType,
    DateTime EntryDateUtc,
    int FiscalYear,
    int FiscalMonth,
    string Concept,
    string? SourceModule,
    int? SourceEntityId,
    string? BeneficiaryName,
    string? BankAccount,
    IReadOnlyList<CreateJournalEntryItemRequest> Items,
    IReadOnlyList<CreateJournalEntryVoucherRequest>? Vouchers
);

public record ApplyJournalEntryCommand(
    int JournalEntryId,
    string AppliedByUser
);

public record CancelJournalEntryCommand(
    int JournalEntryId,
    string CancellationReason,
    string CancelledByUser
);

public record AccountingAccountDto(
    int Id,
    int CompanyId,
    string AccountCode,
    string AccountName,
    string? ParentAccountCode,
    int Level,
    AccountNature Nature,
    AccountClassification Classification,
    bool IsPostable,
    string SatGroupCode,
    string? SatGroupDescription,
    bool IsActive
);

public record CreateAccountingAccountCommand(
    int CompanyId,
    string AccountCode,
    string AccountName,
    string? ParentAccountCode,
    int Level,
    AccountNature Nature,
    AccountClassification Classification,
    bool IsPostable,
    string SatGroupCode,
    string? SatGroupDescription
);

public record AccountingPeriodDto(
    int Id,
    int CompanyId,
    int FiscalYear,
    int FiscalMonth,
    DateTime StartDate,
    DateTime EndDate,
    GeneralLedgerPeriodStatus Status,
    bool IsBankingClosed,
    bool IsAccountsPayableClosed,
    bool IsAccountsReceivableClosed,
    bool IsPayrollClosed,
    bool IsBillingClosed,
    DateTime? ClosedAtUtc,
    string? ClosedByUser
);

public record UpdatePeriodStatusAndLocksCommand(
    int CompanyId,
    int FiscalYear,
    int FiscalMonth,
    GeneralLedgerPeriodStatus Status,
    bool IsBankingClosed,
    bool IsAccountsPayableClosed,
    bool IsAccountsReceivableClosed,
    bool IsPayrollClosed,
    bool IsBillingClosed,
    string UpdatedByUser
);

public record DiotRecordDto(
    int Id,
    int CompanyId,
    int FiscalYear,
    int FiscalMonth,
    int VendorId,
    string VendorName,
    string VendorRfc,
    DiotThirdPartyType ThirdPartyType,
    DiotOperationType OperationType,
    decimal BasePaidAt16Vat,
    decimal BasePaidAt8VatBorder,
    decimal BasePaidAt0Vat,
    decimal ExemptAmount,
    decimal RetainedVatAmount,
    decimal TotalPaidAmount,
    string FiscalUuid,
    string CryptographicHash
);

public record GenerateDiotLayoutCommand(
    int CompanyId,
    int FiscalYear,
    int FiscalMonth
);

public record DiotLayoutResultDto(
    int CompanyId,
    int FiscalYear,
    int FiscalMonth,
    int TotalRecords,
    decimal TotalErogaciones,
    string PipeDelimitedLayoutText
);

public record TrialBalanceAccountDto(
    string AccountCode,
    string AccountName,
    int Level,
    decimal InitialDebit,
    decimal InitialCredit,
    decimal PeriodDebits,
    decimal PeriodCredits,
    decimal FinalDebit,
    decimal FinalCredit,
    string SatGroupCode
);

public record GeneralLedgerStatsDto(
    int TotalJournalEntries,
    decimal TotalDebits,
    decimal TotalCredits,
    decimal BalancedEntriesPercentage,
    int OpenPeriodsCount,
    int ClosedPeriodsCount,
    decimal DiotMonthlyTotal
);
