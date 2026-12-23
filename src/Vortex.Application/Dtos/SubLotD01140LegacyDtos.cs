using System;
using System.Collections.Generic;

namespace Vortex.Application.Dtos;

// ============================================================================
// L722 - brwCitasTallerCalendario.aspx / abcCitasMtto.aspx
// ============================================================================
public record WorkshopCalendarFilterLegacyRequest(
    int CompanyId,
    int Year,
    int Month,
    string? WorkshopFilter = null,
    string? UnitFilter = null,
    string? StatusFilter = null);

public record SaveWorkshopCalendarAppointmentLegacyRequest(
    int Id,
    int CompanyId,
    int UnitId,
    string EconomicNumber,
    int WorkshopId,
    string WorkshopName,
    DateTime ScheduledDateUtc,
    decimal OdometerKm,
    string? Observations,
    string User);

public record DeleteWorkshopCalendarAppointmentLegacyRequest(
    int CompanyId,
    int Id,
    string User);

public record WorkshopCalendarAppointmentItemLegacyDto(
    int Id,
    int CompanyId,
    int UnitId,
    string EconomicNumber,
    int WorkshopId,
    string WorkshopName,
    DateTime ScheduledDateUtc,
    decimal OdometerKm,
    string Observations,
    string ConfirmationStatus,
    string Status,
    bool IsConfirmed,
    int? WorkOrderId,
    bool IsClosed,
    string CalendarColor,
    string PreventiveAlertStatus,
    DateTime CreatedAtUtc,
    string CreatedBy);

public record WorkshopCalendarMonthDaySummaryLegacyDto(
    DateTime DateUtc,
    int TotalCount,
    int PendingCount,
    int CompletedCount,
    int CancelledCount,
    int OverdueCount,
    IReadOnlyList<WorkshopCalendarAppointmentItemLegacyDto> Appointments);

public record WorkshopCalendarMonthResultLegacyDto(
    int Year,
    int Month,
    int TotalMonthCount,
    IReadOnlyList<WorkshopCalendarMonthDaySummaryLegacyDto> Days);

// ============================================================================
// L723 - brwClonarPedido.aspx
// ============================================================================
public record OrderCloningMaxLimitLegacyDto(
    int CompanyId,
    int OrderId,
    string OrderFolio,
    string CustomerName,
    string BookingReference,
    string ContainerNumber,
    int MaxCloneAllowed);

public record BatchCloneFreightOrderLegacyRequest(
    int CompanyId,
    int OrderId,
    int CopyCount,
    string BookingReference,
    string? ContainerPrefix,
    DateTime? TargetScheduledLoadingDateUtc,
    string User);

public record ClonedOrderSearchFilterLegacyRequest(
    int CompanyId,
    int? SourceOrderId = null,
    string? BookingFilter = null,
    string? ContainerFilter = null);

public record ClonedFreightOrderRowLegacyDto(
    int Id,
    int CompanyId,
    int? OriginalClonedOrderId,
    string Folio,
    string CustomerName,
    string BookingReference,
    string ContainerNumber,
    string Status,
    DateTime ScheduledLoadingDateUtc,
    string CloningToken);

public record UpdateClonedOrderBookingContainerLegacyRequest(
    int CompanyId,
    int ClonedOrderId,
    string BookingReference,
    string ContainerNumber,
    string User);

// ============================================================================
// L724 - brwComparacionSaldosPronosticoCobranzaPagoProveedores.aspx
// ============================================================================
public record CollectionVsPayableComparisonFilterLegacyRequest(
    int CompanyId,
    DateTime CutoffDateUtc,
    int IntervalDays = 10,
    int? CustomerId = null,
    int? VendorId = null,
    string? PurchaseOrderFolio = null,
    string? Series = null,
    string? InvoiceFolio = null,
    string? FiscalUuid = null,
    bool OnlyPending = true,
    string? ValidityStatus = null);

public record CollectionIntervalBucketLegacyDto(
    string BucketKey,
    string Label,
    int MinDaysInclusive,
    int MaxDaysInclusive,
    decimal TotalAmount);

public record PayableComparisonRowLegacyDto(
    int InvoiceId,
    int VendorId,
    string VendorLegalName,
    string Series,
    string Folio,
    string InvoiceNumber,
    string PurchaseOrderFolio,
    string FiscalUuid,
    DateTime IssueDateUtc,
    DateTime DueDateUtc,
    decimal TotalAmount,
    decimal PaidAmount,
    decimal CurrentBalance,
    string ValidityStatus);

public record ValidatePayablePaymentSelectionLegacyRequest(
    int CompanyId,
    int VendorInvoiceId,
    decimal ProposedPaymentAmount);

public record ValidatePayablePaymentSelectionResultLegacyDto(
    bool IsValid,
    string Message,
    decimal TotalAmount,
    decimal CurrentBalance,
    bool HasActiveBankAccount);

public record CollectionVsPayableComparisonResultLegacyDto(
    DateTime CutoffDateUtc,
    int IntervalDays,
    decimal TotalArOverdue,
    decimal TotalArProjected,
    decimal TotalArPortfolio,
    decimal TotalApScheduledBalance,
    decimal NetCashPosition,
    IReadOnlyList<CollectionIntervalBucketLegacyDto> ArIntervalBuckets,
    IReadOnlyList<PayableComparisonRowLegacyDto> PayableRows);

// ============================================================================
// L725 - brwcomplementopago.aspx
// ============================================================================
public record PaymentComplementBrowserFilterLegacyRequest(
    int CompanyId,
    string? Search = null,
    string? Status = null,
    string? ClientRfc = null,
    DateTime? StartDateUtc = null,
    DateTime? EndDateUtc = null);

public record PaymentComplementBrowserItemLegacyDto(
    int Id,
    int CompanyId,
    string Folio,
    string Series,
    DateTime PaymentDateUtc,
    string PaymentForm,
    string Currency,
    decimal TotalAmountPaid,
    string Status,
    int ClientId,
    string ClientRfc,
    string ClientBusinessName,
    string? SatUuid,
    string? SatState,
    string? CancellationStatus,
    string? EfosValidation,
    string? SatMessage,
    DateTime? LastCheckedAtUtc);

public record UpdatePaymentComplementSatCheckStatusLegacyRequest(
    int CompanyId,
    string FiscalUuid,
    string StatusCode,
    string SatState,
    string CancelableState,
    string CancellationStatus,
    string EfosValidation,
    bool UpdateToCancel,
    bool UpdateToOtherStatus,
    bool UpdateToFollowUp,
    string RegistrationStatus,
    string Comment,
    bool NotFound,
    string User);

public record UpdatePaymentComplementRelDocSatFieldsLegacyRequest(
    int CompanyId,
    int RelatedDocId,
    string DocumentUuid,
    string Series,
    string Folio,
    string CurrencyCode,
    string TaxObjectCode,
    string User);

// ============================================================================
// L726 - brwcomplementospago.aspx
// ============================================================================
public record PaymentComplementMonitorFilterLegacyRequest(
    int CompanyId,
    string? Folio = null,
    string? Series = null,
    string? CustomerName = null,
    string? CustomerRfc = null,
    string? FiscalUuid = null,
    string? Status = null,
    bool? IsReconciled = null);

public record PaymentComplementMonitorItemLegacyDto(
    int Id,
    int CompanyId,
    string SourceCatalog,
    string Folio,
    string Series,
    string CustomerName,
    string CustomerRfc,
    DateTime PaymentDateUtc,
    string PaymentFormSat,
    string Currency,
    decimal TotalAmountPaid,
    string Status,
    bool IsReconciled,
    string? FiscalUuid,
    int RelatedDocumentsCount);

public record PendingSatCheckComplementItemLegacyDto(
    int ComplementId,
    string FiscalUuid,
    string IssuerRfc,
    string ReceiverRfc,
    decimal TotalAmount,
    string? SatState,
    string DocumentType,
    DateTime? SentForCancellationAtUtc);

// ============================================================================
// L727 - brwcompletarchecklist.aspx
// ============================================================================
public record InteractiveChecklistFormLegacyDto(
    DynamicChecklistTemplateItemLegacyDto Template,
    int? ProgressId,
    string? DraftFormDataJson,
    string? DraftStatus,
    DateTime? DraftUpdatedAtUtc);

public record SaveChecklistDraftProgressLegacyRequest(
    int CompanyId,
    int ChecklistTemplateId,
    string FormDataJson,
    string User);

public record DynamicChecklistProgressItemLegacyDto(
    int Id,
    int CompanyId,
    int ChecklistTemplateId,
    string FormDataJson,
    string Status,
    DateTime CreatedAtUtc,
    DateTime? UpdatedAtUtc,
    string CreatedBy);

public record CompleteChecklistInteractiveLegacyRequest(
    int CompanyId,
    int ChecklistTemplateId,
    string Title,
    string CompletedDataJson,
    int? ExistingCompletionId,
    string User);
