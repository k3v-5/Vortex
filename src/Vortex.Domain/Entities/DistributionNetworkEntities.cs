using System;
using System.Collections.Generic;

namespace Vortex.Domain.Entities;

public enum DistributionFacilityType
{
    DISTRIBUIDOR = 0,
    CEDIS = 1,
    CONCESIONARIO = 2,
    BODEGA = 3,
    PUERTO = 4,
    PATIO_CROSSDOCK = 5
}

public class DistributionCenter
{
    public int Id { get; set; }
    public int CompanyId { get; set; }
    public string Code { get; set; } = string.Empty;
    public string CommercialName { get; set; } = string.Empty;
    public string LegalName { get; set; } = string.Empty;
    public string TaxId { get; set; } = string.Empty; 
    public string ForeignTaxId { get; set; } = string.Empty; 
    public string FiscalResidence { get; set; } = "MEX";
    public DistributionFacilityType FacilityType { get; set; } = DistributionFacilityType.DISTRIBUIDOR;
    public string BrandManufacturer { get; set; } = string.Empty; 
    public string Zone { get; set; } = string.Empty;
    public bool IsActive { get; set; } = true;
    public bool IsBorderCrossing { get; set; } = false;
    public bool IsSeaport { get; set; } = false;
    public bool IsWarehouse { get; set; } = false;
    public bool RequiresSatCartaPorteValidation { get; set; } = true;

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "system";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}

public class DistributionFacilityAddress
{
    public int Id { get; set; }
    public int CompanyId { get; set; }
    public int DistributionCenterId { get; set; }
    public string StreetAndNumber { get; set; } = string.Empty;
    public string ExteriorNumber { get; set; } = string.Empty;
    public string InteriorNumber { get; set; } = string.Empty;
    public string Neighborhood { get; set; } = string.Empty; 
    public string ZipCode { get; set; } = string.Empty;
    public string City { get; set; } = string.Empty;
    public string State { get; set; } = string.Empty;
    public string Country { get; set; } = "México";
    public string Municipality { get; set; } = string.Empty;
    public decimal Latitude { get; set; } = 0.0m;
    public decimal Longitude { get; set; } = 0.0m;
    public decimal GeofenceRadiusMeters { get; set; } = 250.0m;
    public bool ValidateDeliveryCoordinates { get; set; } = true;
    public double CoordinateToleranceMeters { get; set; } = 500.0;

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "system";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}

public class DistributionOperatingSchedule
{
    public int Id { get; set; }
    public int CompanyId { get; set; }
    public int DistributionCenterId { get; set; }
    public string ReceptionHours { get; set; } = "08:00 - 18:00";
    public string ContactPerson { get; set; } = string.Empty;
    public string PhoneNumber { get; set; } = string.Empty;
    public string ManagerEmail { get; set; } = string.Empty;
    public string SecondaryEmail { get; set; } = string.Empty;
    public bool NotificationAlertsEnabled { get; set; } = true;
    public bool AutomaticDocDeliveryEnabled { get; set; } = true;
    public string Remarks { get; set; } = string.Empty;

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "system";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}

public class DistributionClientAssignment
{
    public int Id { get; set; }
    public int CompanyId { get; set; }
    public int DistributionCenterId { get; set; }
    public int ClientId { get; set; }
    public string ClientCode { get; set; } = string.Empty;
    public string ClientName { get; set; } = string.Empty;
    public string AgreementCode { get; set; } = string.Empty;
    public string GroupingCode { get; set; } = string.Empty; 
    public bool IsActive { get; set; } = true;

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "system";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}

public class DistributionSlaAgreement
{
    public int Id { get; set; }
    public int CompanyId { get; set; }
    public int DistributionCenterId { get; set; }
    public string AgreementFolio { get; set; } = string.Empty;
    public string ServiceLevelName { get; set; } = "ESTÁNDAR OPERATIVO";
    public int MaxUnloadingWindowMinutes { get; set; } = 120;
    public int MaxDamageClaimHours { get; set; } = 24;
    public bool StrictCoordinateValidation { get; set; } = false;
    public bool RequiresSatCartaPorteValidation { get; set; } = true;
    public bool IsActive { get; set; } = true;

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "system";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}

public class DistributionPortalUser
{
    public int Id { get; set; }
    public int CompanyId { get; set; }
    public int DistributionCenterId { get; set; }
    public string Username { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string FullName { get; set; } = string.Empty;
    public string Role { get; set; } = "RECEPTOR_CONCESIONARIO";
    public bool IsPortalAccessEnabled { get; set; } = true;
    public DateTime? LastAccessUtc { get; set; }
    public bool IsActive { get; set; } = true;

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "system";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}

public class DistributionLookupItem
{
    public int Id { get; set; }
    public int CompanyId { get; set; }
    public int? DistributionCenterId { get; set; }
    public string Code { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public string Category { get; set; } = string.Empty;
    public string AdditionalData { get; set; } = string.Empty;
    public bool IsActive { get; set; } = true;

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "system";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}
