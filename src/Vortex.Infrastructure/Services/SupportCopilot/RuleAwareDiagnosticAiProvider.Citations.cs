using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using Vortex.Application.Features.ScreenControl.DTOs;
using Vortex.Application.Features.SupportCopilot;

namespace Vortex.Infrastructure.Services.SupportCopilot;

public partial class RuleAwareDiagnosticAiProvider
{
    private static void AppendRagCitationsAndVisualActions(StringBuilder sb, CopilotPromptContext context, bool isEnglish)
    {
        var queryTokens = NormalizeForMatch(!string.IsNullOrWhiteSpace(context.RewrittenQuery) ? context.RewrittenQuery : context.UserPrompt ?? string.Empty)
            .Split(new[] { ' ', ',', '.', '?', '!', ':', ';', '_', '-' }, StringSplitOptions.RemoveEmptyEntries)
            .Where(t => t.Length >= 3)
            .ToArray();

        var relevantHits = (context.RagHits ?? Array.Empty<RagChunkHitDto>())
            .Where(h => h.LexicalScore > 0d || h.VectorScore >= 0.62d)
            .OrderByDescending(h => string.Equals(h.ScreenKey, context.ScreenKey, StringComparison.OrdinalIgnoreCase))
            .ThenByDescending(h => IsRuleOrAuditedMatch(h, queryTokens))
            .ThenByDescending(h => h.Score)
            .Take(4)
            .ToList();

        if (relevantHits.Count > 0)
        {
            sb.AppendLine();
            sb.AppendLine(isEnglish ? "**Relevant operational guidance:**" : "**Guía y políticas relevantes:**");
            foreach (var hit in relevantHits)
            {
                string rawSummary = isEnglish ? hit.ContentEn : hit.ContentEs;
                string summary = CleanHumanSummary(rawSummary);
                if (summary.Length > 240) summary = summary[..240] + "...";

                string title = CleanHumanTitle(isEnglish ? hit.TitleEn : hit.TitleEs, isEnglish);
                bool showCode = context.IncludeTechnicalReferences
                    && (string.Equals(hit.SourceType, "BUSINESS_RULE", StringComparison.OrdinalIgnoreCase)
                        || string.Equals(hit.SourceType, "AUDITED_KNOWLEDGE", StringComparison.OrdinalIgnoreCase));

                if (showCode) sb.AppendLine($"- **{title}** ({hit.SourceKey}): {summary}");
                else sb.AppendLine($"- **{title}:** {summary}");

                string shortTitle = title.Split(" · ", StringSplitOptions.TrimEntries)[0];
                string? preferredHint = isEnglish && !string.IsNullOrWhiteSpace(hit.UiActionHintEn) ? hit.UiActionHintEn : null;
                string localizedHint = preferredHint ?? LocalizeUiActionHint(hit.UiActionHint, shortTitle, isEnglish);
                if (!string.IsNullOrWhiteSpace(localizedHint)
                    && IsUiHintAccessible(localizedHint, context.AvailableModules)
                    && !sb.ToString().Contains(localizedHint, StringComparison.Ordinal))
                    sb.AppendLine(localizedHint);
            }
        }

        if (!string.IsNullOrWhiteSpace(context.ApprovedVisualGuideCode) && !sb.ToString().Contains(context.ApprovedVisualGuideCode, StringComparison.Ordinal))
        {
            sb.AppendLine();
            sb.AppendLine($"[[UI_GUIDE:{context.ApprovedVisualGuideCode}|{(isEnglish ? "Open Visual Guide" : "Ver Guía Visual Interactiva")}]]");
        }
    }

    private static bool IsAuthoritativePermissionsIntent(string normPrompt)
    {
        return MatchesAny(normPrompt, "permiso", "permission", "mis accesos", "my access", "mi rol", "my role");
    }

    private static bool IsUiHintAccessible(string hint, IReadOnlyList<CopilotNavigationSuggestionDto>? availableModules)
    {
        const string navPrefix = "[[UI_NAV:";
        if (!hint.StartsWith(navPrefix, StringComparison.OrdinalIgnoreCase))
            return true;
        if (availableModules == null || availableModules.Count == 0)
            return false;
        int pipeIdx = hint.IndexOf('|');
        int endIdx = pipeIdx > 0 ? pipeIdx : hint.IndexOf("]]", StringComparison.Ordinal);
        if (endIdx <= navPrefix.Length)
            return false;
        string targetKey = hint.Substring(navPrefix.Length, endIdx - navPrefix.Length).Trim();
        return availableModules.Any(m => string.Equals(m.RouteKey, targetKey, StringComparison.OrdinalIgnoreCase));
    }

    private static bool IsRuleOrAuditedMatch(RagChunkHitDto hit, string[] queryTokens)
    {
        bool isRuleOrAudited = string.Equals(hit.SourceType, "BUSINESS_RULE", StringComparison.OrdinalIgnoreCase)
            || string.Equals(hit.SourceType, "AUDITED_KNOWLEDGE", StringComparison.OrdinalIgnoreCase);
        if (!isRuleOrAudited) return false;
        if (queryTokens.Length == 0) return true;
        string haystack = NormalizeForMatch($"{hit.SourceKey} {hit.TitleEs} {hit.TitleEn} {hit.ContentEs} {hit.ContentEn}");
        return queryTokens.Any(t => haystack.Contains(t, StringComparison.Ordinal));
    }

    private static string LocalizeUiActionHint(string? hint, string localizedTitle, bool isEnglish)
    {
        if (string.IsNullOrWhiteSpace(hint) || !isEnglish) return hint ?? string.Empty;
        int pipeIdx = hint.IndexOf('|');
        if (pipeIdx > 0 && hint.EndsWith("]]", StringComparison.Ordinal))
        {
            string prefix = hint[..(pipeIdx + 1)];
            if (prefix.StartsWith("[[UI_NAV:", StringComparison.OrdinalIgnoreCase))
                return $"{prefix}Go to {localizedTitle}]]";
            if (prefix.StartsWith("[[UI_FOCUS:", StringComparison.OrdinalIgnoreCase))
                return $"{prefix}Focus {localizedTitle}]]";
            if (prefix.StartsWith("[[UI_GUIDE:", StringComparison.OrdinalIgnoreCase))
                return $"{prefix}Open {localizedTitle}]]";
        }
        return hint
            .Replace("|Ir a ", "|Go to ", StringComparison.Ordinal)
            .Replace("|Enfocar ", "|Focus ", StringComparison.Ordinal)
            .Replace("|Abrir Guía Visual", "|Open Visual Guide", StringComparison.Ordinal);
    }

    private static string CleanHumanTitle(string rawTitle, bool isEnglish)
    {
        if (string.IsNullOrWhiteSpace(rawTitle)) return isEnglish ? "Information" : "Información";
        string clean = rawTitle.Trim();
        foreach (var prefix in new[] { "Conocimiento Verificado · ", "Verified Knowledge · ", "Regla ", "Rule ", "Campo ", "Field " })
            if (clean.StartsWith(prefix, StringComparison.OrdinalIgnoreCase)) clean = clean[prefix.Length..].Trim();
        int parenIdx = clean.LastIndexOf(" (", StringComparison.Ordinal);
        if (parenIdx > 2 && clean.EndsWith(')'))
        {
            string inner = clean.Substring(parenIdx + 2, clean.Length - parenIdx - 3);
            if (inner.Length >= 2 && inner.All(c => char.IsUpper(c) || char.IsDigit(c) || c == '_'))
                clean = clean[..parenIdx].Trim();
        }
        return clean;
    }

    private static string CleanHumanSummary(string raw) =>
        string.IsNullOrWhiteSpace(raw) ? string.Empty : raw.Replace("..", ".", StringComparison.Ordinal).Trim();
}
