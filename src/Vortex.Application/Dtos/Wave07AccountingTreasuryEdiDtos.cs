using System;
using System.Collections.Generic;

namespace Vortex.Application.Dtos;

public record FinancialStatementAccountRowWave07Dto(
    int AccountId,
    string AccountCode,
    string AccountName,
    string Classification,
    string Nature,
    bool IsPostable,
    string SatGroupCode);

public record ToggleFinancialAccountMappingWave07Request(
    int AccountId,
    string StatementType,
    bool IncludeInStatement);

public record AccountingAuxRowWave07Dto(
    int EntryItemId,
    int JournalEntryId,
    string Folio,
    DateTime EntryDateUtc,
    string AccountCode,
    string AccountName,
    decimal Debit,
    decimal Credit,
    string LineConcept);

public record BankDepositAttachmentRowWave07Dto(
    int ComplementId,
    string Folio,
    string CustomerName,
    string CustomerRfc,
    decimal TotalAmountPaid,
    DateTime PaymentDateUtc,
    string? OperationReference);

public record AttachBankDepositComplementWave07Request(
    int CustomerId,
    string CustomerName,
    string CustomerRfc,
    decimal AmountPaid,
    string Folio,
    string OperationReference,
    string PaymentFormSat = "03");

public record ApplyInvoicesToDepositWave07Request(
    int CustomerId,
    int BankMovementId,
    string InvoiceFolio,
    int InvoiceId,
    decimal AmountToApply);

public record EdiErrorBatchRowWave07Dto(
    int ErrorId,
    int BatchId,
    string BatchFolio,
    string TradingPartnerCode,
    int RecordLineNumber,
    string SegmentIdentifier,
    string ErrorCode,
    string ErrorDescription,
    bool IsResolved);

public record ReprocessEdiErrorsWave07Request(
    IReadOnlyList<int> ErrorIds,
    string? ResolutionNotes = null);

public record LegacyPickActionResultWave07Dto(
    bool Success,
    int AffectedId,
    string Message);
