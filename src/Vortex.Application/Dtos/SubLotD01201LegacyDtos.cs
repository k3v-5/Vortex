using System;
using System.Collections.Generic;

namespace Vortex.Application.Dtos;

// ============================================================================
// L1088: brwReporteFacturaCanceladas.aspx
// ============================================================================

public record CanceledInvoiceReportItemLegacyDto(
    int InvoiceId,
    string Serie,
    string Folio,
    int CustomerId,
    string CustomerName,
    DateTime CreatedAtUtc,
    DateTime? TimbradoAtUtc,
    DateTime? CancelledAtUtc,
    string ModifiedByUser,
    decimal Subtotal,
    decimal VatAmount,
    decimal RetentionVatAmount,
    decimal TotalAmount,
    decimal PaidAmount,
    decimal Balance,
    string Status,
    string CancellationReason,
    string FiscalUuid);

public record CanceledInvoicesReportResultLegacyDto(
    int CompanyId,
    int RowCount,
    decimal TotalCancelledAmount,
    IReadOnlyList<CanceledInvoiceReportItemLegacyDto> Items);

public record RefreshCanceledInvoiceSatStatusLegacyRequest(
    int CompanyId,
    int InvoiceId,
    string SatStatus,
    string? PerformedBy = null);

public record SendInvoiceCancellationLegacyRequest(
    int CompanyId,
    int InvoiceId,
    string? CancellationReason = null,
    string? PerformedBy = null);

public record InvoiceCancellationActionResultLegacyDto(
    int InvoiceId,
    string ResultingStatus,
    string Message);

// ============================================================================
// L1089: brwReporteFacturacion.aspx
// ============================================================================

public record BillingOperationsReportItemLegacyDto(
    int InvoiceId,
    string Serie,
    string Folio,
    int CustomerId,
    string CustomerName,
    decimal Subtotal,
    decimal VatAmount,
    decimal RetentionVatAmount,
    decimal TotalAmount,
    string Status,
    DateTime CreatedAtUtc,
    bool HasRevisionDate,
    DateTime? RevisionDateUtc,
    DateTime? CollectionSentDateUtc,
    string ContraReceiptFolio,
    string ReferenceCode);

public record BillingOperationsReportResultLegacyDto(
    int CompanyId,
    int RowCount,
    decimal GrandTotalAmount,
    int WithRevisionDateCount,
    int WithoutRevisionDateCount,
    IReadOnlyList<BillingOperationsReportItemLegacyDto> Items);

public record UpdateBillingInvoiceControlMetadataLegacyRequest(
    int CompanyId,
    IReadOnlyList<int> InvoiceIds,
    string ActionType,
    DateTime? TargetDateUtc = null,
    string? ReferenceCode = null,
    string? PerformedBy = null);

public record GenerateBatchContraReceiptFromBillingLegacyRequest(
    int CompanyId,
    int CustomerId,
    string CustomerName,
    IReadOnlyList<int> InvoiceIds,
    bool RequireRevisionDate = true,
    string? PerformedBy = null);

public record BillingControlActionResultLegacyDto(
    int AffectedCount,
    int? ContraReceiptId,
    string ContraReceiptFolio,
    string Message);

// ============================================================================
// L1090: brwReporteFacturacionActivos.aspx
// ============================================================================

public record AssetsBillingReportItemLegacyDto(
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
    decimal Total,
    string Status,
    string FiscalUuid,
    bool CanReactivate);

public record AssetsBillingReportResultLegacyDto(
    int CompanyId,
    int RowCount,
    decimal TotalAmountMxn,
    decimal TotalAmountUsd,
    IReadOnlyList<AssetsBillingReportItemLegacyDto> Items);

public record ReactivateCanceledAssetCfdiResultLegacyDto(
    long DocumentId,
    string Status,
    string Message);

// ============================================================================
// L1091–L1093: brwReporteFacturacionSaldo[_v2 / DetalleAbono].aspx
// ============================================================================

public record BillingInvoicePaymentBreakdownLegacyDto(
    int ApplicationId,
    string PaymentFolio,
    DateTime PaymentDateUtc,
    int PartialityNumber,
    decimal PaidAmount,
    decimal RemainingBalance,
    string PaymentStatus);

public record BillingBalanceReportItemLegacyDto(
    int InvoiceId,
    string Serie,
    string Folio,
    int CustomerId,
    string CustomerName,
    string CustomerRfc,
    string Currency,
    DateTime CreatedAtUtc,
    DateTime? TimbradoAtUtc,
    decimal Subtotal,
    decimal VatAmount,
    decimal RetentionVatAmount,
    decimal TotalAmount,
    decimal PaidAmount,
    decimal OutstandingBalance,
    bool HasContraReceipt,
    string ContraReceiptFolio,
    bool SentToCancel,
    string Status,
    string FiscalUuid,
    IReadOnlyList<BillingInvoicePaymentBreakdownLegacyDto> PaymentApplications);

public record BillingBalancesReportResultLegacyDto(
    int CompanyId,
    DateTime StartDateUtc,
    DateTime EndDateUtc,
    IReadOnlyList<string> AvailableSeries,
    int RowCount,
    decimal TotalSubtotal,
    decimal TotalVat,
    decimal TotalRetentionVat,
    decimal TotalAmount,
    decimal TotalPaidAmount,
    decimal TotalOutstandingBalance,
    IReadOnlyList<BillingBalanceReportItemLegacyDto> Items);
