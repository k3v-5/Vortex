using System;
using System.Collections.Generic;
using Vortex.Domain.Common;

namespace Vortex.Domain.Entities;

public class AutomatedReportSchedule : Entity<int>, IAuditableEntity, ISoftDeletable
{
    public int CompanyId { get; set; } = 1;
    public string ScheduleCode { get; set; } = string.Empty;
    public string ReportName { get; set; } = string.Empty;
    public string ReportType { get; set; } = "OPERATIVO"; 
    public string ExportFormat { get; set; } = "PDF"; 
    public string Frequency { get; set; } = "DIARIO"; 
    public string ExecutionTime { get; set; } = "06:00"; 
    public int? DayOfWeek { get; set; } 
    public int? DayOfMonth { get; set; } 
    public bool IsActive { get; set; } = true;
    public DateTime? LastExecutionUtc { get; set; }
    public DateTime? NextExecutionUtc { get; set; }
    public string Status { get; set; } = "ACTIVO"; 
    public string? LastExecutionMessage { get; set; }
    public string? Description { get; set; }

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "SYSTEM";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }

    public ICollection<AutomatedReportRecipient> Recipients { get; set; } = new List<AutomatedReportRecipient>();
    public ICollection<AutomatedReportFilterParameter> FilterParameters { get; set; } = new List<AutomatedReportFilterParameter>();
}

public class AutomatedReportRecipient : Entity<int>, IAuditableEntity, ISoftDeletable
{
    public int CompanyId { get; set; } = 1;
    public int ScheduleId { get; set; }
    public AutomatedReportSchedule? Schedule { get; set; }

    public string RecipientName { get; set; } = string.Empty;
    public string EmailAddress { get; set; } = string.Empty;
    public string RecipientType { get; set; } = "TO"; 
    public string? ClientOrDepartmentReference { get; set; }
    public bool IsActive { get; set; } = true;

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "SYSTEM";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}

public class AutomatedReportFilterParameter : Entity<int>, IAuditableEntity, ISoftDeletable
{
    public int CompanyId { get; set; } = 1;
    public int ScheduleId { get; set; }
    public AutomatedReportSchedule? Schedule { get; set; }

    public string ParameterKey { get; set; } = string.Empty; 
    public string ParameterValue { get; set; } = string.Empty;
    public string DataType { get; set; } = "STRING"; 
    public string? Description { get; set; }

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "SYSTEM";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}

public class AsyncReportExecutionRequest : Entity<int>, IAuditableEntity, ISoftDeletable
{
    public int CompanyId { get; set; } = 1;
    public string RequestFolio { get; set; } = string.Empty; 
    public string ReportIdentifier { get; set; } = string.Empty;
    public string ReportTitle { get; set; } = string.Empty;
    public string RequestedByUsername { get; set; } = string.Empty;
    public string RequestParametersJson { get; set; } = "{}";
    public string DesiredFormat { get; set; } = "EXCEL"; 
    public string Status { get; set; } = "EN_COLA"; 
    public int ProgressPercent { get; set; } = 0;
    public int TotalRowsProcessed { get; set; } = 0;
    public long? FileSizeBytes { get; set; }
    public string? OutputFileUrl { get; set; }
    public string? ErrorDetails { get; set; }
    public long ExecutionDurationMs { get; set; } = 0;
    public DateTime? CompletedAtUtc { get; set; }

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "SYSTEM";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}

public class GraphicDashboardGroup : Entity<int>, IAuditableEntity, ISoftDeletable
{
    public int CompanyId { get; set; } = 1;
    public string GroupCode { get; set; } = string.Empty; 
    public string Name { get; set; } = string.Empty;
    public string OperationalArea { get; set; } = "TRÁFICO";
    public string Description { get; set; } = string.Empty;
    public int DisplayOrder { get; set; } = 1;
    public bool IsActive { get; set; } = true;

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "SYSTEM";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }

    public ICollection<GraphicDashboardItem> Items { get; set; } = new List<GraphicDashboardItem>();
}

public class GraphicDashboardItem : Entity<int>, IAuditableEntity, ISoftDeletable
{
    public int CompanyId { get; set; } = 1;
    public int GroupId { get; set; }
    public GraphicDashboardGroup? Group { get; set; }

    public string ItemCode { get; set; } = string.Empty;
    public string Title { get; set; } = string.Empty;
    public string ChartType { get; set; } = "BAR"; 
    public string MetricSourceKey { get; set; } = string.Empty;
    public string RefreshIntervalMinutes { get; set; } = "15";
    public int SortOrder { get; set; } = 1;
    public bool IsVisible { get; set; } = true;
    public string? ChartConfigJson { get; set; }

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "SYSTEM";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}

public class AnalyticsMetricDefinition : Entity<int>, IAuditableEntity, ISoftDeletable
{
    public int CompanyId { get; set; } = 1;
    public string MetricCode { get; set; } = string.Empty; 
    public string Name { get; set; } = string.Empty;
    public string BusinessCategory { get; set; } = "OPERACIONES"; 
    public string FormulaExpression { get; set; } = string.Empty;
    public string UnitOfMeasure { get; set; } = "MXN/KM"; 
    public decimal TargetBenchmarkValue { get; set; } = 0.0m;
    public decimal WarningThresholdValue { get; set; } = 0.0m;
    public decimal CriticalThresholdValue { get; set; } = 0.0m;
    public bool IsActive { get; set; } = true;

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "SYSTEM";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}

public class NotificationOutboxMessage : Entity<int>, IAuditableEntity, ISoftDeletable
{
    public int CompanyId { get; set; } = 1;
    public string MessageTrackingId { get; set; } = Guid.NewGuid().ToString("N");
    public string Subject { get; set; } = string.Empty;
    public string SenderEmail { get; set; } = string.Empty;
    public string RecipientsTo { get; set; } = string.Empty; 
    public string? RecipientsCc { get; set; }
    public string? RecipientsBcc { get; set; }
    public string BodyHtml { get; set; } = string.Empty;
    public string Priority { get; set; } = "NORMAL"; 
    public string Status { get; set; } = "PENDIENTE"; 
    public int AttemptCount { get; set; } = 0;
    public DateTime? SentAtUtc { get; set; }
    public string? LastErrorLog { get; set; }
    public bool HasAttachments { get; set; } = false;

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "SYSTEM";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }

    public ICollection<NotificationOutboxAttachment> Attachments { get; set; } = new List<NotificationOutboxAttachment>();
}

public class NotificationOutboxAttachment : Entity<int>, IAuditableEntity, ISoftDeletable
{
    public int CompanyId { get; set; } = 1;
    public int OutboxMessageId { get; set; }
    public NotificationOutboxMessage? OutboxMessage { get; set; }

    public string FileName { get; set; } = string.Empty;
    public string MimeType { get; set; } = "application/pdf";
    public long FileSizeBytes { get; set; } = 0;
    public string StoragePathOrUrl { get; set; } = string.Empty;

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "SYSTEM";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}

public class BusinessIntelligenceInsightQuery : Entity<int>, IAuditableEntity, ISoftDeletable
{
    public int CompanyId { get; set; } = 1;
    public string QueryCode { get; set; } = string.Empty;
    public string UserPrompt { get; set; } = string.Empty;
    public string AnalysisCategory { get; set; } = "RENDIMIENTO_FLOTA"; 
    public string GeneratedExecutiveSummary { get; set; } = string.Empty;
    public string KeyMetricsJson { get; set; } = "{}";
    public long ProcessingDurationMs { get; set; } = 0;
    public string Status { get; set; } = "COMPLETADO"; 

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "SYSTEM";
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public string? DeletedBy { get; set; }
}
