using System;
using System.Collections.Generic;

namespace Vortex.Application.Dtos;

// ─── L1046: brwReporteCancelacionCFDIReiniciarValores.aspx ───

public record CfdiPendingCancellationResetItemLegacyDto(
    long CancellationRequestId,
    long BillingDocumentId,
    string Serie,
    string Folio,
    string UuidOriginal,
    string ReceptorName,
    decimal TotalAmount,
    string MotiveCode,
    string CancellationStatus,
    DateTime RequestedAtUtc);

public record ResetCfdiCancellationResultLegacyDto(
    long BillingDocumentId,
    int ResetRequestsCount,
    string RestoredBillingStatus,
    string Message);

// ─── L1047: brwReporteCancelaCXP.aspx ───

public record PayableInvoiceCancellationReportItemLegacyDto(
    int InvoiceId,
    int BeneficiaryId,
    string VendorRfc,
    string VendorName,
    string InvoiceSeries,
    string InvoiceFolio,
    decimal Subtotal,
    decimal TotalAmount,
    decimal PaidAmount,
    decimal CurrentBalance,
    string Status,
    DateTime IssueDateUtc,
    DateTime ReceptionDateUtc);

public record PayableInvoiceCancellationReportResultLegacyDto(
    int CompanyId,
    DateTime StartDateUtc,
    DateTime EndDateUtc,
    decimal TotalAmount,
    int CancelledCount,
    int TotalCount,
    IReadOnlyList<PayableInvoiceCancellationReportItemLegacyDto> Items);

public record CancelPayableInvoiceLegacyRequest(
    int CompanyId,
    int PayableInvoiceId,
    DateTime? CancellationDateUtc,
    string? User);

public record CancelPayableInvoiceResultLegacyDto(
    int PayableInvoiceId,
    string NewStatus,
    DateTime CancellationDateUtc,
    string Message);

// ─── L1048: brwReporteCargasDiesel.aspx ───

public record DieselFuelChargeReportItemLegacyDto(
    int ChargeId,
    string ChargeFolio,
    int UnitId,
    string UnitCode,
    int DriverId,
    string DriverFullName,
    int? TripId,
    string? TripFolio,
    string StationName,
    string TicketNumber,
    decimal LitersCharged,
    decimal UnitPrice,
    decimal TotalAmount,
    string Status,
    string? SettlementFolio,
    DateTime DispatchedAtUtc);

public record DieselFuelChargeReportResultLegacyDto(
    int CompanyId,
    DateTime StartDateUtc,
    DateTime EndDateUtc,
    decimal TotalLiters,
    decimal TotalAmount,
    int TotalCount,
    IReadOnlyList<DieselFuelChargeReportItemLegacyDto> Items);

// ─── L1049, L1050 & L1051: Reportes CartaPorte y Pedidos sin CartaPorte ───

public record CartaPortePendingOrCancelledReportItemLegacyDto(
    int CartaPorteId,
    string Folio,
    string Series,
    string DocumentType,
    int? RelatedTripOrderId,
    string TripReferenceFolio,
    string ClientName,
    string EconomicNumber,
    string OperatorName,
    string StampingStatus,
    decimal TotalAmount,
    DateTime CreatedAtUtc);

public record ReleaseCartaPorteFromInvoiceResultLegacyDto(
    int CartaPorteId,
    string NewStatus,
    string Message);

public record OrderWithoutCartaPorteItemLegacyDto(
    int AssignmentOrderId,
    string OrderSerie,
    string OrderFolio,
    string Status,
    string TripType,
    string? Origin,
    string? Destination,
    bool RebillingMode,
    DateTime CreatedAtUtc);

public record GenerateCartaPorteForOrderLegacyRequest(
    int CompanyId,
    int AssignmentOrderId,
    bool IsRebillingMode,
    string? ClientName,
    string? ClientTaxId,
    string? EconomicNumber,
    string? OperatorName,
    string? User);

public record GenerateCartaPorteForOrderResultLegacyDto(
    int CartaPorteId,
    int AssignmentOrderId,
    string CartaPorteFolio,
    string Message);

public record ConsolidatedCartaPorteReportItemLegacyDto(
    int CartaPorteId,
    string Folio,
    string DocumentType,
    string ClientName,
    string TripReferenceFolio,
    string EconomicNumber,
    string OperatorName,
    string StampingStatus,
    decimal SubtotalAmount,
    decimal TotalAmount,
    string RowColorHex,
    DateTime CreatedAtUtc);

public record ConsolidatedCartaPorteReportResultLegacyDto(
    int CompanyId,
    decimal TotalFreightCost,
    decimal TotalAmount,
    int TotalCount,
    IReadOnlyList<ConsolidatedCartaPorteReportItemLegacyDto> Items);
