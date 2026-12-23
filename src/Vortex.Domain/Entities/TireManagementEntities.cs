using System;
using Vortex.Domain.Common;

namespace Vortex.Domain.Entities;

public class VehicleTireAsset : Entity<int>, IAuditableEntity, ISoftDeletable
{
    public new int Id
    {
        get => base.Id;
        set => base.Id = value;
    }

    public int CompanyId { get; set; }
    public string TireCode { get; set; } = string.Empty; 
    public string DotSerialNumber { get; set; } = string.Empty; 
    public string Brand { get; set; } = string.Empty; 
    public string Model { get; set; } = string.Empty; 
    public string SizeSpecification { get; set; } = "295/75R22.5"; 
    public string RecommendedAxleType { get; set; } = "TRACCION"; 

    public decimal PurchaseCost { get; set; }
    public DateTime PurchaseDateUtc { get; set; } = DateTime.UtcNow;
    public string? PurchaseInvoiceFolio { get; set; }
    public string? SupplierName { get; set; }

    public decimal OriginalTreadDepthMm { get; set; } = 22.0m; 
    public decimal CurrentTreadDepthMm { get; set; } = 22.0m; 
    public int RetreadCycleCount { get; set; } = 0; 
    public int AccumulatedKm { get; set; } = 0; 
    public decimal CostPerKm { get; set; } = 0.0m; 

    public string Status { get; set; } = "STOCK_ALMACEN"; 
    public int? CurrentUnitId { get; set; }
    public string? CurrentUnitEconomicNumber { get; set; }
    public string? CurrentPositionCode { get; set; } 
    public int? CurrentAxleNumber { get; set; } 
    public DateTime? MountDateUtc { get; set; }
    public int? MountOdometerKm { get; set; }

    public string? AttachedTpmsSensorMac { get; set; } 
    public decimal? LastKnownPressurePsi { get; set; }
    public decimal? LastKnownTemperatureCelsius { get; set; }
    public DateTime? LastTelemetryTimestampUtc { get; set; }

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "SYSTEM";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; } = false;
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}

public class TirePositionAssignment : Entity<int>, IAuditableEntity, ISoftDeletable
{
    public new int Id
    {
        get => base.Id;
        set => base.Id = value;
    }

    public int CompanyId { get; set; }
    public int TireAssetId { get; set; }
    public string TireCode { get; set; } = string.Empty;
    public int UnitId { get; set; }
    public string UnitEconomicNumber { get; set; } = string.Empty;

    public int AxleNumber { get; set; } 
    public string PositionCode { get; set; } = string.Empty; 
    public string AxleType { get; set; } = "TRACCION"; 

    public DateTime MountDateUtc { get; set; } = DateTime.UtcNow;
    public int MountOdometerKm { get; set; }
    public decimal MountTreadDepthMm { get; set; }
    public string MountedByTechnician { get; set; } = string.Empty;

    public DateTime? DismountDateUtc { get; set; }
    public int? DismountOdometerKm { get; set; }
    public decimal? DismountTreadDepthMm { get; set; }
    public string? DismountReason { get; set; } 
    public string? DismountedByTechnician { get; set; }
    public bool IsActive { get; set; } = true;

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "SYSTEM";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; } = false;
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}

public class TireInspectionLog : Entity<int>, IAuditableEntity, ISoftDeletable
{
    public new int Id
    {
        get => base.Id;
        set => base.Id = value;
    }

    public int CompanyId { get; set; }
    public int TireAssetId { get; set; }
    public string TireCode { get; set; } = string.Empty;
    public int? UnitId { get; set; }
    public string? UnitEconomicNumber { get; set; }
    public string? PositionCode { get; set; }

    public DateTime InspectionDateUtc { get; set; } = DateTime.UtcNow;
    public int OdometerAtInspectionKm { get; set; }
    public string InspectorName { get; set; } = string.Empty;
    public string InspectionYardLocation { get; set; } = string.Empty; 

    public decimal OuterTreadDepthMm { get; set; }
    public decimal CenterTreadDepthMm { get; set; }
    public decimal InnerTreadDepthMm { get; set; }
    public decimal AverageTreadDepthMm { get; set; } 

    public decimal MeasuredPressurePsi { get; set; }
    public decimal RecommendedPressurePsi { get; set; } = 105.0m;

    public string WearPattern { get; set; } = "UNIFORME"; 
    public string? DetectedDamageType { get; set; } 
    public string ActionRecommended { get; set; } = "CONTINUAR_OPERACION"; 
    public string WearSeverityLamp { get; set; } = "VERDE"; 

    public string? Notes { get; set; }

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "SYSTEM";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; } = false;
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}

public class TireRetreadOrder : Entity<int>, IAuditableEntity, ISoftDeletable
{
    public new int Id
    {
        get => base.Id;
        set => base.Id = value;
    }

    public int CompanyId { get; set; }
    public string RetreadFolio { get; set; } = string.Empty; 
    public int TireAssetId { get; set; }
    public string TireCode { get; set; } = string.Empty;
    public string DotSerialNumber { get; set; } = string.Empty;
    public int PreRetreadCycleCount { get; set; } 

    public int RetreadSupplierId { get; set; }
    public string RetreadSupplierName { get; set; } = string.Empty; 
    public string TreadPatternName { get; set; } = "BDR-AS (Tracción Toda Estación)";
    public decimal TargetTreadDepthMm { get; set; } = 18.0m;

    public DateTime ShippedDateUtc { get; set; } = DateTime.UtcNow;
    public DateTime? ReceivedDateUtc { get; set; }
    public decimal RetreadCost { get; set; } = 3200.00m;
    public string? SupplierCertificateFolio { get; set; }
    public string? WarrantyNotes { get; set; }

    public string Status { get; set; } = "EN_PROCESO_PLANTA"; 
    public string? RejectionReason { get; set; } 
    public decimal? ScrappedCasqueCreditAmount { get; set; } 

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "SYSTEM";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; } = false;
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}

public class TireTpmsSensorTelemetry : Entity<int>, IAuditableEntity, ISoftDeletable
{
    public new int Id
    {
        get => base.Id;
        set => base.Id = value;
    }

    public int CompanyId { get; set; }
    public string SensorMacAddress { get; set; } = string.Empty; 
    public int UnitId { get; set; }
    public string UnitEconomicNumber { get; set; } = string.Empty;
    public int? TireAssetId { get; set; }
    public string? TireCode { get; set; }
    public string PositionCode { get; set; } = string.Empty; 

    public decimal CurrentPressurePsi { get; set; }
    public decimal CurrentTemperatureCelsius { get; set; }
    public int BatteryPercentage { get; set; } = 100;
    public bool IsRapidLeakDetected { get; set; } = false;
    public DateTime TelemetryTimestampUtc { get; set; } = DateTime.UtcNow;

    public string AlertStatus { get; set; } = "NORMAL"; 
    public bool RequiresDispatchLockout { get; set; } = false; 

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "SYSTEM";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; } = false;
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}
