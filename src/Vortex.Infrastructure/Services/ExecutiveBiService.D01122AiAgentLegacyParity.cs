using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.RegularExpressions;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Vortex.Application.Dtos;
using Vortex.Common.Results;
using Vortex.Domain.Entities;

namespace Vortex.Infrastructure.Services;

public partial class ExecutiveBiService
{
    private static readonly Regex DocumentCitationRegex = new(@"【\d+:\d+†[^】]+】", RegexOptions.Compiled);
    private static readonly Regex MultiSpacesRegex = new(@"[ \t]{2,}", RegexOptions.Compiled);
    private static readonly Regex SpaceBeforeNewlineRegex = new(@"\s+\r?\n", RegexOptions.Compiled);
    private static readonly Regex NewlineLeadingSpaceRegex = new(@"\r?\n\s+", RegexOptions.Compiled);

    public async Task<Result<AiAgentChatSessionDto>> CreateOrResumeAiAgentSessionLegacyAsync(
        int companyId,
        CreateOrResumeAiAgentSessionRequest request,
        string actor,
        CancellationToken ct = default)
    {
        if (companyId <= 0)
            return Result<AiAgentChatSessionDto>.Failure("Empresa requerida.");

        string cleanActor = string.IsNullOrWhiteSpace(actor) ? "SYSTEM" : actor.Trim();
        string origin = string.IsNullOrWhiteSpace(request.OriginScreen) ? "brwAgenteIA" : request.OriginScreen.Trim();

        AiAgentChatSessionRecord? session = null;
        if (!string.IsNullOrWhiteSpace(request.ThreadId))
        {
            string cleanThread = request.ThreadId.Trim();
            session = await _dbContext.AiAgentChatSessionRecords
                .Include(s => s.Messages.Where(m => !m.IsDeleted))
                .FirstOrDefaultAsync(s => s.CompanyId == companyId && !s.IsDeleted
                    && s.ThreadId == cleanThread && s.Status == "ACTIVO", ct);
        }

        if (session is null)
        {
            session = new AiAgentChatSessionRecord
            {
                CompanyId = companyId,
                Username = cleanActor,
                OriginScreen = origin,
                ThreadId = string.IsNullOrWhiteSpace(request.ThreadId)
                    ? $"thread_{Guid.NewGuid():N}"[..24]
                    : request.ThreadId.Trim(),
                AssistantId = "VORTEX-ORCHESTRATOR",
                Status = "ACTIVO",
                CreatedBy = cleanActor
            };
            _dbContext.AiAgentChatSessionRecords.Add(session);
            await _dbContext.SaveChangesAsync(ct);
        }

        return Result<AiAgentChatSessionDto>.Success(MapAiSessionDto(session));
    }

    public async Task<Result<AiAgentChatSessionDto>> GetAiAgentSessionMessagesLegacyAsync(
        int companyId,
        int sessionId,
        CancellationToken ct = default)
    {
        if (companyId <= 0)
            return Result<AiAgentChatSessionDto>.Failure("Empresa requerida.");

        var session = await _dbContext.AiAgentChatSessionRecords
            .AsNoTracking()
            .Include(s => s.Messages.Where(m => !m.IsDeleted))
            .FirstOrDefaultAsync(s => s.CompanyId == companyId && s.Id == sessionId && !s.IsDeleted, ct);

        return session is null
            ? Result<AiAgentChatSessionDto>.Failure("Sesión de chat no encontrada.", "NOT_FOUND")
            : Result<AiAgentChatSessionDto>.Success(MapAiSessionDto(session));
    }

    public async Task<Result<SendAiAgentMessageResponseDto>> SendAiAgentMessageLegacyAsync(
        int companyId,
        SendAiAgentMessageRequest request,
        string actor,
        CancellationToken ct = default)
    {
        if (companyId <= 0)
            return Result<SendAiAgentMessageResponseDto>.Failure("Empresa requerida.");
        if (string.IsNullOrWhiteSpace(request.MessageText))
            return Result<SendAiAgentMessageResponseDto>.Failure("El mensaje no puede estar vacío.");

        var session = await _dbContext.AiAgentChatSessionRecords
            .Include(s => s.Messages.Where(m => !m.IsDeleted))
            .FirstOrDefaultAsync(s => s.CompanyId == companyId && s.Id == request.SessionId && !s.IsDeleted, ct);
        if (session is null)
            return Result<SendAiAgentMessageResponseDto>.Failure("Sesión de chat no encontrada.", "NOT_FOUND");

        string cleanActor = string.IsNullOrWhiteSpace(actor) ? "SYSTEM" : actor.Trim();
        var userEntity = new AiAgentChatMessageRecord
        {
            CompanyId = companyId,
            ChatSessionId = session.Id,
            Role = "user",
            RawContent = request.MessageText.Trim(),
            CleanedContent = request.MessageText.Trim(),
            DirectiveType = "USER_PROMPT",
            AttachmentFileName = request.AttachmentFileName?.Trim(),
            AttachmentFileUrl = request.AttachmentFileUrl?.Trim(),
            Status = "ACTIVO",
            ActorUser = cleanActor,
            CreatedBy = cleanActor
        };
        _dbContext.AiAgentChatMessageRecords.Add(userEntity);

        string rawReply = string.IsNullOrWhiteSpace(request.SimulatedAssistantOutput)
            ? $"CONSULTA {request.MessageText.Trim()}"
            : request.SimulatedAssistantOutput.Trim();
        string cleanedRaw = rawReply.Replace("assistant: ", string.Empty, StringComparison.OrdinalIgnoreCase);

        (string directive, string finalReply) = ParseAndCleanAssistantDirective(cleanedRaw);

        var assistantEntity = new AiAgentChatMessageRecord
        {
            CompanyId = companyId,
            ChatSessionId = session.Id,
            Role = "assistant",
            RawContent = rawReply,
            CleanedContent = finalReply,
            DirectiveType = directive,
            Status = "ACTIVO",
            ActorUser = cleanActor,
            CreatedBy = cleanActor
        };
        _dbContext.AiAgentChatMessageRecords.Add(assistantEntity);
        await _dbContext.SaveChangesAsync(ct);

        var history = await _dbContext.AiAgentChatMessageRecords
            .AsNoTracking()
            .Where(m => m.CompanyId == companyId && m.ChatSessionId == session.Id && !m.IsDeleted)
            .OrderBy(m => m.Id)
            .Select(m => MapAiMessageDto(m))
            .ToListAsync(ct);

        return Result<SendAiAgentMessageResponseDto>.Success(new SendAiAgentMessageResponseDto(
            session.Id,
            MapAiMessageDto(userEntity),
            MapAiMessageDto(assistantEntity),
            history));
    }

    public async Task<Result<string>> ClearAiAgentChatSessionLegacyAsync(
        int companyId,
        int sessionId,
        string actor,
        CancellationToken ct = default)
    {
        if (companyId <= 0)
            return Result<string>.Failure("Empresa requerida.");

        var session = await _dbContext.AiAgentChatSessionRecords
            .Include(s => s.Messages.Where(m => !m.IsDeleted))
            .FirstOrDefaultAsync(s => s.CompanyId == companyId && s.Id == sessionId && !s.IsDeleted, ct);
        if (session is null)
            return Result<string>.Failure("Sesión de chat no encontrada.", "NOT_FOUND");

        string cleanActor = string.IsNullOrWhiteSpace(actor) ? "SYSTEM" : actor.Trim();
        var now = DateTime.UtcNow;

        foreach (var msg in session.Messages)
        {
            msg.IsDeleted = true;
            msg.Status = "INACTIVO";
            msg.DeletedBy = cleanActor;
            msg.DeletedAtUtc = now;
        }

        await _dbContext.SaveChangesAsync(ct);
        return Result<string>.Success("Historial de chat depurado.");
    }

    private static (string Directive, string CleanedText) ParseAndCleanAssistantDirective(string input)
    {
        if (input.StartsWith("ACCION VIBE WONRKING", StringComparison.Ordinal))
            return ("ACCION_DENIED", "FUNCION NO HABILITADA PARA ESTE USUARIO");

        if (input.StartsWith("MENSAJE-COMUN", StringComparison.Ordinal))
        {
            string val = input.Substring("MENSAJE-COMUN".Length)
                .Replace(".- [--", string.Empty, StringComparison.Ordinal)
                .Replace(" .- [--", string.Empty, StringComparison.Ordinal)
                .Replace("--]", string.Empty, StringComparison.Ordinal)
                .Replace(" --]", string.Empty, StringComparison.Ordinal);
            return ("MENSAJE-COMUN", CleanDocumentReferences(val));
        }

        if (input.StartsWith("CONSULTA", StringComparison.Ordinal))
            return ("CONSULTA", CleanDocumentReferences(input.Substring("CONSULTA".Length)));

        return ("STANDARD", CleanDocumentReferences(input));
    }

    private static string CleanDocumentReferences(string text)
    {
        if (string.IsNullOrWhiteSpace(text))
            return string.Empty;

        string cleaned = DocumentCitationRegex.Replace(text, string.Empty);
        cleaned = MultiSpacesRegex.Replace(cleaned, " ");
        cleaned = SpaceBeforeNewlineRegex.Replace(cleaned, "\n");
        cleaned = NewlineLeadingSpaceRegex.Replace(cleaned, "\n");
        return cleaned.Trim();
    }

    private static AiAgentChatSessionDto MapAiSessionDto(AiAgentChatSessionRecord session) => new(
        session.Id,
        session.CompanyId,
        session.OriginScreen,
        session.ThreadId,
        session.Status,
        session.Messages.OrderBy(m => m.Id).Select(MapAiMessageDto).ToList());

    private static AiAgentChatMessageDto MapAiMessageDto(AiAgentChatMessageRecord m) => new(
        m.Id,
        m.ChatSessionId,
        m.Role,
        m.RawContent,
        m.CleanedContent,
        m.DirectiveType,
        m.AttachmentFileName,
        m.AttachmentFileUrl,
        m.CreatedAtUtc,
        m.ActorUser);
}
