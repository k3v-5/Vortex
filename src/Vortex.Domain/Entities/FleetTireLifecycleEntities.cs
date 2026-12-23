using System;

namespace Vortex.Domain.Entities;

public enum FleetTireStatus
{
    NUEVA = 1,
    RENOVADA = 2,
    EN_UNIDAD = 3,
    EN_ALMACEN = 4,
    EN_RENOVADO = 5,
    EN_REPARACION = 6,
    DESECHO = 7
}

public enum TireWearSemaphoreStatus
{
    VERDE_OPTIMO = 1,      
    AMARILLO_PREVENCION = 2, 
    ROJO_CAMBIO_URGENTE = 3  
}

public enum TireRetreadRepairType
{
    RENOVADO_COMPLETO_BANDA,
    SECCION_REPARACION,
    PARCHE_VULCANIZADO,
    INSPECCION_RECHAZADO
}

public class FleetTireMaster
{
    public int Id { get; set; }
    public int CompanyId { get; set; }
    public string TireCode { get; set; } = string.Empty; 
    public string SerialNumber { get; set; } = string.Empty;
    public string DotCode { get; set; } = string.Empty; 
    public string Brand { get; set; } = string.Empty; 
    public string Model { get; set; } = string.Empty; 
    public string Size { get; set; } = "295/75R22.5";
    public string TireType { get; set; } = "RADIAL_TUBELESS";
    public string RecommendedAxleType { get; set; } = "TRACCION"; 
    public decimal InitialTreadDepthMm { get; set; } = 22.0m;
    public decimal CurrentTreadDepthMm { get; set; } = 22.0m;
    public decimal TargetPressurePsi { get; set; } = 110.0m;
    public decimal CurrentPressurePsi { get; set; } = 110.0m;
    public decimal PurchaseCost { get; set; }
    public decimal AccumulatedKm { get; set; }
    public int RetreadLifeCount { get; set; } = 0; 
    public FleetTireStatus Status { get; set; } = FleetTireStatus.EN_ALMACEN;
    public int? CurrentUnitId { get; set; }
    public string CurrentUnitEconomicNumber { get; set; } = string.Empty;
    public string CurrentWheelPosition { get; set; } = string.Empty; 
    public string WarehouseLocation { get; set; } = "ALMACEN_CENTRAL_LLANTAS";
    public string? Notes { get; set; }

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = string.Empty;
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}

public class FleetTireAssignment
{
    public int Id { get; set; }
    public int CompanyId { get; set; }
    public int TireId { get; set; }
    public string TireCode { get; set; } = string.Empty;
    public int UnitId { get; set; }
    public string UnitEconomicNumber { get; set; } = string.Empty;
    public string UnitType { get; set; } = "TRACTOCAMION"; 
    public string WheelPosition { get; set; } = string.Empty; 
    public DateTime MountDateUtc { get; set; } = DateTime.UtcNow;
    public decimal MountOdometerKm { get; set; }
    public decimal MountTreadDepthMm { get; set; }
    public DateTime? DismountDateUtc { get; set; }
    public decimal? DismountOdometerKm { get; set; }
    public decimal? DismountTreadDepthMm { get; set; }
    public string? DismountReason { get; set; } 
    public bool IsActive { get; set; } = true;
    public string MountedByWorkerName { get; set; } = string.Empty;

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = string.Empty;
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}

public class FleetTireInspectionLog
{
    public int Id { get; set; }
    public int CompanyId { get; set; }
    public string InspectionFolio { get; set; } = string.Empty; 
    public DateTime InspectionDateUtc { get; set; } = DateTime.UtcNow;
    public int TireId { get; set; }
    public string TireCode { get; set; } = string.Empty;
    public int? UnitId { get; set; }
    public string UnitEconomicNumber { get; set; } = string.Empty;
    public string WheelPosition { get; set; } = string.Empty;
    public decimal UnitOdometerKm { get; set; }
    public decimal OuterTreadDepthMm { get; set; }
    public decimal CenterTreadDepthMm { get; set; }
    public decimal InnerTreadDepthMm { get; set; }
    public decimal AverageTreadDepthMm { get; set; }
    public TireWearSemaphoreStatus SemaphoreStatus { get; set; } = TireWearSemaphoreStatus.VERDE_OPTIMO;
    public decimal MeasuredPressurePsi { get; set; }
    public bool HasIrregularWear { get; set; }
    public bool HasSidewallCutOrBulge { get; set; }
    public string? DamageDescription { get; set; }
    public string InspectorWorkerName { get; set; } = string.Empty;
    public string ActionTaken { get; set; } = "CONSERVAR_EN_RODADO"; 

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = string.Empty;
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}

public class FleetTireRetreadOrder
{
    public int Id { get; set; }
    public int CompanyId { get; set; }
    public string RetreadFolio { get; set; } = string.Empty; 
    public int TireId { get; set; }
    public string TireCode { get; set; } = string.Empty;
    public string SerialNumber { get; set; } = string.Empty;
    public string DotCode { get; set; } = string.Empty;
    public int VendorProviderId { get; set; }
    public string VendorProviderName { get; set; } = string.Empty; 
    public string CasingTrackingToken { get; set; } = string.Empty;
    public TireRetreadRepairType RepairType { get; set; } = TireRetreadRepairType.RENOVADO_COMPLETO_BANDA;
    public string TreadPatternModel { get; set; } = "BDR-AS"; 
    public decimal NewTreadDepthMm { get; set; } = 18.0m;
    public DateTime SentDateUtc { get; set; } = DateTime.UtcNow;
    public DateTime? ReceivedDateUtc { get; set; }
    public decimal RetreadCostMxn { get; set; }
    public int WarrantyMonths { get; set; } = 12;
    public bool PassedCasingInspection { get; set; } = true;
    public string Status { get; set; } = "EN_PROCESO"; 
    public string? Remarks { get; set; }

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = string.Empty;
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}

public class FleetTireScrapRecord
{
    public int Id { get; set; }
    public int CompanyId { get; set; }
    public string ScrapFolio { get; set; } = string.Empty; 
    public int TireId { get; set; }
    public string TireCode { get; set; } = string.Empty;
    public string SerialNumber { get; set; } = string.Empty;
    public DateTime ScrapDateUtc { get; set; } = DateTime.UtcNow;
    public string TechnicalScrapReason { get; set; } = string.Empty; 
    public decimal FinalTreadDepthMm { get; set; }
    public decimal LifetimeAccumulatedKm { get; set; }
    public int TotalLifecyclesCompleted { get; set; }
    public string CertifiedInspectorName { get; set; } = string.Empty;
    public string DisposalMethod { get; set; } = "RECICLAJE_ECOLOGICO_AUTORIZADO";
    public decimal ScrapSalvageValueMxn { get; set; }
    public string? Notes { get; set; }

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = string.Empty;
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}
