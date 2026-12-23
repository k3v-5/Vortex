using System;
using System.Collections.Generic;

namespace Vortex.Application.Dtos;

public record TireRfidPairingDto(
    int Id,
    int CompanyId,
    int TireAssetId,
    string TireCode,
    string RfidTagEpcHex,
    string RfidFrequencyBand,
    string ProtocolStandard,
    DateTime PairingDateUtc,
    string PairedByTechnician,
    bool IsActiveTag,
    DateTime? LastScannedDateUtc,
    string? LastScannedLocation,
    decimal? LastScannedRssiSignalDbm,
    string? LastScannedVehicleEconomicNumber
);

public record CreateTireRfidPairingDto(
    int TireAssetId,
    string TireCode,
    string RfidTagEpcHex,
    string RfidFrequencyBand,
    string ProtocolStandard,
    string PairedByTechnician
);

public record RecordRfidScanDto(
    int PairingId,
    string ScannedLocation,
    decimal RssiSignalDbm,
    string? VehicleEconomicNumber
);

public record TireDismountRecordDto(
    int Id,
    int CompanyId,
    string DismountFolio,
    int TireAssetId,
    string TireCode,
    int UnitId,
    string UnitEconomicNumber,
    string PositionCode,
    int AxleNumber,
    DateTime DismountDateUtc,
    int DismountOdometerKm,
    decimal DismountTreadDepthMm,
    string DismountReason,
    string DismountedByTechnician,
    string DispositionDestination,
    string? ScrapAuthorizationSupervisor,
    string? ScrapDisposalCertificateFolio,
    decimal? ScrapSalvageCreditAmount,
    string? DiagnosticNotes
);

public record CreateTireDismountRecordDto(
    int TireAssetId,
    string TireCode,
    int UnitId,
    string UnitEconomicNumber,
    string PositionCode,
    int AxleNumber,
    int DismountOdometerKm,
    decimal DismountTreadDepthMm,
    string DismountReason,
    string DismountedByTechnician,
    string DispositionDestination,
    string? ScrapAuthorizationSupervisor,
    string? ScrapDisposalCertificateFolio,
    decimal? ScrapSalvageCreditAmount,
    string? DiagnosticNotes
);

public record TireAxleWearAnalysisDto(
    int Id,
    int CompanyId,
    string AnalysisFolio,
    int UnitId,
    string UnitEconomicNumber,
    int AxleNumber,
    string AxleType,
    int UnitOdometerKm,
    DateTime AnalysisDateUtc,
    string EvaluatedBySpecialist,
    string LeftTireCode,
    decimal LeftOuterMm,
    decimal LeftCenterMm,
    decimal LeftInnerMm,
    string RightTireCode,
    decimal RightOuterMm,
    decimal RightCenterMm,
    decimal RightInnerMm,
    decimal LeftWearDeltaMm,
    decimal RightWearDeltaMm,
    decimal CrossAxleDeltaMm,
    string MechanicalDiagnostic,
    string RecommendedAction,
    int? CorrectiveWorkOrderId
);

public record CreateTireAxleWearAnalysisDto(
    int UnitId,
    string UnitEconomicNumber,
    int AxleNumber,
    string AxleType,
    int UnitOdometerKm,
    string EvaluatedBySpecialist,
    string LeftTireCode,
    decimal LeftOuterMm,
    decimal LeftCenterMm,
    decimal LeftInnerMm,
    string RightTireCode,
    decimal RightOuterMm,
    decimal RightCenterMm,
    decimal RightInnerMm
);

public record TireCasingRetreadEvaluationDto(
    int Id,
    int CompanyId,
    string EvaluationFolio,
    int TireAssetId,
    string TireCode,
    string DotSerialNumber,
    int AccumulatedRetreadCycles,
    DateTime InspectionDateUtc,
    string PlantInspectorName,
    string RetreadPlantName,
    bool IsCrownAreaIntact,
    bool IsSidewallCleanNoCuts,
    bool IsBeadAreaFreeOfDamage,
    bool IsInnerLinerHermetic,
    bool ShearographySteelCordApproved,
    string EvaluationVerdict,
    string? AppliedTreadModelTarget,
    decimal EstimatedCasingSalvageValue,
    string? TechnicalComments
);

public record CreateTireCasingRetreadEvaluationDto(
    int TireAssetId,
    string TireCode,
    string DotSerialNumber,
    int AccumulatedRetreadCycles,
    string PlantInspectorName,
    string RetreadPlantName,
    bool IsCrownAreaIntact,
    bool IsSidewallCleanNoCuts,
    bool IsBeadAreaFreeOfDamage,
    bool IsInnerLinerHermetic,
    bool ShearographySteelCordApproved,
    string? AppliedTreadModelTarget,
    decimal EstimatedCasingSalvageValue,
    string? TechnicalComments
);

public record TireConditionCatalogDto(
    int Id,
    int CompanyId,
    string ConditionCode,
    string ConditionName,
    bool IsUsableInOperation,
    bool RequiresRetreadProcessing,
    bool IsScrapFinalState,
    string Description
);

public record CreateTireConditionCatalogDto(
    string ConditionCode,
    string ConditionName,
    bool IsUsableInOperation,
    bool RequiresRetreadProcessing,
    bool IsScrapFinalState,
    string Description
);

public record TireSizeSpecificationCatalogDto(
    int Id,
    int CompanyId,
    string SizeCode,
    int NominalWidthMm,
    int AspectRatioPercentage,
    decimal RimDiameterInches,
    string ConstructionType,
    int LoadIndexSingleKg,
    int LoadIndexDualKg,
    string SpeedRating,
    string RecommendedRimType,
    bool IsSmartWayStandardSize
);

public record CreateTireSizeSpecificationCatalogDto(
    string SizeCode,
    int NominalWidthMm,
    int AspectRatioPercentage,
    decimal RimDiameterInches,
    string ConstructionType,
    int LoadIndexSingleKg,
    int LoadIndexDualKg,
    string SpeedRating,
    string RecommendedRimType,
    bool IsSmartWayStandardSize
);

public record TireDamageTypeCatalogDto(
    int Id,
    int CompanyId,
    string DamageCode,
    string DamageName,
    string TireZoneAffected,
    string SeverityGrade,
    bool RequiresImmediateDismount,
    bool InvalidatesCasingForRetread,
    string StandardReferenceTmc
);

public record CreateTireDamageTypeCatalogDto(
    string DamageCode,
    string DamageName,
    string TireZoneAffected,
    string SeverityGrade,
    bool RequiresImmediateDismount,
    bool InvalidatesCasingForRetread,
    string StandardReferenceTmc
);

public record TireBrandModelCatalogDto(
    int Id,
    int CompanyId,
    string BrandName,
    string ModelName,
    string TargetAxleApplication,
    decimal OriginalTreadDepthMm,
    int EstimatedLifespanOriginalKm,
    bool IsEpaSmartWayVerified,
    string CountryOfOrigin
);

public record CreateTireBrandModelCatalogDto(
    string BrandName,
    string ModelName,
    string TargetAxleApplication,
    decimal OriginalTreadDepthMm,
    int EstimatedLifespanOriginalKm,
    bool IsEpaSmartWayVerified,
    string CountryOfOrigin
);

public record AdvancedTireDashboardSummaryDto(
    int TotalActiveTires,
    int RfidEquippedCount,
    decimal RfidAdoptionPercentage,
    int CasingsInEvaluationCount,
    int DismountsThisMonthCount,
    int AxleAlignmentAlertsCount,
    int CasingsAwaitingRetreadPlantCount,
    int ScrapDecommissionedCount
);

public record TireEntryConditionLegacyDto(
    int Id,
    int CompanyId,
    string Nombre,
    string Message
);

public record SaveTireEntryConditionLegacyDto(
    int Id,
    string Nombre,
    string? User
);

public record TireConditionLegacyDto(
    int Id,
    int CompanyId,
    string Nombre,
    string Message
);

public record SaveTireConditionLegacyDto(
    int Id,
    string Nombre,
    string? User
);
