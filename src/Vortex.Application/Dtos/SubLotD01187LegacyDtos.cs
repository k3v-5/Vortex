using System;
using System.Collections.Generic;

namespace Vortex.Application.Dtos;

// L1004: brwprogramaciontareas.aspx & L1006: brwPronosticoPreventivoCalendario.aspx
public record PreventiveTaskScheduleItemLegacyDto(
    int TaskId,
    int PlanId,
    string PlanCode,
    string PlanTitle,
    string TaskCode,
    string TaskName,
    string ActionType,
    decimal StandardHours,
    bool IsCriticalSafetyItem,
    int DisplaySequence,
    int? VehicleId,
    string EconomicNumber,
    DateTime? NextServiceTargetDateUtc,
    string AlertStatus);

public record PreventiveCalendarAppointmentLegacyDto(
    int AppointmentId,
    string AppointmentFolio,
    int VehicleId,
    string EconomicNumber,
    string PlanTitle,
    string WorkshopFacilityName,
    string AssignedBaySlot,
    DateTime ScheduledStartUtc,
    string TimeText,
    string AppointmentStatus,
    string RowColorHex);

public record PreventiveCalendarMonthResultLegacyDto(
    int Year,
    int Month,
    DateTime SelectedDateUtc,
    string? VehiclePreventiveStatusSummary,
    IReadOnlyList<PreventiveCalendarAppointmentLegacyDto> MonthMarkers,
    IReadOnlyList<PreventiveCalendarAppointmentLegacyDto> SelectedDayAppointments);

// L1005: brwPronosticoCobranza.aspx
public record DynamicCollectionForecastCustomerRowLegacyDto(
    int CustomerId,
    string CustomerName,
    decimal PastDueAmount,
    decimal Period1Amount,
    decimal Period2Amount,
    decimal Period3Amount,
    decimal Period4Amount,
    decimal TotalBalance);

public record DynamicCollectionForecastDetailRowLegacyDto(
    int InvoiceId,
    string InvoiceFolio,
    int CustomerId,
    string CustomerName,
    DateTime IssuedAtUtc,
    DateTime DueDateUtc,
    string BucketLabel,
    decimal OutstandingBalance);

public record DynamicCollectionForecastResultLegacyDto(
    DateTime CutoffDateUtc,
    int IntervalDays,
    decimal PastDueSum,
    decimal Period1Sum,
    decimal Period2Sum,
    decimal Period3Sum,
    decimal Period4Sum,
    decimal GrandTotal,
    IReadOnlyList<DynamicCollectionForecastCustomerRowLegacyDto> SummaryRows,
    IReadOnlyList<DynamicCollectionForecastDetailRowLegacyDto> DetailRows);

// L1007: brwPronosticosDeCobranza.aspx
public record ScheduledCollectionCustomerPeriodRowLegacyDto(
    int CustomerId,
    string CustomerName,
    string PeriodKey,
    decimal PeriodAmount,
    decimal CustomerTotalAmount);

public record ScheduledCollectionProjectionResultLegacyDto(
    DateTime StartDateUtc,
    DateTime EndDateUtc,
    string TimeInterval,
    decimal GrandTotalAmount,
    IReadOnlyList<ScheduledCollectionCustomerPeriodRowLegacyDto> Rows);

// L1008: brwPronosticosDePagos.aspx
public record VendorPaymentForecastRowLegacyDto(
    int VendorId,
    string VendorLegalName,
    bool IsCreditor,
    decimal TotalMxn,
    decimal TotalUsd,
    decimal PorVencer,
    decimal Rango1,
    decimal Rango2,
    decimal Rango3,
    decimal Rango4);

public record VendorPaymentForecastDetailLegacyDto(
    int VendorInvoiceId,
    int VendorId,
    string VendorLegalName,
    string InvoiceNumber,
    string Currency,
    DateTime DueDateUtc,
    int AgingDays,
    bool HasContraRecibo,
    decimal TotalAmount,
    decimal CurrentBalance);

public record VendorPaymentForecastResultLegacyDto(
    bool EffectiveOnlyWithContraRecibo,
    bool ContraReciboDefaultLocked,
    decimal TotalMxnSum,
    decimal TotalUsdSum,
    decimal PorVencerSum,
    decimal Rango1Sum,
    decimal Rango2Sum,
    decimal Rango3Sum,
    decimal Rango4Sum,
    IReadOnlyList<VendorPaymentForecastRowLegacyDto> Rows,
    IReadOnlyList<VendorPaymentForecastDetailLegacyDto> DetailRows);
