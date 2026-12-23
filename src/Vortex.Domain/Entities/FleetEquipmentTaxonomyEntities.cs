using Vortex.Domain.Common;

namespace Vortex.Domain.Entities;

public class EquipmentManufacturer : Entity<int>, IAuditableEntity, ISoftDeletable
{
    public int CompanyId { get; set; }
    public string Code { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
    public string CountryOfOrigin { get; set; } = "MEX";
    public string Category { get; set; } = "OEM_TRUCKS"; 
    public string TaxId { get; set; } = string.Empty;
    public string? ContactEmail { get; set; }
    public string? SupportPhone { get; set; }
    public string? WebsiteUrl { get; set; }
    public bool IsActive { get; set; } = true;
    public bool RequiresCertifiedTechnicians { get; set; }
    public bool HasDirectWarrantyChannel { get; set; } = true;
    public string? Notes { get; set; }

    public DateTime CreatedAtUtc { get; set; }
    public string CreatedBy { get; set; } = string.Empty;
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}

public class EquipmentBrand : Entity<int>, IAuditableEntity, ISoftDeletable
{
    public int CompanyId { get; set; }
    public int ManufacturerId { get; set; }
    public string Code { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
    public string Segment { get; set; } = "CLASS_8_HEAVY"; 
    public string? Description { get; set; }
    public bool IsOemApproved { get; set; } = true;
    public bool IsActive { get; set; } = true;

    public DateTime CreatedAtUtc { get; set; }
    public string CreatedBy { get; set; } = string.Empty;
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}

public class VehicleModel : Entity<int>, IAuditableEntity, ISoftDeletable
{
    public int CompanyId { get; set; }
    public int BrandId { get; set; }
    public string ModelCode { get; set; } = string.Empty;
    public string CommercialName { get; set; } = string.Empty;
    public string VehicleCategory { get; set; } = "TRACTOCAMION"; 
    public string DefaultEngine { get; set; } = string.Empty;
    public string AxleConfiguration { get; set; } = "6X4"; 
    public decimal GrossVehicleWeightRatingKg { get; set; }
    public string FuelType { get; set; } = "DIESEL"; 
    public int ExpectedLifespanKm { get; set; } = 1500000;
    public int DefaultPreventiveMaintenanceKm { get; set; } = 40000;
    public bool IsActive { get; set; } = true;

    public DateTime CreatedAtUtc { get; set; }
    public string CreatedBy { get; set; } = string.Empty;
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}

public class ProductFamily : Entity<int>, IAuditableEntity, ISoftDeletable
{
    public int CompanyId { get; set; }
    public string Code { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
    public string ClassificationGroup { get; set; } = "MOTOR"; 
    public string SatExpenseClassification { get; set; } = "501";
    public string AccountingAccountCode { get; set; } = "5.1.03.01";
    public string DefaultCostCenter { get; set; } = "CC-TALLER-MEC";
    public bool RequiresBatchOrSerialNumber { get; set; }
    public bool IsActive { get; set; } = true;

    public DateTime CreatedAtUtc { get; set; }
    public string CreatedBy { get; set; } = string.Empty;
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}

public class EquipmentSeries : Entity<int>, IAuditableEntity, ISoftDeletable
{
    public int CompanyId { get; set; }
    public int VehicleModelId { get; set; }
    public string SeriesCode { get; set; } = string.Empty;
    public int ProductionYear { get; set; }
    public string ChassisPrefix { get; set; } = string.Empty;
    public string PowertrainConfiguration { get; set; } = string.Empty;
    public decimal ListPriceMxn { get; set; }
    public int BaseWarrantyMonths { get; set; } = 36;
    public int BaseWarrantyKm { get; set; } = 400000;
    public string EmissionStandard { get; set; } = "EURO_VI"; 
    public string Status { get; set; } = "ACTIVA"; 
    public bool IsActive { get; set; } = true;

    public DateTime CreatedAtUtc { get; set; }
    public string CreatedBy { get; set; } = string.Empty;
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}

public class EquipmentSerialNumber : Entity<int>, IAuditableEntity, ISoftDeletable
{
    public int CompanyId { get; set; }
    public int SeriesId { get; set; }
    public int? ProductFamilyId { get; set; }
    public string SerialNumber { get; set; } = string.Empty;
    public string ComponentType { get; set; } = "CHASIS"; 
    public string Status { get; set; } = "DISPONIBLE_STOCK"; 
    public string? CurrentVehicleUnitNumber { get; set; }
    public string? CurrentVehicleVin { get; set; }
    public DateTime ManufactureDateUtc { get; set; }
    public DateTime? InstallationDateUtc { get; set; }
    public bool IsActive { get; set; } = true;

    public DateTime CreatedAtUtc { get; set; }
    public string CreatedBy { get; set; } = string.Empty;
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}

public class CargoTypeCategory : Entity<int>, IAuditableEntity, ISoftDeletable
{
    public int CompanyId { get; set; }
    public string Code { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
    public string SatClaveProdServDefault { get; set; } = "78101802";
    public bool RequiresHazmatEndorsement { get; set; }
    public bool RequiresTemperatureControl { get; set; }
    public decimal? TargetTemperatureMinCelsius { get; set; }
    public decimal? TargetTemperatureMaxCelsius { get; set; }
    public bool RequiresSanitaryWashingCertificate { get; set; }
    public decimal InsuranceRiskFactor { get; set; } = 1.0m;
    public bool IsActive { get; set; } = true;

    public DateTime CreatedAtUtc { get; set; }
    public string CreatedBy { get; set; } = string.Empty;
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}

public class VehicleConfigurationType : Entity<int>, IAuditableEntity, ISoftDeletable
{
    public int CompanyId { get; set; }
    public string Code { get; set; } = string.Empty; 
    public string Description { get; set; } = string.Empty;
    public string SctNom012Classification { get; set; } = string.Empty;
    public decimal MaxGrossWeightTon { get; set; }
    public int TotalAxles { get; set; }
    public int TotalTires { get; set; }
    public bool AllowsDoubleArticulatedFull { get; set; }
    public bool RequiresSctSpecialPermit { get; set; }
    public bool IsActive { get; set; } = true;

    public DateTime CreatedAtUtc { get; set; }
    public string CreatedBy { get; set; } = string.Empty;
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}

public class ModelYearFuelTarget : Entity<int>, IAuditableEntity, ISoftDeletable
{
    public int CompanyId { get; set; }
    public int VehicleModelId { get; set; }
    public int ModelYear { get; set; }
    public string EngineFamily { get; set; } = string.Empty;
    public decimal LoadedKmLiterTarget { get; set; }
    public decimal EmptyKmLiterTarget { get; set; }
    public decimal CombinedBaselineKmLiter { get; set; }
    public decimal FuelBonusThresholdKmLiter { get; set; }
    public decimal TariffPerKmChargeMxn { get; set; }
    public decimal MaxToleratedDeviationPercent { get; set; } = 5.0m;
    public bool IsActive { get; set; } = true;

    public DateTime CreatedAtUtc { get; set; }
    public string CreatedBy { get; set; } = string.Empty;
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}


public class FuelPerformanceCategory : Entity<int>, IAuditableEntity, ISoftDeletable
{
    public int CompanyId { get; set; }
    public string Name { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public bool IsActive { get; set; } = true;

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "SYSTEM";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}
