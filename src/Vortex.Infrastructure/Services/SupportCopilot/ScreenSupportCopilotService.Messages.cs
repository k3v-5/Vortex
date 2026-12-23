using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.Json;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Vortex.Application.Features.SupportCopilot;
using Vortex.Common.Results;
using Vortex.Domain.Entities;

namespace Vortex.Infrastructure.Services.SupportCopilot;

public partial class ScreenSupportCopilotService
{
    public async Task<Result<SupportChatMessageDto>> SendUserMessageAsync(
        int companyId,
        int userId,
        string username,
        string userFullName,
        SendSupportMessageRequestDto request,
        CancellationToken cancellationToken = default)
    {
        var session = await _context.SupportChatSessions
            .FirstOrDefaultAsync(s => s.CompanyId == companyId && s.Id == request.SessionId, cancellationToken);

        if (session == null)
            return Result<SupportChatMessageDto>.Failure("No se encontró la sesión de soporte.");

        var effectiveLanguage = !string.IsNullOrWhiteSpace(request.Language)
            ? request.Language.Trim().ToLowerInvariant()
            : "es";
        var isEnglish = effectiveLanguage == "en";

        var activeErrorsJson = request.ActiveScreenIssues != null && request.ActiveScreenIssues.Count > 0
            ? JsonSerializer.Serialize(request.ActiveScreenIssues, JsonOpts)
            : session.ActiveScreenErrorsSnapshotJson;

        var userMsg = new SupportChatMessage
        {
            CompanyId = companyId,
            SessionId = session.Id,
            SenderType = "USER",
            SenderUserId = userId,
            SenderDisplayName = username,
            MessageText = request.MessageText,
            SanitizedScreenContextJson = activeErrorsJson,
            SentAtUtc = DateTime.UtcNow,
            CreatedAtUtc = DateTime.UtcNow,
            CreatedBy = username
        };
        await _context.SupportChatMessages.AddAsync(userMsg, cancellationToken);
        session.LastActivityAtUtc = DateTime.UtcNow;

        if (session.Status == "AI_ACTIVE")
        {
            var settings = await GetOrCreateSettingsAsync(companyId, cancellationToken);
            var aiTurnCount = await _context.SupportChatMessages
                .CountAsync(m => m.SessionId == session.Id && m.SenderType == "AI_COPILOT", cancellationToken);

            if (aiTurnCount >= settings.MaxAiTurnsBeforeEscalation)
            {
                session.CurrentTier = "TIER3_HUMAN_EXECUTIVE";
                session.Status = "ESCALATED_PENDING";
                session.EscalatedAtUtc = DateTime.UtcNow;
                session.EscalationReason = isEnglish
                    ? $"Max AI interaction turns ({settings.MaxAiTurnsBeforeEscalation}) reached."
                    : $"Se alcanzó el límite de turnos automáticos ({settings.MaxAiTurnsBeforeEscalation}).";

                var handoffMsg = new SupportChatMessage
                {
                    CompanyId = companyId,
                    SessionId = session.Id,
                    SenderType = "SYSTEM_HANDOFF",
                    SenderDisplayName = isEnglish ? "System Dispatcher" : "Coordinador del Sistema",
                    MessageText = isEnglish
                        ? "Maximum automated assistant turns reached. Your request has been transferred to a support executive for specialized review."
                        : "Se alcanzó el máximo de turnos automáticos. Tu consulta fue turnada a un ejecutivo de soporte para atención especializada.",
                    SentAtUtc = DateTime.UtcNow,
                    CreatedAtUtc = DateTime.UtcNow,
                    CreatedBy = "SYSTEM"
                };
                await _context.SupportChatMessages.AddAsync(handoffMsg, cancellationToken);
                await _context.SaveChangesAsync(cancellationToken);
                return Result<SupportChatMessageDto>.Success(MapToMessageDto(handoffMsg));
            }

            var priorTurns = await LoadRecentConversationHistoryAsync(companyId, session.Id, cancellationToken);

            var promptContext = await BuildPromptContextAsync(
                companyId,
                userId,
                username,
                request.ScreenKey,
                session.ScreenTitle,
                request.MessageText,
                request.ActiveScreenIssues,
                settings.SystemPromptTemplate,
                request.Language,
                priorTurns,
                settings.ModelName,
                settings.EndpointUrl,
                settings.ActiveProvider,
                request.LiveSnapshot,
                cancellationToken);
            var reply = await GenerateOrchestratedReplyAsync(companyId, settings.ActiveProvider, promptContext, cancellationToken);

            var aiMsg = new SupportChatMessage
            {
                CompanyId = companyId,
                SessionId = session.Id,
                SenderType = "AI_COPILOT",
                SenderDisplayName = ResolveAssistantDisplayName(reply.ProviderKey, isEnglish),
                MessageText = reply.ReplyText,
                AiProviderName = reply.ProviderKey,
                AiConfidenceScore = reply.ConfidenceScore,
                AiLatencyMs = reply.LatencyMs,
                MatchedRuleOrKnowledgeCode = reply.MatchedRuleOrTopicCode,
                SentAtUtc = DateTime.UtcNow,
                CreatedAtUtc = DateTime.UtcNow,
                CreatedBy = "AI_COPILOT"
            };
            await _context.SupportChatMessages.AddAsync(aiMsg, cancellationToken);

            bool shouldEscalate = (!reply.IsAvailable && settings.AutoEscalateOnProviderOffline)
                || (reply.ConfidenceScore < settings.ConfidenceThreshold)
                || reply.RecommendExecutiveEscalation;

            if (shouldEscalate)
            {
                session.CurrentTier = "TIER3_HUMAN_EXECUTIVE";
                session.Status = "ESCALATED_PENDING";
                session.EscalatedAtUtc = DateTime.UtcNow;
                session.EscalationReason = reply.EscalationReason ?? (isEnglish
                    ? "Low assistant confidence score or user request."
                    : "Transferencia solicitada o baja certeza automática.");

                var handoffMsg = new SupportChatMessage
                {
                    CompanyId = companyId,
                    SessionId = session.Id,
                    SenderType = "SYSTEM_HANDOFF",
                    SenderDisplayName = isEnglish ? "System Dispatcher" : "Coordinador del Sistema",
                    MessageText = isEnglish
                        ? $"Ticket escalated to company support executive queue. Reason: {session.EscalationReason}"
                        : $"Solicitud canalizada al equipo de soporte ejecutivo. Motivo: {session.EscalationReason}",
                    SanitizedScreenContextJson = activeErrorsJson,
                    SentAtUtc = DateTime.UtcNow,
                    CreatedAtUtc = DateTime.UtcNow,
                    CreatedBy = "SYSTEM"
                };
                await _context.SupportChatMessages.AddAsync(handoffMsg, cancellationToken);
            }

            await _context.SaveChangesAsync(cancellationToken);
            return Result<SupportChatMessageDto>.Success(MapToMessageDto(aiMsg));
        }

        await _context.SaveChangesAsync(cancellationToken);
        return Result<SupportChatMessageDto>.Success(MapToMessageDto(userMsg));
    }

    private async Task<IReadOnlyList<CopilotConversationTurnDto>> LoadRecentConversationHistoryAsync(
        int companyId,
        int sessionId,
        CancellationToken cancellationToken)
    {
        var recent = await _context.SupportChatMessages
            .AsNoTracking()
            .Where(m => m.CompanyId == companyId
                        && m.SessionId == sessionId
                        && !m.IsDeleted
                        && (m.SenderType == "USER" || m.SenderType == "AI_COPILOT"))
            .OrderByDescending(m => m.SentAtUtc)
            .ThenByDescending(m => m.Id)
            .Take(8)
            .ToListAsync(cancellationToken);

        recent.Reverse();
        return recent.Select(m => new CopilotConversationTurnDto(
            m.SenderType == "AI_COPILOT" ? "assistant" : "user",
            m.MessageText)).ToList();
    }

    private async Task<CopilotPromptContext> BuildPromptContextAsync(
        int companyId,
        int userId,
        string username,
        string screenKey,
        string screenTitle,
        string userPrompt,
        IReadOnlyList<ScreenFieldIssueDto>? activeIssues,
        string systemPromptTemplate,
        string? language,
        IReadOnlyList<CopilotConversationTurnDto>? conversationHistory = null,
        string? configuredModelName = null,
        string? configuredEndpointUrl = null,
        string? configuredProviderKey = null,
        LiveScreenSnapshotDto? liveSnapshot = null,
        CancellationToken cancellationToken = default)
    {
        var effectiveLanguage = !string.IsNullOrWhiteSpace(language) ? language.Trim().ToLowerInvariant() : "es";

        var metadata = await ResolveScreenMetadataAsync(screenKey, screenTitle, cancellationToken);

        var knowledgeEntries = await _context.ScreenKnowledgeEntries
            .Where(k => (k.CompanyId == companyId || k.CompanyId == 0) && k.ScreenKey == screenKey && k.IsActive)
            .OrderByDescending(k => k.IsCompanyVerifiedOverride)
            .ToListAsync(cancellationToken);

        var rawBusinessRules = await _context.TenantBusinessRules
            .Where(r => r.CompanyId == companyId && r.IsActive)
            .OrderBy(r => r.Id)
            .Take(8)
            .ToListAsync(cancellationToken);

        var businessRules = rawBusinessRules
            .Select(r => $"{r.RuleKey}: {r.RuleValue}")
            .ToList();

        var (permissions, availableModules) = await LoadUserPermissionsAndModulesAsync(companyId, userId, effectiveLanguage, cancellationToken);
        var liveMetrics = await LoadLiveOperationalMetricsAsync(companyId, metadata.Domain, cancellationToken);
        var resolvedTitle = effectiveLanguage == "en" ? metadata.DisplayTitleEn : metadata.DisplayTitleEs;
        var control = await ResolveRagAndControlContextAsync(
            companyId, userId, screenKey, userPrompt, effectiveLanguage,
            conversationHistory, resolvedTitle, cancellationToken);

        var sanitizedHistory = (conversationHistory ?? Array.Empty<CopilotConversationTurnDto>())
            .Select(t => control.PiiMaskingRequired && _piiGuard != null
                ? t with { Content = _piiGuard.Redact(t.Content).RedactedText }
                : t)
            .ToList();

        var knowledgeDtos = knowledgeEntries
            .Select(k => MapToKnowledgeDto(k) with { OfficialGuidanceEs = k.OfficialGuidanceEs })
            .ToList();

        var effectiveIssues = activeIssues != null && activeIssues.Count > 0
            ? activeIssues
            : CopilotPastedErrorParser.Parse(control.SanitizedPrompt, effectiveLanguage);

        var resolvedTarget = _llmOptions != null
            ? _llmOptions.CurrentValue.ResolveEffectiveTarget(
                configuredProviderKey,
                configuredModelName,
                configuredEndpointUrl,
                control.ActiveLlmMode)
            : (ProviderKey: configuredProviderKey ?? CopilotProviders.OpenAiCompatible,
               ModelName: configuredModelName,
               EndpointUrl: configuredEndpointUrl);

        return new CopilotPromptContext(
            CompanyId: companyId,
            UserId: userId,
            Username: username,
            ScreenKey: screenKey,
            ScreenTitle: resolvedTitle,
            UserPrompt: control.SanitizedPrompt,
            ActiveScreenErrors: effectiveIssues,
            ActiveUserPermissions: permissions,
            MatchingKnowledgeEntries: knowledgeDtos,
            TenantBusinessRules: businessRules,
            SystemPromptTemplate: systemPromptTemplate,
            Language: effectiveLanguage,
            ScreenMetadata: metadata,
            LiveOperationalMetrics: liveMetrics,
            AvailableModules: availableModules,
            RagHits: control.RagHits,
            ActiveLlmMode: control.ActiveLlmMode,
            ApprovedVisualGuideCode: control.GuideCode,
            ApprovedVisualGuideTitle: control.GuideTitle,
            IncludeTechnicalReferences: control.IncludeTechnicalReferences,
            ConversationHistory: sanitizedHistory,
            RewrittenQuery: control.RewrittenQuery,
            AllowRecordLevelLookup: control.AllowRecordLevelLookup,
            IsSuperAdmin: control.IsSuperAdmin,
            Roles: control.Roles,
            ConfiguredModelName: resolvedTarget.ModelName,
            ConfiguredEndpointUrl: resolvedTarget.EndpointUrl,
            ConfiguredProviderKey: resolvedTarget.ProviderKey,
            LiveSnapshot: liveSnapshot
        );
    }

    private static string ResolveAssistantDisplayName(string providerKey, bool isEnglish)
    {
        if (CopilotProviders.IsOpenAiCompatibleFamily(providerKey)
            || string.Equals(providerKey, CopilotProviders.Anthropic, StringComparison.OrdinalIgnoreCase)
            || string.Equals(providerKey, CopilotProviders.Gemini, StringComparison.OrdinalIgnoreCase))
        {
            return isEnglish ? "Vortex Smart Assistant" : "Asistente Inteligente Vortex";
        }
        return isEnglish ? "Vortex Assistant" : "Asistente Vortex";
    }
}
