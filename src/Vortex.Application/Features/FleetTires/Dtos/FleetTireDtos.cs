using System;

namespace Vortex.Application.Features.FleetTires.Dtos;

public record FleetTireMasterDto(
    int Id,
    int CompanyId,
    string TireCode,
    string SerialNumber,
    string DotCode,
    string Brand,
    string Model,
    string Size,
    string TireType,
    string RecommendedAxleType,
    decimal InitialTreadDepthMm,
    decimal CurrentTreadDepthMm,
    decimal TargetPressurePsi,
    decimal CurrentPressurePsi,
    decimal PurchaseCost,
    decimal AccumulatedKm,
    int RetreadLifeCount,
    string Status,
    int? CurrentUnitId,
    string CurrentUnitEconomicNumber,
    string CurrentWheelPosition,
    string WarehouseLocation,
    string? Notes,
    DateTime CreatedAtUtc
);

public record FleetTireAssignmentDto(
    int Id,
    int CompanyId,
    int TireId,
    string TireCode,
    int UnitId,
    string UnitEconomicNumber,
    string UnitType,
    string WheelPosition,
    DateTime MountDateUtc,
    decimal MountOdometerKm,
    decimal MountTreadDepthMm,
    DateTime? DismountDateUtc,
    decimal? DismountOdometerKm,
    decimal? DismountTreadDepthMm,
    string? DismountReason,
    bool IsActive,
    string MountedByWorkerName,
    DateTime CreatedAtUtc
);

public record FleetTireInspectionLogDto(
    int Id,
    int CompanyId,
    string InspectionFolio,
    DateTime InspectionDateUtc,
    int TireId,
    string TireCode,
    int? UnitId,
    string UnitEconomicNumber,
    string WheelPosition,
    decimal UnitOdometerKm,
    decimal OuterTreadDepthMm,
    decimal CenterTreadDepthMm,
    decimal InnerTreadDepthMm,
    decimal AverageTreadDepthMm,
    string SemaphoreStatus,
    decimal MeasuredPressurePsi,
    bool HasIrregularWear,
    bool HasSidewallCutOrBulge,
    string? DamageDescription,
    string InspectorWorkerName,
    string ActionTaken,
    DateTime CreatedAtUtc
);

public record FleetTireRetreadOrderDto(
    int Id,
    int CompanyId,
    string RetreadFolio,
    int TireId,
    string TireCode,
    string SerialNumber,
    string DotCode,
    int VendorProviderId,
    string VendorProviderName,
    string CasingTrackingToken,
    string RepairType,
    string TreadPatternModel,
    decimal NewTreadDepthMm,
    DateTime SentDateUtc,
    DateTime? ReceivedDateUtc,
    decimal RetreadCostMxn,
    int WarrantyMonths,
    bool PassedCasingInspection,
    string Status,
    string? Remarks,
    DateTime CreatedAtUtc
);

public record FleetTireScrapRecordDto(
    int Id,
    int CompanyId,
    string ScrapFolio,
    int TireId,
    string TireCode,
    string SerialNumber,
    DateTime ScrapDateUtc,
    string TechnicalScrapReason,
    decimal FinalTreadDepthMm,
    decimal LifetimeAccumulatedKm,
    int TotalLifecyclesCompleted,
    string CertifiedInspectorName,
    string DisposalMethod,
    decimal ScrapSalvageValueMxn,
    string? Notes,
    DateTime CreatedAtUtc
);

public record FleetTireSummaryDto(
    int TotalTiresInInventory,
    int TotalMountedOnUnits,
    int TotalInRetreadProcess,
    int TotalScrappedLifetime,
    int TiresInGreenOptimal,
    int TiresInYellowWarning,
    int TiresInRedCritical,
    decimal AverageFleetTreadDepthMm
);

public record CreateOrUpdateTirePayload(
    string TireCode,
    string SerialNumber,
    string DotCode,
    string Brand,
    string Model,
    string Size,
    string TireType,
    string RecommendedAxleType,
    decimal InitialTreadDepthMm,
    decimal TargetPressurePsi,
    decimal PurchaseCost,
    string WarehouseLocation,
    string? Notes
);

public record AssignTirePayload(
    int TireId,
    int UnitId,
    string UnitEconomicNumber,
    string UnitType,
    string WheelPosition,
    decimal MountOdometerKm,
    string MountedByWorkerName
);

public record DismountTirePayload(
    int AssignmentId,
    decimal DismountOdometerKm,
    decimal DismountTreadDepthMm,
    string DismountReason,
    string NewWarehouseLocation
);

public record RegisterInspectionPayload(
    int TireId,
    int? UnitId,
    string UnitEconomicNumber,
    string WheelPosition,
    decimal UnitOdometerKm,
    decimal OuterTreadDepthMm,
    decimal CenterTreadDepthMm,
    decimal InnerTreadDepthMm,
    decimal MeasuredPressurePsi,
    bool HasIrregularWear,
    bool HasSidewallCutOrBulge,
    string? DamageDescription,
    string InspectorWorkerName
);

public record CreateRetreadOrderPayload(
    int TireId,
    int VendorProviderId,
    string VendorProviderName,
    string CasingTrackingToken,
    string RepairType,
    string TreadPatternModel,
    decimal RetreadCostMxn,
    int WarrantyMonths,
    string? Remarks
);

public record RegisterScrapPayload(
    int TireId,
    string TechnicalScrapReason,
    decimal FinalTreadDepthMm,
    string CertifiedInspectorName,
    string DisposalMethod,
    string? Notes
);

public record ReceiveRetreadRequest(
    decimal NewTreadDepthMm,
    bool PassedInspection,
    string? Remarks
);

public record RotateUnitTiresPayload(
    int UnitId,
    string Position1,
    string Position2,
    int WorkerId,
    string? Notes
);

public record RotateUnitTiresResponseDto(
    int UnitId,
    string Position1,
    string Position2,
    string Tire1Code,
    string Tire2Code,
    DateTime RotationDateUtc,
    string RotatedByUser
);

public record UpdateUnitTireDepthPayload(
    int UnitId,
    string WheelPosition,
    decimal TreadDepthMm,
    int WorkerId,
    decimal? PressurePsi,
    string? Remarks
);

public record AssignSpareTirePayload(
    int UnitId,
    int TireId,
    int WorkerId,
    int? OperatorId,
    DateTime InspectionDate,
    int OdometerKm,
    string? Remarks
);
