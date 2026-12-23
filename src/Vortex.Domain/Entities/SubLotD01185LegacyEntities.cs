using System;
using System.ComponentModel.DataAnnotations.Schema;
using Vortex.Domain.Common;

namespace Vortex.Domain.Entities;

[Table("PricingSystemParameterValueRecords", Schema = "Commercial")]
public class PricingSystemParameterValueRecord : Entity<int>, IAuditableEntity, ISoftDeletable
{
    public int CompanyId { get; set; }
    public int PricingSystemParameterId { get; set; }
    public DateTime StartEffectiveDateUtc { get; set; } = DateTime.UtcNow.Date;
    public decimal Value { get; set; }
    public string Reference { get; set; } = string.Empty;
    public int StatusReg { get; set; } = 1;

    public PricingSystemParameterExtendedRecord? PricingSystemParameter { get; set; }

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "SYSTEM";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}

[Table("PricingTariffPerKmRecords", Schema = "Commercial")]
public class PricingTariffPerKmRecord : Entity<int>, IAuditableEntity, ISoftDeletable
{
    public int CompanyId { get; set; }
    public int TripTypeId { get; set; }
    public string TripTypeName { get; set; } = string.Empty;
    public int CargoTypeId { get; set; }
    public string CargoTypeName { get; set; } = string.Empty;
    public int TripModalityId { get; set; }
    public string TripModalityName { get; set; } = string.Empty;
    public decimal PricePerKm { get; set; }
    public decimal DriverPayPerKm { get; set; }
    public decimal FixedPay { get; set; }
    public decimal PercentagePay { get; set; }
    public int StatusReg { get; set; } = 1;

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "SYSTEM";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}
