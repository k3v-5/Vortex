using Vortex.Common.Results;

namespace Vortex.Application.Features.TireLifecycle.Dtos;

public record TireMasterDto(
    int Id,
    string Folio,
    string EconomicNumber,
    string SerialNumber,
    string DotCode,
    int BrandId,
    string BrandName,
    int ModelId,
    string ModelName,
    int SizeId,
    string SizeName,
    string TireType,
    string TreadPatternType,
    string Status,
    int? CurrentUnitId,
    string CurrentUnitEconomicNumber,
    string CurrentPosition,
    decimal CurrentTreadDepthMm,
    decimal OriginalTreadDepthMm,
    decimal CurrentPressurePsi,
    decimal AccumulatedKilometers,
    decimal TotalCost,
    decimal CostPerKilometer,
    int RetreadCount,
    int WarehouseId,
    string WarehouseName,
    int CompanyId,
    DateTime CreatedAtUtc
);

public record CreateTireMasterRequest(
    string EconomicNumber,
    string SerialNumber,
    string DotCode,
    int BrandId,
    string BrandName,
    int ModelId,
    string ModelName,
    int SizeId,
    string SizeName,
    string TireType,
    string TreadPatternType,
    decimal OriginalTreadDepthMm,
    decimal CurrentPressurePsi,
    int WarehouseId,
    string WarehouseName,
    decimal TotalCost
);

public record UpdateTireMasterRequest(
    int Id,
    int BrandId,
    string BrandName,
    int ModelId,
    string ModelName,
    int SizeId,
    string SizeName,
    string TireType,
    string TreadPatternType,
    int WarehouseId,
    string WarehouseName
);

public record MountTireRequest(
    int TireId,
    int UnitId,
    string UnitEconomicNumber,
    string PositionCode,
    int AxleNumber,
    bool IsDualPosition,
    int? DualMateTireId,
    string DualMateEconomicNumber,
    decimal MountOdometerKm,
    decimal MountTreadDepthMm
);

public record UnmountTireRequest(
    int MountId,
    decimal UnmountOdometerKm,
    decimal UnmountTreadDepthMm,
    string UnmountReason,
    int TargetWarehouseId,
    string TargetWarehouseName
);

public record RecordTireLifecycleInspectionRequest(
    int TireId,
    int UnitId,
    string UnitEconomicNumber,
    string PositionCode,
    decimal PressurePsi,
    decimal DepthInternalMm,
    decimal DepthCenterMm,
    decimal DepthExternalMm,
    bool HasDamage,
    int? DamageTypeId,
    string DamageNotes,
    string InspectorName
);

public record CreateRetreadOrderRequest(
    int TireId,
    string CascoQualityRating,
    int RetreadProviderId,
    string RetreadProviderName,
    string RetreadTreadPattern,
    decimal EstimatedCost,
    int WarrantyMonths,
    string Notes
);

public record ReceiveRetreadOrderRequest(
    int OrderId,
    decimal ActualCost,
    decimal AppliedDepthMm,
    string Notes
);

public record ScrapTireRequest(
    int TireId,
    decimal FinalKilometers,
    decimal FinalDepthMm,
    string DisposalReason,
    int? DamageTypeId,
    string DamageDescription,
    string AuthorizedBy,
    decimal ScrapValueRecovered,
    string EnvironmentalCertificateFolio
);

public record TireLifecycleMetricsDto(
    int TotalTires,
    int MountedTires,
    int InWarehouseTires,
    int InRetreadTires,
    int CriticalTires,
    int WarningTires,
    int OptimalTires,
    int ScrappedTires,
    decimal AverageDepthMm,
    decimal AverageLifeKilometers
);

public record CreateTireBrandRequest(
    string BrandCode,
    string Name,
    string CountryOfOrigin
);

public record CreateTireSizeRequest(
    string SizeCode,
    decimal RimDiameterInches,
    decimal WidthMm
);

public record CreateTireModelRequest(
    string ModelCode,
    string Name,
    int BrandId,
    string RecommendedApplication,
    decimal StandardTreadDepthMm,
    decimal StandardLifeKilometers
);

public record CreateTirePositionSchemeRequest(
    string PositionCode,
    int AxleNumber,
    string Side,
    string Location,
    string Description
);

public record CreateTireDamageTypeRequest(
    string DamageCode,
    string Name,
    string Severity,
    bool RequiresImmediateUnmount
);

public record DualPairingCheckRequest(
    int Tire1Id,
    int Tire2Id
);

public record DualPairingCheckResult(
    bool IsValid,
    decimal Tire1DepthMm,
    decimal Tire2DepthMm,
    decimal VarianceMm,
    decimal MaxAllowedVarianceMm,
    string Message
);


public record SaveLegacyTireDamageClassificationRequest(
    int Id,
    string Name,
    string? Description,
    string? DamageCode,
    string? Severity,
    bool RequiresImmediateUnmount,
    string? User
);

public record LegacyTireDamageClassificationResultDto(
    int Id,
    int CompanyId,
    string DamageCode,
    string Name,
    string Description,
    bool IsActive,
    string Message
);
