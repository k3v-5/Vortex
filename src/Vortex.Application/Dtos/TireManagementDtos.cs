using System;
using System.Collections.Generic;

namespace Vortex.Application.Dtos;

public record TireAssetDto(
    int Id,
    int CompanyId,
    string TireCode,
    string DotSerialNumber,
    string Brand,
    string Model,
    string SizeSpecification,
    string RecommendedAxleType,
    decimal PurchaseCost,
    DateTime PurchaseDateUtc,
    string? PurchaseInvoiceFolio,
    string? SupplierName,
    decimal OriginalTreadDepthMm,
    decimal CurrentTreadDepthMm,
    int RetreadCycleCount,
    int AccumulatedKm,
    decimal CostPerKm,
    string Status,
    int? CurrentUnitId,
    string? CurrentUnitEconomicNumber,
    string? CurrentPositionCode,
    int? CurrentAxleNumber,
    DateTime? MountDateUtc,
    int? MountOdometerKm,
    string? AttachedTpmsSensorMac,
    decimal? LastKnownPressurePsi,
    decimal? LastKnownTemperatureCelsius,
    DateTime? LastTelemetryTimestampUtc
);

public record CreateTireAssetRequest(
    string TireCode,
    string DotSerialNumber,
    string Brand,
    string Model,
    string SizeSpecification,
    string RecommendedAxleType,
    decimal PurchaseCost,
    DateTime? PurchaseDateUtc,
    string? PurchaseInvoiceFolio,
    string? SupplierName,
    decimal OriginalTreadDepthMm
);

public record TirePositionAssignmentDto(
    int Id,
    int CompanyId,
    int TireAssetId,
    string TireCode,
    int UnitId,
    string UnitEconomicNumber,
    int AxleNumber,
    string PositionCode,
    string AxleType,
    DateTime MountDateUtc,
    int MountOdometerKm,
    decimal MountTreadDepthMm,
    string MountedByTechnician,
    DateTime? DismountDateUtc,
    int? DismountOdometerKm,
    decimal? DismountTreadDepthMm,
    string? DismountReason,
    string? DismountedByTechnician,
    bool IsActive
);

public record MountTireRequest(
    int TireAssetId,
    int UnitId,
    string UnitEconomicNumber,
    int AxleNumber,
    string PositionCode,
    string AxleType,
    int MountOdometerKm,
    string MountedByTechnician
);

public record DismountTireRequest(
    int DismountOdometerKm,
    decimal DismountTreadDepthMm,
    string DismountReason, 
    string DismountedByTechnician
);

public record TireInspectionLogDto(
    int Id,
    int CompanyId,
    int TireAssetId,
    string TireCode,
    int? UnitId,
    string? UnitEconomicNumber,
    string? PositionCode,
    DateTime InspectionDateUtc,
    int OdometerAtInspectionKm,
    string InspectorName,
    string InspectionYardLocation,
    decimal OuterTreadDepthMm,
    decimal CenterTreadDepthMm,
    decimal InnerTreadDepthMm,
    decimal AverageTreadDepthMm,
    decimal MeasuredPressurePsi,
    decimal RecommendedPressurePsi,
    string WearPattern,
    string? DetectedDamageType,
    string ActionRecommended,
    string WearSeverityLamp,
    string? Notes
);

public record RecordTireInspectionRequest(
    int TireAssetId,
    int? UnitId,
    string? UnitEconomicNumber,
    string? PositionCode,
    int OdometerAtInspectionKm,
    string InspectorName,
    string InspectionYardLocation,
    decimal OuterTreadDepthMm,
    decimal CenterTreadDepthMm,
    decimal InnerTreadDepthMm,
    decimal MeasuredPressurePsi,
    string WearPattern,
    string? DetectedDamageType,
    string? Notes
);

public record TireRetreadOrderDto(
    int Id,
    int CompanyId,
    string RetreadFolio,
    int TireAssetId,
    string TireCode,
    string DotSerialNumber,
    int PreRetreadCycleCount,
    int RetreadSupplierId,
    string RetreadSupplierName,
    string TreadPatternName,
    decimal TargetTreadDepthMm,
    DateTime ShippedDateUtc,
    DateTime? ReceivedDateUtc,
    decimal RetreadCost,
    string? SupplierCertificateFolio,
    string? WarrantyNotes,
    string Status,
    string? RejectionReason,
    decimal? ScrappedCasqueCreditAmount
);

public record CreateTireRetreadOrderRequest(
    int TireAssetId,
    int RetreadSupplierId,
    string RetreadSupplierName,
    string TreadPatternName,
    decimal TargetTreadDepthMm,
    decimal RetreadCost,
    string? WarrantyNotes
);

public record ReceiveRetreadOrderRequest(
    string SupplierCertificateFolio,
    decimal ActualTreadDepthMm,
    bool IsCasqueApproved,
    string? RejectionReason,
    decimal? ScrappedCasqueCreditAmount
);

public record TireTpmsSensorTelemetryDto(
    int Id,
    int CompanyId,
    string SensorMacAddress,
    int UnitId,
    string UnitEconomicNumber,
    int? TireAssetId,
    string? TireCode,
    string PositionCode,
    decimal CurrentPressurePsi,
    decimal CurrentTemperatureCelsius,
    int BatteryPercentage,
    bool IsRapidLeakDetected,
    DateTime TelemetryTimestampUtc,
    string AlertStatus,
    bool RequiresDispatchLockout
);

public record IngestTpmsTelemetryRequest(
    string SensorMacAddress,
    int UnitId,
    string UnitEconomicNumber,
    int? TireAssetId,
    string PositionCode,
    decimal CurrentPressurePsi,
    decimal CurrentTemperatureCelsius,
    int BatteryPercentage,
    bool IsRapidLeakDetected
);

public record TireManagementSummaryDto(
    int TotalActiveTiresCount,
    int TiresMountedCount,
    int TiresInStockYardCount,
    int TiresInRetreadProcessCount,
    int CriticalWearTiresCount, 
    int WarningWearTiresCount, 
    int ActiveTpmsAlertsCount,
    int UnitsLockedByTpmsCount,
    decimal FleetAverageTreadDepthMm,
    decimal FleetAverageCostPerKm
);
