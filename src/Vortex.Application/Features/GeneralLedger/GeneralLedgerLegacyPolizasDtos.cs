using System;
using Vortex.Domain.Entities;

namespace Vortex.Application.Features.GeneralLedger;

public record SaveJournalEntryHeaderLegacyRequest(
    int CompanyId,
    int? JournalEntryId,
    int FiscalYear,
    int FiscalMonth,
    JournalEntryType EntryType,
    string Series,
    DateTime EntryDateUtc,
    string Concept,
    bool AccountingBalanceEnabled,
    bool FiscalBalanceEnabled,
    string? BeneficiaryName,
    string? BeneficiaryType,
    string? OriginSource,
    int? ModuleId,
    bool IsTemplate,
    string User
);

public record AddOrUpdateJournalEntryLineLegacyRequest(
    int CompanyId,
    int JournalEntryId,
    int? LineId,
    string AccountCode,
    string? CostCenterCode,
    decimal Debit,
    decimal Credit,
    string Reference,
    string LineConcept,
    string User
);

public record AttachJournalEntryVoucherLegacyRequest(
    int CompanyId,
    int JournalEntryId,
    string FiscalUuid,
    string IssuerRfc,
    string ReceiverRfc,
    decimal Amount,
    DateTime VoucherDateUtc,
    string? PaymentMethodSat,
    string User
);

public record GenerateNegativeContraEntryLegacyRequest(
    int CompanyId,
    int SourceJournalEntryId,
    string User
);

public record CloneJournalEntryLegacyRequest(
    int CompanyId,
    int SourceJournalEntryId,
    DateTime TargetEntryDateUtc,
    int TargetFiscalYear,
    int TargetFiscalMonth,
    string User
);

public record GenerateFromTemplateLegacyRequest(
    int CompanyId,
    int TemplateJournalEntryId,
    DateTime TargetEntryDateUtc,
    int TargetFiscalYear,
    int TargetFiscalMonth,
    string User
);

public record CancelJournalEntryLegacyRequest(
    int CompanyId,
    int JournalEntryId,
    string CancellationReason,
    string User
);

public record ReopenJournalEntryLegacyRequest(
    int CompanyId,
    int JournalEntryId,
    string User
);

public record AccountLookupLegacyDto(
    int Id,
    string AccountCode,
    string AccountName,
    bool IsPostable,
    bool IsActive
);

public record LegacyPolizaOperationResultDto(
    JournalEntryDetailDto? Entry,
    string Message,
    int? AffectedPayableInvoiceId = null
);
