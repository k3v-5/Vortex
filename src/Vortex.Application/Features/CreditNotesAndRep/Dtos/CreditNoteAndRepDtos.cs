using System;
using System.Collections.Generic;
using Vortex.Domain.Entities;

namespace Vortex.Application.Features.CreditNotesAndRep.Dtos;

public record CreditNoteSummaryDto(
    int Id,
    int CompanyId,
    string Folio,
    string Serie,
    int CustomerId,
    string CustomerName,
    string CustomerRfc,
    string Currency,
    decimal Subtotal,
    decimal VatAmount,
    decimal RetentionVatAmount,
    decimal TotalAmount,
    decimal AvailableBalance,
    CreditNoteStatus Status,
    CreditNoteConceptType ConceptType,
    string? FiscalUuid,
    DateTime? TimbradoAtUtc,
    BillingPacProvider PacProvider,
    bool RequiresDualApproval,
    bool IsApproved,
    string? ApprovedByUser,
    string SecurityHashSha256,
    DateTime CreatedAtUtc);

public record CreditNoteItemDto(
    int Id,
    int CreditNoteId,
    string SatProductCode,
    string SatUnitCode,
    string Description,
    decimal Quantity,
    decimal UnitPrice,
    decimal Subtotal,
    decimal VatAmount,
    decimal RetentionVatAmount,
    decimal TotalAmount,
    int? RelatedFreightInvoiceId,
    string? RelatedInvoiceFolio);

public record CreditNoteApplicationDto(
    int Id,
    int CreditNoteId,
    int FreightInvoiceId,
    string InvoiceFolio,
    string? InvoiceFiscalUuid,
    decimal PreviousInvoiceBalance,
    decimal AppliedAmount,
    decimal RemainingInvoiceBalance,
    int InstallmentNumber,
    DateTime AppliedAtUtc,
    string AppliedByUser,
    string ApplicationNotes,
    string SecurityTokenSha256);

public record CreditNoteDetailDto(
    CreditNoteSummaryDto Note,
    List<CreditNoteItemDto> Items,
    List<CreditNoteApplicationDto> Applications);

public record CreateCreditNoteItemCommand(
    string SatProductCode,
    string SatUnitCode,
    string Description,
    decimal Quantity,
    decimal UnitPrice,
    int? RelatedFreightInvoiceId,
    string? RelatedInvoiceFolio);

public record CreateCreditNoteCommand(
    int CompanyId,
    int CustomerId,
    string CustomerName,
    string CustomerRfc,
    string CustomerTaxRegime,
    string CustomerZipCode,
    string Currency,
    decimal ExchangeRate,
    CreditNoteConceptType ConceptType,
    string ReasonNotes,
    decimal VatRate,
    bool ApplyRetention,
    List<CreateCreditNoteItemCommand> Items);

public record StampCreditNoteCommand(
    int CreditNoteId,
    bool ForceFailoverPac,
    string? RequestedByUser);

public record StampCreditNoteResultDto(
    int CreditNoteId,
    string FiscalUuid,
    string SatSeal,
    string CfdiSeal,
    DateTime TimbradoAtUtc,
    BillingPacProvider PacUsed,
    bool WasFailover,
    string SecurityHashSha256);

public record AuthorizeCreditNoteCommand(
    int CreditNoteId,
    string ApprovedByUser,
    string ApprovalComments);

public record ApplyCreditNoteToInvoiceCommand(
    int CreditNoteId,
    int FreightInvoiceId,
    decimal AmountToApply,
    string AppliedByUser,
    string ApplicationNotes);

public record CreditNoteApplicationResultDto(
    int ApplicationId,
    int CreditNoteId,
    int FreightInvoiceId,
    string InvoiceFolio,
    decimal AppliedAmount,
    decimal NewAvailableBalance,
    decimal NewInvoiceRemainingBalance,
    string SecurityTokenSha256);

public record CreatePaymentReceiptDocRelatedCommand(
    int FreightInvoiceId,
    string InvoiceFiscalUuid,
    string InvoiceSerie,
    string InvoiceFolio,
    decimal PreviousBalanceAmount,
    decimal PaidAmount,
    int InstallmentNumber);

public record CreatePaymentReceiptCommand(
    int CompanyId,
    int CustomerId,
    string CustomerName,
    string CustomerRfc,
    string CustomerTaxRegime,
    string CustomerZipCode,
    DateTime PaymentDateUtc,
    string PaymentFormSat,
    string Currency,
    decimal ExchangeRate,
    decimal TotalAmountPaid,
    string? OperationReference,
    string? SenderBankName,
    string? SenderAccountOrClabe,
    string? ReceiverBankName,
    string? ReceiverAccountOrClabe,
    List<CreatePaymentReceiptDocRelatedCommand> RelatedDocuments);

public record PaymentReceiptDocRelatedDto(
    int Id,
    int PaymentReceiptComplementId,
    int FreightInvoiceId,
    string InvoiceFiscalUuid,
    string InvoiceSerie,
    string InvoiceFolio,
    int InstallmentNumber,
    decimal PreviousBalanceAmount,
    decimal PaidAmount,
    decimal RemainingBalanceAmount,
    decimal BaseAmountIva,
    decimal TaxAmountIva,
    decimal RetentionTaxAmount);

public record PaymentReceiptSummaryDto(
    int Id,
    int CompanyId,
    string Folio,
    string Serie,
    int CustomerId,
    string CustomerName,
    string CustomerRfc,
    DateTime PaymentDateUtc,
    string PaymentFormSat,
    string Currency,
    decimal TotalAmountPaid,
    string? OperationReference,
    string? ReceiverBankName,
    string? ReceiverAccountOrClabe,
    PaymentReceiptStatus Status,
    string? FiscalUuid,
    DateTime? TimbradoAtUtc,
    BillingPacProvider PacProvider,
    string SecurityHashSha256,
    int RelatedDocumentsCount,
    DateTime CreatedAtUtc);

public record PaymentReceiptDetailDto(
    PaymentReceiptSummaryDto Receipt,
    List<PaymentReceiptDocRelatedDto> RelatedDocuments);

public record StampPaymentReceiptCommand(
    int PaymentReceiptId,
    bool ForceFailoverPac,
    string? RequestedByUser);

public record StampPaymentReceiptResultDto(
    int PaymentReceiptId,
    string FiscalUuid,
    string SatSeal,
    string CfdiSeal,
    DateTime TimbradoAtUtc,
    BillingPacProvider PacUsed,
    bool WasFailover,
    string SecurityHashSha256);

public record CollectionForecastItemDto(
    int Id,
    int CompanyId,
    int CustomerId,
    string CustomerName,
    int FreightInvoiceId,
    string InvoiceFolio,
    DateTime InvoiceIssueDateUtc,
    DateTime DueDateUtc,
    int OverdueDays,
    decimal TotalInvoiceAmount,
    decimal TotalAppliedCreditNotes,
    decimal TotalPaidAmount,
    decimal CurrentBalance,
    decimal ProjectedCollectionAmount,
    DateTime? CustomerPromiseDateUtc,
    CollectionForecastRiskLevel RiskLevel,
    string CollectorNotes);

public record CreditNotesAndRepStatsDto(
    int CompanyId,
    int TotalCreditNotesCount,
    int PendingApprovalCount,
    int StampedCreditNotesCount,
    decimal TotalCreditNotesAmount,
    decimal TotalAvailableBalance,
    int TotalRepReceiptsCount,
    int StampedRepCount,
    decimal TotalRepAmountCollected,
    decimal TotalForecastProjectedAmount);
