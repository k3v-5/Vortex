using System;
using System.Collections.Generic;

namespace Vortex.Application.Dtos;

public record PreTripInspectionItemDto(
    string SystemCategory,
    string ItemCode,
    string ItemDescription,
    bool IsApproved,
    string Severity,
    string? DefectDescription,
    string? CorrectiveActionRequired,
    int? WorkOrderId,
    int OrderIndex
);

public record PreTripVehicleInspectionResponseDto(
    int Id,
    int CompanyId,
    string InspectionFolio,
    int UnitId,
    string UnitEconomicNumber,
    int? Trailer1Id,
    string? Trailer1EconomicNumber,
    int? DollyId,
    string? DollyEconomicNumber,
    int? Trailer2Id,
    string? Trailer2EconomicNumber,
    int DriverId,
    string DriverFullName,
    int InspectorId,
    string InspectorFullName,
    string InspectionYardCode,
    DateTime InspectionDateUtc,
    decimal OdometerKm,
    string OverallStatusLamp,
    bool DispatchReleaseApproved,
    string? DispatchBlockedReason,
    bool RequiresWorkOrder,
    string? GeneratedWorkOrderFolio,
    DateTime ExpirationDateUtc,
    string? InspectorDigitalSignature,
    string? DriverDigitalSignature,
    string? Notes,
    IReadOnlyList<PreTripInspectionItemDto> Items,
    DateTime CreatedAtUtc
);

public record RegisterPreTripInspectionDto(
    int CompanyId,
    int UnitId,
    string UnitEconomicNumber,
    int? Trailer1Id,
    string? Trailer1EconomicNumber,
    int? DollyId,
    string? DollyEconomicNumber,
    int? Trailer2Id,
    string? Trailer2EconomicNumber,
    int DriverId,
    string DriverFullName,
    int InspectorId,
    string InspectorFullName,
    string InspectionYardCode,
    decimal OdometerKm,
    string? InspectorDigitalSignature,
    string? DriverDigitalSignature,
    List<PreTripInspectionItemDto> Items,
    string? Notes
);

public record Security17PointInspectionResponseDto(
    int Id,
    int CompanyId,
    string SecurityInspectionFolio,
    string TrailerEconomicNumber,
    DateTime InspectionDateUtc,
    string InspectorName,
    string SecuritySealNumber,
    bool SecuritySealIntact,
    bool FrontBumperOk,
    bool EngineCompartmentOk,
    bool TiresRimsOk,
    bool FloorUnderbodyOk,
    bool FuelTanksOk,
    bool CabInteriorOk,
    bool DoorsLocksMechanismsOk,
    bool FifthWheelOk,
    bool FrontWallOk,
    bool LeftSideOk,
    bool RightSideOk,
    bool RoofOk,
    bool InsideFloorOk,
    bool InsideCeilingOk,
    bool InsideWallsOk,
    bool KingPinOk,
    bool HiddenCompartmentsDetected,
    bool All17PointsPassed,
    string? SealPhotoEvidenceUrl,
    string InspectionVerdict,
    string? Notes,
    DateTime CreatedAtUtc
);

public record RegisterSecurity17PointInspectionDto(
    int CompanyId,
    string TrailerEconomicNumber,
    string InspectorName,
    string SecuritySealNumber,
    bool SecuritySealIntact,
    bool FrontBumperOk,
    bool EngineCompartmentOk,
    bool TiresRimsOk,
    bool FloorUnderbodyOk,
    bool FuelTanksOk,
    bool CabInteriorOk,
    bool DoorsLocksMechanismsOk,
    bool FifthWheelOk,
    bool FrontWallOk,
    bool LeftSideOk,
    bool RightSideOk,
    bool RoofOk,
    bool InsideFloorOk,
    bool InsideCeilingOk,
    bool InsideWallsOk,
    bool KingPinOk,
    bool HiddenCompartmentsDetected,
    string? SealPhotoEvidenceUrl,
    string? Notes
);

public record SafetyChecklistTemplateResponseDto(
    int Id,
    int CompanyId,
    string TemplateCode,
    string TemplateName,
    string VehicleType,
    string Version,
    bool IsActive,
    int TotalCheckpoints,
    int MandatoryCheckpoints,
    string TemplateSchemaJson,
    DateTime CreatedAtUtc
);

public record CreateSafetyChecklistTemplateDto(
    int CompanyId,
    string TemplateCode,
    string TemplateName,
    string VehicleType,
    string Version,
    int TotalCheckpoints,
    int MandatoryCheckpoints,
    string TemplateSchemaJson
);

public record OperationalSafetyChecklistResponseDto(
    int Id,
    int CompanyId,
    string ChecklistFolio,
    int TemplateId,
    string TemplateName,
    string UnitEconomicNumber,
    string DriverName,
    string InspectorName,
    DateTime ExecutionDateUtc,
    int PassedCheckpoints,
    int FailedCheckpoints,
    decimal ComplianceScore,
    string ResultStatus,
    string? InspectorSignature,
    string? DriverSignature,
    string ResponsesJson,
    string? Notes,
    DateTime CreatedAtUtc
);

public record ExecuteOperationalSafetyChecklistDto(
    int CompanyId,
    int TemplateId,
    string UnitEconomicNumber,
    string DriverName,
    string InspectorName,
    int PassedCheckpoints,
    int FailedCheckpoints,
    decimal ComplianceScore,
    string? InspectorSignature,
    string? DriverSignature,
    string ResponsesJson,
    string? Notes
);

public record VehicleSafetyEquipmentResponseDto(
    int Id,
    int CompanyId,
    string EquipmentCode,
    string EquipmentName,
    string Category,
    bool IsMandatoryForDispatch,
    int StandardQuantityRequired,
    bool RequiresExpirationDate,
    string NormativeReference,
    bool IsActive,
    string? Notes,
    DateTime CreatedAtUtc
);

public record CreateVehicleSafetyEquipmentDto(
    int CompanyId,
    string EquipmentCode,
    string EquipmentName,
    string Category,
    bool IsMandatoryForDispatch,
    int StandardQuantityRequired,
    bool RequiresExpirationDate,
    string NormativeReference,
    string? Notes
);

public record PreTripInspectionDashboardSummaryDto(
    int TotalInspectionsConducted,
    int TotalApprovedDispatches,
    int TotalBlockedDispatches,
    int TotalSecurity17PointInspections,
    int ActiveWorkOrdersGenerated,
    decimal AverageInspectionComplianceRate,
    int ExpiredInspectionsCount
);
