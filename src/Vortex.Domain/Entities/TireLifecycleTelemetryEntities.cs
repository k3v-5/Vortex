using System;
using Vortex.Domain.Common;

namespace Vortex.Domain.Entities;

public class TireAxleSchemePosition : Entity<int>, IAuditableEntity, ISoftDeletable
{
    public new int Id
    {
        get => base.Id;
        set => base.Id = value;
    }

    public int CompanyId { get; set; }
    public string VehicleConfiguration { get; set; } = "TRACTO_6X4"; 
    public int AxleNumber { get; set; } = 1; 
    public string PositionCode { get; set; } = string.Empty; 
    public string PositionName { get; set; } = string.Empty; 
    public string AxleFunction { get; set; } = "DIRECCION"; 
    public string Side { get; set; } = "IZQUIERDA"; 
    public string DualPlacement { get; set; } = "SENCILLA"; 
    public int SequenceOrder { get; set; } = 1;
    public bool IsActive { get; set; } = true;

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "SYSTEM";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; } = false;
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}

public class TireModelDesign : Entity<int>, IAuditableEntity, ISoftDeletable
{
    public new int Id
    {
        get => base.Id;
        set => base.Id = value;
    }

    public int CompanyId { get; set; }
    public string BrandName { get; set; } = string.Empty; 
    public string ModelCode { get; set; } = string.Empty; 
    public string ModelName { get; set; } = string.Empty;
    public string SizeSpecification { get; set; } = "295/75R22.5"; 
    public string TireTypeCategory { get; set; } = "TRACCION"; 
    public string OperatingApplication { get; set; } = "LARGA_DISTANCIA"; 
    public decimal OriginalTreadDepthMm { get; set; } = 22.0m;
    public decimal RecommendedInflationPsi { get; set; } = 105.0m;
    public int LoadIndex { get; set; } = 144;
    public string SpeedRating { get; set; } = "L"; 
    public int ProjectedUsefulLifeKm { get; set; } = 180000;
    public bool IsActive { get; set; } = true;

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "SYSTEM";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; } = false;
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}

public class TireTechnicalSpecification : Entity<int>, IAuditableEntity, ISoftDeletable
{
    public new int Id
    {
        get => base.Id;
        set => base.Id = value;
    }

    public int CompanyId { get; set; }
    public string TireCode { get; set; } = string.Empty; 
    public string SerialNumber { get; set; } = string.Empty;
    public string DotCode { get; set; } = string.Empty; 
    public int ModelDesignId { get; set; }
    public string Brand { get; set; } = string.Empty;
    public string Model { get; set; } = string.Empty;
    public string Size { get; set; } = string.Empty;
    public string RimType { get; set; } = "ALUMINIO_22.5"; 

    public decimal PurchaseCost { get; set; }
    public DateTime AcquisitionDateUtc { get; set; } = DateTime.UtcNow;
    public string ConditionStatus { get; set; } = "NUEVA"; 
    public decimal InitialTreadDepthMm { get; set; }
    public decimal CurrentTreadDepthMm { get; set; }
    public int TotalAccumulatedKm { get; set; } = 0;
    public decimal CostPerKm { get; set; } = 0.0m; 

    public bool IsCurrentlyMounted { get; set; } = false;
    public string? CurrentUnitPlate { get; set; }
    public string? CurrentPositionCode { get; set; }
    public int? CurrentMountingOdometer { get; set; }

    public bool IsCtpatInspected { get; set; } = false;
    public DateTime? LastCtpatInspectionDateUtc { get; set; }
    public string? SelloDigitalSha256 { get; set; }

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "SYSTEM";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; } = false;
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}

public class TireDamageTechnicalDiagnosis : Entity<int>, IAuditableEntity, ISoftDeletable
{
    public new int Id
    {
        get => base.Id;
        set => base.Id = value;
    }

    public int CompanyId { get; set; }
    public string DiagnosisFolio { get; set; } = string.Empty; 
    public int TireTechnicalSpecificationId { get; set; }
    public string TireCode { get; set; } = string.Empty;
    public string UnitPlate { get; set; } = string.Empty;
    public string PositionCode { get; set; } = string.Empty;

    public string AffectedZone { get; set; } = "BANDA_RODAMIENTO"; 
    public string DamageType { get; set; } = "CORTE_PENETRACION"; 
    public string RootCause { get; set; } = "OBJETO_CARRETERA"; 

    public decimal TreadDepthAtDiagnosisMm { get; set; }
    public int OdometerAtDiagnosis { get; set; }
    public string TechnicalVerdict { get; set; } = "DESECHO_TOTAL"; 
    public decimal ResidualCasqueValue { get; set; } = 0.0m;
    public string TechnicianUsername { get; set; } = string.Empty;
    public string? DestructionCertificateFolio { get; set; }
    public string? SelloDigitalSha256 { get; set; }

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "SYSTEM";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; } = false;
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}

public class TireRoadsideEmergencyService : Entity<int>, IAuditableEntity, ISoftDeletable
{
    public new int Id
    {
        get => base.Id;
        set => base.Id = value;
    }

    public int CompanyId { get; set; }
    public string ServiceFolio { get; set; } = string.Empty; 
    public string TireCode { get; set; } = string.Empty;
    public string UnitPlate { get; set; } = string.Empty;
    public string PositionCode { get; set; } = string.Empty;
    public string RouteLocation { get; set; } = string.Empty; 

    public string RepairType { get; set; } = "PARCHE_RADIAL"; 
    public string ServiceProviderName { get; set; } = string.Empty; 
    public string? ProviderInvoiceOrTicket { get; set; }
    public decimal ServiceCost { get; set; }
    public int OdometerAtService { get; set; }
    public decimal PressureBeforePsi { get; set; }
    public decimal PressureAfterPsi { get; set; }
    public DateTime ServiceDateUtc { get; set; } = DateTime.UtcNow;
    public string DriverLicenseNumber { get; set; } = string.Empty;
    public string AuthorizedByUsername { get; set; } = string.Empty;
    public string? SelloDigitalSha256 { get; set; }

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "SYSTEM";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; } = false;
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}

public class TireRetreadBatchItem : Entity<int>, IAuditableEntity, ISoftDeletable
{
    public new int Id
    {
        get => base.Id;
        set => base.Id = value;
    }

    public int CompanyId { get; set; }
    public string BatchFolio { get; set; } = string.Empty; 
    public string TireCode { get; set; } = string.Empty;
    public string DotCode { get; set; } = string.Empty;
    public string OriginalBrand { get; set; } = string.Empty;
    public string SizeSpecification { get; set; } = string.Empty;
    public int RetreadCycleNumber { get; set; } = 1; 

    public string RetreadPlantName { get; set; } = string.Empty; 
    public string AppliedTreadPattern { get; set; } = string.Empty; 
    public decimal AppliedTreadDepthMm { get; set; } = 18.0m;
    public decimal RetreadUnitCost { get; set; }

    public string CasingAcceptanceVerdict { get; set; } = "ACEPTADO_SHEAROGRAPHY"; 
    public string? RejectionReason { get; set; }
    public string Status { get; set; } = "EN_PLANTA"; 
    public DateTime SentDateUtc { get; set; } = DateTime.UtcNow;
    public DateTime? ReceivedDateUtc { get; set; }
    public string? PlantWarrantyCertificate { get; set; }
    public string? SelloDigitalSha256 { get; set; }

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "SYSTEM";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; } = false;
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}
