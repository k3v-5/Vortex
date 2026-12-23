using System;
using System.Collections.Generic;

namespace Vortex.Application.Dtos;

public record CreateYardTireDto(
    int CompanyId,
    string TireCode,
    string DotSerialNumber,
    string Brand,
    string Model,
    string SizeSpecification,
    string TireCondition,
    string YardLocationCode,
    string CurrentRackPosition,
    decimal TreadDepthMm,
    decimal PressurePsi,
    decimal PurchaseCost,
    string? AttachedTpmsSensorCode,
    string? Notes
);

public record UpdateYardTireDto(
    int Id,
    string Brand,
    string Model,
    string SizeSpecification,
    string TireCondition,
    string YardLocationCode,
    string CurrentRackPosition,
    decimal TreadDepthMm,
    decimal PressurePsi,
    string? AttachedTpmsSensorCode,
    string? Notes
);

public record YardTireResponseDto(
    int Id,
    int CompanyId,
    string TireCode,
    string DotSerialNumber,
    string Brand,
    string Model,
    string SizeSpecification,
    string TireCondition,
    string YardLocationCode,
    string CurrentRackPosition,
    decimal TreadDepthMm,
    decimal PressurePsi,
    decimal PurchaseCost,
    decimal AccumulatedCost,
    string Status,
    string? CurrentUnitEconomicNumber,
    string? CurrentAxlePositionCode,
    int RetreadCycleCount,
    int AccumulatedKm,
    string? AttachedTpmsSensorCode,
    string? Notes,
    DateTime CreatedAtUtc
);

public record MountYardTireDto(
    int CompanyId,
    int TireInventoryId,
    int UnitId,
    string UnitEconomicNumber,
    int AxleNumber,
    string PositionCode,
    string AxleType,
    int MountingOdometerKm,
    decimal MountingTreadDepthMm,
    string TechnicianName,
    decimal CalibratedTorqueFootPounds,
    string? TorqueWrenchSerial,
    string? Notes
);

public record DismountYardTireDto(
    int MountingId,
    int DismountOdometerKm,
    decimal DismountTreadDepthMm,
    string DismountReason,
    string DismountTechnicianName,
    string TargetDestination, 
    string? Notes
);

public record YardTireMountingResponseDto(
    int Id,
    int CompanyId,
    string MountingFolio,
    int TireInventoryId,
    string TireCode,
    int UnitId,
    string UnitEconomicNumber,
    int AxleNumber,
    string PositionCode,
    string AxleType,
    DateTime MountingDateUtc,
    int MountingOdometerKm,
    decimal MountingTreadDepthMm,
    string TechnicianName,
    decimal CalibratedTorqueFootPounds,
    string? TorqueWrenchSerial,
    DateTime? DismountDateUtc,
    int? DismountOdometerKm,
    decimal? DismountTreadDepthMm,
    string? DismountReason,
    string? DismountTechnicianName,
    bool IsActive,
    string? Notes
);

public record RecordMillimeterInspectionDto(
    int CompanyId,
    int TireInventoryId,
    string UnitEconomicNumber,
    string PositionCode,
    string AxleType,
    int OdometerKm,
    string InspectorTechnicianName,
    string InspectionYardCode,
    decimal OuterShoulderDepthMm,
    decimal CenterTreadDepthMm,
    decimal InnerShoulderDepthMm,
    decimal TpmsMeasuredPressurePsi,
    decimal TemperatureCelsius,
    string IrregularWearType,
    string? ActionTaken,
    string? Notes
);

public record YardTireInspectionResponseDto(
    int Id,
    int CompanyId,
    string InspectionFolio,
    int TireInventoryId,
    string TireCode,
    string UnitEconomicNumber,
    string PositionCode,
    string AxleType,
    DateTime InspectionDateUtc,
    string InspectorTechnicianName,
    string InspectionYardCode,
    int OdometerKm,
    decimal OuterShoulderDepthMm,
    decimal CenterTreadDepthMm,
    decimal InnerShoulderDepthMm,
    decimal AverageTreadDepthMm,
    decimal TpmsMeasuredPressurePsi,
    decimal NominalPressurePsi,
    decimal TemperatureCelsius,
    string WearStatusLamp,
    string IrregularWearType,
    bool RequiresImmediateDismount,
    string? ActionTaken,
    string? Notes
);

public record ExecuteYardTireRotationDto(
    int CompanyId,
    string UnitEconomicNumber,
    int OdometerKm,
    string RotationTechnicianName,
    string YardLocationCode,
    string RotationPattern,
    bool RequiresWheelBalancing,
    bool WheelBalancingCompleted,
    decimal AppliedTorqueFootPounds,
    string? TorqueWrenchSerial,
    List<RotationMovementDetailDto> Movements,
    string? Notes
);

public record RotationMovementDetailDto(
    string TireCode,
    string FromPositionCode,
    string ToPositionCode,
    decimal TreadDepthBeforeMm,
    decimal PressureBeforePsi
);

public record YardTireRotationResponseDto(
    int Id,
    int CompanyId,
    string RotationFolio,
    string UnitEconomicNumber,
    DateTime RotationDateUtc,
    int OdometerKm,
    string RotationTechnicianName,
    string YardLocationCode,
    string RotationPattern,
    bool RequiresWheelBalancing,
    bool WheelBalancingCompleted,
    decimal AppliedTorqueFootPounds,
    string? TorqueWrenchSerial,
    int TotalTiresRotated,
    string Status,
    string? Notes
);

public record CreateRetreadShipmentDto(
    int CompanyId,
    int TireInventoryId,
    string RetreadPlantName,
    string ShipmentGuideNumber,
    bool PreRetreadCasingInspectionApproved,
    string ApprovedRetreadTreadPattern,
    string RetreadCycleIndex,
    string? Notes
);

public record ReceiveRetreadOrderDto(
    int OrderId,
    string ReceptionQualityInspector,
    decimal PostRetreadTreadDepthMm,
    decimal RetreadCost,
    int WarrantyPeriodMonths,
    bool IsApproved,
    string? RejectionReason,
    string? Notes
);

public record YardTireRetreadResponseDto(
    int Id,
    int CompanyId,
    string OrderFolio,
    int TireInventoryId,
    string TireCode,
    string DotSerialNumber,
    string RetreadPlantName,
    DateTime ShipmentDateUtc,
    string ShipmentGuideNumber,
    bool PreRetreadCasingInspectionApproved,
    string ApprovedRetreadTreadPattern,
    string RetreadCycleIndex,
    DateTime? ReceptionDateUtc,
    string? ReceptionQualityInspector,
    decimal? PostRetreadTreadDepthMm,
    decimal RetreadCost,
    int WarrantyPeriodMonths,
    string Status,
    string? RejectionReason,
    string? Notes
);

public record RecordScrapDisposalDto(
    int CompanyId,
    int TireInventoryId,
    string CertifiedTechnicianName,
    string AuthorizingManagerName,
    string DamageClassification,
    int FinalOdometerKm,
    int AccumulatedTotalKm,
    decimal FinalTreadDepthMm,
    string EcologicalDisposalCertificateNumber,
    string ScrapRecyclingFacilityName,
    decimal SalvageRecoveryAmount,
    string? RootCauseDiagnosis,
    string? Notes
);

public record YardTireScrapResponseDto(
    int Id,
    int CompanyId,
    string ScrapFolio,
    int TireInventoryId,
    string TireCode,
    string DotSerialNumber,
    DateTime DisposalDateUtc,
    string CertifiedTechnicianName,
    string AuthorizingManagerName,
    string DamageClassification,
    int FinalOdometerKm,
    int AccumulatedTotalKm,
    decimal FinalTreadDepthMm,
    string EcologicalDisposalCertificateNumber,
    string ScrapRecyclingFacilityName,
    decimal SalvageRecoveryAmount,
    string? RootCauseDiagnosis,
    string? Notes
);

public record YardTireDashboardSummaryDto(
    int TotalTiresInYard,
    int TotalActiveMountedTires,
    int TiresPendingDismountWarningCount,
    int TiresInRetreadProcessCount,
    int MonthlyScrappedCount,
    decimal TorqueCompliancePercentage,
    decimal AverageFleetTreadDepthMm
);
