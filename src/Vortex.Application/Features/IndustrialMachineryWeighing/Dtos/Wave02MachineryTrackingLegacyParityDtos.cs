using System;
using System.Collections.Generic;

namespace Vortex.Application.Features.IndustrialMachineryWeighing.Dtos;

public sealed record MachineryTrackingTaskItemWave02Dto(
    int TaskId,
    int MachineryUnitId,
    string EconomicNumber,
    string MachineryType,
    int? ShippingOrderId,
    string? OrderFolio,
    string TaskCode,
    string TaskDescription,
    DateTime WorkDateUtc,
    decimal InitialHourMeter,
    decimal FinalHourMeter,
    decimal TotalHoursWorked,
    decimal HourlyRate,
    decimal SubtotalAmount,
    int OperatorEmployeeId,
    string OperatorName,
    string Status);

public sealed record MachineryTrackingReportWave02Dto(
    int CompanyId,
    int TotalCount,
    decimal TotalHoursWorked,
    decimal TotalSubtotalAmount,
    IReadOnlyList<MachineryTrackingTaskItemWave02Dto> Items);

public sealed record SaveMachineryDayTaskWave02Request(
    int MachineryUnitId,
    int? ShippingOrderId,
    string TaskCode,
    string TaskDescription,
    DateTime WorkDate,
    decimal InitialHourMeter,
    decimal FinalHourMeter,
    decimal HourlyRate,
    int OperatorEmployeeId,
    string OperatorName,
    string? SupervisorNotes = null,
    string? PerformedBy = null);

public sealed record MachineryOperationalCloseWave02Request(
    int OrderId,
    string? InvoiceSeries = "MAQ",
    string? PerformedBy = null);

public sealed record MachineryOperationalCloseWave02Response(
    int OrderId,
    int InvoiceId,
    string InvoiceFolio,
    decimal Subtotal,
    decimal TotalAmount,
    string Message);

public sealed record ReopenMachineryOrderWave02Request(
    int OrderId,
    string? PerformedBy = null);

public sealed record ReopenMachineryOrderWave02Response(
    int OrderId,
    string OrderFolio,
    string Status,
    string Message);
