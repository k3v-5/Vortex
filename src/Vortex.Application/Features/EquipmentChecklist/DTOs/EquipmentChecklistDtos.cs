namespace Vortex.Application.Features.EquipmentChecklist.DTOs;

public record EquipmentChecklistKpisDto(
    int TotalActiveTemplates,
    int PendingChecklistsToday,
    int CompletedChecklistsThisMonth,
    int OpenActionPlansCount,
    int CriticalActionPlansCount,
    int AvailableToolsCount,
    int ToolsRequiringCalibrationCount,
    int AvailableYardContainersCount,
    int PendingServiceRequestsCount
);

public record EquipmentChecklistTemplateDto(
    int Id,
    int CompanyId,
    string Code,
    string Title,
    string EquipmentType,
    string Category,
    int VersionNumber,
    string Description,
    string SectionsJson,
    bool IsActive,
    bool RequiresSupervisorSign,
    int EstimatedDurationMinutes,
    DateTime CreatedAtUtc
);

public record CreateEquipmentChecklistTemplateRequest(
    string Code,
    string Title,
    string EquipmentType,
    string Category,
    string Description,
    string SectionsJson,
    bool RequiresSupervisorSign,
    int EstimatedDurationMinutes
);

public record EquipmentChecklistExecutionDto(
    int Id,
    int CompanyId,
    string Folio,
    int TemplateId,
    string EquipmentEconomicNumber,
    string EquipmentType,
    string InspectorName,
    DateTime ExecutionDateUtc,
    string Status,
    decimal ScorePercentage,
    int TotalItemsChecked,
    int TotalDefectsFound,
    string LocationYardOrBase,
    string AnswersJson,
    string InspectorDigitalSignature,
    string SupervisorDigitalSignature,
    DateTime? ApprovedAtUtc,
    string ApprovedBy,
    string GeneralNotes
);

public record CreateEquipmentChecklistExecutionRequest(
    int TemplateId,
    string EquipmentEconomicNumber,
    string EquipmentType,
    string InspectorName,
    string LocationYardOrBase,
    string AnswersJson,
    decimal ScorePercentage,
    int TotalItemsChecked,
    int TotalDefectsFound,
    string InspectorDigitalSignature,
    string GeneralNotes
);

public record ApproveEquipmentChecklistRequest(
    int Id,
    string ApprovedBy,
    string SupervisorDigitalSignature,
    string Notes
);

public record EquipmentActionPlanDto(
    int Id,
    int CompanyId,
    string Folio,
    int ExecutionId,
    string EquipmentEconomicNumber,
    string Severity,
    string RootCause,
    string CorrectiveAction,
    string AssignedToTechnician,
    DateTime TargetCompletionDateUtc,
    DateTime? ActualCompletionDateUtc,
    string Status,
    string ResolutionNotes,
    int? LinkedWorkOrderId
);

public record CreateEquipmentActionPlanRequest(
    int ExecutionId,
    string EquipmentEconomicNumber,
    string Severity,
    string RootCause,
    string CorrectiveAction,
    string AssignedToTechnician,
    DateTime TargetCompletionDateUtc,
    int? LinkedWorkOrderId
);

public record ResolveEquipmentActionPlanRequest(
    int Id,
    string ResolutionNotes,
    string TechnicianName
);

public record WorkshopTaskMasterDto(
    int Id,
    int CompanyId,
    string TaskCode,
    string Name,
    string TargetEquipmentType,
    int? TaskClassificationId,
    int? PreventativeClassificationId,
    decimal StandardHours,
    decimal EstimatedLaborCostMxn,
    bool RequiresCertification,
    bool BlocksVehicleDispatch,
    bool IsActive,
    string StandardOperatingProcedure
);

public record CreateWorkshopTaskMasterRequest(
    string TaskCode,
    string Name,
    string TargetEquipmentType,
    int? TaskClassificationId,
    int? PreventativeClassificationId,
    decimal StandardHours,
    decimal EstimatedLaborCostMxn,
    bool RequiresCertification,
    bool BlocksVehicleDispatch,
    string StandardOperatingProcedure
);

public record TaskClassificationDto(
    int Id,
    int CompanyId,
    string Code,
    string Name,
    string VehicleSystem,
    string Description,
    bool IsActive
);

public record PreventativeClassificationDto(
    int Id,
    int CompanyId,
    string Code,
    string Name,
    int IntervalKilometers,
    int IntervalDays,
    string SeverityLevel,
    string ScopeDescription,
    bool IsActive
);

public record ScheduledTaskAssignmentDto(
    int Id,
    int CompanyId,
    string AssignmentFolio,
    int TaskMasterId,
    string EquipmentEconomicNumber,
    int? WorkOrderId,
    string AssignedTechnician,
    DateTime ScheduledDateUtc,
    DateTime? StartedAtUtc,
    DateTime? CompletedAtUtc,
    string Status,
    decimal ActualLaborHours,
    string TechnicianNotes
);

public record CreateScheduledTaskAssignmentRequest(
    int TaskMasterId,
    string EquipmentEconomicNumber,
    int? WorkOrderId,
    string AssignedTechnician,
    DateTime ScheduledDateUtc,
    string TechnicianNotes
);

public record WorkshopToolItemDto(
    int Id,
    int CompanyId,
    string ToolCode,
    string Name,
    string SerialNumber,
    string Brand,
    string Model,
    string ToolType,
    decimal AcquisitionCostMxn,
    bool RequiresCalibration,
    DateTime? LastCalibrationUtc,
    DateTime? NextCalibrationDueUtc,
    string Status,
    string CurrentLocationOrBay
);

public record CreateWorkshopToolItemRequest(
    string ToolCode,
    string Name,
    string SerialNumber,
    string Brand,
    string Model,
    string ToolType,
    decimal AcquisitionCostMxn,
    bool RequiresCalibration,
    DateTime? LastCalibrationUtc,
    string CurrentLocationOrBay
);

public record ToolAssignmentRecordDto(
    int Id,
    int CompanyId,
    int ToolId,
    string AssignedToTechnician,
    DateTime HandoverDateUtc,
    DateTime ExpectedReturnDateUtc,
    DateTime? ActualReturnDateUtc,
    string Status,
    string HandoverCondition,
    string ReturnCondition,
    string SupervisedBy
);

public record AssignToolRequest(
    int ToolId,
    string AssignedToTechnician,
    DateTime ExpectedReturnDateUtc,
    string HandoverCondition,
    string SupervisedBy
);

public record ReturnToolRequest(
    int AssignmentId,
    string ReturnCondition,
    string SupervisedBy
);

public record YardContainerInventoryDto(
    int Id,
    int CompanyId,
    string ContainerNumber,
    string ContainerType,
    string ShippingLineOwner,
    DateTime EntryDateUtc,
    string EntryCondition,
    bool HasStructuralDamage,
    string DamageDescription,
    string YardBayLocation,
    string Status,
    string InspectedBy
);

public record CreateYardContainerInventoryRequest(
    string ContainerNumber,
    string ContainerType,
    string ShippingLineOwner,
    string EntryCondition,
    bool HasStructuralDamage,
    string DamageDescription,
    string YardBayLocation,
    string InspectedBy
);

public record ServiceRequestTicketDto(
    int Id,
    int CompanyId,
    string Folio,
    string EquipmentEconomicNumber,
    string ServiceCategory,
    string FailureDescription,
    string ReportedBy,
    DateTime RequestDateUtc,
    string Priority,
    string Status,
    string CurrentLocationOrKm,
    int? LinkedWorkOrderId
);

public record CreateServiceRequestTicketRequest(
    string EquipmentEconomicNumber,
    string ServiceCategory,
    string FailureDescription,
    string ReportedBy,
    string Priority,
    string CurrentLocationOrKm
);

public record AssemblyPreparationBundleDto(
    int Id,
    int CompanyId,
    string BundleCode,
    string Name,
    string ComponentType,
    decimal TotalCostMxn,
    int PiecesCount,
    string Status,
    string PreparedByTechnician,
    DateTime PreparedDateUtc,
    string TechnicalSpecifications
);

public record CreateAssemblyPreparationBundleRequest(
    string BundleCode,
    string Name,
    string ComponentType,
    decimal TotalCostMxn,
    int PiecesCount,
    string PreparedByTechnician,
    string TechnicalSpecifications
);

public record SaveLegacyTaskClassificationRequest(
    int Id,
    string Nombre,
    int? CtaMttoExt,
    int? CtaMttoInt,
    string? NomCtaMttoExt,
    string? NomCtaMttoInt,
    string? Descripcion,
    string? User
);

public record LegacyTaskClassificationDto(
    int Id,
    int CompanyId,
    string Nombre,
    string Descripcion,
    int? CtaMttoExt,
    int? CtaMttoInt,
    string? NomCtaMttoExt,
    string? NomCtaMttoInt,
    string Message
);

public record SaveLegacyPreventativeClassificationRequest(
    int Id,
    string Nombre,
    string? Descripcion,
    string? User
);

public record LegacyPreventativeClassificationDto(
    int Id,
    int CompanyId,
    string Nombre,
    string Descripcion,
    string Message
);
