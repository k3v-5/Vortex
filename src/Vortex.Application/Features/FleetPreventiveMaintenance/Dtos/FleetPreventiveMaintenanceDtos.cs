using System;
using System.Collections.Generic;

namespace Vortex.Application.Features.FleetPreventiveMaintenance.Dtos;

public record PreventiveMaintenanceKpiDto(
    int TotalActiveVehicles,
    int UpToDateVehicles,
    int DueSoonVehicles,
    int OverdueVehicles,
    int ActiveWorkshopAppointments,
    int PendingFaultNotices,
    int PendingBillableOrdersCount,
    decimal PendingBillableOrdersTotalAmount
);

public record MechanicalSystemDto(
    int Id,
    int CompanyId,
    string SystemCode,
    string Name,
    string Description,
    string SubsystemCategory,
    bool IsActive,
    int DisplayOrder
);

public record CreateMechanicalSystemDto(
    string SystemCode,
    string Name,
    string Description,
    string SubsystemCategory,
    int DisplayOrder = 1
);

public record PreventiveClassificationDto(
    int Id,
    int CompanyId,
    string ClassificationCode,
    string Name,
    string Description,
    decimal EstimatedDurationHours,
    decimal StandardLaborCost,
    bool RequiresDockPit,
    bool IsActive
);

public record CreatePreventiveClassificationDto(
    string ClassificationCode,
    string Name,
    string Description,
    decimal EstimatedDurationHours,
    decimal StandardLaborCost,
    bool RequiresDockPit
);

public record PreventivePlanTaskDto(
    int Id,
    int PlanId,
    int SystemId,
    string SystemName,
    string TaskCode,
    string TaskName,
    string ActionType,
    decimal StandardHours,
    bool IsCriticalSafetyItem,
    int DisplaySequence
);

public record PreventivePlanDto(
    int Id,
    int CompanyId,
    int ClassificationId,
    string ClassificationName,
    string PlanCode,
    string PlanTitle,
    string TargetVehicleType,
    int IntervalKilometers,
    int IntervalDays,
    int ToleranceKilometers,
    int ToleranceDays,
    decimal EstimatedTotalCost,
    bool IsActive,
    List<PreventivePlanTaskDto> Tasks
);

public record CreatePreventivePlanDto(
    int ClassificationId,
    string PlanCode,
    string PlanTitle,
    string TargetVehicleType,
    int IntervalKilometers,
    int IntervalDays,
    int ToleranceKilometers,
    int ToleranceDays,
    decimal EstimatedTotalCost
);

public record CreatePlanTaskDto(
    int PlanId,
    int SystemId,
    string TaskCode,
    string TaskName,
    string ActionType,
    decimal StandardHours,
    bool IsCriticalSafetyItem,
    int DisplaySequence = 1
);

public record VehiclePreventiveAssignmentDto(
    int Id,
    int CompanyId,
    int PlanId,
    string PlanTitle,
    int VehicleId,
    string EconomicNumber,
    string VehicleModel,
    int StartingOdometerKms,
    DateTime AssignedDateUtc,
    bool IsActive
);

public record CreateVehicleAssignmentDto(
    int PlanId,
    int VehicleId,
    string EconomicNumber,
    string VehicleModel,
    int StartingOdometerKms
);

public record PreventiveServiceForecastDto(
    int Id,
    int CompanyId,
    int VehicleId,
    string EconomicNumber,
    int PlanId,
    string PlanTitle,
    int LastServiceOdometerKms,
    DateTime LastServiceDateUtc,
    int CurrentOdometerKms,
    DateTime CurrentOdometerDateUtc,
    int NextServiceTargetKms,
    DateTime NextServiceTargetDateUtc,
    int RemainingKilometers,
    int RemainingDays,
    string AlertStatus,
    string UrgencyLevel,
    bool IsServiceScheduled,
    int? ScheduledAppointmentId
);

public record WorkshopAppointmentDto(
    int Id,
    int CompanyId,
    string AppointmentFolio,
    int VehicleId,
    string EconomicNumber,
    int PlanId,
    string PlanTitle,
    string WorkshopFacilityName,
    string AssignedBaySlot,
    DateTime ScheduledStartUtc,
    DateTime ScheduledEndUtc,
    string AssignedLeadMechanic,
    string AppointmentStatus,
    string? Remarks
);

public record CreateWorkshopAppointmentDto(
    int VehicleId,
    string EconomicNumber,
    int PlanId,
    string WorkshopFacilityName,
    string AssignedBaySlot,
    DateTime ScheduledStartUtc,
    DateTime ScheduledEndUtc,
    string AssignedLeadMechanic,
    string? Remarks
);

public record WorkshopNoticeOfFaultDto(
    int Id,
    int CompanyId,
    string NoticeFolio,
    int VehicleId,
    string EconomicNumber,
    int? OperatorWorkerId,
    string OperatorName,
    int? SystemId,
    string? SystemName,
    string Severity,
    string ReportedLocationDesc,
    decimal Latitude,
    decimal Longitude,
    string DiagnosticTroubleCodes,
    string OperatorComments,
    string Status,
    bool RequiresRoadRescue,
    int? ResultingWorkOrderId,
    DateTime CreatedAtUtc
);

public record CreateWorkshopNoticeOfFaultDto(
    int VehicleId,
    string EconomicNumber,
    int? OperatorWorkerId,
    string OperatorName,
    int? SystemId,
    string Severity,
    string ReportedLocationDesc,
    decimal Latitude,
    decimal Longitude,
    string DiagnosticTroubleCodes,
    string OperatorComments,
    bool RequiresRoadRescue
);

public record MaintenanceAssociatedPartDto(
    int Id,
    int BillableOrderId,
    string PartNumber,
    string PartDescription,
    string Brand,
    decimal Quantity,
    string UnitOfMeasure,
    decimal UnitCost,
    decimal UnitPriceCharged,
    decimal LineSubtotal,
    string WarehouseLocationCode,
    bool IsOemCertified
);

public record MaintenanceBillableOrderDto(
    int Id,
    int CompanyId,
    string WorkOrderFolio,
    int VehicleId,
    string EconomicNumber,
    bool IsExternalClientVehicle,
    int? ClientBeneficiaryId,
    string ClientName,
    string ClientTaxId,
    decimal QuotedLaborHours,
    decimal LaborHourlyRate,
    decimal LaborSubtotal,
    decimal PartsSubtotal,
    decimal SubtotalAmount,
    decimal TaxIvaAmount,
    decimal TotalAmount,
    string BillingStatus,
    string? SatFiscalUuid,
    DateTime? BilledDateUtc,
    string? AuthorizationTokenHmac,
    List<MaintenanceAssociatedPartDto> AssociatedParts
);

public record CreateMaintenanceBillableOrderDto(
    string WorkOrderFolio,
    int VehicleId,
    string EconomicNumber,
    bool IsExternalClientVehicle,
    int? ClientBeneficiaryId,
    string ClientName,
    string ClientTaxId,
    decimal QuotedLaborHours,
    decimal LaborHourlyRate,
    decimal PartsSubtotal
);

public record AddAssociatedPartDto(
    int BillableOrderId,
    string PartNumber,
    string PartDescription,
    string Brand,
    decimal Quantity,
    string UnitOfMeasure,
    decimal UnitCost,
    decimal UnitPriceCharged,
    string WarehouseLocationCode,
    bool IsOemCertified
);


public record UpdateWorkshopAppointmentScheduleRequest(
    int Id,
    string WorkshopFacilityName,
    DateTime? ScheduledDate,
    string? ScheduledDateText,
    string? ScheduledTimeText,
    string? Remarks,
    string? User
);

public record LegacyWorkshopAppointmentResultDto(
    int Id,
    int CompanyId,
    int VehicleId,
    string EconomicNumber,
    string WorkshopFacilityName,
    DateTime ScheduledStartUtc,
    string ScheduledTimeHHmm,
    string AppointmentStatus,
    string Remarks,
    string Message
);
