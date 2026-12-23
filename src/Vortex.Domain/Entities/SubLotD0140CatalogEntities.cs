using System;
using Vortex.Domain.Common;

namespace Vortex.Domain.Entities;

public class BitacoraVinDamageRecord : Entity<int>, IAuditableEntity, ISoftDeletable
{
    public int CompanyId { get; set; }
    public int BitacoraId { get; set; }
    public int? DispatchOrderId { get; set; }
    public string Vin { get; set; } = string.Empty;
    public int? VehicleVinMasterId { get; set; }
    public string DamageCode { get; set; } = string.Empty;
    public string PartCode { get; set; } = string.Empty;
    public string DamageTypeCode { get; set; } = string.Empty;
    public string SeverityCode { get; set; } = string.Empty;
    public string SideCode { get; set; } = string.Empty;
    public string InsurancePolicy { get; set; } = string.Empty;
    public string Declaration { get; set; } = string.Empty;
    public decimal DeductibleAmount { get; set; }
    public string DamageOrigin { get; set; } = string.Empty;
    public int? DriverEmployeeId { get; set; }
    public bool DriverDeclared { get; set; }
    public bool IsFloorRepair { get; set; }
    public decimal RepairCost { get; set; }
    public bool IsDriverCharge { get; set; }
    public bool IsAgreementCharge { get; set; }
    public decimal ChargeAmount { get; set; }
    public string Status { get; set; } = "ACTIVO";

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "SYSTEM";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}

public class BitacoraVinDamageAttachment : Entity<int>, IAuditableEntity, ISoftDeletable
{
    public int CompanyId { get; set; }
    public string Vin { get; set; } = string.Empty;
    public string FileName { get; set; } = string.Empty;
    public string FileExtension { get; set; } = string.Empty;
    public string FileUrl { get; set; } = string.Empty;
    public string Status { get; set; } = "ACTIVO";

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "SYSTEM";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}

public class PayrollLegacyDeductionCatalogItem : Entity<int>, IAuditableEntity, ISoftDeletable
{
    public int CompanyId { get; set; }
    public string Code { get; set; } = string.Empty;
    public string Concept { get; set; } = string.Empty;
    public bool IsFixed { get; set; }
    public bool IsGlobal { get; set; }
    public bool IsPercentage { get; set; }
    public decimal AmountOrRate { get; set; }
    public string Status { get; set; } = "ACTIVO";

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "SYSTEM";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}

public class PayrollDeductionGroupCatalog : Entity<int>, IAuditableEntity, ISoftDeletable
{
    public int CompanyId { get; set; }
    public string GroupName { get; set; } = string.Empty;
    public int SortOrder { get; set; }
    public string Status { get; set; } = "ACTIVO";

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "SYSTEM";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}

public class PayrollDeductionGroupPercentage : Entity<int>, IAuditableEntity, ISoftDeletable
{
    public int CompanyId { get; set; }
    public int DeductionGroupId { get; set; }
    public PayrollDeductionGroupCatalog? DeductionGroup { get; set; }
    public decimal Percentage { get; set; }
    public decimal CapAmount { get; set; }
    public int SortOrder { get; set; }
    public string Status { get; set; } = "ACTIVO";

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "SYSTEM";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}

public class OperatorDeductionGroupPercentage : Entity<int>, IAuditableEntity, ISoftDeletable
{
    public int CompanyId { get; set; }
    public int OperatorEmployeeId { get; set; }
    public int DeductionGroupId { get; set; }
    public PayrollDeductionGroupCatalog? DeductionGroup { get; set; }
    public decimal Percentage { get; set; }
    public decimal CapAmount { get; set; }
    public int SortOrder { get; set; }
    public string Status { get; set; } = "ACTIVO";

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "SYSTEM";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}
