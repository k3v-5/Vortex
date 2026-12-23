using System;
using Vortex.Domain.Entities;

namespace Vortex.Application.Dtos;

public record VehicleEnvironmentalVerificationDto(
    int Id,
    int CompanyId,
    int VehicleId,
    string EconomicNumber,
    string VerificationCertificateFolio,
    string VerificationPeriod,
    EnvironmentalHologramType HologramType,
    string VerificationCenterName,
    string LocationState,
    string LocationMunicipality,
    DateTime TestDateUtc,
    DateTime ValidFromUtc,
    DateTime ValidToUtc,
    decimal SmokeAbsorptionCoefficientK,
    decimal SmokeOpacityPercentage,
    decimal DynamometerHydrocarbonsPpm,
    decimal DynamometerCarbonMonoxidePercent,
    decimal DynamometerNitrogenOxidesPpm,
    int OdometerKm,
    decimal CostAmount,
    VerificationInspectionStatus Status,
    string ApprovedByTechnician,
    string TechnicalNotes,
    DateTime CreatedAtUtc
);

public record CreateEnvironmentalVerificationDto(
    int VehicleId,
    string EconomicNumber,
    string VerificationCertificateFolio,
    string VerificationPeriod,
    EnvironmentalHologramType HologramType,
    string VerificationCenterName,
    string LocationState,
    string LocationMunicipality,
    DateTime TestDateUtc,
    decimal SmokeAbsorptionCoefficientK,
    decimal SmokeOpacityPercentage,
    decimal DynamometerHydrocarbonsPpm,
    decimal DynamometerCarbonMonoxidePercent,
    decimal DynamometerNitrogenOxidesPpm,
    int OdometerKm,
    decimal CostAmount,
    string ApprovedByTechnician,
    string TechnicalNotes,
    int VehicleModelYear
);

public record CleanTransportationSmartWayAssessmentDto(
    int Id,
    int CompanyId,
    int AssessmentYear,
    CleanTransportationProgramType ProgramType,
    int VehicleId,
    string EconomicNumber,
    decimal AnnualDistanceKm,
    decimal AnnualDieselConsumedLiters,
    decimal AverageFuelEfficiencyKmPerLiter,
    decimal AnnualFreightTonKilometers,
    decimal CarbonIntensityGramsCo2PerTonKm,
    bool HasSpeedGovernor,
    bool HasCabAeroRoofFairing,
    bool HasTrailerSideSkirts,
    bool HasLowRollingResistanceTires,
    bool HasAuxiliaryPowerUnitOrIdleReduction,
    bool HasTelematicsEcoDriving,
    CleanTransportationAwardLevel AwardLevel,
    decimal AwardScore,
    string AssessmentNotes,
    DateTime CreatedAtUtc
);

public record CreateSmartWayAssessmentDto(
    int AssessmentYear,
    CleanTransportationProgramType ProgramType,
    int VehicleId,
    string EconomicNumber,
    decimal AnnualDistanceKm,
    decimal AnnualDieselConsumedLiters,
    decimal AnnualFreightTonKilometers,
    bool HasSpeedGovernor,
    bool HasCabAeroRoofFairing,
    bool HasTrailerSideSkirts,
    bool HasLowRollingResistanceTires,
    bool HasAuxiliaryPowerUnitOrIdleReduction,
    bool HasTelematicsEcoDriving,
    string AssessmentNotes
);

public record TripCarbonFootprintEmissionDto(
    int Id,
    int CompanyId,
    string TripFolio,
    int? AssignmentOrderId,
    int VehicleId,
    string EconomicNumber,
    string OriginLocation,
    string DestinationLocation,
    decimal DistanceKm,
    decimal CargoWeightTons,
    decimal TonKilometers,
    decimal DieselConsumedLiters,
    decimal EmissionFactorKgCo2ePerLiter,
    decimal TotalCo2eEmissionsKg,
    decimal CarbonIntensityGramsCo2ePerTonKm,
    decimal BaselineExpectedEmissionsKg,
    decimal EmissionsSavedKg,
    DateTime CalculationDateUtc,
    bool IsOffsetCertified,
    DateTime CreatedAtUtc
);

public record CalculateTripCarbonFootprintDto(
    string TripFolio,
    int? AssignmentOrderId,
    int VehicleId,
    string EconomicNumber,
    string OriginLocation,
    string DestinationLocation,
    decimal DistanceKm,
    decimal CargoWeightTons,
    decimal DieselConsumedLiters,
    decimal? BaselineEfficiencyKmPerLiter
);

public record EnvironmentalInsuranceAndCarbonOffsetDto(
    int Id,
    int CompanyId,
    string PolicyFolio,
    string InsuranceCarrierName,
    string PolicyNumber,
    EnvironmentalCoverageType CoverageType,
    decimal InsuredAmount,
    decimal DeductibleAmount,
    DateTime ValidFromUtc,
    DateTime ValidToUtc,
    decimal CarbonCreditsPurchasedTons,
    string CarbonOffsetProjectName,
    string CarbonOffsetCertificateUrl,
    string Status,
    decimal AnnualPremiumAmount,
    DateTime CreatedAtUtc
);

public record CreateEnvironmentalInsuranceOffsetDto(
    string InsuranceCarrierName,
    string PolicyNumber,
    EnvironmentalCoverageType CoverageType,
    decimal InsuredAmount,
    decimal DeductibleAmount,
    DateTime ValidFromUtc,
    DateTime ValidToUtc,
    decimal CarbonCreditsPurchasedTons,
    string CarbonOffsetProjectName,
    string CarbonOffsetCertificateUrl,
    decimal AnnualPremiumAmount
);

public record EnvironmentalEmissionsSummaryDto(
    int TotalVerifications,
    int ActiveValidVerifications,
    decimal AverageOpacityK,
    int SmartWayCertifiedVehicles,
    decimal TotalFleetCo2eEmissionsTons,
    decimal TotalCarbonCreditsOffsetTons,
    int DoubleZeroHologramCount,
    int ZeroHologramCount
);
