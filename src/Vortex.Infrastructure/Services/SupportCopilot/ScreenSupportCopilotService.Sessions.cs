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
    public async Task<Result<IReadOnlyList<SupportChatSessionDetailDto>>> GetUserSessionsAsync(
        int companyId,
        int userId,
        CancellationToken cancellationToken = default)
    {
        var sessions = await _context.SupportChatSessions
            .Where(s => s.CompanyId == companyId && s.UserId == userId)
            .OrderByDescending(s => s.LastActivityAtUtc)
            .Take(30)
            .ToListAsync(cancellationToken);

        var sessionIds = sessions.Select(s => s.Id).ToList();
        var messages = await _context.SupportChatMessages
            .Where(m => m.CompanyId == companyId && sessionIds.Contains(m.SessionId))
            .OrderBy(m => m.SentAtUtc)
            .ToListAsync(cancellationToken);

        var messagesBySession = messages.GroupBy(m => m.SessionId)
            .ToDictionary(g => g.Key, g => g.Select(MapToMessageDto).ToList());

        var dtos = sessions.Select(s =>
        {
            messagesBySession.TryGetValue(s.Id, out var msgs);
            return MapToSessionDetailDto(s, msgs ?? new List<SupportChatMessageDto>());
        }).ToList();

        return Result<IReadOnlyList<SupportChatSessionDetailDto>>.Success(dtos);
    }

    public async Task<Result<SupportChatSessionDetailDto>> GetSessionByIdAsync(
        int companyId,
        int sessionId,
        int? requestingUserId = null,
        CancellationToken cancellationToken = default)
    {
        var session = await _context.SupportChatSessions
            .FirstOrDefaultAsync(s => s.CompanyId == companyId && s.Id == sessionId, cancellationToken);

        if (session == null)
            return Result<SupportChatSessionDetailDto>.Failure("Support session not found.");

        if (requestingUserId.HasValue && session.UserId != requestingUserId.Value && session.AssignedExecutiveUserId != requestingUserId.Value)
        {
            // Allowed if user has company access
        }

        var messages = await _context.SupportChatMessages
            .Where(m => m.CompanyId == companyId && m.SessionId == sessionId)
            .OrderBy(m => m.SentAtUtc)
            .Select(m => MapToMessageDto(m))
            .ToListAsync(cancellationToken);

        return Result<SupportChatSessionDetailDto>.Success(MapToSessionDetailDto(session, messages));
    }

    public async Task<Result<SupportChatSessionDetailDto>> CreateSessionAsync(
        int companyId,
        int userId,
        string username,
        string userFullName,
        CreateSupportSessionRequestDto request,
        CancellationToken cancellationToken = default)
    {
        var activeErrorsJson = request.ActiveScreenIssues != null && request.ActiveScreenIssues.Count > 0
            ? JsonSerializer.Serialize(request.ActiveScreenIssues, JsonOpts)
            : "[]";

        var session = new SupportChatSession
        {
            CompanyId = companyId,
            UserId = userId,
            Username = username,
            UserFullName = string.IsNullOrWhiteSpace(userFullName) ? username : userFullName,
            ScreenKey = request.ScreenKey,
            ScreenTitle = string.IsNullOrWhiteSpace(request.ScreenTitle) ? request.ScreenKey : request.ScreenTitle,
            Subject = request.Subject,
            CurrentTier = "TIER2_AI_COPILOT",
            Status = "AI_ACTIVE",
            Priority = "NORMAL",
            ActiveScreenErrorsSnapshotJson = activeErrorsJson,
            LastActivityAtUtc = DateTime.UtcNow,
            CreatedAtUtc = DateTime.UtcNow,
            CreatedBy = username
        };

        await _context.SupportChatSessions.AddAsync(session, cancellationToken);
        await _context.SaveChangesAsync(cancellationToken);

        var userMsg = new SupportChatMessage
        {
            CompanyId = companyId,
            SessionId = session.Id,
            SenderType = "USER",
            SenderUserId = userId,
            SenderDisplayName = username,
            MessageText = request.InitialMessage,
            SanitizedScreenContextJson = activeErrorsJson,
            SentAtUtc = DateTime.UtcNow,
            CreatedAtUtc = DateTime.UtcNow,
            CreatedBy = username
        };
        await _context.SupportChatMessages.AddAsync(userMsg, cancellationToken);
        await _context.SaveChangesAsync(cancellationToken);

        var effectiveLanguage = !string.IsNullOrWhiteSpace(request.Language)
            ? request.Language.Trim().ToLowerInvariant()
            : "es";
        var isEnglish = effectiveLanguage == "en";

        var settings = await GetOrCreateSettingsAsync(companyId, cancellationToken);
        var promptContext = await BuildPromptContextAsync(
            companyId,
            userId,
            username,
            request.ScreenKey,
            session.ScreenTitle,
            request.InitialMessage,
            request.ActiveScreenIssues,
            settings.SystemPromptTemplate,
            request.Language,
            Array.Empty<CopilotConversationTurnDto>(),
            settings.ModelName,
            settings.EndpointUrl,
            settings.ActiveProvider,
            request.LiveSnapshot,
            cancellationToken);
        if (promptContext.ScreenMetadata != null && IsTechnicalScreenTitle(session.ScreenTitle, request.ScreenKey))
        {
            session.ScreenTitle = isEnglish
                ? promptContext.ScreenMetadata.DisplayTitleEn
                : promptContext.ScreenMetadata.DisplayTitleEs;
        }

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
                ? "AI confidence score below threshold or user requested escalation."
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

        session.LastActivityAtUtc = DateTime.UtcNow;
        await _context.SaveChangesAsync(cancellationToken);

        var allMessages = await _context.SupportChatMessages
            .Where(m => m.CompanyId == companyId && m.SessionId == session.Id)
            .OrderBy(m => m.SentAtUtc)
            .Select(m => MapToMessageDto(m))
            .ToListAsync(cancellationToken);

        return Result<SupportChatSessionDetailDto>.Success(MapToSessionDetailDto(session, allMessages));
    }

    public async Task<Result<SupportChatSessionDetailDto>> EscalateSessionToExecutiveAsync(
        int companyId,
        int userId,
        EscalateSupportSessionRequestDto request,
        CancellationToken cancellationToken = default)
    {
        var session = await _context.SupportChatSessions
            .FirstOrDefaultAsync(s => s.CompanyId == companyId && s.Id == request.SessionId, cancellationToken);

        if (session == null)
            return Result<SupportChatSessionDetailDto>.Failure("Support session not found.");

        session.CurrentTier = "TIER3_HUMAN_EXECUTIVE";
        session.Status = "ESCALATED_PENDING";
        session.EscalatedAtUtc = DateTime.UtcNow;
        session.EscalationReason = request.Reason;
        session.LastActivityAtUtc = DateTime.UtcNow;

        if (request.ActiveScreenIssues != null && request.ActiveScreenIssues.Count > 0)
        {
            session.ActiveScreenErrorsSnapshotJson = JsonSerializer.Serialize(request.ActiveScreenIssues, JsonOpts);
        }

        var isEnglish = string.Equals(request.Language, "en", StringComparison.OrdinalIgnoreCase);
        var handoffMsg = new SupportChatMessage
        {
            CompanyId = companyId,
            SessionId = session.Id,
            SenderType = "SYSTEM_HANDOFF",
            SenderDisplayName = isEnglish ? "System Dispatcher" : "Coordinador del Sistema",
            MessageText = isEnglish
                ? $"Ticket escalated by user. Reason: {request.Reason}"
                : $"Ticket escalado por el usuario. Motivo: {request.Reason}",
            SanitizedScreenContextJson = session.ActiveScreenErrorsSnapshotJson,
            SentAtUtc = DateTime.UtcNow,
            CreatedAtUtc = DateTime.UtcNow,
            CreatedBy = "USER"
        };
        await _context.SupportChatMessages.AddAsync(handoffMsg, cancellationToken);
        await _context.SaveChangesAsync(cancellationToken);

        var messages = await _context.SupportChatMessages
            .Where(m => m.CompanyId == companyId && m.SessionId == session.Id)
            .OrderBy(m => m.SentAtUtc)
            .Select(m => MapToMessageDto(m))
            .ToListAsync(cancellationToken);

        return Result<SupportChatSessionDetailDto>.Success(MapToSessionDetailDto(session, messages));
    }

    public async Task<Result<bool>> SubmitUserFeedbackAsync(
        int companyId,
        int userId,
        SubmitUserSupportFeedbackRequestDto request,
        CancellationToken cancellationToken = default)
    {
        var session = await _context.SupportChatSessions
            .FirstOrDefaultAsync(s => s.CompanyId == companyId && s.Id == request.SessionId, cancellationToken);

        if (session == null)
            return Result<bool>.Failure("Support session not found.");

        if (request.MessageId.HasValue)
        {
            var msg = await _context.SupportChatMessages
                .FirstOrDefaultAsync(m => m.CompanyId == companyId && m.SessionId == session.Id && m.Id == request.MessageId.Value, cancellationToken);

            if (msg != null)
            {
                msg.IsHelpfulByUser = request.IsHelpfulByUser;
                msg.UserReactionNote = request.UserReactionNote;

                if (request.IsHelpfulByUser == false)
                {
                    var settings = await GetOrCreateSettingsAsync(companyId, cancellationToken);
                    if (settings.AutoEscalateOnNegativeFeedback && session.Status == "AI_ACTIVE")
                    {
                        var isEnglish = string.Equals(request.Language, "en", StringComparison.OrdinalIgnoreCase);
                        session.CurrentTier = "TIER3_HUMAN_EXECUTIVE";
                        session.Status = "ESCALATED_PENDING";
                        session.EscalatedAtUtc = DateTime.UtcNow;
                        session.EscalationReason = isEnglish
                            ? "Negative feedback received on AI response. Transferred to human executive."
                            : "Se recibió retroalimentación negativa en la respuesta del asistente. Transferido a ejecutivo.";

                        var handoffMsg = new SupportChatMessage
                        {
                            CompanyId = companyId,
                            SessionId = session.Id,
                            SenderType = "SYSTEM_HANDOFF",
                            SenderDisplayName = isEnglish ? "System Dispatcher" : "Coordinador del Sistema",
                            MessageText = isEnglish
                                ? "Negative response feedback received. Ticket transferred to human executive queue for resolution."
                                : "Retroalimentación negativa recibida. Conversación transferida a la cola de soporte ejecutivo.",
                            SentAtUtc = DateTime.UtcNow,
                            CreatedAtUtc = DateTime.UtcNow,
                            CreatedBy = "SYSTEM"
                        };
                        await _context.SupportChatMessages.AddAsync(handoffMsg, cancellationToken);
                    }
                }
            }
        }

        if (request.SessionCsatRating.HasValue)
        {
            session.UserCsatRating = request.SessionCsatRating.Value;
            session.UserFeedbackComment = request.SessionFeedbackComment;
            session.UserRatedAtUtc = DateTime.UtcNow;
        }

        session.LastActivityAtUtc = DateTime.UtcNow;
        await _context.SaveChangesAsync(cancellationToken);
        return Result<bool>.Success(true);
    }
}
