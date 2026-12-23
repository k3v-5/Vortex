using System;

namespace Vortex.Application.Dtos;

public record TrackingLogisticsCutoverTariffWave20Request(
    int CompanyId,
    int TripLogId,
    string StageAction,
    decimal? ThermometerTempCelsius = null,
    string? Reason = null);

public record SplitCxpOrReadCfdiXmlWave20Request(
    int CompanyId,
    int InvoiceId,
    string ActionKind,
    decimal SplitAmount,
    string? PaymentMethodCode = null);

public record YardVinServiceScheduleWave20Request(
    int CompanyId,
    int ExecutionId,
    int YardLocationId,
    DateTime NewServiceDateUtc,
    int? ReassignedWorkerId = null);

public record PettyCashReplenishmentWave20Request(
    int CompanyId,
    int FundId,
    decimal RequestedAmount,
    string? Notes = null);

public record WorkerDeductionSaveWave20Request(
    int CompanyId,
    int EmployeeId,
    string EmployeeNumber,
    string EmployeeName,
    string DeductionCode,
    decimal ScheduledPeriodAmount,
    bool DeleteExisting = false);

public record TransferDriverExpenseDepositWave20Request(
    int CompanyId,
    int? BitacoraTripId,
    int? DepositAdvanceId,
    decimal TransferAmount,
    bool Unlink = false);

public record WorkboardInspectPdfTicketWave20Request(
    int CompanyId,
    string ActionKind,
    int? TicketId,
    string? Comments = null);

public record WorkshopOperatorPartsWave20Request(
    int CompanyId,
    int WorkOrderId,
    int ProductPartId,
    decimal? Quantity,
    decimal AvailableStock,
    string ObservationNotes);

public record GeographicCatalogItemWave20Dto(
    int Id,
    string Code,
    string Name,
    string ParentCode);
