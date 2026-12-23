using System;
using System.Collections.Generic;
using Vortex.Domain.Entities;

namespace Vortex.Application.Features.Workshop;

public record MaintenanceRoutinePlanDto(
    int Id,
    int CompanyId,
    string RoutineCode,
    string RoutineName,
    string VehicleTargetType,
    int EveryKilometers,
    int EveryEngineHours,
    int EveryDays,
    int WarningNoticeKm1,
    int WarningNoticeKm2,
    decimal EstimatedStandardCost,
    int EstimatedDurationMinutes,
    bool BlocksVehicleOnOverdue,
    string Notes,
    bool IsActive,
    IReadOnlyList<WorkshopStandardTaskDto> Tasks
);

public record CreateMaintenanceRoutinePlanRequest(
    string RoutineCode,
    string RoutineName,
    string VehicleTargetType,
    int EveryKilometers,
    int EveryEngineHours,
    int EveryDays,
    int WarningNoticeKm1,
    int WarningNoticeKm2,
    decimal EstimatedStandardCost,
    int EstimatedDurationMinutes,
    bool BlocksVehicleOnOverdue,
    string Notes
);

public record WorkshopTaskSparePartRequirementDto(
    int Id,
    int WorkshopStandardTaskId,
    int ProductPartId,
    string PartCode,
    string PartDescription,
    decimal QuantityRequired,
    string UnitOfMeasure,
    decimal EstimatedUnitCost
);

public record CreateWorkshopTaskSparePartRequirementRequest(
    int ProductPartId,
    string PartCode,
    string PartDescription,
    decimal QuantityRequired,
    string UnitOfMeasure,
    decimal EstimatedUnitCost
);

public record WorkshopStandardTaskDto(
    int Id,
    int CompanyId,
    int? MaintenanceRoutinePlanId,
    string TaskCode,
    string TaskName,
    string SpecialtyCategory,
    string Description,
    int StandardMinutes,
    decimal StandardLaborRatePerHour,
    bool RequiresSpareParts,
    bool IsMandatorySecurityPoint,
    bool IsActive,
    IReadOnlyList<WorkshopTaskSparePartRequirementDto> RequiredParts
);

public record CreateWorkshopStandardTaskRequest(
    int? MaintenanceRoutinePlanId,
    string TaskCode,
    string TaskName,
    string SpecialtyCategory,
    string Description,
    int StandardMinutes,
    decimal StandardLaborRatePerHour,
    bool RequiresSpareParts,
    bool IsMandatorySecurityPoint,
    IReadOnlyList<CreateWorkshopTaskSparePartRequirementRequest>? RequiredParts
);

public record UpdateWorkshopStandardTaskRequest(
    string TaskCode,
    string TaskName,
    string SpecialtyCategory,
    string Description,
    int StandardMinutes,
    decimal StandardLaborRatePerHour,
    bool RequiresSpareParts,
    bool IsMandatorySecurityPoint,
    bool IsActive,
    IReadOnlyList<CreateWorkshopTaskSparePartRequirementRequest>? RequiredParts
);

public record WorkshopAppointmentDto(
    int Id,
    int CompanyId,
    string AppointmentFolio,
    int UnitId,
    string EconomicNumber,
    string VehicleType,
    int WorkshopFacilityId,
    string WorkshopName,
    DateTime ScheduledDateTimeUtc,
    MaintenanceType ServiceType,
    int? RoutinePlanId,
    string BayAssigned,
    string OperatorName,
    string ReasonForVisit,
    WorkshopAppointmentStatus Status,
    int? GeneratedWorkOrderId,
    string Notes
);

public record CreateWorkshopAppointmentRequest(
    int UnitId,
    string EconomicNumber,
    string VehicleType,
    int WorkshopFacilityId,
    string WorkshopName,
    DateTime ScheduledDateTimeUtc,
    MaintenanceType ServiceType,
    int? RoutinePlanId,
    string BayAssigned,
    string OperatorName,
    string ReasonForVisit,
    string Notes
);

public record UpdateWorkshopAppointmentStatusRequest(
    WorkshopAppointmentStatus Status,
    int? GeneratedWorkOrderId,
    string? Notes
);

public record ExternalWorkshopOrderDto(
    int Id,
    int CompanyId,
    string ExternalOrderFolio,
    int UnitId,
    string EconomicNumber,
    int CurrentOdometerKm,
    int VendorSupplierId,
    string VendorSupplierName,
    string VendorRfc,
    string VendorContactPhone,
    string BreakdownLocation,
    string FailureDescription,
    decimal QuotedAmount,
    decimal AuthorizedAmount,
    DateTime ServiceDateUtc,
    DateTime? PromisedDeliveryDateUtc,
    DateTime? ActualReceivedDateUtc,
    string ReceivingTechnician,
    string AuthorizedByUser,
    string? SecondAuthorizedByUser,
    string AuthorizationDigitalSealSha256,
    ExternalWorkOrderStatus Status,
    string? AssociatedCxPInvoiceUuid,
    decimal InvoicedAmountFinal,
    string InspectionChecklistResult,
    string Notes
);

public record CreateExternalWorkshopOrderRequest(
    int UnitId,
    string EconomicNumber,
    int CurrentOdometerKm,
    int VendorSupplierId,
    string VendorSupplierName,
    string VendorRfc,
    string VendorContactPhone,
    string BreakdownLocation,
    string FailureDescription,
    decimal QuotedAmount,
    DateTime ServiceDateUtc,
    DateTime? PromisedDeliveryDateUtc,
    string Notes
);

public record AuthorizeExternalWorkshopOrderRequest(
    decimal AuthorizedAmount,
    string AuthorizedByUser,
    string? SecondAuthorizedByUser
);

public record ReceiveExternalWorkshopOrderRequest(
    DateTime ActualReceivedDateUtc,
    string ReceivingTechnician,
    decimal InvoicedAmountFinal,
    string? AssociatedCxPInvoiceUuid,
    string InspectionChecklistResult,
    string Notes
);

public record WorkshopMechanicTimeLogDto(
    int Id,
    int CompanyId,
    int WorkOrderId,
    string WorkOrderFolio,
    int WorkshopStandardTaskId,
    string TaskName,
    int MechanicEmployeeId,
    string MechanicEmployeeNumber,
    string MechanicName,
    string? AssistantMechanicName,
    DateTime StartDateTimeUtc,
    DateTime? EndDateTimeUtc,
    int ActualMinutesElapsed,
    int StandardMinutesAllocated,
    decimal EfficiencyPercentage,
    WorkshopTaskStatus TaskStatus,
    string DiagnosticNotes
);

public record StartWorkshopTaskTimeLogRequest(
    int WorkOrderId,
    string WorkOrderFolio,
    int WorkshopStandardTaskId,
    int MechanicEmployeeId,
    string MechanicEmployeeNumber,
    string MechanicName,
    string? AssistantMechanicName,
    string DiagnosticNotes
);

public record FinishWorkshopTaskTimeLogRequest(
    WorkshopTaskStatus TaskStatus,
    string DiagnosticNotes
);

public record WorkshopDashboardSummaryDto(
    int CompanyId,
    int OpenWorkOrdersCount,
    int ScheduledAppointmentsCount,
    int ActiveExternalOrdersCount,
    int ActiveMechanicsInServiceCount,
    decimal TotalMaintenanceCostMonth,
    decimal OverduePreventiveVehiclesCount
);

public record WorkshopTechnicianHelperDto(
    int Id,
    int CompanyId,
    int LeadTechnicianId,
    string LeadTechnicianName,
    int HelperTechnicianId,
    string HelperTechnicianName,
    int? BaseFacilityId,
    bool IsActive,
    DateTime CreatedAtUtc
);

public record AssignWorkshopHelperRequest(
    int LeadTechnicianId,
    string LeadTechnicianName,
    int HelperTechnicianId,
    string HelperTechnicianName,
    int? BaseFacilityId
);
