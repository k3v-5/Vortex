using System;
using System.Collections.Generic;

namespace Vortex.Application.Dtos;

// =========================================================================
// abctrabajador_viaticos.aspx + PickTrabajadorViaticos (stp_MuestraPoliticaDeGastos)
// =========================================================================

public record WorkerTravelExpensePolicyDto(
    int Id,
    int CompanyId,
    int EmployeeId,
    string EmployeeNumber,
    string EmployeeName,
    string WorkerType,
    bool HasBankAccountReady,
    bool HasAccountingAccountReady,
    bool IsEligibleForExpenseSelection,
    bool IsPolicyActive,
    string? PolicySummary,
    decimal MaxDailyFoodAmount,
    decimal MaxDailyLodgingAmount,
    decimal MaxDailyTollAmount,
    decimal MaxDailyFuelAmount,
    decimal MaxDailyOtherAmount,
    bool AllowCompanionAssignment,
    string AllowedCompanionScope,
    string? AuthorizedBy,
    string Status);

public record SaveWorkerTravelExpensePolicyRequest(
    int Id = 0,
    int CompanyId = 0,
    int EmployeeId = 0,
    bool IsPolicyActive = true,
    string? PolicySummary = null,
    decimal MaxDailyFoodAmount = 0m,
    decimal MaxDailyLodgingAmount = 0m,
    decimal MaxDailyTollAmount = 0m,
    decimal MaxDailyFuelAmount = 0m,
    decimal MaxDailyOtherAmount = 0m,
    bool AllowCompanionAssignment = false,
    string AllowedCompanionScope = "TODOS",
    string User = "SYSTEM");

public record AttachWorkerCompanionRequest(
    int CompanyId,
    int AdvanceId,
    int CompanionEmployeeId,
    string User = "SYSTEM");

// =========================================================================
// abcTramos.aspx + abcTramosCompleta.aspx
// =========================================================================

public record RouteLegCompleteLegacyDto(
    int Id,
    int CompanyId,
    string LegCode,
    string LegName,
    int OriginLocationId,
    string OriginLocationName,
    int DestinationLocationId,
    string DestinationLocationName,
    decimal DistanceKm,
    decimal DistanceMiles,
    decimal TransitTimeHours,
    int StandardTimeMinutes,
    int FullTimeMinutes,
    decimal SingleFuelEfficiencyKmpl,
    decimal FullFuelEfficiencyKmpl,
    string? GroupName,
    string RouteStrategyType,
    string? VehicleAssetType,
    string? SctConfigurationCode,
    int SctAxleCount,
    string MovementType,
    int? OperatorCostCategoryId,
    string DriverPayType,
    decimal DriverPayRateAmount,
    string DriverPayCurrency,
    decimal FuelYieldParam,
    decimal CityFuelYieldParam,
    decimal HighwayFuelYieldParam,
    decimal FuelCostPerLiter,
    decimal ExchangeRate,
    decimal OriginLatitude,
    decimal OriginLongitude,
    decimal DestinationLatitude,
    decimal DestinationLongitude,
    string? SatProductServiceCode,
    bool ContainsHazardousMaterial,
    bool IsReeferRequired,
    bool IsReturnLeg,
    bool IsCriticalRoute,
    bool IsTollFreeLeg,
    bool IsAuthorized,
    bool GeneratedFromCompleteScreen,
    int? SourceClonedLegId,
    string? Notes,
    string Status,
    int TollBoothCount,
    IReadOnlyList<RouteLegOperatorPayRateLegacyDto> OperatorPayRates,
    IReadOnlyList<RouteLegTollBoothLegacyDto> TollBooths,
    RouteLegTollAxleSummaryDto TollSummary);

public record SaveRouteLegCompleteLegacyRequest(
    int Id = 0,
    int CompanyId = 0,
    string? LegCode = null,
    string? LegName = null,
    int OriginLocationId = 0,
    string OriginLocationName = "",
    int DestinationLocationId = 0,
    string DestinationLocationName = "",
    decimal DistanceKm = 0m,
    decimal TransitTimeHours = 0m,
    int StandardTimeMinutes = 0,
    int FullTimeMinutes = 0,
    decimal SingleFuelEfficiencyKmpl = 0m,
    decimal FullFuelEfficiencyKmpl = 0m,
    string? GroupName = null,
    string RouteStrategyType = "practical",
    string? VehicleAssetType = null,
    string? SctConfigurationCode = null,
    string MovementType = "CARGADO",
    int? OperatorCostCategoryId = null,
    string DriverPayType = "POR_KILOMETRO",
    decimal DriverPayRateAmount = 0m,
    string DriverPayCurrency = "MXN",
    decimal FuelYieldParam = 0m,
    decimal CityFuelYieldParam = 0m,
    decimal HighwayFuelYieldParam = 0m,
    decimal FuelCostPerLiter = 0m,
    decimal ExchangeRate = 1m,
    decimal OriginLatitude = 0m,
    decimal OriginLongitude = 0m,
    decimal DestinationLatitude = 0m,
    decimal DestinationLongitude = 0m,
    string? SatProductServiceCode = null,
    bool ContainsHazardousMaterial = false,
    bool IsReeferRequired = false,
    bool IsReturnLeg = false,
    bool IsCriticalRoute = false,
    bool IsTollFreeLeg = false,
    bool IsAuthorized = true,
    bool EnforceCompleteValidations = false,
    string? EncodedPolyline = null,
    string? WaypointsJson = null,
    string? Notes = null,
    string User = "SYSTEM");

public record CalculateOperatorLegSalaryRequest(
    string DriverPayType,
    decimal DriverPayRateAmount,
    string DriverPayCurrency,
    decimal ExchangeRate,
    decimal DistanceKm,
    decimal DistanceMiles);

public record OperatorLegSalaryResultDto(
    decimal SueldoOperadorMxn,
    decimal SueldoOperadorUsd);

public record RouteLegOperatorPayRateLegacyDto(
    int Id,
    int CompanyId,
    int RouteLegId,
    int? SubWorkerTypeId,
    string SubWorkerTypeName,
    string OperatorLicenseType,
    string UnitSubType,
    string MovementType,
    string LegMovementType,
    int? MovementClassificationId,
    int? CustomerId,
    decimal PaymentAmount,
    decimal PaymentPercentage,
    decimal FreightRate,
    string Status);

public record SaveRouteLegOperatorPayRateRequest(
    int Id = 0,
    int CompanyId = 0,
    int RouteLegId = 0,
    int? SubWorkerTypeId = null,
    string SubWorkerTypeName = "",
    string OperatorLicenseType = "",
    string UnitSubType = "",
    string MovementType = "CARGADO",
    string LegMovementType = "NORMAL",
    int? MovementClassificationId = null,
    int? CustomerId = null,
    decimal PaymentAmount = 0m,
    decimal PaymentPercentage = 0m,
    decimal FreightRate = 0m,
    string User = "SYSTEM");

public record RouteLegTollBoothLegacyDto(
    int Id,
    int CompanyId,
    int RouteLegId,
    int? TollBoothCatalogId,
    string BoothName,
    string? HighwayName,
    string? StateName,
    string CountryCode,
    int AxleCount,
    decimal TagOrAgreedCost,
    decimal CashCost,
    decimal EffectiveCost,
    bool UsesCashFallback,
    bool IsAgreed,
    int SequenceOrder,
    string RoutingProvider,
    string Status);

public record SaveRouteLegTollBoothRequest(
    int CompanyId,
    int RouteLegId,
    int? TollBoothCatalogId,
    string BoothName,
    string? HighwayName = null,
    string? StateName = null,
    string CountryCode = "MEX",
    int AxleCount = 5,
    decimal TagOrAgreedCost = 0m,
    decimal CashCost = 0m,
    bool IsAgreed = false,
    string RoutingProvider = "tollguru",
    string User = "SYSTEM");

public record SyncRouteLegTollBoothsBatchRequest(
    int CompanyId,
    int RouteLegId,
    int AxleCount,
    IReadOnlyList<SaveRouteLegTollBoothRequest> Tolls,
    string User = "SYSTEM");

public record RouteLegTollAxleSummaryDto(
    int TotalBooths,
    decimal TotalEffectiveCost,
    decimal Suma2Ejes,
    decimal Suma3Ejes,
    decimal Suma4Ejes,
    decimal Suma5Ejes,
    decimal Suma6Ejes,
    decimal Suma7Ejes,
    decimal Suma8Ejes,
    decimal Suma9Ejes);
