using System;
using System.ComponentModel.DataAnnotations.Schema;
using Vortex.Domain.Common;

namespace Vortex.Domain.Entities;

[Table("SystemStartupMessages", Schema = "System")]
public class SystemStartupMessageRecord : Entity<int>, ITenantScoped, IAuditableEntity, ISoftDeletable
{
    public new int Id { get => base.Id; set => base.Id = value; }
    public int CompanyId { get; set; }
    public string Message { get; set; } = string.Empty;
    public DateTime? ValidFromUtc { get; set; }
    public DateTime? ValidToUtc { get; set; }
    public string Priority { get; set; } = "MUY IMPORTANTE";
    public string Status { get; set; } = "ACTIVO";

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "SYSTEM";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}

[Table("SystemNavigationMenus", Schema = "Security")]
public class SystemNavigationMenuRecord : Entity<int>, ITenantScoped, IAuditableEntity, ISoftDeletable
{
    public new int Id { get => base.Id; set => base.Id = value; }
    public int CompanyId { get; set; }
    public int? ParentModuleId { get; set; }
    public string Title { get; set; } = string.Empty;
    public bool Display { get; set; } = true;
    public string? Code { get; set; }
    public string? Reference { get; set; }
    public string? Description { get; set; }
    public int StatusId { get; set; } = 1;
    public int Order { get; set; }
    public string? Target { get; set; }
    public string? ManualDescription { get; set; }
    public string? ManualFile { get; set; }
    public string? DiagramFile { get; set; }
    public string? DiagramDescription { get; set; }
    public bool IsGenericReport { get; set; }
    public int? GenericReportId { get; set; }
    public string? GenericReport { get; set; }

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "SYSTEM";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}

[Table("CafeteriaDiningMenuItems", Schema = "Payroll")]
public class CafeteriaDiningMenuItemRecord : Entity<int>, ITenantScoped, IAuditableEntity, ISoftDeletable
{
    public new int Id { get => base.Id; set => base.Id = value; }
    public int CompanyId { get; set; }
    public string Name { get; set; } = string.Empty;
    public string? Description { get; set; }
    public decimal Price { get; set; }
    public string? PhotoPath { get; set; }
    public bool HasPhoto { get; set; }

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "SYSTEM";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}
