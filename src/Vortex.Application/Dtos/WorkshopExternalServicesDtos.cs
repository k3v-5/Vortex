using System;

namespace Vortex.Application.Dtos;

public record ExternalRepairWorkOrderDto(
    int Id,
    string WorkOrderFolio,
    int UnitTractorId,
    string TractorEconomicNumber,
    string TractorPlate,
    int CurrentOdometerKm,
    int VendorId,
    string VendorName,
    string VendorRfc,
    string VendorContactPhone,
    int DriverEmployeeId,
    string DriverFullName,
    string ServiceCategory,
    string FailureDescription,
    string FailureLocationHighway,
    decimal AuthorizedBudgetMxn,
    decimal ActualCostMxn,
    string? InvoiceUuid,
    string Status,
    string AuthorizedByUsername,
    DateTime? AuthorizedAtUtc,
    DateTime? ReceivedAtUtc,
    DateTime? CompletedAtUtc,
    string? SelloDigitalSha256);

public record CreateExternalRepairWorkOrderDto(
    int UnitTractorId,
    string TractorEconomicNumber,
    string TractorPlate,
    int CurrentOdometerKm,
    int VendorId,
    string VendorName,
    string VendorRfc,
    string VendorContactPhone,
    int DriverEmployeeId,
    string DriverFullName,
    string ServiceCategory,
    string FailureDescription,
    string FailureLocationHighway,
    decimal AuthorizedBudgetMxn,
    string AuthorizedByUsername);

public record AuthorizeExternalWorkOrderDto(
    int WorkOrderId,
    decimal ApprovedBudgetMxn,
    string AuthorizedByUsername,
    string Comments);

public record CompleteExternalWorkOrderDto(
    int WorkOrderId,
    decimal ActualCostMxn,
    string? InvoiceUuid,
    string ReceivedByUsername,
    string CompletionSummary);

public record ShopBayAppointmentCalendarDto(
    int Id,
    string AppointmentFolio,
    int UnitTractorId,
    string TractorEconomicNumber,
    string TractorPlate,
    int WorkshopId,
    string WorkshopName,
    DateTime ScheduledDateUtc,
    decimal EstimatedDurationHours,
    string ReasonCategory,
    string OperationalComments,
    bool IsConfirmed,
    string? ConfirmedByUsername,
    DateTime? ConfirmedAtUtc,
    bool IsReceived,
    DateTime? ReceivedAtUtc,
    int? AssociatedWorkOrderId,
    string Status);

public record CreateShopBayAppointmentDto(
    int UnitTractorId,
    string TractorEconomicNumber,
    string TractorPlate,
    int WorkshopId,
    string WorkshopName,
    DateTime ScheduledDateUtc,
    decimal EstimatedDurationHours,
    string ReasonCategory,
    string OperationalComments);

public record ConfirmShopBayAppointmentDto(
    int AppointmentId,
    string ConfirmedByUsername,
    string ConfirmationNotes);

public record ReceiveUnitAtShopBayDto(
    int AppointmentId,
    string ReceivedByMechanicUsername,
    int? AssociatedWorkOrderId);

public record PreventativeMaintenanceScheduleDto(
    int Id,
    int UnitTractorId,
    string TractorEconomicNumber,
    string TractorPlate,
    string MaintenancePlanName,
    int ServiceIntervalKm,
    int ServiceIntervalDays,
    int LastMaintenanceOdometerKm,
    DateTime LastMaintenanceDateUtc,
    int NextMaintenanceOdometerKm,
    DateTime NextMaintenanceDueDateUtc,
    int CurrentOdometerKm,
    int RemainingKm,
    int WarningKmThreshold,
    bool IsOverdue,
    string Status);

public record CreatePreventativeScheduleDto(
    int UnitTractorId,
    string TractorEconomicNumber,
    string TractorPlate,
    string MaintenancePlanName,
    int ServiceIntervalKm,
    int ServiceIntervalDays,
    int LastMaintenanceOdometerKm,
    DateTime LastMaintenanceDateUtc,
    int CurrentOdometerKm);

public record UpdateOdometerPreventativeDto(
    int ScheduleId,
    int CurrentOdometerKm);

public record MaintenanceTaskStandardDto(
    int Id,
    string TaskCode,
    string TaskName,
    string Description,
    string VehicleSystemCode,
    int StandardHours,
    int StandardMinutes,
    bool IsPreventative,
    int TriggerIntervalKm,
    bool BlocksUnitDispatch,
    bool IsActive);

public record CreateMaintenanceTaskStandardDto(
    string TaskCode,
    string TaskName,
    string Description,
    string VehicleSystemCode,
    int StandardHours,
    int StandardMinutes,
    bool IsPreventative,
    int TriggerIntervalKm,
    bool BlocksUnitDispatch);

public record MaintenanceTaskRequiredSupplyDto(
    int Id,
    int TaskId,
    string PartItemCode,
    string PartDescription,
    int WarehouseId,
    decimal StandardQuantity,
    string UnitOfMeasure,
    decimal EstimatedUnitCostMxn,
    bool IsMandatoryReplacement,
    bool IsActive);

public record CreateTaskRequiredSupplyDto(
    int TaskId,
    string PartItemCode,
    string PartDescription,
    int WarehouseId,
    decimal StandardQuantity,
    string UnitOfMeasure,
    decimal EstimatedUnitCostMxn,
    bool IsMandatoryReplacement);

public record WorkshopExternalDashboardSummaryDto(
    int TotalExternalOrders,
    int PendingApprovalOrders,
    int ActiveInOutsideShop,
    int ScheduledAppointmentsCount,
    int OverduePreventativesCount,
    decimal MonthlyExternalMaintenanceCostMxn,
    int CriticalDispatchBlockedUnits);
