using System;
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
    private static readonly string[] SpanishMarkers =
    [
        " el ", " la ", " los ", " las ", " de ", " del ", " para ", " con ", " por ",
        " campo ", " debe ", " validar ", " verificar ", " factura ", " operador ", " unidad ",
        " captura ", " correo ", " codigo ", " código ", " permiso ", " empresa "
    ];

    public async Task<Result<bool>> SubmitCompanyLlmAuditAsync(
        int companyId,
        int executiveUserId,
        SubmitCompanyLlmAuditRequestDto request,
        CancellationToken cancellationToken = default)
    {
        var session = await _context.SupportChatSessions
            .IgnoreQueryFilters()
            .FirstOrDefaultAsync(s => !s.IsDeleted && (companyId <= 0 || s.CompanyId == companyId) && s.Id == request.SessionId, cancellationToken);

        if (session == null)
            return Result<bool>.Failure("No se encontró la sesión de soporte.");

        session.CompanyLlmQualityRating = request.LlmQualityRating;
        session.CompanyLlmEvaluationTag = request.EvaluationTag;
        session.CompanyLlmAuditNotes = request.AuditNotes;
        session.AuditedByExecutiveUserId = executiveUserId;
        session.CompanyAuditedAtUtc = DateTime.UtcNow;

        string? primaryAnswer = FirstNonBlank(
            request.CorrectedOfficialAnswer,
            request.CorrectedOfficialAnswerEs,
            request.CorrectedOfficialAnswerEn);

        if (request.MessageId.HasValue)
        {
            var msg = await _context.SupportChatMessages
                .IgnoreQueryFilters()
                .FirstOrDefaultAsync(
                    m => !m.IsDeleted && m.CompanyId == session.CompanyId && m.SessionId == session.Id && m.Id == request.MessageId.Value,
                    cancellationToken);

            if (msg != null)
            {
                msg.CompanyMessageGrade = request.LlmQualityRating;
                msg.CompanyDiagnosticTag = request.EvaluationTag;
                msg.CorrectedOfficialAnswer = primaryAnswer;
            }
        }

        bool correctionSaved = false;
        if (primaryAnswer != null)
        {
            string patternSummary = string.IsNullOrWhiteSpace(request.QuestionPattern)
                ? session.Subject
                : request.QuestionPattern.Trim();

            var (guidanceEs, guidanceEn) = ResolveBilingualGuidance(
                request.CorrectedOfficialAnswer,
                request.CorrectedOfficialAnswerEs,
                request.CorrectedOfficialAnswerEn,
                session.ScreenKey,
                patternSummary);

            ScreenKnowledgeEntry? existingOverride = null;
            if (request.MessageId.HasValue)
            {
                existingOverride = await _context.ScreenKnowledgeEntries
                    .FirstOrDefaultAsync(
                        k => k.CompanyId == session.CompanyId
                             && k.ScreenKey == session.ScreenKey
                             && k.IsCompanyVerifiedOverride
                             && k.SourceAuditedMessageId == request.MessageId.Value,
                        cancellationToken);
            }

            if (existingOverride != null)
            {
                existingOverride.OfficialGuidanceEs = guidanceEs;
                existingOverride.OfficialGuidanceEn = guidanceEn;
                existingOverride.QuestionPattern = patternSummary;
                existingOverride.UpdatedAtUtc = DateTime.UtcNow;
                existingOverride.UpdatedBy = $"EXECUTIVE_{executiveUserId}";
            }
            else
            {
                string topicCode = await BuildUniqueCorrectionTopicCodeAsync(
                    session.CompanyId, session.ScreenKey, session.Id, request.MessageId, cancellationToken);

                var newKnowledge = new ScreenKnowledgeEntry
                {
                    CompanyId = session.CompanyId,
                    ScreenKey = session.ScreenKey,
                    Domain = session.ScreenKey.Split('.').FirstOrDefault() ?? "General",
                    TopicCode = topicCode,
                    QuestionPattern = patternSummary,
                    OfficialGuidanceEs = guidanceEs,
                    OfficialGuidanceEn = guidanceEn,
                    RequiredFieldsChecklistJson = "[]",
                    CommonValidationFixesJson = "[]",
                    SourceAuditedMessageId = request.MessageId,
                    IsCompanyVerifiedOverride = true,
                    IsActive = true,
                    CreatedAtUtc = DateTime.UtcNow,
                    CreatedBy = $"EXECUTIVE_{executiveUserId}"
                };
                await _context.ScreenKnowledgeEntries.AddAsync(newKnowledge, cancellationToken);
            }

            correctionSaved = true;
        }

        await _context.SaveChangesAsync(cancellationToken);

        if (correctionSaved && _ragKnowledgeService != null)
        {
            await _ragKnowledgeService.ReindexAsync(session.CompanyId, $"EXECUTIVE_{executiveUserId}", cancellationToken);
        }

        return Result<bool>.Success(true);
    }

    private async Task<string> BuildUniqueCorrectionTopicCodeAsync(
        int companyId,
        string screenKey,
        int sessionId,
        int? messageId,
        CancellationToken ct)
    {
        string candidate = messageId.HasValue
            ? $"COMPANY_AUDIT_CORRECTION_MSG_{messageId.Value}"
            : $"COMPANY_AUDIT_CORRECTION_SES_{sessionId}_{DateTime.UtcNow:yyyyMMddHHmmssfff}";

        bool exists = await _context.ScreenKnowledgeEntries
            .AsNoTracking()
            .AnyAsync(k => k.CompanyId == companyId && k.ScreenKey == screenKey && k.TopicCode == candidate, ct);

        return exists
            ? $"{candidate}_{Guid.NewGuid().ToString("N")[..6].ToUpperInvariant()}"
            : candidate;
    }

    private static (string GuidanceEs, string GuidanceEn) ResolveBilingualGuidance(
        string? rawUnified,
        string? rawEs,
        string? rawEn,
        string screenKey,
        string patternSummary)
    {
        string? cleanEs = string.IsNullOrWhiteSpace(rawEs) ? null : rawEs.Trim();
        string? cleanEn = string.IsNullOrWhiteSpace(rawEn) ? null : rawEn.Trim();

        if (cleanEs != null && cleanEn != null)
            return (TruncateMax(cleanEs, 2400), TruncateMax(cleanEn, 2400));

        string single = (cleanEs ?? cleanEn ?? rawUnified ?? string.Empty).Trim();
        bool isSpanish = cleanEs != null || (cleanEn == null && LooksSpanish(single));

        if (isSpanish)
        {
            string framedEn = $"[Verified company policy ({screenKey}) — Topic: {patternSummary}] Official Spanish guidance: {single}";
            return (TruncateMax(single, 2400), TruncateMax(framedEn, 2400));
        }

        string framedEs = $"[Criterio oficial verificado ({screenKey}) — Tema: {patternSummary}] Referencia oficial en inglés: {single}";
        return (TruncateMax(framedEs, 2400), TruncateMax(single, 2400));
    }

    private static string TruncateMax(string value, int maxLength) =>
        value.Length <= maxLength ? value : value[..maxLength];

    private static bool LooksSpanish(string text)
    {
        if (string.IsNullOrWhiteSpace(text)) return true;
        foreach (char ch in text)
        {
            if (ch is 'á' or 'é' or 'í' or 'ó' or 'ú' or 'ñ' or 'ü' or 'Á' or 'É' or 'Í' or 'Ó' or 'Ú' or 'Ñ' or '¿' or '¡')
                return true;
        }
        string padded = $" {text.ToLowerInvariant()} ";
        return SpanishMarkers.Any(m => padded.Contains(m, StringComparison.Ordinal));
    }

    private static string? FirstNonBlank(params string?[] candidates)
    {
        foreach (var c in candidates)
        {
            if (!string.IsNullOrWhiteSpace(c)) return c.Trim();
        }
        return null;
    }
}
