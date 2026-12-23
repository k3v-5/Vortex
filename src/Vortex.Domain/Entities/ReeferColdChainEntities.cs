using System;
using Vortex.Domain.Common;

namespace Vortex.Domain.Entities;

public class ReeferUnitAsset : Entity<int>, IAuditableEntity, ISoftDeletable
{
    public new int Id
    {
        get => base.Id;
        set => base.Id = value;
    }

    public int CompanyId { get; set; }
    public string EquipmentCode { get; set; } = string.Empty; 
    public string SerialNumber { get; set; } = string.Empty; 
    public string Brand { get; set; } = "THERMO_KING"; 
    public string Model { get; set; } = string.Empty; 
    public int ModelYear { get; set; }
    public string RefrigerantType { get; set; } = "R-404A"; 
    public int SupportedZonesCount { get; set; } = 1; 
    public decimal EngineHoursAccumulated { get; set; } 
    public decimal ElectricStandbyHoursAccumulated { get; set; } 
    public string AssignedTrailerEconomicNumber { get; set; } = string.Empty; 
    public decimal AuxiliaryTankCapacityLiters { get; set; } = 200.0m; 
    public string TelematicsModemImei { get; set; } = string.Empty; 
    public string OperationalStatus { get; set; } = "DISPONIBLE"; 
    public DateTime? LastServiceDateUtc { get; set; }
    public decimal? NextServiceDueHours { get; set; }
    public string Notes { get; set; } = string.Empty;

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "SYSTEM";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }

    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}

public class ColdChainTripOrder : Entity<int>, IAuditableEntity, ISoftDeletable
{
    public new int Id
    {
        get => base.Id;
        set => base.Id = value;
    }

    public int CompanyId { get; set; }
    public int AssignmentOrderId { get; set; }
    public string AssignmentOrderFolio { get; set; } = string.Empty;
    public int ReeferUnitAssetId { get; set; }
    public string ReeferEquipmentCode { get; set; } = string.Empty;
    public string UnitEconomicNumber { get; set; } = string.Empty;
    public string TrailerEconomicNumber { get; set; } = string.Empty;
    public string OperatorName { get; set; } = string.Empty;
    public string CargoType { get; set; } = "CARNE_CONGELADA"; 
    public string TemperatureZone { get; set; } = "CONGELADO"; 

    public decimal TargetSetPointCelsius { get; set; } = -18.0m;
    public decimal MinAllowedTemperatureCelsius { get; set; } = -22.0m;
    public decimal MaxAllowedTemperatureCelsius { get; set; } = -15.0m;
    public decimal TemperatureToleranceMarginCelsius { get; set; } = 2.0m;
    public string RequiredReeferMode { get; set; } = "CONTINUO"; 

    public decimal? CargoLoadingTemperatureCelsius { get; set; } 
    public bool IsPreCoolingCertified { get; set; }
    public DateTime? PreCoolingCertifiedAtUtc { get; set; }
    public string? PreCoolingCertifiedBy { get; set; }

    public decimal CurrentReturnAirTempCelsius { get; set; } 
    public decimal CurrentSupplyAirTempCelsius { get; set; } 
    public decimal? CurrentZone2TempCelsius { get; set; } 
    public decimal CurrentAmbientTempCelsius { get; set; } 
    public decimal CurrentFuelLevelPercent { get; set; } 
    public string CurrentReeferOperatingMode { get; set; } = "COOL"; 

    public bool HasActiveThermalExcursion { get; set; }
    public DateTime? ThermalExcursionStartedAtUtc { get; set; }
    public int ThermalExcursionTotalMinutes { get; set; }
    public string ColdChainStatus { get; set; } = "OPTIMA"; 
    public string QualityObservationNotes { get; set; } = string.Empty;

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "SYSTEM";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }

    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}

public class ReeferTemperatureTelemetry : Entity<int>, IAuditableEntity, ISoftDeletable
{
    public new int Id
    {
        get => base.Id;
        set => base.Id = value;
    }

    public int CompanyId { get; set; }
    public int ColdChainTripOrderId { get; set; }
    public int ReeferUnitAssetId { get; set; }
    public string ReeferEquipmentCode { get; set; } = string.Empty;
    public DateTime TelemetryTimestampUtc { get; set; }
    public decimal Latitude { get; set; }
    public decimal Longitude { get; set; }
    public decimal SetPointCelsius { get; set; }
    public decimal ReturnAirTempCelsius { get; set; } 
    public decimal DischargeAirTempCelsius { get; set; } 
    public decimal? Zone2TempCelsius { get; set; } 
    public decimal? Zone3TempCelsius { get; set; } 
    public decimal AmbientTempCelsius { get; set; } 
    public string OperatingMode { get; set; } = "COOL"; 
    public string EngineSpeedMode { get; set; } = "HIGH_SPEED"; 
    public decimal FuelLevelPercent { get; set; } 
    public decimal BatteryVoltage { get; set; } = 12.6m;
    public decimal TotalEngineHours { get; set; }
    public bool IsDoorOpen { get; set; } 
    public bool IsAlarmActive { get; set; }
    public string? ActiveAlarmCodes { get; set; } 
    public bool IsDeviationDetected { get; set; } 

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "SYSTEM";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }

    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}

public class ReeferFuelVoucherAndEfficiency : Entity<int>, IAuditableEntity, ISoftDeletable
{
    public new int Id
    {
        get => base.Id;
        set => base.Id = value;
    }

    public int CompanyId { get; set; }
    public int ColdChainTripOrderId { get; set; }
    public string VoucherFolio { get; set; } = string.Empty; 
    public string ReeferEquipmentCode { get; set; } = string.Empty;
    public string TrailerEconomicNumber { get; set; } = string.Empty;
    public string OperatorName { get; set; } = string.Empty;
    public decimal InitialEngineHours { get; set; }
    public decimal FinalEngineHours { get; set; }
    public decimal TotalOperatingHours { get; set; } 
    public decimal LoadedLiters { get; set; } 
    public decimal StandardExpectedRateLitersPerHour { get; set; } = 2.5m; 
    public decimal ExpectedConsumptionLiters { get; set; } 
    public decimal ActualRateLitersPerHour { get; set; } 
    public decimal DifferenceLiters { get; set; } 
    public decimal FuelUnitPrice { get; set; } = 24.50m;
    public decimal TotalCostAmount { get; set; }
    public decimal ExcessiveConsumptionPenaltyAmount { get; set; } 
    public string EfficiencyStatus { get; set; } = "CONSUMO_NORMAL"; 
    public string SettlementResolutionNotes { get; set; } = string.Empty;
    public string ValidatedBy { get; set; } = string.Empty;
    public DateTime? ValidatedAtUtc { get; set; }

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "SYSTEM";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }

    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}

public class PreCoolingInspectionCertificate : Entity<int>, IAuditableEntity, ISoftDeletable
{
    public new int Id
    {
        get => base.Id;
        set => base.Id = value;
    }

    public int CompanyId { get; set; }
    public string CertificateFolio { get; set; } = string.Empty; 
    public string TrailerEconomicNumber { get; set; } = string.Empty;
    public string ReeferEquipmentCode { get; set; } = string.Empty;
    public string InspectionYardLocation { get; set; } = "PATIO_CENTRAL_MTY";
    public DateTime InspectionDateUtc { get; set; }
    public decimal AmbientTemperatureCelsius { get; set; }
    public decimal InitialBoxTemperatureCelsius { get; set; }
    public decimal TargetPreCoolTemperatureCelsius { get; set; }
    public decimal FinalPreCoolTemperatureCelsius { get; set; }
    public int PreCoolingDurationMinutes { get; set; }
    public bool AreDoorSealsIntact { get; set; } 
    public bool AreAirChutesInstalledAndFunctional { get; set; } 
    public bool IsDrainCleanAndUnobstructed { get; set; } 
    public bool IsFloorGroovedForAirflow { get; set; } 
    public bool IsInspectionApproved { get; set; } 
    public string InspectorFullName { get; set; } = string.Empty;
    public string Observations { get; set; } = string.Empty;

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "SYSTEM";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }

    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}
