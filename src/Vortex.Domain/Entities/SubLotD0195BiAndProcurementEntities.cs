using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Vortex.Domain.Common;

namespace Vortex.Domain.Entities;

[Table("AutomatedReportScheduleLegacyExtensions", Schema = "Analytics")]
public class AutomatedReportScheduleLegacyExtension : Entity<int>, IAuditableEntity, ITenantScoped, ISoftDeletable
{
    public int CompanyId { get; set; }
    public int AutomatedReportScheduleId { get; set; }
    public AutomatedReportSchedule? AutomatedReportSchedule { get; set; }

    [MaxLength(10)]
    public string VersionTag { get; set; } = "V2";

    [MaxLength(80)]
    public string ReportViewType { get; set; } = string.Empty;

    [MaxLength(80)]
    public string SubReportType { get; set; } = string.Empty;

    public int? GenericReportDefinitionId { get; set; }

    [MaxLength(200)]
    public string SenderEmail { get; set; } = string.Empty;

    [MaxLength(150)]
    public string MailServerHost { get; set; } = string.Empty;

    public int MailServerPort { get; set; } = 587;

    [MaxLength(150)]
    public string MailUsername { get; set; } = string.Empty;

    [MaxLength(128)]
    public string MailPasswordSha256 { get; set; } = string.Empty;

    public bool InternetAccessEnabled { get; set; }

    [MaxLength(120)]
    public string PortalUsername { get; set; } = string.Empty;

    [MaxLength(128)]
    public string PortalPasswordSha256 { get; set; } = string.Empty;

    public bool NotifyByWhatsApp { get; set; }
    public int? IntervalDays { get; set; }
    public bool ReportByStatus { get; set; }
    public bool IncludeUnassigned { get; set; }

    [MaxLength(40)]
    public string DayMaskFlags { get; set; } = string.Empty;

    [MaxLength(30)]
    public string Status { get; set; } = "ACTIVO";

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

[Table("AutomatedReportColumnSettings", Schema = "Analytics")]
public class AutomatedReportColumnSetting : Entity<int>, IAuditableEntity, ITenantScoped, ISoftDeletable
{
    public int CompanyId { get; set; }
    public int ScheduleId { get; set; }

    [MaxLength(80)]
    public string ReportType { get; set; } = string.Empty;

    [MaxLength(120)]
    public string ColumnName { get; set; } = string.Empty;

    [MaxLength(120)]
    public string ColumnAlias { get; set; } = string.Empty;

    public int DisplayOrder { get; set; } = 1;
    public bool ShowColumn { get; set; } = true;

    [MaxLength(30)]
    public string Status { get; set; } = "ACTIVO";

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

[Table("AutomatedReportScheduleSlots", Schema = "Analytics")]
public class AutomatedReportScheduleSlot : Entity<int>, IAuditableEntity, ITenantScoped, ISoftDeletable
{
    public int CompanyId { get; set; }
    public int ScheduleId { get; set; }

    [MaxLength(20)]
    public string DayOfWeekName { get; set; } = string.Empty;

    public int ExecutionHour { get; set; }
    public int ExecutionMinute { get; set; }

    [MaxLength(30)]
    public string Status { get; set; } = "ACTIVO";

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

[Table("SupplyRequisitionLegacyExtensions", Schema = "Procurement")]
public class SupplyRequisitionLegacyExtension : Entity<int>, IAuditableEntity, ITenantScoped, ISoftDeletable
{
    public int CompanyId { get; set; }
    public int SupplyRequisitionId { get; set; }
    public SupplyRequisition? SupplyRequisition { get; set; }

    public int BaseId { get; set; }

    [MaxLength(150)]
    public string BaseName { get; set; } = string.Empty;

    [MaxLength(40)]
    public string DestinationType { get; set; } = "OTRO";

    public int? DestinationId { get; set; }

    [MaxLength(150)]
    public string DestinationName { get; set; } = string.Empty;

    public int? RequesterEmployeeId { get; set; }
    public bool WithOperatorCharge { get; set; }
    public long? OriginWarehouseId { get; set; }
    public bool LinkedToQuote { get; set; }

    [MaxLength(30)]
    public string Status { get; set; } = "ACTIVO";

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

[Table("SupplyRequisitionItemLegacyExtensions", Schema = "Procurement")]
public class SupplyRequisitionItemLegacyExtension : Entity<int>, IAuditableEntity, ITenantScoped, ISoftDeletable
{
    public int CompanyId { get; set; }
    public int SupplyRequisitionItemId { get; set; }
    public SupplyRequisitionItem? SupplyRequisitionItem { get; set; }

    public long WarehouseId { get; set; }

    [MaxLength(150)]
    public string WarehouseName { get; set; } = string.Empty;

    public int? UnitOfMeasureId { get; set; }

    [MaxLength(50)]
    public string UnitOfMeasureName { get; set; } = string.Empty;

    public bool RequiresSupplierQuote { get; set; }

    [MaxLength(500)]
    public string Observations { get; set; } = string.Empty;

    [MaxLength(30)]
    public string Status { get; set; } = "ACTIVO";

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

[Table("SupplyRequisitionAttachments", Schema = "Procurement")]
public class SupplyRequisitionAttachment : Entity<int>, IAuditableEntity, ITenantScoped, ISoftDeletable
{
    public int CompanyId { get; set; }
    public int SupplyRequisitionId { get; set; }
    public SupplyRequisition? SupplyRequisition { get; set; }

    [MaxLength(200)]
    public string FileName { get; set; } = string.Empty;

    [MaxLength(20)]
    public string FileExtension { get; set; } = string.Empty;

    [MaxLength(120)]
    public string ContentType { get; set; } = "application/octet-stream";

    public long FileSizeBytes { get; set; }

    [MaxLength(128)]
    public string ContentSha256 { get; set; } = string.Empty;

    [MaxLength(30)]
    public string Status { get; set; } = "ACTIVO";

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
