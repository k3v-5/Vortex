using System;
using System.Collections.Generic;

namespace Vortex.Application.Dtos;

// ============================================================================
// L1100: brwReporteFacturasPagadasComplemento.aspx & L1101: brwReporteFacturasPagosCliente.aspx
// ============================================================================

public record PaidInvoiceVsRepItemLegacyDto(
    int InvoiceId,
    string Serie,
    string Folio,
    int CustomerId,
    string CustomerName,
    decimal TotalInvoiceAmount,
    decimal PaidAmount,
    bool HasPaymentComplementRep,
    int? ComplementRepId,
    string ComplementUuid,
    string ComplementStatus);

public record PaidInvoicesVsRepReportResultLegacyDto(
    int CompanyId,
    int RowCount,
    int WithRepCount,
    int PendingRepCount,
    decimal TotalPaidAmount,
    IReadOnlyList<PaidInvoiceVsRepItemLegacyDto> Items);

public record ClientPaymentRepReportItemLegacyDto(
    int ApplicationId,
    int ApplicationItemId,
    int DepositId,
    int? ComplementRepId,
    string ComplementFolio,
    string ComplementUuid,
    string ComplementStatus,
    DateTime PaymentDateUtc,
    int ClientId,
    string ClientName,
    string InvoiceSerie,
    string InvoiceFolio,
    decimal InvoiceTotalAmount,
    decimal PaidAmount,
    decimal PendingBalance,
    decimal PaidVatAmount,
    decimal RetainedVatAmount);

public record ClientPaymentsRepReportResultLegacyDto(
    int CompanyId,
    DateTime StartDateUtc,
    DateTime EndDateUtc,
    int RowCount,
    decimal SumTotalInvoice,
    decimal SumAmountPaid,
    decimal SumPendingBalance,
    decimal SumPaidVat,
    decimal SumRetainedVat,
    IReadOnlyList<ClientPaymentRepReportItemLegacyDto> Items);

public record CancelClientPaymentRepLegacyRequest(
    int CompanyId,
    int ComplementId,
    string CancellationReason = "03",
    string? PerformedBy = null);

public record ClientPaymentRepActionResultLegacyDto(
    int ComplementId,
    string ResultingStatus,
    string Message);

// ============================================================================
// L1102: brwReporteFacturasProveedor.aspx
// ============================================================================

public record VendorInvoiceComplianceItemLegacyDto(
    int InvoiceId,
    string Serie,
    string Folio,
    string FiscalUuid,
    string VendorRfc,
    string VendorName,
    DateTime ReceptionDateUtc,
    decimal Subtotal,
    decimal VatAmount,
    decimal TotalAmount,
    string Status,
    bool HasPdf,
    bool HasXml);

public record VendorInvoicesComplianceReportResultLegacyDto(
    int CompanyId,
    DateTime StartDateUtc,
    DateTime EndDateUtc,
    int RowCount,
    decimal TotalAmountMxn,
    IReadOnlyList<VendorInvoiceComplianceItemLegacyDto> Items);

public record ToggleVendorInvoiceApplicableLegacyRequest(
    int CompanyId,
    int InvoiceId,
    bool MarkAsNotApplicable,
    string? PerformedBy = null);

public record VendorInvoiceComplianceActionResultLegacyDto(
    int InvoiceId,
    string ResultingStatus,
    string Message);

// ============================================================================
// L1103: brwReporteGastosEsxtraordinariosTimbres.aspx & L1104: brwReporteGastosExtraordinarios.aspx
// ============================================================================

public record ExtraordinaryReceiptStampingItemLegacyDto(
    int ReceiptId,
    string ReceiptFolio,
    int EmployeeId,
    string EmployeeName,
    string EmployeeNumber,
    DateTime IssueDateUtc,
    decimal TotalPerceptions,
    decimal TotalDeductions,
    decimal NetAmount,
    string ReasonDescription,
    string Status,
    string CfdiUuid,
    string AuthorizationToken);

public record ExtraordinaryReceiptsStampingReportResultLegacyDto(
    int CompanyId,
    int RowCount,
    decimal TotalNetAmount,
    int StampedCount,
    int PendingCount,
    IReadOnlyList<ExtraordinaryReceiptStampingItemLegacyDto> Items);

public record StampOrCancelExtraordinaryReceiptLegacyRequest(
    int CompanyId,
    int ReceiptId,
    bool CancelInsteadOfStamp = false,
    string? PerformedBy = null);

public record ExtraordinaryReceiptStampingActionResultLegacyDto(
    int ReceiptId,
    string Status,
    string CfdiUuid,
    string Message);

public record ExtraordinaryExpenseReportItemLegacyDto(
    int ReceiptMasterId,
    string ReceiptFolio,
    DateTime ReceiptDateUtc,
    int DriverEmployeeId,
    string DriverFullName,
    string TractorUnitCode,
    string TripFolio,
    decimal SubtotalAmountMxn,
    decimal TaxesAmountMxn,
    decimal TotalAmountMxn,
    string Status,
    string DigitalSignatureSha256,
    int DetailsCount);

public record ExtraordinaryExpensesReportResultLegacyDto(
    int CompanyId,
    DateTime StartDateUtc,
    DateTime EndDateUtc,
    int RowCount,
    decimal GrandTotalAmountMxn,
    IReadOnlyList<ExtraordinaryExpenseReportItemLegacyDto> Items);

// ============================================================================
// L1105: brwReporteHistorialMedico.aspx
// ============================================================================

public record MedicalHistoryReportItemLegacyDto(
    int RecordId,
    string SourceKind,
    int EmployeeId,
    string EmployeeName,
    int? Age,
    DateTime RecordDateUtc,
    string FolioOrTime,
    string VerdictOrStatus,
    string Notes);

public record MedicalHistoryReportResultLegacyDto(
    int CompanyId,
    DateTime StartDateUtc,
    DateTime EndDateUtc,
    int RowCount,
    IReadOnlyList<MedicalHistoryReportItemLegacyDto> Items);
