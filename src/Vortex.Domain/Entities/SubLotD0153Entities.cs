using System;
using Vortex.Domain.Common;

namespace Vortex.Domain.Entities;

public class PaymentMethodTermLegacyExtension : Entity<int>, ITenantScoped, IAuditableEntity, ISoftDeletable
{
    public int CompanyId { get; set; }
    public int SatPaymentMethodTermId { get; set; }
    public DateTime? EffectiveStartDateUtc { get; set; }
    public DateTime? EffectiveEndDateUtc { get; set; }

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "SYSTEM";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}

public class LabelThermalFieldLegacyExtension : Entity<int>, ITenantScoped, IAuditableEntity, ISoftDeletable
{
    public int CompanyId { get; set; }
    public int LabelThermalFieldId { get; set; }
    public decimal Indentation { get; set; }

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "SYSTEM";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}

public class MeasurementUnitConversionRecord : Entity<int>, ITenantScoped, IAuditableEntity, ISoftDeletable
{
    public int CompanyId { get; set; }
    public int PurchaseUnitId { get; set; }
    public string PurchaseUnitCode { get; set; } = string.Empty;
    public string PurchaseUnitName { get; set; } = string.Empty;
    public int OutputUnitId { get; set; }
    public string OutputUnitCode { get; set; } = string.Empty;
    public string OutputUnitName { get; set; } = string.Empty;
    public decimal ConversionFactor { get; set; } = 1.0m;
    public string Status { get; set; } = "ACTIVO";

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "SYSTEM";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}
