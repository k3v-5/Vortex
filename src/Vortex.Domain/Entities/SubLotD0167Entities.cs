using System;
using System.ComponentModel.DataAnnotations.Schema;
using Vortex.Domain.Common;

namespace Vortex.Domain.Entities;

[Table("VehicleBrandLegacyRecords", Schema = "Fleet")]
public class VehicleBrandLegacyRecord : Entity<int>, ITenantScoped, IAuditableEntity, ISoftDeletable
{
    public new int Id { get => base.Id; set => base.Id = value; }
    public int CompanyId { get; set; }
    public string BrandName { get; set; } = string.Empty;
    public bool IsGlobal { get; set; }

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "SYSTEM";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}

[Table("ProductBrandLegacyRecords", Schema = "Warehouse")]
public class ProductBrandLegacyRecord : Entity<int>, ITenantScoped, IAuditableEntity, ISoftDeletable
{
    public new int Id { get => base.Id; set => base.Id = value; }
    public int CompanyId { get; set; }
    public string BrandCode { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "SYSTEM";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}

[Table("RecoveredWorkshopMaterialRecords", Schema = "Workshop")]
public class RecoveredWorkshopMaterialRecord : Entity<int>, ITenantScoped, IAuditableEntity, ISoftDeletable
{
    public new int Id { get => base.Id; set => base.Id = value; }
    public int CompanyId { get; set; }
    public int WarehouseId { get; set; }
    public string? WarehouseName { get; set; }
    public int ArticleId { get; set; }
    public string? ArticleName { get; set; }
    public decimal CurrentStock { get; set; }
    public decimal Quantity { get; set; }

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "SYSTEM";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}

[Table("OperatorSalaryMatrixRuleRecords", Schema = "Settlements")]
public class OperatorSalaryMatrixRuleRecord : Entity<int>, ITenantScoped, IAuditableEntity, ISoftDeletable
{
    public new int Id { get => base.Id; set => base.Id = value; }
    public int CompanyId { get; set; }
    public int BeneficiaryId { get; set; }
    public string? BeneficiaryName { get; set; }
    public DateTime? EffectiveFromDate { get; set; }
    public decimal InitialKm { get; set; }
    public decimal FinalKm { get; set; }
    public decimal LoadedGuaranteedSalary { get; set; }
    public decimal EmptyGuaranteedSalary { get; set; }
    public decimal AssistantGuaranteedSalary { get; set; }
    public decimal AssistantEmptyGuaranteedSalary { get; set; }
    public decimal LeadOperatorPercentage { get; set; }
    public decimal AssistantOperatorPercentage { get; set; }
    public decimal LeadOperatorLoadedKmRate { get; set; }
    public decimal LeadOperatorEmptyKmRate { get; set; }
    public decimal AssistantLoadedKmRate { get; set; }
    public decimal AssistantEmptyKmRate { get; set; }

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "SYSTEM";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}

[Table("TireSizeCatalogLegacyRecords", Schema = "TireWarehouse")]
public class TireSizeCatalogLegacyRecord : Entity<int>, ITenantScoped, IAuditableEntity, ISoftDeletable
{
    public new int Id { get => base.Id; set => base.Id = value; }
    public int CompanyId { get; set; }
    public string SizeName { get; set; } = string.Empty;
    public bool IsActive { get; set; } = true;

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "SYSTEM";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}
