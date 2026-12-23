using System;

namespace Vortex.Application.Dtos;

public record TireAxleSchemePositionDto(
    int Id,
    string VehicleConfiguration,
    int AxleNumber,
    string PositionCode,
    string PositionName,
    string AxleFunction,
    string Side,
    string DualPlacement,
    int SequenceOrder,
    bool IsActive);

public record CreateTireAxleSchemePositionDto(
    string VehicleConfiguration,
    int AxleNumber,
    string PositionCode,
    string PositionName,
    string AxleFunction,
    string Side,
    string DualPlacement,
    int SequenceOrder);

public record TireModelDesignDto(
    int Id,
    string BrandName,
    string ModelCode,
    string ModelName,
    string SizeSpecification,
    string TireTypeCategory,
    string OperatingApplication,
    decimal OriginalTreadDepthMm,
    decimal RecommendedInflationPsi,
    int LoadIndex,
    string SpeedRating,
    int ProjectedUsefulLifeKm,
    bool IsActive);

public record CreateTireModelDesignDto(
    string BrandName,
    string ModelCode,
    string ModelName,
    string SizeSpecification,
    string TireTypeCategory,
    string OperatingApplication,
    decimal OriginalTreadDepthMm,
    decimal RecommendedInflationPsi,
    int LoadIndex,
    string SpeedRating,
    int ProjectedUsefulLifeKm);

public record TireTechnicalSpecificationDto(
    int Id,
    string TireCode,
    string SerialNumber,
    string DotCode,
    int ModelDesignId,
    string Brand,
    string Model,
    string Size,
    string RimType,
    decimal PurchaseCost,
    DateTime AcquisitionDateUtc,
    string ConditionStatus,
    decimal InitialTreadDepthMm,
    decimal CurrentTreadDepthMm,
    int TotalAccumulatedKm,
    decimal CostPerKm,
    bool IsCurrentlyMounted,
    string? CurrentUnitPlate,
    string? CurrentPositionCode,
    int? CurrentMountingOdometer,
    bool IsCtpatInspected,
    DateTime? LastCtpatInspectionDateUtc,
    string? SelloDigitalSha256);

public record CreateTireSpecificationDto(
    string TireCode,
    string SerialNumber,
    string DotCode,
    int ModelDesignId,
    string Brand,
    string Model,
    string Size,
    string RimType,
    decimal PurchaseCost,
    string ConditionStatus,
    decimal InitialTreadDepthMm);

public record MountTireRequestDto(
    string TireCode,
    string UnitPlate,
    string PositionCode,
    int MountingOdometer,
    decimal MountingTreadDepthMm,
    decimal CurrentPressurePsi,
    string TechnicianUsername,
    bool IsCtpatCleared);

public record DismountTireRequestDto(
    string TireCode,
    int DismountOdometer,
    decimal CurrentTreadDepthMm,
    string Reason,
    string DestinationStatus,
    string TechnicianUsername);

public record TireDamageDiagnosisDto(
    int Id,
    string DiagnosisFolio,
    string TireCode,
    string UnitPlate,
    string PositionCode,
    string AffectedZone,
    string DamageType,
    string RootCause,
    decimal TreadDepthAtDiagnosisMm,
    int OdometerAtDiagnosis,
    string TechnicalVerdict,
    decimal ResidualCasqueValue,
    string TechnicianUsername,
    string? DestructionCertificateFolio,
    string? SelloDigitalSha256,
    DateTime CreatedAtUtc);

public record CreateTireDamageDiagnosisDto(
    string TireCode,
    string UnitPlate,
    string PositionCode,
    string AffectedZone,
    string DamageType,
    string RootCause,
    decimal TreadDepthAtDiagnosisMm,
    int OdometerAtDiagnosis,
    string TechnicalVerdict,
    decimal ResidualCasqueValue,
    string TechnicianUsername,
    string? DestructionCertificateFolio);

public record TireRoadsideEmergencyServiceDto(
    int Id,
    string ServiceFolio,
    string TireCode,
    string UnitPlate,
    string PositionCode,
    string RouteLocation,
    string RepairType,
    string ServiceProviderName,
    string? ProviderInvoiceOrTicket,
    decimal ServiceCost,
    int OdometerAtService,
    decimal PressureBeforePsi,
    decimal PressureAfterPsi,
    DateTime ServiceDateUtc,
    string DriverLicenseNumber,
    string AuthorizedByUsername,
    string? SelloDigitalSha256);

public record CreateRoadsideEmergencyServiceDto(
    string TireCode,
    string UnitPlate,
    string PositionCode,
    string RouteLocation,
    string RepairType,
    string ServiceProviderName,
    string? ProviderInvoiceOrTicket,
    decimal ServiceCost,
    int OdometerAtService,
    decimal PressureBeforePsi,
    decimal PressureAfterPsi,
    string DriverLicenseNumber,
    string AuthorizedByUsername);

public record TireRetreadBatchItemDto(
    int Id,
    string BatchFolio,
    string TireCode,
    string DotCode,
    string OriginalBrand,
    string SizeSpecification,
    int RetreadCycleNumber,
    string RetreadPlantName,
    string AppliedTreadPattern,
    decimal AppliedTreadDepthMm,
    decimal RetreadUnitCost,
    string CasingAcceptanceVerdict,
    string? RejectionReason,
    string Status,
    DateTime SentDateUtc,
    DateTime? ReceivedDateUtc,
    string? PlantWarrantyCertificate,
    string? SelloDigitalSha256);

public record CreateRetreadBatchItemDto(
    string BatchFolio,
    string TireCode,
    string DotCode,
    string OriginalBrand,
    string SizeSpecification,
    int RetreadCycleNumber,
    string RetreadPlantName,
    string AppliedTreadPattern,
    decimal AppliedTreadDepthMm,
    decimal RetreadUnitCost,
    string CasingAcceptanceVerdict,
    string? RejectionReason);

public record TireLifecycleDashboardSummaryDto(
    int TotalTiresTracked,
    int TotalMounted,
    int TotalInInventory,
    int TotalInRetread,
    decimal AverageTreadDepthMm,
    int CriticalWearCount,
    int LowPressureCount,
    decimal MonthlyTalachasCost);
