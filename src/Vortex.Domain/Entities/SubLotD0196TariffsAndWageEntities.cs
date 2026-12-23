using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Vortex.Domain.Common;

namespace Vortex.Domain.Entities;

[Table("ClientRouteTariffMasters", Schema = "Fleet")]
public class ClientRouteTariffMaster : Entity<int>, IAuditableEntity, ITenantScoped, ISoftDeletable
{
    public int CompanyId { get; set; }
    public int CustomerId { get; set; }
    [MaxLength(200)]
    public string CustomerName { get; set; } = string.Empty;
    public int ManufacturerId { get; set; }
    [MaxLength(150)]
    public string ManufacturerName { get; set; } = string.Empty;

    public int OriginLocalityId { get; set; }
    public int DestinationLocalityId { get; set; }
    public int OriginStateId { get; set; }
    public int DestinationStateId { get; set; }
    public int? AlternateLocalityId { get; set; }
    [MaxLength(150)]
    public string AlternateLocalityName { get; set; } = string.Empty;

    public decimal Kilometers { get; set; }
    [MaxLength(100)]
    public string Corridor { get; set; } = string.Empty;
    [MaxLength(100)]
    public string Zone { get; set; } = string.Empty;
    [MaxLength(10)]
    public string Currency { get; set; } = "MXN";
    public DateTime EffectiveFrom { get; set; } = DateTime.UtcNow.Date;
    public int? OperatorMatrixId { get; set; }
    [MaxLength(25)]
    public string LegacyStatus { get; set; } = "ACTIVO";
    [MaxLength(500)]
    public string Notes { get; set; } = string.Empty;

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    [MaxLength(100)]
    public string CreatedBy { get; set; } = "SYSTEM";
    public DateTime? UpdatedAtUtc { get; set; }
    [MaxLength(100)]
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    [MaxLength(100)]
    public string? DeletedBy { get; set; }
}

[Table("ClientRouteTariffRateDetails", Schema = "Fleet")]
public class ClientRouteTariffRateDetail : Entity<int>, IAuditableEntity, ITenantScoped, ISoftDeletable
{
    public int CompanyId { get; set; }
    public int ClientRouteTariffMasterId { get; set; }
    public ClientRouteTariffMaster? TariffMaster { get; set; }

    public DateTime EffectiveDate { get; set; } = DateTime.UtcNow.Date;
    [MaxLength(40)]
    public string BillingTypePrimary { get; set; } = "POR_VIAJE";
    public decimal RatePerVehicle { get; set; }
    public decimal RatePerTrip { get; set; }
    public decimal RatePerKm { get; set; }
    public decimal OtherCharge { get; set; }

    [MaxLength(40)]
    public string BillingTypeSecondary { get; set; } = "POR_VIAJE";
    public decimal RatePerVehicleSec { get; set; }
    public decimal RatePerTripSec { get; set; }
    public decimal RatePerKmSec { get; set; }
    public decimal OtherChargeSec { get; set; }

    public decimal AutoHaulerCapacity { get; set; }
    public decimal FlagfallAmount { get; set; }
    public decimal BranchLineAmount { get; set; }
    public decimal TollTariffAmount { get; set; }
    public bool IsActive { get; set; } = true;

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    [MaxLength(100)]
    public string CreatedBy { get; set; } = "SYSTEM";
    public DateTime? UpdatedAtUtc { get; set; }
    [MaxLength(100)]
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    [MaxLength(100)]
    public string? DeletedBy { get; set; }
}

[Table("ClientRouteTariffBrandLinks", Schema = "Fleet")]
public class ClientRouteTariffBrandLink : Entity<int>, IAuditableEntity, ITenantScoped, ISoftDeletable
{
    public int CompanyId { get; set; }
    public int ClientRouteTariffMasterId { get; set; }
    public ClientRouteTariffMaster? TariffMaster { get; set; }

    public int BrandId { get; set; }
    [MaxLength(120)]
    public string BrandName { get; set; } = string.Empty;
    public bool IsActive { get; set; } = true;

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    [MaxLength(100)]
    public string CreatedBy { get; set; } = "SYSTEM";
    public DateTime? UpdatedAtUtc { get; set; }
    [MaxLength(100)]
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    [MaxLength(100)]
    public string? DeletedBy { get; set; }
}

[Table("ClientRouteTariffConcepts", Schema = "Fleet")]
public class ClientRouteTariffConcept : Entity<int>, IAuditableEntity, ITenantScoped, ISoftDeletable
{
    public int CompanyId { get; set; }
    public int ClientRouteTariffMasterId { get; set; }
    public ClientRouteTariffMaster? TariffMaster { get; set; }

    [MaxLength(40)]
    public string ConceptCode { get; set; } = string.Empty;
    [MaxLength(160)]
    public string ConceptName { get; set; } = string.Empty;
    public decimal Amount { get; set; }
    public decimal VatAmount { get; set; }
    public decimal RetentionAmount { get; set; }
    public bool IsActive { get; set; } = true;

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    [MaxLength(100)]
    public string CreatedBy { get; set; } = "SYSTEM";
    public DateTime? UpdatedAtUtc { get; set; }
    [MaxLength(100)]
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    [MaxLength(100)]
    public string? DeletedBy { get; set; }
}

[Table("ClientRouteDistributorRates", Schema = "Fleet")]
public class ClientRouteDistributorRate : Entity<int>, IAuditableEntity, ITenantScoped, ISoftDeletable
{
    public int CompanyId { get; set; }
    public int ClientRouteTariffMasterId { get; set; }
    public ClientRouteTariffMaster? TariffMaster { get; set; }

    public int DistributorId { get; set; }
    [MaxLength(200)]
    public string DistributorName { get; set; } = string.Empty;
    public decimal TariffAmount { get; set; }
    [MaxLength(10)]
    public string Currency { get; set; } = "MXN";
    public DateTime EffectiveFrom { get; set; } = DateTime.UtcNow.Date;
    [MaxLength(300)]
    public string Notes { get; set; } = string.Empty;
    public bool IsActive { get; set; } = true;

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    [MaxLength(100)]
    public string CreatedBy { get; set; } = "SYSTEM";
    public DateTime? UpdatedAtUtc { get; set; }
    [MaxLength(100)]
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    [MaxLength(100)]
    public string? DeletedBy { get; set; }
}

[Table("MinimumWageScheduleLegacies", Schema = "Payroll")]
public class MinimumWageScheduleLegacyRecord : Entity<int>, IAuditableEntity, ITenantScoped, ISoftDeletable
{
    public int CompanyId { get; set; }
    public DateTime EffectiveDate { get; set; }
    public decimal DailyAmount { get; set; }
    [MaxLength(300)]
    public string Notes { get; set; } = string.Empty;
    public bool IsActive { get; set; } = true;

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    [MaxLength(100)]
    public string CreatedBy { get; set; } = "SYSTEM";
    public DateTime? UpdatedAtUtc { get; set; }
    [MaxLength(100)]
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    [MaxLength(100)]
    public string? DeletedBy { get; set; }
}
