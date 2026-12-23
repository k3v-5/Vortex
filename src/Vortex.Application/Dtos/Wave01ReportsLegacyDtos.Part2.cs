using System;
using System.Collections.Generic;

namespace Vortex.Application.Dtos;

// ============================================================================
// L1114 & L1129: CustomerFreightOrders (Modify Amount & Operational Report)
// ============================================================================

public record OrderAmountModificationItemLegacyDto(
    int OrderId,
    string Folio,
    string BookingReference,
    int CustomerId,
    string CustomerName,
    string OriginLocationName,
    string DestinationLocationName,
    string ContainerNumber,
    decimal FreightRateAmount,
    decimal VatPercentage,
    decimal VatAmount,
    decimal VatRetentionPercentage,
    decimal VatRetentionAmount,
    decimal TotalAmount,
    DateTime OrderDateUtc,
    string Status);

public record OrderAmountModificationReportResultLegacyDto(
    int CompanyId,
    DateTime StartDateUtc,
    DateTime EndDateUtc,
    int RowCount,
    decimal TotalFreightRateMxn,
    decimal GrandTotalAmountMxn,
    IReadOnlyList<OrderAmountModificationItemLegacyDto> Items);

public record ModifyOrderBillingAmountLegacyRequest(
    int CompanyId,
    int OrderId,
    decimal NewFreightRateAmount,
    decimal? VatPercentage,
    decimal? VatRetentionPercentage,
    string? PerformedBy = null);

public record FreightOrderOperationalReportItemLegacyDto(
    int OrderId,
    string Folio,
    string BookingReference,
    int CustomerId,
    string CustomerName,
    string OriginLocationName,
    string DestinationLocationName,
    string AssignedTractorCode,
    string AssignedTrailerCode,
    string ContainerNumber,
    bool IsFullTrip,
    decimal FreightRateAmount,
    decimal TotalAmount,
    string InvoiceFolio,
    string Status,
    string Notes,
    DateTime OrderDateUtc);

public record FreightOrdersOperationalReportResultLegacyDto(
    int CompanyId,
    DateTime StartDateUtc,
    DateTime EndDateUtc,
    int RowCount,
    decimal TotalFreightRateMxn,
    decimal GrandTotalAmountMxn,
    IReadOnlyList<FreightOrderOperationalReportItemLegacyDto> Items);

public record SaveOrderDelayObservationLegacyRequest(
    int CompanyId,
    int OrderId,
    string ObservationText,
    string? PerformedBy = null);

// ============================================================================
// L1115: brwReporteMovimientosPatios.aspx (YardMovementOrder)
// ============================================================================

public record YardMovementReportItemLegacyDto(
    int MovementOrderId,
    string MovementFolio,
    int YardLocationId,
    string UnitOrTrailerIdentifier,
    string ContainerOrBooking,
    string OriginSlotCode,
    string DestinationSlotCode,
    string MovementReason,
    string YardMuleEconomicNumber,
    string YardOperatorFullName,
    string Status,
    int CycleDurationMinutes,
    decimal CostAmount,
    DateTime ScheduledAtUtc);

public record YardMovementsReportResultLegacyDto(
    int CompanyId,
    DateTime StartDateUtc,
    DateTime EndDateUtc,
    int RowCount,
    decimal TotalCostMxn,
    int TotalCycleMinutes,
    IReadOnlyList<YardMovementReportItemLegacyDto> Items);

// ============================================================================
// L1123: brwReporteNotasCargo.aspx (CfdiBillingDocument + Policy Recovery)
// ============================================================================

public record DebitNoteReportItemLegacyDto(
    long DocumentId,
    string Serie,
    string Folio,
    string TipoComprobante,
    string UuidSat,
    string RfcReceptor,
    string RazonSocialReceptor,
    string Moneda,
    decimal Subtotal,
    decimal Total,
    string EstadoTimbrado,
    DateTime FechaEmisionUtc);

public record DebitNotesReportResultLegacyDto(
    int CompanyId,
    DateTime StartDateUtc,
    DateTime EndDateUtc,
    int RowCount,
    decimal TotalSubtotalMxn,
    decimal GrandTotalMxn,
    IReadOnlyList<DebitNoteReportItemLegacyDto> Items);

public record RecoverCancelledDebitNotePolicyLegacyRequest(
    int CompanyId,
    long DocumentId,
    string? PerformedBy = null);

public record DebitNotePolicyRecoveryResultLegacyDto(
    long DocumentId,
    string NewEstadoTimbrado,
    string Message);

// ============================================================================
// L1124: brwReporteNotasDeCredito.aspx (CreditNote)
// ============================================================================

public record CreditNoteReportItemLegacyDto(
    int CreditNoteId,
    string Serie,
    string Folio,
    int CustomerId,
    string CustomerName,
    string CustomerRfc,
    string Currency,
    decimal Subtotal,
    decimal VatAmount,
    decimal RetentionVatAmount,
    decimal TotalAmount,
    decimal AvailableBalance,
    string Status,
    string FiscalUuid,
    DateTime CreatedAtUtc);

public record CreditNotesReportResultLegacyDto(
    int CompanyId,
    DateTime StartDateUtc,
    DateTime EndDateUtc,
    int RowCount,
    decimal SumSubtotalMxn,
    decimal SumVatMxn,
    decimal SumRetentionVatMxn,
    decimal SumTotalMxn,
    decimal SumAvailableBalanceMxn,
    IReadOnlyList<CreditNoteReportItemLegacyDto> Items);

public record RebuildCreditNotePdfManifestResultLegacyDto(
    int CreditNoteId,
    string FileName,
    string FiscalUuid,
    string Message);

// ============================================================================
// L1127: brwReportePagosCliente.aspx (CfdiPaymentComplementRep)
// ============================================================================

public record ClientPaymentStampingReportItemLegacyDto(
    int ComplementRepId,
    int ApplicationId,
    int DepositId,
    string Folio,
    string UuidSat,
    string EstatusTimbrado,
    string ReceptorRfc,
    string ReceptorNombre,
    decimal MontoTotal,
    DateTime FechaAplicacionUtc,
    string ReferenceSpei);

public record ClientPaymentsStampingReportResultLegacyDto(
    int CompanyId,
    DateTime StartDateUtc,
    DateTime EndDateUtc,
    int RowCount,
    decimal TotalMontoMxn,
    IReadOnlyList<ClientPaymentStampingReportItemLegacyDto> Items);

public record BatchClientPaymentRepActionLegacyRequest(
    int CompanyId,
    IReadOnlyList<int> ComplementIds,
    string ActionMode = "STAMP",
    string? PerformedBy = null);

public record BatchClientPaymentRepActionResultLegacyDto(
    int ProcessedCount,
    IReadOnlyList<string> ProcessedFolios,
    string Message);

// ============================================================================
// L1128: brwReportePagosComprasConfirmacion.aspx (VendorPayablePaymentApplication)
// ============================================================================

public record ApPaymentConfirmationItemLegacyDto(
    int PaymentApplicationId,
    int VendorPayableInvoiceId,
    string InvoiceFolio,
    string VendorName,
    string VendorRfc,
    string PaymentReference,
    string TreasuryTransactionFolio,
    DateTime PaymentDateUtc,
    decimal AppliedAmountMxn,
    string Status);

public record ApPaymentConfirmationsReportResultLegacyDto(
    int CompanyId,
    DateTime StartDateUtc,
    DateTime EndDateUtc,
    int RowCount,
    decimal TotalAppliedMxn,
    IReadOnlyList<ApPaymentConfirmationItemLegacyDto> Items);
