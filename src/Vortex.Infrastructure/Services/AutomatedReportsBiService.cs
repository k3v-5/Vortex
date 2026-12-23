using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using FluentValidation;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using Vortex.Application.Features.AutomatedReportsBi.Dtos;
using Vortex.Application.Features.AutomatedReportsBi.Services;
using Vortex.Application.Tenancy;
using Vortex.Common.Results;
using Vortex.Domain.Entities;
using Vortex.Infrastructure.Data;

namespace Vortex.Infrastructure.Services;

public partial class AutomatedReportsBiService : IAutomatedReportsBiService
{
    private readonly VortexDbContext _dbContext;
    private readonly ITenantPolicyProvider _policyProvider;
    private readonly ITenantContext _tenantContext;
    private readonly ILogger<AutomatedReportsBiService> _logger;

    private readonly IValidator<CreateAutomatedReportScheduleRequest> _createScheduleValidator;
    private readonly IValidator<EnqueueAsyncReportRequest> _enqueueAsyncValidator;
    private readonly IValidator<CreateGraphicDashboardGroupRequest> _dashboardGroupValidator;
    private readonly IValidator<CreateGraphicDashboardItemRequest> _dashboardItemValidator;
    private readonly IValidator<CreateAnalyticsMetricRequest> _createMetricValidator;
    private readonly IValidator<QueueNotificationMessageRequest> _queueNotificationValidator;
    private readonly IValidator<ExecuteBiInsightQueryRequest> _executeBiQueryValidator;

    public AutomatedReportsBiService(
        VortexDbContext dbContext,
        ITenantPolicyProvider policyProvider,
        ITenantContext tenantContext,
        ILogger<AutomatedReportsBiService> logger,
        IValidator<CreateAutomatedReportScheduleRequest> createScheduleValidator,
        IValidator<EnqueueAsyncReportRequest> enqueueAsyncValidator,
        IValidator<CreateGraphicDashboardGroupRequest> dashboardGroupValidator,
        IValidator<CreateGraphicDashboardItemRequest> dashboardItemValidator,
        IValidator<CreateAnalyticsMetricRequest> createMetricValidator,
        IValidator<QueueNotificationMessageRequest> queueNotificationValidator,
        IValidator<ExecuteBiInsightQueryRequest> executeBiQueryValidator)
    {
        _dbContext = dbContext;
        _policyProvider = policyProvider;
        _tenantContext = tenantContext;
        _logger = logger;
        _createScheduleValidator = createScheduleValidator;
        _enqueueAsyncValidator = enqueueAsyncValidator;
        _dashboardGroupValidator = dashboardGroupValidator;
        _dashboardItemValidator = dashboardItemValidator;
        _createMetricValidator = createMetricValidator;
        _queueNotificationValidator = queueNotificationValidator;
        _executeBiQueryValidator = executeBiQueryValidator;
    }

    private int CurrentCompanyId => _tenantContext.CurrentCompanyId != 0 ? _tenantContext.CurrentCompanyId : 1;

    public async Task<Result<AutomatedReportsBiKpisDto>> GetKpisAsync(CancellationToken ct = default)
    {
        var companyId = CurrentCompanyId;
        var today = DateTime.UtcNow.Date;

        var activeSchedules = await _dbContext.AutomatedReportSchedules
            .CountAsync(s => s.CompanyId == companyId && s.IsActive, ct);

        var queuedAsync = await _dbContext.AsyncReportExecutionRequests
            .CountAsync(r => r.CompanyId == companyId && (r.Status == "EN_COLA" || r.Status == "PROCESANDO"), ct);

        var sentEmails = await _dbContext.NotificationOutboxMessages
            .CountAsync(m => m.CompanyId == companyId && m.Status == "ENVIADO" && m.SentAtUtc >= today, ct);

        var failedEmails = await _dbContext.NotificationOutboxMessages
            .CountAsync(m => m.CompanyId == companyId && (m.Status == "FALLIDO_DEFINITIVO" || m.Status == "ERROR_REINTENTO"), ct);

        var biQueries = await _dbContext.BusinessIntelligenceInsightQueries
            .CountAsync(q => q.CompanyId == companyId, ct);

        var totalMetrics = await _dbContext.AnalyticsMetricDefinitions
            .CountAsync(m => m.CompanyId == companyId && m.IsActive, ct);

        var kpi = new AutomatedReportsBiKpisDto(
            activeSchedules,
            queuedAsync,
            sentEmails,
            failedEmails,
            biQueries,
            totalMetrics
        );

        return Result<AutomatedReportsBiKpisDto>.Success(kpi);
    }

    private static DateTime CalculateNextExecution(string frequency, string executionTime)
    {
        var now = DateTime.UtcNow;
        if (!TimeSpan.TryParse(executionTime, out var timeSpan))
            timeSpan = TimeSpan.FromHours(6);

        var next = now.Date.Add(timeSpan);
        if (next <= now)
        {
            next = frequency.ToUpperInvariant() switch
            {
                "HORARIO" => now.AddHours(1),
                "DIARIO" => next.AddDays(1),
                "SEMANAL" => next.AddDays(7),
                "QUINCENAL" => next.AddDays(15),
                "MENSUAL" => next.AddMonths(1),
                _ => next.AddDays(1)
            };
        }
        return next;
    }

    private static AutomatedReportScheduleDto MapScheduleToDto(AutomatedReportSchedule s) =>
        new(
            s.Id,
            s.CompanyId,
            s.ScheduleCode,
            s.ReportName,
            s.ReportType,
            s.ExportFormat,
            s.Frequency,
            s.ExecutionTime,
            s.DayOfWeek,
            s.DayOfMonth,
            s.IsActive,
            s.LastExecutionUtc,
            s.NextExecutionUtc,
            s.Status,
            s.LastExecutionMessage,
            s.Description,
            s.CreatedAtUtc,
            s.Recipients?.Select(r => new AutomatedReportRecipientDto(
                r.Id,
                r.ScheduleId,
                r.RecipientName,
                r.EmailAddress,
                r.RecipientType,
                r.ClientOrDepartmentReference,
                r.IsActive
            )).ToList() ?? new List<AutomatedReportRecipientDto>(),
            s.FilterParameters?.Select(p => new AutomatedReportFilterParameterDto(
                p.Id,
                p.ScheduleId,
                p.ParameterKey,
                p.ParameterValue,
                p.DataType,
                p.Description
            )).ToList() ?? new List<AutomatedReportFilterParameterDto>()
        );

    private static AsyncReportExecutionRequestDto MapAsyncRequestToDto(AsyncReportExecutionRequest r) =>
        new(
            r.Id,
            r.CompanyId,
            r.RequestFolio,
            r.ReportIdentifier,
            r.ReportTitle,
            r.RequestedByUsername,
            r.RequestParametersJson,
            r.DesiredFormat,
            r.Status,
            r.ProgressPercent,
            r.TotalRowsProcessed,
            r.FileSizeBytes,
            r.OutputFileUrl,
            r.ErrorDetails,
            r.ExecutionDurationMs,
            r.CompletedAtUtc,
            r.CreatedAtUtc
        );

    private static GraphicDashboardGroupDto MapGroupToDto(GraphicDashboardGroup g) =>
        new(
            g.Id,
            g.CompanyId,
            g.GroupCode,
            g.Name,
            g.OperationalArea,
            g.Description,
            g.DisplayOrder,
            g.IsActive,
            g.Items?.Select(MapItemToDto).ToList() ?? new List<GraphicDashboardItemDto>()
        );

    private static GraphicDashboardItemDto MapItemToDto(GraphicDashboardItem i) =>
        new(
            i.Id,
            i.GroupId,
            i.ItemCode,
            i.Title,
            i.ChartType,
            i.MetricSourceKey,
            i.RefreshIntervalMinutes,
            i.SortOrder,
            i.IsVisible,
            i.ChartConfigJson
        );

    private static AnalyticsMetricDefinitionDto MapMetricToDto(AnalyticsMetricDefinition m) =>
        new(
            m.Id,
            m.CompanyId,
            m.MetricCode,
            m.Name,
            m.BusinessCategory,
            m.FormulaExpression,
            m.UnitOfMeasure,
            m.TargetBenchmarkValue,
            m.WarningThresholdValue,
            m.CriticalThresholdValue,
            m.IsActive
        );

    private static NotificationOutboxMessageDto MapOutboxToDto(NotificationOutboxMessage m) =>
        new(
            m.Id,
            m.CompanyId,
            m.MessageTrackingId,
            m.Subject,
            m.SenderEmail,
            m.RecipientsTo,
            m.RecipientsCc,
            m.RecipientsBcc,
            m.BodyHtml,
            m.Priority,
            m.Status,
            m.AttemptCount,
            m.SentAtUtc,
            m.LastErrorLog,
            m.HasAttachments,
            m.CreatedAtUtc,
            m.Attachments?.Select(a => new NotificationOutboxAttachmentDto(
                a.Id,
                a.OutboxMessageId,
                a.FileName,
                a.MimeType,
                a.FileSizeBytes,
                a.StoragePathOrUrl
            )).ToList() ?? new List<NotificationOutboxAttachmentDto>()
        );

    private static BusinessIntelligenceInsightQueryDto MapBiQueryToDto(BusinessIntelligenceInsightQuery q) =>
        new(
            q.Id,
            q.CompanyId,
            q.QueryCode,
            q.UserPrompt,
            q.AnalysisCategory,
            q.GeneratedExecutiveSummary,
            q.KeyMetricsJson,
            q.ProcessingDurationMs,
            q.Status,
            q.CreatedAtUtc
        );
}
