using System;
using Vortex.Domain.Common;

namespace Vortex.Domain.Entities;

public class YardTireInventory : Entity<int>, IAuditableEntity, ISoftDeletable
{
    public int CompanyId { get; set; }
    public string TireCode { get; set; } = string.Empty; 
    public string DotSerialNumber { get; set; } = string.Empty; 
    public string Brand { get; set; } = string.Empty; 
    public string Model { get; set; } = string.Empty; 
    public string SizeSpecification { get; set; } = "295/75R22.5"; 
    public string TireCondition { get; set; } = "NUEVA"; 
    public string YardLocationCode { get; set; } = "PATIO_CENTRAL_MTY"; 
    public string CurrentRackPosition { get; set; } = "RACK-A-01"; 
    public decimal TreadDepthMm { get; set; } = 22.0m; 
    public decimal PressurePsi { get; set; } = 105.0m; 
    public decimal PurchaseCost { get; set; }
    public decimal AccumulatedCost { get; set; } 
    public string Status { get; set; } = "EN_PATIO_STOCK"; 
    public string? CurrentUnitEconomicNumber { get; set; }
    public string? CurrentAxlePositionCode { get; set; } 
    public int RetreadCycleCount { get; set; } = 0; 
    public int AccumulatedKm { get; set; } = 0;
    public string? AttachedTpmsSensorCode { get; set; } 
    public string? Notes { get; set; }

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "SYSTEM";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}

public class YardTireMounting : Entity<int>, IAuditableEntity, ISoftDeletable
{
    public int CompanyId { get; set; }
    public string MountingFolio { get; set; } = string.Empty; 
    public int TireInventoryId { get; set; }
    public string TireCode { get; set; } = string.Empty;
    public int UnitId { get; set; }
    public string UnitEconomicNumber { get; set; } = string.Empty; 
    public int AxleNumber { get; set; } = 1; 
    public string PositionCode { get; set; } = string.Empty; 
    public string AxleType { get; set; } = "TRACCION"; 

    public DateTime MountingDateUtc { get; set; } = DateTime.UtcNow;
    public int MountingOdometerKm { get; set; }
    public decimal MountingTreadDepthMm { get; set; }
    public string TechnicianName { get; set; } = string.Empty;
    public decimal CalibratedTorqueFootPounds { get; set; } = 475.0m; 
    public string? TorqueWrenchSerial { get; set; } 

    public DateTime? DismountDateUtc { get; set; }
    public int? DismountOdometerKm { get; set; }
    public decimal? DismountTreadDepthMm { get; set; }
    public string? DismountReason { get; set; } 
    public string? DismountTechnicianName { get; set; }
    public bool IsActive { get; set; } = true;
    public string? Notes { get; set; }

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "SYSTEM";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}

public class YardTireMillimeterInspection : Entity<int>, IAuditableEntity, ISoftDeletable
{
    public int CompanyId { get; set; }
    public string InspectionFolio { get; set; } = string.Empty; 
    public int TireInventoryId { get; set; }
    public string TireCode { get; set; } = string.Empty;
    public string UnitEconomicNumber { get; set; } = string.Empty;
    public string PositionCode { get; set; } = string.Empty;
    public string AxleType { get; set; } = "TRACCION";

    public DateTime InspectionDateUtc { get; set; } = DateTime.UtcNow;
    public string InspectorTechnicianName { get; set; } = string.Empty;
    public string InspectionYardCode { get; set; } = "PATIO_CENTRAL_MTY";
    public int OdometerKm { get; set; }

    public decimal OuterShoulderDepthMm { get; set; }
    public decimal CenterTreadDepthMm { get; set; }
    public decimal InnerShoulderDepthMm { get; set; }
    public decimal AverageTreadDepthMm { get; set; }

    public decimal TpmsMeasuredPressurePsi { get; set; }
    public decimal NominalPressurePsi { get; set; } = 105.0m;
    public decimal TemperatureCelsius { get; set; } = 28.0m;

    public string WearStatusLamp { get; set; } = "VERDE"; 
    public string IrregularWearType { get; set; } = "NINGUNO"; 
    public bool RequiresImmediateDismount { get; set; } = false;
    public string? ActionTaken { get; set; } 
    public string? Notes { get; set; }

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "SYSTEM";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}

public class YardTireRotation : Entity<int>, IAuditableEntity, ISoftDeletable
{
    public int CompanyId { get; set; }
    public string RotationFolio { get; set; } = string.Empty; 
    public string UnitEconomicNumber { get; set; } = string.Empty;
    public DateTime RotationDateUtc { get; set; } = DateTime.UtcNow;
    public int OdometerKm { get; set; }
    public string RotationTechnicianName { get; set; } = string.Empty;
    public string YardLocationCode { get; set; } = "PATIO_CENTRAL_MTY";
    public string RotationPattern { get; set; } = "CRUZADA_X"; 
    public bool RequiresWheelBalancing { get; set; } = true;
    public bool WheelBalancingCompleted { get; set; } = true;
    public decimal AppliedTorqueFootPounds { get; set; } = 475.0m;
    public string? TorqueWrenchSerial { get; set; }
    public int TotalTiresRotated { get; set; } = 4;
    public string Status { get; set; } = "COMPLETADA"; 
    public string? Notes { get; set; }

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "SYSTEM";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}

public class YardTireRotationDetail : Entity<int>, IAuditableEntity, ISoftDeletable
{
    public int CompanyId { get; set; }
    public int RotationId { get; set; }
    public string TireCode { get; set; } = string.Empty;
    public string FromPositionCode { get; set; } = string.Empty;
    public string ToPositionCode { get; set; } = string.Empty;
    public decimal TreadDepthBeforeMm { get; set; }
    public decimal PressureBeforePsi { get; set; }

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "SYSTEM";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}

public class YardTireRetreadOrder : Entity<int>, IAuditableEntity, ISoftDeletable
{
    public int CompanyId { get; set; }
    public string OrderFolio { get; set; } = string.Empty; 
    public int TireInventoryId { get; set; }
    public string TireCode { get; set; } = string.Empty;
    public string DotSerialNumber { get; set; } = string.Empty;
    public string RetreadPlantName { get; set; } = "Bandag Planta Norte"; 
    public DateTime ShipmentDateUtc { get; set; } = DateTime.UtcNow;
    public string ShipmentGuideNumber { get; set; } = string.Empty;
    public bool PreRetreadCasingInspectionApproved { get; set; } = true;
    public string ApprovedRetreadTreadPattern { get; set; } = "Bandag BDR-AS";
    public string RetreadCycleIndex { get; set; } = "R1"; 

    public DateTime? ReceptionDateUtc { get; set; }
    public string? ReceptionQualityInspector { get; set; }
    public decimal? PostRetreadTreadDepthMm { get; set; } = 20.0m;
    public decimal RetreadCost { get; set; } = 3200.0m;
    public int WarrantyPeriodMonths { get; set; } = 12;
    public string Status { get; set; } = "EN_PLANTA_RENOVADO"; 
    public string? RejectionReason { get; set; }
    public string? Notes { get; set; }

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "SYSTEM";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}

public class YardTireScrapDisposal : Entity<int>, IAuditableEntity, ISoftDeletable
{
    public int CompanyId { get; set; }
    public string ScrapFolio { get; set; } = string.Empty; 
    public int TireInventoryId { get; set; }
    public string TireCode { get; set; } = string.Empty;
    public string DotSerialNumber { get; set; } = string.Empty;
    public DateTime DisposalDateUtc { get; set; } = DateTime.UtcNow;
    public string CertifiedTechnicianName { get; set; } = string.Empty;
    public string AuthorizingManagerName { get; set; } = string.Empty;
    public string DamageClassification { get; set; } = "ROTURA_CEJA_TALON"; 
    public int FinalOdometerKm { get; set; }
    public int AccumulatedTotalKm { get; set; }
    public decimal FinalTreadDepthMm { get; set; } = 2.5m;
    public string EcologicalDisposalCertificateNumber { get; set; } = string.Empty; 
    public string ScrapRecyclingFacilityName { get; set; } = "Recicladora Ecológica de Neumáticos del Norte S.A.";
    public decimal SalvageRecoveryAmount { get; set; } = 350.0m; 
    public string? RootCauseDiagnosis { get; set; }
    public string? Notes { get; set; }

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "SYSTEM";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}
