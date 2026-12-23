using System;
using System.Collections.Generic;

namespace Vortex.Application.Dtos;

public record ReeferUnitAssetDto(
    int Id,
    int CompanyId,
    string EquipmentCode,
    string SerialNumber,
    string Brand,
    string Model,
    int ModelYear,
    string RefrigerantType,
    int SupportedZonesCount,
    decimal EngineHoursAccumulated,
    decimal ElectricStandbyHoursAccumulated,
    string AssignedTrailerEconomicNumber,
    decimal AuxiliaryTankCapacityLiters,
    string TelematicsModemImei,
    string OperationalStatus,
    DateTime? LastServiceDateUtc,
    decimal? NextServiceDueHours,
    string Notes
);

public record CreateReeferUnitAssetDto(
    string EquipmentCode,
    string SerialNumber,
    string Brand,
    string Model,
    int ModelYear,
    string RefrigerantType,
    int SupportedZonesCount,
    decimal EngineHoursAccumulated,
    string AssignedTrailerEconomicNumber,
    decimal AuxiliaryTankCapacityLiters,
    string TelematicsModemImei,
    string Notes
);

public record ColdChainTripOrderDto(
    int Id,
    int CompanyId,
    int AssignmentOrderId,
    string AssignmentOrderFolio,
    int ReeferUnitAssetId,
    string ReeferEquipmentCode,
    string UnitEconomicNumber,
    string TrailerEconomicNumber,
    string OperatorName,
    string CargoType,
    string TemperatureZone,
    decimal TargetSetPointCelsius,
    decimal MinAllowedTemperatureCelsius,
    decimal MaxAllowedTemperatureCelsius,
    decimal TemperatureToleranceMarginCelsius,
    string RequiredReeferMode,
    decimal? CargoLoadingTemperatureCelsius,
    bool IsPreCoolingCertified,
    DateTime? PreCoolingCertifiedAtUtc,
    string? PreCoolingCertifiedBy,
    decimal CurrentReturnAirTempCelsius,
    decimal CurrentSupplyAirTempCelsius,
    decimal? CurrentZone2TempCelsius,
    decimal CurrentAmbientTempCelsius,
    decimal CurrentFuelLevelPercent,
    string CurrentReeferOperatingMode,
    bool HasActiveThermalExcursion,
    int ThermalExcursionTotalMinutes,
    string ColdChainStatus,
    string? QualityObservationNotes,
    DateTime CreatedAtUtc
);

public record CreateColdChainTripOrderDto(
    int AssignmentOrderId,
    string AssignmentOrderFolio,
    int ReeferUnitAssetId,
    string UnitEconomicNumber,
    string TrailerEconomicNumber,
    string OperatorName,
    string CargoType,
    string TemperatureZone,
    decimal TargetSetPointCelsius,
    decimal MinAllowedTemperatureCelsius,
    decimal MaxAllowedTemperatureCelsius,
    string RequiredReeferMode,
    decimal? CargoLoadingTemperatureCelsius,
    string? QualityObservationNotes
);

public record ReeferTemperatureTelemetryDto(
    int Id,
    int CompanyId,
    int ColdChainTripOrderId,
    int ReeferUnitAssetId,
    string ReeferEquipmentCode,
    DateTime TelemetryTimestampUtc,
    decimal Latitude,
    decimal Longitude,
    decimal SetPointCelsius,
    decimal ReturnAirTempCelsius,
    decimal DischargeAirTempCelsius,
    decimal? Zone2TempCelsius,
    decimal? Zone3TempCelsius,
    decimal AmbientTempCelsius,
    string OperatingMode,
    string EngineSpeedMode,
    decimal FuelLevelPercent,
    decimal BatteryVoltage,
    decimal TotalEngineHours,
    bool IsDoorOpen,
    bool IsAlarmActive,
    string? ActiveAlarmCodes,
    bool IsDeviationDetected
);

public record IngestReeferTelemetryDto(
    int ColdChainTripOrderId,
    int ReeferUnitAssetId,
    DateTime TelemetryTimestampUtc,
    decimal Latitude,
    decimal Longitude,
    decimal SetPointCelsius,
    decimal ReturnAirTempCelsius,
    decimal DischargeAirTempCelsius,
    decimal? Zone2TempCelsius,
    decimal AmbientTempCelsius,
    string OperatingMode,
    string EngineSpeedMode,
    decimal FuelLevelPercent,
    decimal BatteryVoltage,
    decimal TotalEngineHours,
    bool IsDoorOpen,
    bool IsAlarmActive,
    string? ActiveAlarmCodes
);

public record ReeferFuelVoucherAndEfficiencyDto(
    int Id,
    int CompanyId,
    int ColdChainTripOrderId,
    string VoucherFolio,
    string ReeferEquipmentCode,
    string TrailerEconomicNumber,
    string OperatorName,
    decimal InitialEngineHours,
    decimal FinalEngineHours,
    decimal TotalOperatingHours,
    decimal LoadedLiters,
    decimal StandardExpectedRateLitersPerHour,
    decimal ExpectedConsumptionLiters,
    decimal ActualRateLitersPerHour,
    decimal DifferenceLiters,
    decimal FuelUnitPrice,
    decimal TotalCostAmount,
    decimal ExcessiveConsumptionPenaltyAmount,
    string EfficiencyStatus,
    string SettlementResolutionNotes,
    string ValidatedBy,
    DateTime? ValidatedAtUtc
);

public record RegisterReeferFuelVoucherDto(
    int ColdChainTripOrderId,
    string ReeferEquipmentCode,
    string TrailerEconomicNumber,
    string OperatorName,
    decimal InitialEngineHours,
    decimal FinalEngineHours,
    decimal LoadedLiters,
    decimal FuelUnitPrice,
    string ValidatedBy,
    string SettlementResolutionNotes
);

public record PreCoolingInspectionCertificateDto(
    int Id,
    int CompanyId,
    string CertificateFolio,
    string TrailerEconomicNumber,
    string ReeferEquipmentCode,
    string InspectionYardLocation,
    DateTime InspectionDateUtc,
    decimal AmbientTemperatureCelsius,
    decimal InitialBoxTemperatureCelsius,
    decimal TargetPreCoolTemperatureCelsius,
    decimal FinalPreCoolTemperatureCelsius,
    int PreCoolingDurationMinutes,
    bool AreDoorSealsIntact,
    bool AreAirChutesInstalledAndFunctional,
    bool IsDrainCleanAndUnobstructed,
    bool IsFloorGroovedForAirflow,
    bool IsInspectionApproved,
    string InspectorFullName,
    string Observations
);

public record CreatePreCoolingInspectionCertificateDto(
    string TrailerEconomicNumber,
    string ReeferEquipmentCode,
    string InspectionYardLocation,
    decimal AmbientTemperatureCelsius,
    decimal InitialBoxTemperatureCelsius,
    decimal TargetPreCoolTemperatureCelsius,
    decimal FinalPreCoolTemperatureCelsius,
    int PreCoolingDurationMinutes,
    bool AreDoorSealsIntact,
    bool AreAirChutesInstalledAndFunctional,
    bool IsDrainCleanAndUnobstructed,
    bool IsFloorGroovedForAirflow,
    bool IsInspectionApproved,
    string InspectorFullName,
    string Observations
);

public record ReeferColdChainDashboardSummaryDto(
    int ActiveReeferTripsCount,
    int MonitoredReefersCount,
    int ActiveThermalExcursionsCount,
    decimal AverageFleetTemperatureCelsius,
    decimal TotalReeferFuelLoadedMonthLiters,
    decimal TotalFuelEfficiencyLossPenaltyAmount,
    int CertifiedPreCoolingsTodayCount
);
