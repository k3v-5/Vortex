using System;
using System.Collections.Generic;

namespace Vortex.Application.Dtos;

// ============================================================================
// L728 - brwcompletechecklist.aspx
// ============================================================================
public record PositionalChecklistOptionDto(
    string Text,
    bool Selected = false);

public record PositionalChecklistElementDto(
    string? Id,
    string Type,
    string Text,
    int X,
    int Y,
    int Width,
    IReadOnlyList<PositionalChecklistOptionDto>? Options = null);

public record PositionalChecklistFormLegacyDto(
    DynamicChecklistTemplateItemLegacyDto Template,
    int ElementsCount,
    string? DraftFormDataJson,
    DateTime? DraftUpdatedAtUtc,
    IReadOnlyList<PositionalChecklistElementDto> Elements);

public record CompletePositionalChecklistLegacyRequest(
    int CompanyId,
    int ChecklistTemplateId,
    string? Title,
    string FormDataJson,
    string User);

// ============================================================================
// L729 - brwcomprobantefiscalproveedores.aspx
// ============================================================================
public record VendorInvoiceBrowserFilterLegacyRequest(
    int CompanyId,
    string? Filter = null,
    string? Status = null,
    int? VendorId = null,
    DateTime? StartDateUtc = null,
    DateTime? EndDateUtc = null,
    bool OnlyPending = false);

public record VendorInvoiceBrowserRowLegacyDto(
    int Id,
    int CompanyId,
    int VendorId,
    string InvoiceNumber,
    string VendorRfc,
    string VendorLegalName,
    string FiscalUuid,
    DateTime IssueDateUtc,
    decimal Subtotal,
    decimal VatRetentionAmount,
    decimal TotalAmount,
    decimal CurrentBalance,
    string Status,
    DateTime DueDateUtc,
    bool IsThreeWayMatched,
    bool IsSatCompliant);

// ============================================================================
// L730 - brwcomprobantesfiscales_depositos.aspx
// ============================================================================
public record DepositCollectionApplicationFilterLegacyRequest(
    int CompanyId,
    string? Filter = null,
    string? Status = null,
    string? PaymentMethodSat = null,
    DateTime? StartDateUtc = null,
    DateTime? EndDateUtc = null);

public record DepositCollectionApplicationRowLegacyDto(
    int ApplicationId,
    int ItemId,
    int CompanyId,
    string ApplicationFolio,
    string CustomerName,
    string InvoiceFolio,
    string InvoiceUuid,
    DateTime PaymentDateUtc,
    decimal PreviousBalance,
    decimal AmountApplied,
    decimal RemainingBalance,
    int InstallmentNumber,
    string PaymentMethodSat,
    string ReferenceOrTrackingKey,
    string Status);

// ============================================================================
// L731 & L732 - brwConciliacionbanco.aspx / brwConciliacionbanco_v2.aspx
// ============================================================================
public record LegacyBankReconciliationAccountItemDto(
    int Id,
    int CompanyId,
    string BankName,
    string AccountNumber,
    string Alias,
    string DisplayLabel);

public record UpsertLegacyBankReconciliationHeaderRequest(
    int Id,
    int CompanyId,
    int BankAccountId,
    int PeriodYear,
    int PeriodMonth,
    DateTime PeriodStartDateUtc,
    DateTime PeriodEndDateUtc,
    int StatementRecordCount,
    decimal StatementClosingBalance,
    string ConciliationType,
    string User);

public record LegacyBankReconciliationHeaderStateDto(
    int Id,
    int CompanyId,
    string Folio,
    int BankAccountId,
    string BankAccountLabel,
    int PeriodYear,
    int PeriodMonth,
    DateTime PeriodStartDateUtc,
    DateTime PeriodEndDateUtc,
    int TotalStatementItemsCount,
    int ReconciledItemsCount,
    int PendingItemsCount,
    decimal StatementClosingBalance,
    decimal FinalBookBalance,
    decimal TotalDeposits,
    decimal TotalWithdrawals,
    string ConciliationType,
    string Status,
    string? PreviousPeriodStatus,
    bool CanClose,
    bool CanReopen,
    bool CanEditBalances);

public record LegacyBankReconciliationFilterRequest(
    int CompanyId,
    int? BankReconciliationRecordId = null,
    int? BankAccountId = null,
    string? Reference = null,
    DateTime? StartDateUtc = null,
    DateTime? EndDateUtc = null,
    bool PendingOnly = false,
    string? MovementType = null,
    decimal? Amount = null);

public record LegacyBankReconciliationStatementLineDto(
    int Id,
    int CompanyId,
    int? BankReconciliationRecordId,
    int? MatchedBankMovementId,
    DateTime OperationDateUtc,
    string BankReference,
    string Concept,
    decimal Amount,
    string MovementType,
    decimal RunningBalance,
    string Status,
    string ReconciliationLabel);

public record LegacyBankReconciliationSummaryRowDto(
    string Category,
    int MovementCount,
    int DebitsCount,
    decimal DebitsAmount,
    int CreditsCount,
    decimal CreditsAmount);

public record AttachBankReconciliationDossierDocRequest(
    int CompanyId,
    int BankReconciliationRecordId,
    string DocumentType,
    string DocumentTitle,
    string FileChecksumSha256,
    long DocumentSizeBytes,
    string User);

public record LegacyBankReconciliationDossierDocDto(
    int Id,
    int CompanyId,
    int BankReconciliationRecordId,
    string DocumentType,
    string DocumentTitle,
    string FileChecksumSha256,
    long DocumentSizeBytes,
    string Status,
    DateTime CreatedAtUtc);

public record BankReconciliationActionByIdRequest(
    int CompanyId,
    int BankReconciliationRecordId,
    string User);

public record UnreconcileBankMatchLegacyRequest(
    int CompanyId,
    int BankReconciliationRecordId,
    int BankStatementItemId,
    string User);

public record DeleteBankReconciliationStatementDayRequest(
    int CompanyId,
    int BankReconciliationRecordId,
    DateTime TargetDateUtc,
    string User);

// ============================================================================
// L733 - brwconciliacioncasetafactura.aspx
// ============================================================================
public record MonthlyTollPayableReconciliationFilterLegacyRequest(
    int CompanyId,
    string? Search = null,
    string? TagProvider = null,
    string? ReconciliationStatus = null);

public record CreateOrRecalculateMonthlyTollPayableReconciliationRequest(
    int CompanyId,
    string TagProvider,
    int? VendorInvoiceId,
    string? InvoiceUuid,
    DateTime PeriodStartDateUtc,
    DateTime PeriodEndDateUtc,
    string? Notes,
    string User);

public record AuthorizeMonthlyTollPayableDiscrepancyRequest(
    int CompanyId,
    int ReconciliationId,
    string Notes,
    string User);

public record MonthlyTollPayableReconciliationItemLegacyDto(
    int Id,
    int CompanyId,
    string ReconciliationFolio,
    string TagProvider,
    int? VendorInvoiceId,
    string InvoiceUuid,
    DateTime PeriodStartDateUtc,
    DateTime PeriodEndDateUtc,
    int TotalCrossingsCount,
    decimal InvoicedAmount,
    decimal CalculatedTollAmount,
    decimal AmountDiscrepancy,
    string ReconciliationStatus,
    string? AuthorizedBy,
    DateTime? AuthorizedAtUtc,
    string Notes);
