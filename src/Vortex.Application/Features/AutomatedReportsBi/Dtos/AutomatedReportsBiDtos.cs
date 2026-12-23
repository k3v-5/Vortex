using System;
using System.Collections.Generic;

namespace Vortex.Application.Features.AutomatedReportsBi.Dtos;

public record AutomatedReportScheduleDto(
    int Id,
    int CompanyId,
    string ScheduleCode,
    string ReportName,
    string ReportType,
    string ExportFormat,
    string Frequency,
    string ExecutionTime,
    int? DayOfWeek,
    int? DayOfMonth,
    bool IsActive,
    DateTime? LastExecutionUtc,
    DateTime? NextExecutionUtc,
    string Status,
    string? LastExecutionMessage,
    string? Description,
    DateTime CreatedAtUtc,
    List<AutomatedReportRecipientDto> Recipients,
    List<AutomatedReportFilterParameterDto> FilterParameters
);

public record AutomatedReportRecipientDto(
    int Id,
    int ScheduleId,
    string RecipientName,
    string EmailAddress,
    string RecipientType,
    string? ClientOrDepartmentReference,
    bool IsActive
);

public record AutomatedReportFilterParameterDto(
    int Id,
    int ScheduleId,
    string ParameterKey,
    string ParameterValue,
    string DataType,
    string? Description
);

public record CreateAutomatedReportScheduleRequest(
    string ScheduleCode,
    string ReportName,
    string ReportType,
    string ExportFormat,
    string Frequency,
    string ExecutionTime,
    int? DayOfWeek,
    int? DayOfMonth,
    string? Description,
    List<CreateReportRecipientRequest> Recipients,
    List<CreateReportFilterParameterRequest> FilterParameters
);

public record UpdateAutomatedReportScheduleRequest(
    int Id,
    string ReportName,
    string ReportType,
    string ExportFormat,
    string Frequency,
    string ExecutionTime,
    int? DayOfWeek,
    int? DayOfMonth,
    bool IsActive,
    string? Description
);

public record CreateReportRecipientRequest(
    string RecipientName,
    string EmailAddress,
    string RecipientType,
    string? ClientOrDepartmentReference
);

public record CreateReportFilterParameterRequest(
    string ParameterKey,
    string ParameterValue,
    string DataType,
    string? Description
);

public record AsyncReportExecutionRequestDto(
    int Id,
    int CompanyId,
    string RequestFolio,
    string ReportIdentifier,
    string ReportTitle,
    string RequestedByUsername,
    string RequestParametersJson,
    string DesiredFormat,
    string Status,
    int ProgressPercent,
    int TotalRowsProcessed,
    long? FileSizeBytes,
    string? OutputFileUrl,
    string? ErrorDetails,
    long ExecutionDurationMs,
    DateTime? CompletedAtUtc,
    DateTime CreatedAtUtc
);

public record EnqueueAsyncReportRequest(
    string ReportIdentifier,
    string ReportTitle,
    string RequestedByUsername,
    string RequestParametersJson,
    string DesiredFormat
);

public record GraphicDashboardGroupDto(
    int Id,
    int CompanyId,
    string GroupCode,
    string Name,
    string OperationalArea,
    string Description,
    int DisplayOrder,
    bool IsActive,
    List<GraphicDashboardItemDto> Items
);

public record GraphicDashboardItemDto(
    int Id,
    int GroupId,
    string ItemCode,
    string Title,
    string ChartType,
    string MetricSourceKey,
    string RefreshIntervalMinutes,
    int SortOrder,
    bool IsVisible,
    string? ChartConfigJson
);

public record CreateGraphicDashboardGroupRequest(
    string GroupCode,
    string Name,
    string OperationalArea,
    string Description,
    int DisplayOrder
);

public record CreateGraphicDashboardItemRequest(
    int GroupId,
    string ItemCode,
    string Title,
    string ChartType,
    string MetricSourceKey,
    string RefreshIntervalMinutes,
    int SortOrder,
    string? ChartConfigJson
);

public record AnalyticsMetricDefinitionDto(
    int Id,
    int CompanyId,
    string MetricCode,
    string Name,
    string BusinessCategory,
    string FormulaExpression,
    string UnitOfMeasure,
    decimal TargetBenchmarkValue,
    decimal WarningThresholdValue,
    decimal CriticalThresholdValue,
    bool IsActive
);

public record CreateAnalyticsMetricRequest(
    string MetricCode,
    string Name,
    string BusinessCategory,
    string FormulaExpression,
    string UnitOfMeasure,
    decimal TargetBenchmarkValue,
    decimal WarningThresholdValue,
    decimal CriticalThresholdValue
);

public record UpdateAnalyticsMetricRequest(
    int Id,
    string Name,
    string BusinessCategory,
    string FormulaExpression,
    string UnitOfMeasure,
    decimal TargetBenchmarkValue,
    decimal WarningThresholdValue,
    decimal CriticalThresholdValue,
    bool IsActive
);

public record NotificationOutboxMessageDto(
    int Id,
    int CompanyId,
    string MessageTrackingId,
    string Subject,
    string SenderEmail,
    string RecipientsTo,
    string? RecipientsCc,
    string? RecipientsBcc,
    string BodyHtml,
    string Priority,
    string Status,
    int AttemptCount,
    DateTime? SentAtUtc,
    string? LastErrorLog,
    bool HasAttachments,
    DateTime CreatedAtUtc,
    List<NotificationOutboxAttachmentDto> Attachments
);

public record NotificationOutboxAttachmentDto(
    int Id,
    int OutboxMessageId,
    string FileName,
    string MimeType,
    long FileSizeBytes,
    string StoragePathOrUrl
);

public record QueueNotificationMessageRequest(
    string Subject,
    string SenderEmail,
    string RecipientsTo,
    string? RecipientsCc,
    string? RecipientsBcc,
    string BodyHtml,
    string Priority,
    List<QueueNotificationAttachmentRequest>? Attachments
);

public record QueueNotificationAttachmentRequest(
    string FileName,
    string MimeType,
    long FileSizeBytes,
    string StoragePathOrUrl
);

public record BusinessIntelligenceInsightQueryDto(
    int Id,
    int CompanyId,
    string QueryCode,
    string UserPrompt,
    string AnalysisCategory,
    string GeneratedExecutiveSummary,
    string KeyMetricsJson,
    long ProcessingDurationMs,
    string Status,
    DateTime CreatedAtUtc
);

public record ExecuteBiInsightQueryRequest(
    string UserPrompt,
    string AnalysisCategory
);

public record AutomatedReportsBiKpisDto(
    int TotalActiveSchedules,
    int QueuedAsyncReports,
    int SentEmailsToday,
    int FailedEmailsToday,
    int TotalBiQueries,
    int TotalMetricsDefined
);

public record KpiMetricConceptLegacyDto(
    int Id,
    int CompanyId,
    string Concepto,
    int StatusCode,
    string Message
);

public record SaveKpiMetricConceptLegacyRequest(
    int Id,
    string Concepto,
    string? User
);
