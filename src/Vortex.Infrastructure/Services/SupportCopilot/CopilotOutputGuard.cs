using System;
using System.Linq;
using System.Text.RegularExpressions;

namespace Vortex.Infrastructure.Services.SupportCopilot;

public sealed record CopilotOutputGuardResult(
    bool IsSafe,
    bool ShouldFallbackToRuleEngine,
    string SanitizedText,
    string? ViolationReason);

/// <summary>
/// Deterministic post-generation guardrail for LLM Copilot replies.
/// Prevents internal tool names, database jargon, architecture terms, pseudo-commands,
/// and mid-sentence truncated completions from reaching end users.
/// </summary>
public static class CopilotOutputGuard
{
    private static readonly Regex InternalToolLeakRegex = new(
        @"\b(vortex_[a-z0-9_]+|usp_[a-zA-Z0-9_]+|stp_[a-zA-Z0-9_]+|tool_calls?|function_call)\b",
        RegexOptions.IgnoreCase | RegexOptions.Compiled);

    private static readonly Regex AlwaysBlockedSqlAndArchRegex = new(
        @"\b(PGVECTOR|HNSW|Stored\s+Procedure|sql\s+table|database\s+tables?|e_[A-Z][a-zA-Z0-9_]+)\b",
        RegexOptions.IgnoreCase | RegexOptions.Compiled);

    private static readonly Regex CodeFenceCommandRegex = new(
        @"```(?:bash|sh|shell|sql|json|powershell|ps1|cmd|cli)\b",
        RegexOptions.IgnoreCase | RegexOptions.Compiled);

    private static readonly Regex TechnicalJargonRegex = new(
        @"\b(RAG|PGVECTOR|HNSW|Fase\s+\d+|Phase\s+\d+|stp_[a-zA-Z0-9_]+|usp_[a-zA-Z0-9_]+|Stored\s+Procedure)\b",
        RegexOptions.IgnoreCase | RegexOptions.Compiled);

    private static readonly Regex DatabaseJargonRegex = new(
        @"\b(tablas?\s+de\s+[a-záéíóúñ]+|database\s+tables?|sql\s+table|base\s+de\s+datos|usar\s+el\s+siguiente\s+comando|use\s+the\s+following\s+command)\b",
        RegexOptions.IgnoreCase | RegexOptions.Compiled);

    private static readonly Regex EchoedCitationBracketTagRegex = new(
        @"(?<!\[)\[(?:Operational\s+Policy|Pol[ií]tica\s+Operativa|Verified\s+Source|Fuente\s+Verificada|Regla\s+Global[^\]\r\n]*|Regla\s+Empresa[^\]\r\n]*|Base\s+Auditada[^\]\r\n]*|Manifiesto[^\]\r\n]*|Guide|Gu[ií]a)\](?!\])\s*",
        RegexOptions.IgnoreCase | RegexOptions.Compiled);

    private static readonly Regex MultiSpaceInlineRegex = new(
        @"[ \t]{2,}",
        RegexOptions.Compiled);

    private static readonly Regex TrailingIncompleteColonRegex = new(
        @"[^\n]*:\s*$",
        RegexOptions.Compiled);

    public static CopilotOutputGuardResult Evaluate(
        string? rawText,
        string? finishReason,
        bool includeTechnicalReferences,
        bool isEnglish)
    {
        if (string.IsNullOrWhiteSpace(rawText))
        {
            return new CopilotOutputGuardResult(false, true, string.Empty, "EMPTY_OUTPUT");
        }

        string text = rawText.Trim();

        if (InternalToolLeakRegex.IsMatch(text))
        {
            return new CopilotOutputGuardResult(
                false, true, string.Empty, "INTERNAL_TOOL_NAME_LEAK");
        }

        if (AlwaysBlockedSqlAndArchRegex.IsMatch(text))
        {
            return new CopilotOutputGuardResult(
                false, true, string.Empty, "INTERNAL_SQL_ARCHITECTURE_LEAK");
        }

        if (!includeTechnicalReferences && CodeFenceCommandRegex.IsMatch(text))
        {
            return new CopilotOutputGuardResult(
                false, true, string.Empty, "PSEUDO_COMMAND_CODE_FENCE_LEAK");
        }

        if (!includeTechnicalReferences && DatabaseJargonRegex.IsMatch(text))
        {
            return new CopilotOutputGuardResult(
                false, true, string.Empty, "DATABASE_OR_COMMAND_JARGON_LEAK");
        }

        if (!includeTechnicalReferences && TechnicalJargonRegex.IsMatch(text))
        {
            return new CopilotOutputGuardResult(
                false, true, string.Empty, "INTERNAL_ARCHITECTURE_JARGON_LEAK");
        }

        bool wasTruncated = string.Equals(finishReason, "length", StringComparison.OrdinalIgnoreCase);
        if (wasTruncated || TrailingIncompleteColonRegex.IsMatch(text))
        {
            string trimmed = TrimToLastCompleteSentence(text);
            if (string.IsNullOrWhiteSpace(trimmed))
            {
                return new CopilotOutputGuardResult(
                    false, true, string.Empty, "TRUNCATED_WITHOUT_COMPLETE_SENTENCE");
            }
            text = trimmed;
        }

        text = StripEchoedCitationTags(text);

        if (string.IsNullOrWhiteSpace(text))
        {
            return new CopilotOutputGuardResult(
                false, true, string.Empty, "EMPTY_AFTER_SANITIZATION");
        }

        return new CopilotOutputGuardResult(true, false, text, null);
    }

    public static string StripEchoedCitationTags(string text)
    {
        if (string.IsNullOrWhiteSpace(text)) return string.Empty;
        string cleaned = EchoedCitationBracketTagRegex.Replace(text, string.Empty);
        var lines = cleaned.Split('\n')
            .Select(line => MultiSpaceInlineRegex.Replace(line.TrimEnd(), " "))
            .Select(line => line.StartsWith("- ", StringComparison.Ordinal) || line.StartsWith("* ", StringComparison.Ordinal)
                ? line
                : line.TrimStart());
        return string.Join('\n', lines).Trim();
    }

    public static string TrimToLastCompleteSentence(string text)
    {
        if (string.IsNullOrWhiteSpace(text)) return string.Empty;

        string cleaned = text.Trim();
        var lines = cleaned.Split('\n').ToList();
        while (lines.Count > 0 && lines[^1].TrimEnd().EndsWith(':'))
        {
            lines.RemoveAt(lines.Count - 1);
        }

        cleaned = string.Join('\n', lines).Trim();
        if (cleaned.Length == 0) return string.Empty;

        char lastChar = cleaned[^1];
        if (lastChar is '.' or '!' or '?' or ']')
            return cleaned;

        int lastDot = cleaned.LastIndexOf('.');
        int lastBang = cleaned.LastIndexOf('!');
        int lastQuestion = cleaned.LastIndexOf('?');
        int cutIndex = Math.Max(lastDot, Math.Max(lastBang, lastQuestion));
        if (cutIndex >= 15)
        {
            return cleaned[..(cutIndex + 1)].Trim();
        }

        return string.Empty;
    }
}
