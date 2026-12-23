using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Vortex.Domain.Common;

namespace Vortex.Domain.Entities;

[Table("TireAssetCatalogRecords", Schema = "TireWarehouse")]
public class TireAssetCatalogRecord : Entity<int>, ITenantScoped, IAuditableEntity, ISoftDeletable
{
    public new int Id { get => base.Id; set => base.Id = value; }
    public int CompanyId { get; set; }
    public int ConsecutiveNumber { get; set; }
    public string TireCode { get; set; } = string.Empty;
    public string TireSeries { get; set; } = string.Empty;
    public string Month { get; set; } = string.Empty;
    public string Year { get; set; } = string.Empty;
    public DateTime? PurchaseDate { get; set; }
    public DateTime? RegistrationDate { get; set; }
    public int? TireTypeId { get; set; }
    public string? TireTypeName { get; set; }
    public int? InvoiceId { get; set; }
    public int? SupplierId { get; set; }
    public string? SupplierName { get; set; }
    public int? DrawingTypeId { get; set; }
    public int? UsageTypeId { get; set; }
    public int? SoilTerrainTypeId { get; set; }
    public decimal UnitCost { get; set; }
    public int InitialDepth32nds { get; set; }
    public int StatusId { get; set; }
    public int ConditionId { get; set; }
    public int? WarehouseId { get; set; }
    public int? AssignedUnitId { get; set; }
    public string? AssignedUnitName { get; set; }
    public string? AssignedUnitType { get; set; }
    public string? Position { get; set; }
    public decimal CurrentKm { get; set; }
    public decimal LifeKm { get; set; }
    public string? DotCode { get; set; }
    public string? Observations { get; set; }

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "SYSTEM";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}

[Table("TireRetreadOrderRecords", Schema = "TireWarehouse")]
public class TireRetreadOrderRecord : Entity<int>, ITenantScoped, IAuditableEntity, ISoftDeletable
{
    public new int Id { get => base.Id; set => base.Id = value; }
    public int CompanyId { get; set; }
    public string BatchToken { get; set; } = string.Empty;
    public DateTime? RetreadDate { get; set; }
    public string? RetreadTime { get; set; }
    public int? SupplierId { get; set; }
    public string? SupplierReason { get; set; }
    public string RetreadType { get; set; } = string.Empty;
    public string Status { get; set; } = "ACTIVO";
    public decimal TotalAmount { get; set; }
    public string? Observations { get; set; }

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "SYSTEM";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}

[Table("TireRetreadOrderDetailItems", Schema = "TireWarehouse")]
public class TireRetreadOrderDetailItem : Entity<int>, ITenantScoped, IAuditableEntity, ISoftDeletable
{
    public new int Id { get => base.Id; set => base.Id = value; }
    public int CompanyId { get; set; }
    public string BatchToken { get; set; } = string.Empty;
    public int? TireRetreadOrderId { get; set; }
    public int TireId { get; set; }
    public string? TireCode { get; set; }
    public decimal Cost { get; set; }
    public int DepthBefore32nds { get; set; }
    public int DepthAfter32nds { get; set; }
    public string? Observations { get; set; }

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "SYSTEM";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}

[Table("TireBrandModelAssignmentRecords", Schema = "TireWarehouse")]
public class TireBrandModelAssignmentRecord : Entity<int>, ITenantScoped, IAuditableEntity, ISoftDeletable
{
    public new int Id { get => base.Id; set => base.Id = value; }
    public int CompanyId { get; set; }
    public int BrandId { get; set; }
    public string BrandName { get; set; } = string.Empty;
    public int? ModelId { get; set; }
    public string? ModelName { get; set; }
    public int? SizeId { get; set; }
    public string? SizeName { get; set; }
    public int TireNumber { get; set; }
    public string? BrandSeries { get; set; }
    public decimal Cost { get; set; }
    public DateTime? PurchaseDate { get; set; }
    public int? CurrentUnitId { get; set; }
    public string? CurrentUnitType { get; set; }
    public int? CurrentPositionId { get; set; }
    public decimal KilometersTraveled { get; set; }
    public string? EntryCondition { get; set; }
    public int? InitialDepthId { get; set; }
    public string? TireTreadType { get; set; }
    public string? ControlSeries { get; set; }
    public string? DotCode { get; set; }
    public string? Observations { get; set; }

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "SYSTEM";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}

[Table("TireConditionCatalogRecords", Schema = "TireWarehouse")]
public class TireConditionCatalogRecord : Entity<int>, ITenantScoped, IAuditableEntity, ISoftDeletable
{
    public new int Id { get => base.Id; set => base.Id = value; }
    public int CompanyId { get; set; }
    public string ConditionCode { get; set; } = string.Empty;
    public string ConditionName { get; set; } = string.Empty;
    public string? Description { get; set; }
    public bool IsActive { get; set; } = true;

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "SYSTEM";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}
