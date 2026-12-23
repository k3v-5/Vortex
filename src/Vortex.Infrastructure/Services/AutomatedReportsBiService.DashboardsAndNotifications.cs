using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Vortex.Application.Features.AutomatedReportsBi.Dtos;
using Vortex.Common.Results;
using Vortex.Domain.Entities;
using Vortex.Domain.Policies;

namespace Vortex.Infrastructure.Services;

public partial class AutomatedReportsBiService
{
    public async Task<Result<GraphicDashboardGroupDto>> CreateDashboardGroupAsync(CreateGraphicDashboardGroupRequest request, CancellationToken ct = default)
    {
        var validation = await _dashboardGroupValidator.ValidateAsync(request, ct);
        if (!validation.IsValid)
            return Result<GraphicDashboardGroupDto>.Failure(string.Join("; ", validation.Errors.Select(e => e.ErrorMessage)));

        var companyId = CurrentCompanyId;
        var exists = await _dbContext.GraphicDashboardGroups
            .AnyAsync(g => g.CompanyId == companyId && g.GroupCode == request.GroupCode, ct);

        if (exists)
            return Result<GraphicDashboardGroupDto>.Failure($"Ya existe un grupo de tableros con el código '{request.GroupCode}'.");

        var group = new GraphicDashboardGroup
        {
            CompanyId = companyId,
            GroupCode = request.GroupCode.Trim().ToUpperInvariant(),
            Name = request.Name.Trim(),
            OperationalArea = request.OperationalArea.Trim().ToUpperInvariant(),
            Description = request.Description?.Trim() ?? string.Empty,
            DisplayOrder = request.DisplayOrder,
            IsActive = true,
            CreatedAtUtc = DateTime.UtcNow,
            CreatedBy = "SYSTEM"
        };

        _dbContext.GraphicDashboardGroups.Add(group);
        await _dbContext.SaveChangesAsync(ct);

        return Result<GraphicDashboardGroupDto>.Success(MapGroupToDto(group));
    }

    public async Task<Result<IReadOnlyList<GraphicDashboardGroupDto>>> GetDashboardGroupsAsync(CancellationToken ct = default)
    {
        var companyId = CurrentCompanyId;
        var groups = await _dbContext.GraphicDashboardGroups
            .AsNoTracking()
            .Where(g => g.CompanyId == companyId)
            .Include(g => g.Items)
            .OrderBy(g => g.DisplayOrder)
            .ToListAsync(ct);

        var dtos = groups.Select(MapGroupToDto).ToList();
        return Result<IReadOnlyList<GraphicDashboardGroupDto>>.Success(dtos);
    }

    public async Task<Result<GraphicDashboardItemDto>> CreateDashboardItemAsync(CreateGraphicDashboardItemRequest request, CancellationToken ct = default)
    {
        var validation = await _dashboardItemValidator.ValidateAsync(request, ct);
        if (!validation.IsValid)
            return Result<GraphicDashboardItemDto>.Failure(string.Join("; ", validation.Errors.Select(e => e.ErrorMessage)));

        var companyId = CurrentCompanyId;
        var groupExists = await _dbContext.GraphicDashboardGroups
            .AnyAsync(g => g.Id == request.GroupId && g.CompanyId == companyId, ct);

        if (!groupExists)
            return Result<GraphicDashboardItemDto>.Failure("El grupo de tablero especificado no existe.");

        var item = new GraphicDashboardItem
        {
            CompanyId = companyId,
            GroupId = request.GroupId,
            ItemCode = request.ItemCode.Trim().ToUpperInvariant(),
            Title = request.Title.Trim(),
            ChartType = request.ChartType.Trim().ToUpperInvariant(),
            MetricSourceKey = request.MetricSourceKey.Trim(),
            RefreshIntervalMinutes = string.IsNullOrWhiteSpace(request.RefreshIntervalMinutes) ? "15" : request.RefreshIntervalMinutes.Trim(),
            SortOrder = request.SortOrder,
            IsVisible = true,
            ChartConfigJson = request.ChartConfigJson,
            CreatedAtUtc = DateTime.UtcNow,
            CreatedBy = "SYSTEM"
        };

        _dbContext.GraphicDashboardItems.Add(item);
        await _dbContext.SaveChangesAsync(ct);

        return Result<GraphicDashboardItemDto>.Success(MapItemToDto(item));
    }

    public async Task<Result<IReadOnlyList<GraphicDashboardItemDto>>> GetDashboardItemsByGroupAsync(int groupId, CancellationToken ct = default)
    {
        var companyId = CurrentCompanyId;
        var items = await _dbContext.GraphicDashboardItems
            .AsNoTracking()
            .Where(i => i.GroupId == groupId && i.CompanyId == companyId)
            .OrderBy(i => i.SortOrder)
            .ToListAsync(ct);

        var dtos = items.Select(MapItemToDto).ToList();
        return Result<IReadOnlyList<GraphicDashboardItemDto>>.Success(dtos);
    }

    public async Task<Result<AnalyticsMetricDefinitionDto>> CreateMetricAsync(CreateAnalyticsMetricRequest request, CancellationToken ct = default)
    {
        var validation = await _createMetricValidator.ValidateAsync(request, ct);
        if (!validation.IsValid)
            return Result<AnalyticsMetricDefinitionDto>.Failure(string.Join("; ", validation.Errors.Select(e => e.ErrorMessage)));

        var companyId = CurrentCompanyId;
        var exists = await _dbContext.AnalyticsMetricDefinitions
            .AnyAsync(m => m.CompanyId == companyId && m.MetricCode == request.MetricCode, ct);

        if (exists)
            return Result<AnalyticsMetricDefinitionDto>.Failure($"Ya existe una métrica con el código '{request.MetricCode}'.");

        var metric = new AnalyticsMetricDefinition
        {
            CompanyId = companyId,
            MetricCode = request.MetricCode.Trim().ToUpperInvariant(),
            Name = request.Name.Trim(),
            BusinessCategory = request.BusinessCategory.Trim().ToUpperInvariant(),
            FormulaExpression = request.FormulaExpression.Trim(),
            UnitOfMeasure = request.UnitOfMeasure.Trim(),
            TargetBenchmarkValue = request.TargetBenchmarkValue,
            WarningThresholdValue = request.WarningThresholdValue,
            CriticalThresholdValue = request.CriticalThresholdValue,
            IsActive = true,
            CreatedAtUtc = DateTime.UtcNow,
            CreatedBy = "SYSTEM"
        };

        _dbContext.AnalyticsMetricDefinitions.Add(metric);
        await _dbContext.SaveChangesAsync(ct);

        return Result<AnalyticsMetricDefinitionDto>.Success(MapMetricToDto(metric));
    }

    public async Task<Result<AnalyticsMetricDefinitionDto>> UpdateMetricAsync(UpdateAnalyticsMetricRequest request, CancellationToken ct = default)
    {
        var companyId = CurrentCompanyId;
        var metric = await _dbContext.AnalyticsMetricDefinitions
            .FirstOrDefaultAsync(m => m.Id == request.Id && m.CompanyId == companyId, ct);

        if (metric == null)
            return Result<AnalyticsMetricDefinitionDto>.Failure("Métrica analítica no encontrada.");

        metric.Name = request.Name.Trim();
        metric.BusinessCategory = request.BusinessCategory.Trim().ToUpperInvariant();
        metric.FormulaExpression = request.FormulaExpression.Trim();
        metric.UnitOfMeasure = request.UnitOfMeasure.Trim();
        metric.TargetBenchmarkValue = request.TargetBenchmarkValue;
        metric.WarningThresholdValue = request.WarningThresholdValue;
        metric.CriticalThresholdValue = request.CriticalThresholdValue;
        metric.IsActive = request.IsActive;
        metric.UpdatedAtUtc = DateTime.UtcNow;

        await _dbContext.SaveChangesAsync(ct);
        return Result<AnalyticsMetricDefinitionDto>.Success(MapMetricToDto(metric));
    }

    public async Task<Result<IReadOnlyList<AnalyticsMetricDefinitionDto>>> GetMetricsAsync(CancellationToken ct = default)
    {
        var companyId = CurrentCompanyId;
        var list = await _dbContext.AnalyticsMetricDefinitions
            .AsNoTracking()
            .Where(m => m.CompanyId == companyId)
            .OrderBy(m => m.BusinessCategory)
            .ThenBy(m => m.MetricCode)
            .ToListAsync(ct);

        var dtos = list.Select(MapMetricToDto).ToList();
        return Result<IReadOnlyList<AnalyticsMetricDefinitionDto>>.Success(dtos);
    }

    public async Task<Result<NotificationOutboxMessageDto>> QueueNotificationAsync(QueueNotificationMessageRequest request, CancellationToken ct = default)
    {
        var validation = await _queueNotificationValidator.ValidateAsync(request, ct);
        if (!validation.IsValid)
            return Result<NotificationOutboxMessageDto>.Failure(string.Join("; ", validation.Errors.Select(e => e.ErrorMessage)));

        var companyId = CurrentCompanyId;
        var policy = _policyProvider.GetPolicy<IReportDistributionPolicy>(companyId);

        long totalBytes = request.Attachments?.Sum(a => a.FileSizeBytes) ?? 0;
        var attachValidation = policy.ValidateAttachmentSize(totalBytes);
        if (!attachValidation.IsValid)
            return Result<NotificationOutboxMessageDto>.Failure(attachValidation.ErrorMessage ?? "Adjuntos exceden límite.");

        var msg = new NotificationOutboxMessage
        {
            CompanyId = companyId,
            MessageTrackingId = Guid.NewGuid().ToString("N"),
            Subject = request.Subject.Trim(),
            SenderEmail = request.SenderEmail.Trim(),
            RecipientsTo = request.RecipientsTo.Trim(),
            RecipientsCc = request.RecipientsCc?.Trim(),
            RecipientsBcc = request.RecipientsBcc?.Trim(),
            BodyHtml = request.BodyHtml,
            Priority = request.Priority.Trim().ToUpperInvariant(),
            Status = "PENDIENTE",
            AttemptCount = 0,
            HasAttachments = request.Attachments != null && request.Attachments.Count > 0,
            CreatedAtUtc = DateTime.UtcNow,
            CreatedBy = "SYSTEM"
        };

        if (request.Attachments != null)
        {
            foreach (var a in request.Attachments)
            {
                msg.Attachments.Add(new NotificationOutboxAttachment
                {
                    CompanyId = companyId,
                    FileName = a.FileName.Trim(),
                    MimeType = a.MimeType.Trim(),
                    FileSizeBytes = a.FileSizeBytes,
                    StoragePathOrUrl = a.StoragePathOrUrl.Trim(),
                    CreatedAtUtc = DateTime.UtcNow,
                    CreatedBy = "SYSTEM"
                });
            }
        }

        _dbContext.NotificationOutboxMessages.Add(msg);
        await _dbContext.SaveChangesAsync(ct);

        return Result<NotificationOutboxMessageDto>.Success(MapOutboxToDto(msg));
    }

    public async Task<Result<IReadOnlyList<NotificationOutboxMessageDto>>> GetOutboxMessagesAsync(string? status = null, CancellationToken ct = default)
    {
        var companyId = CurrentCompanyId;
        var query = _dbContext.NotificationOutboxMessages
            .AsNoTracking()
            .Where(m => m.CompanyId == companyId);

        if (!string.IsNullOrWhiteSpace(status))
            query = query.Where(m => m.Status == status.Trim().ToUpperInvariant());

        var list = await query
            .Include(m => m.Attachments)
            .OrderByDescending(m => m.CreatedAtUtc)
            .Take(100)
            .ToListAsync(ct);

        var dtos = list.Select(MapOutboxToDto).ToList();
        return Result<IReadOnlyList<NotificationOutboxMessageDto>>.Success(dtos);
    }

    public async Task<Result<bool>> RetryFailedNotificationAsync(int id, CancellationToken ct = default)
    {
        var companyId = CurrentCompanyId;
        var msg = await _dbContext.NotificationOutboxMessages
            .FirstOrDefaultAsync(m => m.Id == id && m.CompanyId == companyId, ct);

        if (msg == null)
            return Result<bool>.Failure("Mensaje de notificación no encontrado.");

        var policy = _policyProvider.GetPolicy<IReportDistributionPolicy>(companyId);
        if (msg.AttemptCount >= policy.MaxRetryAttempts)
        {
            msg.Status = "FALLIDO_DEFINITIVO";
            msg.LastErrorLog = $"Máximo número de reintentos ({policy.MaxRetryAttempts}) alcanzado.";
            await _dbContext.SaveChangesAsync(ct);
            return Result<bool>.Failure($"El mensaje ha alcanzado el límite máximo de {policy.MaxRetryAttempts} reintentos permitidos.");
        }

        msg.AttemptCount++;
        msg.Status = "PENDIENTE";
        msg.LastErrorLog = null;
        msg.UpdatedAtUtc = DateTime.UtcNow;

        await _dbContext.SaveChangesAsync(ct);
        return Result<bool>.Success(true);
    }
}
