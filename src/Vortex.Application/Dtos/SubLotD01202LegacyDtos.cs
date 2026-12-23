using System;
using System.Collections.Generic;

namespace Vortex.Application.Dtos;

// ============================================================================
// L1094: brwReporteFacturacionSaldoLogistica.aspx
// ============================================================================

public record LogisticsBillingBalanceItemLegacyDto(
    int Id,
    int InvoiceId,
    string InvoiceFolio,
    int ClientId,
    string ClientName,
    string FiscalUuid,
    DateTime InvoiceDateUtc,
    DateTime DueDateUtc,
    decimal TotalAmountMxn,
    decimal PaidAmountMxn,
    decimal CurrentBalanceMxn,
    int DaysOverdue,
    string AgingBucket,
    DateTime? LastPaymentDateUtc);

public record LogisticsBillingBalancesReportResultLegacyDto(
    int CompanyId,
    DateTime StartDateUtc,
    DateTime EndDateUtc,
    int RowCount,
    decimal TotalBilledMxn,
    decimal TotalPaidMxn,
    decimal TotalOutstandingMxn,
    IReadOnlyList<LogisticsBillingBalanceItemLegacyDto> Items);

// ============================================================================
// L1095–L1097: brwReportefacturaMaster[_v2 / Completo].aspx
// ============================================================================

public record MasterInvoiceReportItemLegacyDto(
    long DocumentId,
    string Serie,
    string Folio,
    string TipoComprobante,
    string ReceiverRfc,
    string ReceiverName,
    DateTime IssuedAtUtc,
    DateTime? StampedAtUtc,
    string Currency,
    decimal ExchangeRate,
    decimal Subtotal,
    decimal VatAmount,
    decimal RetainedTaxAmount,
    decimal Total,
    string Status,
    string FiscalUuid,
    bool HasPendingSatCancellation,
    string AdditionalTrackingNotes);

public record MasterInvoicesReportResultLegacyDto(
    int CompanyId,
    int RowCount,
    decimal TotalSubtotal,
    decimal TotalVat,
    decimal TotalRetainedTax,
    decimal TotalAmountMxn,
    decimal TotalAmountUsd,
    IReadOnlyList<MasterInvoiceReportItemLegacyDto> Items);

public record UpdateMasterInvoiceAdditionalDataLegacyRequest(
    int CompanyId,
    IReadOnlyList<long> DocumentIds,
    string? RequisitionNumber = null,
    string? PurchaseOrderNumber = null,
    string? ConfirmationFolio = null,
    string? PerformedBy = null);

public record MasterInvoiceActionResultLegacyDto(
    int AffectedCount,
    string Message);

// ============================================================================
// L1098–L1099: brwReporteFacturasCXP.aspx & brwReporteFacturasCXP2.aspx
// ============================================================================

public record CxpInvoiceReportItemLegacyDto(
    int InvoiceId,
    int BeneficiaryId,
    string VendorRfc,
    string VendorName,
    string Serie,
    string Folio,
    string UuidFiscal,
    DateTime IssueDateUtc,
    DateTime DueDateUtc,
    DateTime ReceptionDateUtc,
    DateTime? ApprovalDateUtc,
    DateTime? PaymentDateUtc,
    string Currency,
    decimal Subtotal,
    decimal TaxIva,
    decimal TaxRetIva,
    decimal TotalAmount,
    decimal PaidAmount,
    decimal CurrentBalance,
    string Status,
    string ExpenseConceptName,
    bool HasXml,
    bool HasPdf,
    string Notes,
    string ApprovalNotes);

public record CxpInvoicesReportResultLegacyDto(
    int CompanyId,
    DateTime StartDateUtc,
    DateTime EndDateUtc,
    int RowCount,
    decimal TotalAmountMxn,
    decimal TotalPaidMxn,
    decimal TotalCurrentBalanceMxn,
    IReadOnlyList<CxpInvoiceReportItemLegacyDto> Items);

public record DecideVendorSubmittedCxpInvoiceLegacyRequest(
    int CompanyId,
    int InvoiceId,
    bool IsApproved,
    DateTime? TentativePaymentDateUtc = null,
    string? Comment = null,
    string? PerformedBy = null);

public record ScheduleCxpPaymentWithAdvanceLegacyRequest(
    int CompanyId,
    int InvoiceId,
    decimal PaymentAmount,
    int? AdvanceDepositId = null,
    string? PaymentReference = null,
    string? PerformedBy = null);

public record GenerateCxpContraReceiptLegacyRequest(
    int CompanyId,
    IReadOnlyList<int> InvoiceIds,
    string? PerformedBy = null);

public record GenerateCxpContraReceiptResultLegacyDto(
    int ContraReceiptId,
    string ContraReceiptFolio,
    int IncludedInvoicesCount,
    decimal TotalAmount,
    string Message);

public record AddCxpInvoiceCommentLegacyRequest(
    int CompanyId,
    int InvoiceId,
    string Comment,
    string? PerformedBy = null);

public record CxpInvoiceCommentsResultLegacyDto(
    int InvoiceId,
    IReadOnlyList<string> Comments);
