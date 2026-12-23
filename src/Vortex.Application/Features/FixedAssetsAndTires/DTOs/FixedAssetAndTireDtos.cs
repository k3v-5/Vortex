using System;
using System.Collections.Generic;

namespace Vortex.Application.Features.FixedAssetsAndTires.DTOs;

public record FixedAssetDto(
    int Id,
    int CompanyId,
    string AssetCode,
    string Description,
    string AssetType,
    DateTime AcquisitionDateUtc,
    decimal OriginalAcquisitionCost,
    decimal ResidualValue,
    decimal AnnualDepreciationRate,
    string DepreciationMethod,
    decimal AccumulatedDepreciation,
    decimal CurrentBookValue,
    int UsefulLifeMonths,
    int DepreciatedMonths,
    string SerialOrVin,
    int? AssociatedUnitId,
    string AssociatedUnitNumber,
    string CostCenter,
    string PhysicalLocation,
    string Status,
    string Notes,
    DateTime CreatedAtUtc
);

public record CreateFixedAssetRequest(
    int CompanyId,
    string AssetCode,
    string Description,
    string AssetType,
    DateTime AcquisitionDateUtc,
    decimal OriginalAcquisitionCost,
    decimal ResidualValue,
    string SerialOrVin,
    int? AssociatedUnitId,
    string AssociatedUnitNumber,
    string CostCenter,
    string PhysicalLocation,
    string Notes
);

public record GenerateDepreciationRequest(
    int FixedAssetId,
    int FiscalYear,
    int FiscalPeriodMonth,
    string Notes
);

public record FixedAssetDepreciationDto(
    int Id,
    int CompanyId,
    int FixedAssetId,
    int FiscalYear,
    int FiscalPeriodMonth,
    DateTime CalculationDateUtc,
    decimal DepreciatedAmount,
    decimal PriorBookValue,
    decimal NewBookValue,
    decimal AppliedRatePercentage,
    string AccountingDebitAccount,
    string AccountingCreditAccount,
    string Status,
    string Notes
);

public record TireAssetDto(
    int Id,
    int CompanyId,
    string TireCode,
    string SerialNumber,
    string Brand,
    string Model,
    string Size,
    string TireType,
    DateTime PurchaseDateUtc,
    decimal PurchaseCost,
    decimal OriginalTreadDepthMm,
    decimal CurrentTreadDepthMm,
    int RetreadCount,
    int MaxAllowedRetreads,
    int? CurrentUnitId,
    string CurrentUnitNumber,
    string AxlePosition,
    bool IsSteerAxle,
    decimal? InstallationOdometerKm,
    decimal? CurrentOdometerKm,
    decimal TotalAccumulatedKm,
    decimal CostPerKilometer,
    string ConditionStatus,
    DateTime? LastInspectionDateUtc,
    string Notes,
    DateTime CreatedAtUtc
);

public record CreateTireAssetRequest(
    int CompanyId,
    string TireCode,
    string SerialNumber,
    string Brand,
    string Model,
    string Size,
    string TireType,
    DateTime PurchaseDateUtc,
    decimal PurchaseCost,
    decimal OriginalTreadDepthMm,
    string Notes
);

public record InspectTireRequest(
    int TireAssetId,
    DateTime InspectionDateUtc,
    string InspectorName,
    decimal MeasuredTreadDepthMm,
    decimal MeasuredPressurePsi,
    string WearPattern,
    bool HasDamage,
    string DamageDescription,
    string ActionRecommended,
    string TechnicalDiagnosis
);

public record TireInspectionDto(
    int Id,
    int CompanyId,
    int TireAssetId,
    DateTime InspectionDateUtc,
    string InspectorName,
    decimal MeasuredTreadDepthMm,
    decimal MeasuredPressurePsi,
    string WearPattern,
    bool HasDamage,
    string DamageDescription,
    string ActionRecommended,
    string TechnicalDiagnosis,
    DateTime CreatedAtUtc
);

public record MountTireRequest(
    int TireAssetId,
    int UnitId,
    string UnitNumber,
    string AxlePosition,
    bool IsSteerAxle,
    decimal InstallationOdometerKm
);

public record RetreadTireRequest(
    int TireAssetId,
    DateTime RetreadDateUtc,
    int? RetreadProviderId,
    string RetreadProviderName,
    string TreadBandModel,
    decimal InitialTreadDepthMm,
    decimal RetreadCost,
    bool CascoInspectionPassed,
    int WarrantyMonths,
    string Notes
);

public record TireRetreadLogDto(
    int Id,
    int CompanyId,
    int TireAssetId,
    DateTime RetreadDateUtc,
    int RetreadCycleNumber,
    int? RetreadProviderId,
    string RetreadProviderName,
    string TreadBandModel,
    decimal InitialTreadDepthMm,
    decimal RetreadCost,
    bool CascoInspectionPassed,
    int WarrantyMonths,
    string Notes,
    DateTime CreatedAtUtc
);

public record VehicleInsurancePolicyDto(
    int Id,
    int CompanyId,
    string InsuranceCompanyName,
    string PolicyNumber,
    string EndorsementNumber,
    int UnitId,
    string UnitNumber,
    string CoverageType,
    DateTime EffectiveStartDateUtc,
    DateTime EffectiveEndDateUtc,
    decimal InsuredAmount,
    decimal NetPremium,
    decimal MaterialDamageDeductiblePercentage,
    decimal TotalTheftDeductiblePercentage,
    bool IncludesTowingAndRoadsideAssistance,
    string PolicyStatus,
    string BrokerContact,
    string EmergencyPhone,
    string Notes,
    int DaysRemaining,
    string AlertLevel,
    DateTime CreatedAtUtc
);

public record CreateVehicleInsurancePolicyRequest(
    int CompanyId,
    string InsuranceCompanyName,
    string PolicyNumber,
    string EndorsementNumber,
    int UnitId,
    string UnitNumber,
    string CoverageType,
    DateTime EffectiveStartDateUtc,
    DateTime EffectiveEndDateUtc,
    decimal InsuredAmount,
    decimal NetPremium,
    decimal MaterialDamageDeductiblePercentage,
    decimal TotalTheftDeductiblePercentage,
    bool IncludesTowingAndRoadsideAssistance,
    string BrokerContact,
    string EmergencyPhone,
    string Notes
);

public record FixedAssetAndTireDashboardSummaryDto(
    int TotalFixedAssets,
    decimal TotalMoiValue,
    decimal TotalBookValue,
    int TotalActiveTires,
    int AlertTiresCount,
    int CriticalRetireTiresCount,
    int TotalInsurancePolicies,
    int ExpiringInsurancePoliciesCount,
    int ExpiredInsurancePoliciesCount
);
