using System;

namespace Vortex.Domain.Entities;

public class CountryRecord
{
    public int Id { get; set; }
    public int CompanyId { get; set; }
    public string Code { get; set; } = string.Empty; 
    public string Iso2Code { get; set; } = string.Empty; 
    public string Name { get; set; } = string.Empty;
    public string Continent { get; set; } = "AMERICA";
    public string PhonePrefix { get; set; } = "+52";
    public string CurrencyCode { get; set; } = "MXN";
    public bool IsActive { get; set; } = true;

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "SYSTEM";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}

public class StateProvinceRecord
{
    public int Id { get; set; }
    public int CompanyId { get; set; }
    public int CountryId { get; set; }
    public string CountryCode { get; set; } = "MEX";
    public string SatStateCode { get; set; } = string.Empty; 
    public string Name { get; set; } = string.Empty;
    public string? NissanCode { get; set; }
    public string CapitalCity { get; set; } = string.Empty;
    public bool IsActive { get; set; } = true;

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "SYSTEM";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}

public class MunicipalityRecord
{
    public int Id { get; set; }
    public int CompanyId { get; set; }
    public int StateProvinceId { get; set; }
    public string StateProvinceCode { get; set; } = string.Empty;
    public string SatMunicipalityCode { get; set; } = string.Empty; 
    public string? InegiCode { get; set; }
    public string Name { get; set; } = string.Empty;
    public bool IsActive { get; set; } = true;

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "SYSTEM";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}

public class PostalCodeSettlementRecord
{
    public int Id { get; set; }
    public int CompanyId { get; set; }
    public int MunicipalityId { get; set; }
    public string StateProvinceCode { get; set; } = string.Empty;
    public string PostalCode { get; set; } = string.Empty; 
    public string SettlementName { get; set; } = string.Empty; 
    public string SettlementType { get; set; } = "COLONIA"; 
    public string ZoneType { get; set; } = "URBANO"; 
    public string SatColoniaCode { get; set; } = string.Empty; 
    public bool IsActive { get; set; } = true;

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "SYSTEM";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}

public class GeographicCoordinatesRecord
{
    public int Id { get; set; }
    public int CompanyId { get; set; }
    public string EntityType { get; set; } = "CUSTOMER_DESTINATION"; 
    public string EntityReference { get; set; } = string.Empty;
    public decimal Latitude { get; set; }
    public decimal Longitude { get; set; }
    public decimal? AltitudeMeters { get; set; }
    public string GeocodingSource { get; set; } = "GPS_DEVICE"; 
    public string? ReverseGeocodeAddress { get; set; }
    public int AccuracyRadiusMeters { get; set; } = 50;
    public bool IsVerified { get; set; } = true;
    public DateTime? VerifiedAtUtc { get; set; }
    public string? VerifiedBy { get; set; }
    public bool IsActive { get; set; } = true;

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "SYSTEM";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}

public class LogisticsCorridorRecord
{
    public int Id { get; set; }
    public int CompanyId { get; set; }
    public string Code { get; set; } = string.Empty; 
    public string Name { get; set; } = string.Empty;
    public string OriginHub { get; set; } = string.Empty;
    public string DestinationHub { get; set; } = string.Empty;
    public string HighwayClassification { get; set; } = "ET4"; 
    public decimal DistanceKm { get; set; }
    public decimal EstimatedTollCostMxn { get; set; }
    public int MaxSpeedKmh { get; set; } = 95;
    public bool IsHazmatPermitted { get; set; } = true;
    public bool AllowsDoubleArticulatedFull { get; set; } = true;
    public bool RequiresExecutiveSwitchApproval { get; set; } = false;
    public bool IsActive { get; set; } = true;

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "SYSTEM";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}

public class SoilTerrainTypeRecord
{
    public int Id { get; set; }
    public int CompanyId { get; set; }
    public string Code { get; set; } = string.Empty; 
    public string Description { get; set; } = string.Empty;
    public string TerrainCategory { get; set; } = "PAVED_HIGHWAY"; 
    public decimal RollingResistanceFactor { get; set; } = 1.0m; 
    public decimal TireWearImpactFactor { get; set; } = 1.0m; 
    public bool RequiresAllTerrainTractor { get; set; } = false;
    public bool IsActive { get; set; } = true;

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "SYSTEM";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}

public class GeographicAddressRecord
{
    public int Id { get; set; }
    public int CompanyId { get; set; }
    public string TargetEntity { get; set; } = "CUSTOMER"; 
    public int TargetEntityId { get; set; }
    public string Street { get; set; } = string.Empty;
    public string ExteriorNumber { get; set; } = string.Empty;
    public string? InteriorNumber { get; set; }
    public string PostalCode { get; set; } = string.Empty;
    public string SettlementName { get; set; } = string.Empty;
    public string MunicipalityName { get; set; } = string.Empty;
    public string StateProvinceName { get; set; } = string.Empty;
    public string CountryCode { get; set; } = "MEX";
    public decimal Latitude { get; set; }
    public decimal Longitude { get; set; }
    public string AddressType { get; set; } = "FISCAL"; 
    public string? DeliveryAccessNotes { get; set; }
    public bool IsActive { get; set; } = true;

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "SYSTEM";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}
