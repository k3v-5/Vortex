using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Vortex.Application.Features.SupportCopilot;
using Vortex.Common.Results;
using Vortex.Domain.Entities;

namespace Vortex.Infrastructure.Services.SupportCopilot;

public partial class ScreenSupportCopilotService
{
    public async Task<Result<IReadOnlyList<SupportChatSessionDetailDto>>> GetCompanySupportQueueAsync(
        int companyId,
        string? status = null,
        CancellationToken cancellationToken = default)
    {
        var query = _context.SupportChatSessions
            .IgnoreQueryFilters()
            .Where(s => !s.IsDeleted && (companyId <= 0 || s.CompanyId == companyId));

        if (!string.IsNullOrWhiteSpace(status) && status != "ALL")
        {
            query = query.Where(s => s.Status == status);
        }

        var sessions = await query.OrderByDescending(s => s.LastActivityAtUtc).ToListAsync(cancellationToken);
        var sessionIds = sessions.Select(s => s.Id).ToList();

        var messages = await _context.SupportChatMessages
            .IgnoreQueryFilters()
            .Where(m => !m.IsDeleted && (companyId <= 0 || m.CompanyId == companyId) && sessionIds.Contains(m.SessionId))
            .OrderBy(m => m.SentAtUtc)
            .ToListAsync(cancellationToken);

        var map = messages.GroupBy(m => m.SessionId).ToDictionary(g => g.Key, g => g.Select(MapToMessageDto).ToList());
        var dtos = sessions.Select(s => MapToSessionDetailDto(s, map.GetValueOrDefault(s.Id) ?? new List<SupportChatMessageDto>())).ToList();

        return Result<IReadOnlyList<SupportChatSessionDetailDto>>.Success(dtos);
    }

    public async Task<Result<SupportChatSessionDetailDto>> ClaimSessionAsExecutiveAsync(
        int companyId,
        int executiveUserId,
        string executiveName,
        int sessionId,
        CancellationToken cancellationToken = default)
    {
        var session = await _context.SupportChatSessions
            .IgnoreQueryFilters()
            .FirstOrDefaultAsync(s => !s.IsDeleted && (companyId <= 0 || s.CompanyId == companyId) && s.Id == sessionId, cancellationToken);

        if (session == null)
            return Result<SupportChatSessionDetailDto>.Failure("No se encontró la sesión de soporte.");

        session.AssignedExecutiveUserId = executiveUserId;
        session.AssignedExecutiveName = executiveName;
        session.CurrentTier = "TIER3_HUMAN_EXECUTIVE";
        session.Status = "EXECUTIVE_ACTIVE";
        session.LastActivityAtUtc = DateTime.UtcNow;

        var systemMsg = new SupportChatMessage
        {
            CompanyId = session.CompanyId,
            SessionId = session.Id,
            SenderType = "SYSTEM_HANDOFF",
            SenderDisplayName = "Coordinador del Sistema",
            MessageText = $"El ejecutivo de soporte {executiveName} tomó la sesión y te atiende en vivo.",
            SentAtUtc = DateTime.UtcNow,
            CreatedAtUtc = DateTime.UtcNow,
            CreatedBy = executiveName
        };
        await _context.SupportChatMessages.AddAsync(systemMsg, cancellationToken);
        await _context.SaveChangesAsync(cancellationToken);

        var messages = await _context.SupportChatMessages
            .IgnoreQueryFilters()
            .Where(m => !m.IsDeleted && m.CompanyId == session.CompanyId && m.SessionId == session.Id)
            .OrderBy(m => m.SentAtUtc)
            .Select(m => MapToMessageDto(m))
            .ToListAsync(cancellationToken);

        return Result<SupportChatSessionDetailDto>.Success(MapToSessionDetailDto(session, messages));
    }

    public async Task<Result<SupportChatMessageDto>> SendExecutiveReplyAsync(
        int companyId,
        int executiveUserId,
        string executiveName,
        ExecutiveReplyRequestDto request,
        CancellationToken cancellationToken = default)
    {
        var session = await _context.SupportChatSessions
            .IgnoreQueryFilters()
            .FirstOrDefaultAsync(s => !s.IsDeleted && (companyId <= 0 || s.CompanyId == companyId) && s.Id == request.SessionId, cancellationToken);

        if (session == null)
            return Result<SupportChatMessageDto>.Failure("No se encontró la sesión de soporte.");

        var msg = new SupportChatMessage
        {
            CompanyId = session.CompanyId,
            SessionId = session.Id,
            SenderType = "HUMAN_EXECUTIVE",
            SenderUserId = executiveUserId,
            SenderDisplayName = executiveName,
            MessageText = request.MessageText,
            SentAtUtc = DateTime.UtcNow,
            CreatedAtUtc = DateTime.UtcNow,
            CreatedBy = executiveName
        };
        await _context.SupportChatMessages.AddAsync(msg, cancellationToken);

        session.LastActivityAtUtc = DateTime.UtcNow;
        if (request.MarkAsResolved)
        {
            session.Status = "RESOLVED";
            session.ResolvedAtUtc = DateTime.UtcNow;
        }

        await _context.SaveChangesAsync(cancellationToken);
        return Result<SupportChatMessageDto>.Success(MapToMessageDto(msg));
    }

    public async Task<Result<SupportGovernanceDashboardDto>> GetGovernanceDashboardMetricsAsync(
        int companyId,
        CancellationToken cancellationToken = default)
    {
        var totalTelemetries = await _context.ScreenValidationTelemetries
            .CountAsync(t => t.CompanyId == companyId, cancellationToken);

        var sessions = await _context.SupportChatSessions
            .Where(s => s.CompanyId == companyId)
            .ToListAsync(cancellationToken);

        int totalSessions = sessions.Count;
        int tier1Contained = totalTelemetries - totalSessions;
        if (tier1Contained < 0) tier1Contained = 0;

        int totalIssuesDetected = totalTelemetries > totalSessions ? totalTelemetries : totalSessions;
        decimal tier1Rate = totalIssuesDetected > 0 ? Math.Round((decimal)tier1Contained / totalIssuesDetected * 100m, 2) : 100.0m;

        int tier2AiHandled = sessions.Count(s => s.CurrentTier == "TIER2_AI_COPILOT" && (s.Status == "RESOLVED" || s.Status == "AI_ACTIVE"));
        int tier3ExecutiveEscalated = sessions.Count(s => s.CurrentTier == "TIER3_HUMAN_EXECUTIVE" || s.Status == "ESCALATED_PENDING" || s.Status == "EXECUTIVE_ACTIVE");

        decimal tier2Rate = totalSessions > 0 ? Math.Round((decimal)tier2AiHandled / totalSessions * 100m, 2) : 0m;
        decimal tier3Rate = totalSessions > 0 ? Math.Round((decimal)tier3ExecutiveEscalated / totalSessions * 100m, 2) : 0m;

        var csatList = sessions.Where(s => s.UserCsatRating.HasValue).Select(s => s.UserCsatRating!.Value).ToList();
        decimal avgCsat = csatList.Count > 0 ? Math.Round((decimal)csatList.Average(), 2) : 0m;

        var auditList = sessions.Where(s => s.CompanyLlmQualityRating.HasValue).Select(s => s.CompanyLlmQualityRating!.Value).ToList();
        decimal avgAudit = auditList.Count > 0 ? Math.Round((decimal)auditList.Average(), 2) : 0m;

        var rawTelemetries = await _context.ScreenValidationTelemetries
            .Where(t => t.CompanyId == companyId)
            .GroupBy(t => new { t.ScreenKey, t.FieldName, t.FieldLabel, t.RuleType })
            .Select(g => new
            {
                g.Key.ScreenKey,
                g.Key.FieldName,
                g.Key.FieldLabel,
                g.Key.RuleType,
                OccurrenceCount = g.Count(),
                EscalatedCount = g.Count(x => x.WasEscalatedToChat),
                LastOccurredAtUtc = g.Max(x => x.OccurredAtUtc)
            })
            .OrderByDescending(x => x.OccurrenceCount)
            .Take(15)
            .ToListAsync(cancellationToken);

        var heatmapItems = rawTelemetries.Select(x => new ScreenErrorHeatmapItemDto(
            ScreenKey: x.ScreenKey,
            FieldName: x.FieldName,
            FieldLabel: string.IsNullOrWhiteSpace(x.FieldLabel) ? x.FieldName : x.FieldLabel,
            RuleType: x.RuleType,
            OccurrenceCount: x.OccurrenceCount,
            EscalatedCount: x.EscalatedCount,
            EscalationRatePercentage: x.OccurrenceCount > 0 ? Math.Round((decimal)x.EscalatedCount / x.OccurrenceCount * 100m, 2) : 0m,
            LastOccurredAtUtc: x.LastOccurredAtUtc
        )).ToList();

        var settingsEntities = await _context.TenantCopilotSettings
            .Where(s => s.CompanyId == companyId)
            .ToListAsync(cancellationToken);

        var settingsDtos = settingsEntities.Select(MapToSettingsDto).ToList();

        var dashboard = new SupportGovernanceDashboardDto(
            TotalScreenIssuesDetected: totalIssuesDetected,
            Tier1ContainedCount: tier1Contained,
            Tier1ContainmentRate: tier1Rate,
            Tier2AiHandledCount: tier2AiHandled,
            Tier2ResolutionRate: tier2Rate,
            Tier3ExecutiveEscalatedCount: tier3ExecutiveEscalated,
            Tier3EscalationRate: tier3Rate,
            AverageUserCsatRating: avgCsat,
            TotalCsatResponses: csatList.Count,
            AverageCompanyLlmGrade: avgAudit,
            TotalCompanyLlmAudits: auditList.Count,
            ScreenErrorHeatmap: heatmapItems,
            CompanySettings: settingsDtos
        );

        return Result<SupportGovernanceDashboardDto>.Success(dashboard);
    }

    public async Task<Result<TenantCopilotSettingsDto>> GetTenantCopilotSettingsAsync(
        int companyId,
        CancellationToken cancellationToken = default)
    {
        var settings = await GetOrCreateSettingsAsync(companyId, cancellationToken);
        return Result<TenantCopilotSettingsDto>.Success(MapToSettingsDto(settings));
    }

    public async Task<Result<TenantCopilotSettingsDto>> UpdateTenantCopilotSettingsAsync(
        int companyId,
        TenantCopilotSettingsDto request,
        CancellationToken cancellationToken = default)
    {
        var settings = await _context.TenantCopilotSettings
            .FirstOrDefaultAsync(s => s.CompanyId == companyId, cancellationToken);

        if (settings == null)
        {
            settings = new TenantCopilotSettings
            {
                CompanyId = companyId,
                CreatedAtUtc = DateTime.UtcNow,
                CreatedBy = "SETTINGS_UPDATE"
            };
            await _context.TenantCopilotSettings.AddAsync(settings, cancellationToken);
        }

        settings.ActiveProvider = request.ActiveProvider;
        settings.ModelName = request.ModelName;
        settings.EndpointUrl = request.EndpointUrl;
        settings.ConfidenceThreshold = request.ConfidenceThreshold;
        settings.MaxAiTurnsBeforeEscalation = request.MaxAiTurnsBeforeEscalation;
        settings.AutoEscalateOnNegativeFeedback = request.AutoEscalateOnNegativeFeedback;
        settings.AutoEscalateOnProviderOffline = request.AutoEscalateOnProviderOffline;
        settings.SystemPromptTemplate = request.SystemPromptTemplate;
        settings.IsActive = request.IsActive;
        settings.UpdatedAtUtc = DateTime.UtcNow;
        settings.UpdatedBy = "SYSTEM";

        await _context.SaveChangesAsync(cancellationToken);
        return Result<TenantCopilotSettingsDto>.Success(MapToSettingsDto(settings));
    }

    private async Task<TenantCopilotSettings> GetOrCreateSettingsAsync(int companyId, CancellationToken cancellationToken)
    {
        var settings = await _context.TenantCopilotSettings
            .FirstOrDefaultAsync(s => s.CompanyId == companyId, cancellationToken);

        if (settings != null) return settings;

        settings = new TenantCopilotSettings
        {
            CompanyId = companyId,
            ActiveProvider = "OPENAI_COMPATIBLE",
            ModelName = "qwen2.5:3b",
            EndpointUrl = "http://127.0.0.1:11434/v1/chat/completions",
            ConfidenceThreshold = 0.70m,
            MaxAiTurnsBeforeEscalation = 4,
            AutoEscalateOnNegativeFeedback = true,
            AutoEscalateOnProviderOffline = true,
            SystemPromptTemplate = "Eres el Copiloto Operativo Contextual de Vortex ERP. Guía al usuario de manera precisa y profesional en su idioma de trabajo.",
            IsActive = true,
            CreatedAtUtc = DateTime.UtcNow,
            CreatedBy = "DATA_SEEDER"
        };
        await _context.TenantCopilotSettings.AddAsync(settings, cancellationToken);
        await _context.SaveChangesAsync(cancellationToken);
        return settings;
    }
}
