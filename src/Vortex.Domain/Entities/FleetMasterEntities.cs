using Vortex.Domain.Common;

namespace Vortex.Domain.Entities;

public class Company : Entity<int>, IAuditableEntity, ITenantScoped, ISoftDeletable
{
    public string BusinessName { get; set; } = string.Empty; 
    public string TradeName { get; set; } = string.Empty;    
    public string Rfc { get; set; } = string.Empty;
    public string CompanyCode { get; set; } = string.Empty;  
    public bool IsActive { get; set; } = true;
    public bool IsDemo { get; set; } = false;
    public string EnvironmentType { get; set; } = "Production";
    public int CompanyId => Id;
    public string Status => IsActive ? "ACTIVO" : "INACTIVO";

    public CompanyTaxProfile? TaxProfile { get; set; }
    public CompanyDigitalCertificate? DigitalCertificate { get; set; }
    public CompanyBillingConfig? BillingConfig { get; set; }

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "SYSTEM";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }

    public Company() { }

    public Company(int id, string businessName, string tradeName, string rfc, string companyCode = "")
    {
        Id = id;
        BusinessName = businessName;
        TradeName = tradeName;
        Rfc = rfc;
        CompanyCode = string.IsNullOrWhiteSpace(companyCode) ? $"EMP-{id:D2}" : companyCode;
        CreatedAtUtc = DateTime.UtcNow;
    }
}

public class CompanyTaxProfile
{
    public int Id { get; set; }
    public int CompanyId { get; set; }
    public string TaxRegime { get; set; } = "601"; 
    public string FiscalStreet { get; set; } = string.Empty;
    public string ExteriorNumber { get; set; } = string.Empty;
    public string? InteriorNumber { get; set; }
    public string Colony { get; set; } = string.Empty;
    public string Municipality { get; set; } = string.Empty;
    public string State { get; set; } = string.Empty;
    public string PostalCode { get; set; } = "64000";
    public string Country { get; set; } = "MEX";
    public string? ImssEmployerRegistration { get; set; }
    public string? CanacarRegistrationNumber { get; set; }
    public string? SctGeneralPermitNumber { get; set; }
}

public class CompanyDigitalCertificate
{
    public int Id { get; set; }
    public int CompanyId { get; set; }
    public string CertificateNumber { get; set; } = string.Empty;
    public DateTime? CertificateExpirationDateUtc { get; set; }
    public bool HasCsdInstalled { get; set; } = false;
    public string? CsdPasswordEncrypted { get; set; }

    public int DaysUntilCertificateExpiry =>
        CertificateExpirationDateUtc.HasValue
            ? (int)(CertificateExpirationDateUtc.Value.Date - DateTime.UtcNow.Date).TotalDays
            : 0;

    public bool IsCertificateValid =>
        HasCsdInstalled && CertificateExpirationDateUtc.HasValue && CertificateExpirationDateUtc.Value > DateTime.UtcNow;
}

public class CompanyBillingConfig
{
    public int Id { get; set; }
    public int CompanyId { get; set; }
    public string InvoiceSeries { get; set; } = "A";
    public string CartaPorteSeries { get; set; } = "CP";
    public int NextInvoiceFolio { get; set; } = 1;
    public int NextCartaPorteFolio { get; set; } = 1;
    public string DefaultCurrency { get; set; } = "MXN";
    public string CfdiVersion { get; set; } = "4.0";
    public string CartaPorteVersion { get; set; } = "3.1";
    public string PrimaryContactEmail { get; set; } = string.Empty;
    public string PrimaryContactPhone { get; set; } = string.Empty;
    public string TollSystemProvider { get; set; } = "IAVE"; 
}

public class Unit : Entity<int>, IAuditableEntity, ITenantScoped, ISoftDeletable
{
    public string EconomicNumber { get; set; } = string.Empty; 
    public string Vin { get; set; } = string.Empty;
    public string Plate { get; set; } = string.Empty;
    public string PlateNumber => Plate;
    public string Brand { get; set; } = string.Empty;
    public int ModelYear { get; set; }
    public string UnitType { get; set; } = "TRACTOCAMION"; 
    public string Status { get; set; } = "DISPONIBLE";     
    public int CompanyId { get; set; }

    public UnitSpecification? Specification { get; set; }
    public UnitInsurance? Insurance { get; set; }
    public UnitSctInspection? SctInspection { get; set; }
    public UnitTelemetry? Telemetry { get; set; }

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "SYSTEM";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }

    public Unit() { }

    public Unit(int id, string economicNumber, string vin, string plate, string brand, int modelYear, string unitType, int companyId)
    {
        Id = id;
        EconomicNumber = economicNumber;
        Vin = vin;
        Plate = plate;
        Brand = brand;
        ModelYear = modelYear;
        UnitType = unitType;
        CompanyId = companyId;
        CreatedAtUtc = DateTime.UtcNow;
    }
}

public class UnitSpecification
{
    public int Id { get; set; }
    public int UnitId { get; set; }
    public string EngineBrand { get; set; } = "CUMMINS";
    public string EngineModel { get; set; } = "ISX15";
    public string EngineSerialNumber { get; set; } = string.Empty;
    public string TransmissionType { get; set; } = "EATON FULLER 18 VEL";
    public string DifferentialRatio { get; set; } = "3.73";
    public string SuspensionType { get; set; } = "NEUMATICA";
    public decimal FuelTankCapacityLiters { get; set; } = 1000m;
    public decimal GrossVehicleWeightKg { get; set; } = 48500m;
    public string TireSize { get; set; } = "295/75R22.5";
    public string SctVehicleConfiguration { get; set; } = "T3S2"; 
}

public class UnitInsurance
{
    public int Id { get; set; }
    public int UnitId { get; set; }

    public string CivilInsuranceCompany { get; set; } = "QUALITAS";
    public string CivilPolicyNumber { get; set; } = string.Empty;
    public DateTime? CivilPolicyExpiryDate { get; set; }

    public string CargoInsuranceCompany { get; set; } = "GNP";
    public string CargoPolicyNumber { get; set; } = string.Empty;
    public DateTime? CargoPolicyExpiryDate { get; set; }

    public string EnvironmentalInsuranceCompany { get; set; } = "CHUBB";
    public string EnvironmentalPolicyNumber { get; set; } = string.Empty;
    public DateTime? EnvironmentalPolicyExpiryDate { get; set; }

    public decimal AnnualInsurancePremium { get; set; } = 45000m;

    public bool IsCivilValid(DateTime checkDate) =>
        CivilPolicyExpiryDate.HasValue && CivilPolicyExpiryDate.Value.Date >= checkDate.Date;

    public bool IsCargoValid(DateTime checkDate) =>
        CargoPolicyExpiryDate.HasValue && CargoPolicyExpiryDate.Value.Date >= checkDate.Date;

    public bool IsEnvironmentalValid(DateTime checkDate) =>
        EnvironmentalPolicyExpiryDate.HasValue && EnvironmentalPolicyExpiryDate.Value.Date >= checkDate.Date;
}

public class UnitSctInspection
{
    public int Id { get; set; }
    public int UnitId { get; set; }
    public string SctPermitType { get; set; } = "TPAF01"; 
    public string SctPermitNumber { get; set; } = string.Empty;
    public DateTime? MechanicalInspectionDate { get; set; }
    public DateTime? MechanicalInspectionExpiryDate { get; set; }
    public DateTime? EnvironmentalInspectionDate { get; set; }
    public DateTime? EnvironmentalInspectionExpiryDate { get; set; }
    public DateTime? CirculationCardExpiryDate { get; set; }

    public bool IsMechanicalValid(DateTime checkDate) =>
        MechanicalInspectionExpiryDate.HasValue && MechanicalInspectionExpiryDate.Value.Date >= checkDate.Date;

    public bool IsEnvironmentalValid(DateTime checkDate) =>
        EnvironmentalInspectionExpiryDate.HasValue && EnvironmentalInspectionExpiryDate.Value.Date >= checkDate.Date;
}

public class UnitTelemetry
{
    public int Id { get; set; }
    public int UnitId { get; set; }
    public string GpsProvider { get; set; } = "OMNITRACS"; 
    public string GpsDeviceId { get; set; } = string.Empty;
    public decimal CurrentOdometerKm { get; set; }
    public decimal MaintenanceOdometerKm { get; set; }
    public decimal LastLatitude { get; set; }
    public decimal LastLongitude { get; set; }
    public DateTime? LastPingAtUtc { get; set; }
    public decimal FuelEfficiencyKmPerLiter { get; set; } = 2.4m;
}
