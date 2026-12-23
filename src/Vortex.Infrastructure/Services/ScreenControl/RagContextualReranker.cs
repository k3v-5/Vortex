using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using Vortex.Application.Features.ScreenControl.DTOs;

namespace Vortex.Infrastructure.Services.ScreenControl;

public sealed record RagGroundingResult(
    bool IsGrounded,
    double TopRerankScore,
    string Reason,
    IReadOnlyList<RagChunkHitDto> Hits);

/// <summary>
/// Stage-2 deterministic contextual reranker and groundedness abstention gate.
/// Boosts active screen hits, tenant-verified overrides, authoritative source types,
/// and domain token overlap while filtering low-signal cross-screen noise.
/// </summary>
public static class RagContextualReranker
{
    public const double MinGroundedVectorScore = 0.52d;
    public const double MinGroundedLexicalScore = 0.12d;
    public const double MinCrossScreenVectorScore = 0.65d;

    private static readonly HashSet<string> GenericQueryStopWords = new(StringComparer.OrdinalIgnoreCase)
    {
        "politica", "politicas", "regla", "reglas", "norma", "normas", "interna", "interno",
        "empresa", "cual", "como", "cuando", "donde", "quien", "para", "sobre", "este", "esta",
        "estos", "estas", "pantalla", "modulo", "aplica", "aplican", "funcion", "funciona",
        "puedo", "debo", "tengo", "necesito", "quiero", "dime", "explica", "revisar", "datos",
        "pasos", "favor", "sistema", "vortex", "policy", "policies", "rule", "rules", "internal",
        "company", "screen", "module", "what", "when", "where", "which", "does", "apply",
        "applies", "about", "this", "that", "from", "with", "have", "need", "should", "must"
    };

    public static RagGroundingResult RerankAndEvaluate(
        IReadOnlyList<RagChunkHitDto> candidates,
        string query,
        string? activeScreenKey,
        int companyId,
        int maxResults = 5,
        bool enableAbstentionGate = true)
    {
        if (candidates == null || candidates.Count == 0)
        {
            return new RagGroundingResult(false, 0d, "NO_CANDIDATES", Array.Empty<RagChunkHitDto>());
        }

        string active = activeScreenKey?.Trim() ?? string.Empty;
        var queryTokens = ExtractMeaningfulTokens(query);

        var scored = candidates
            .Select(hit =>
            {
                bool isActiveScreen = !string.IsNullOrWhiteSpace(active)
                    && string.Equals(hit.ScreenKey, active, StringComparison.OrdinalIgnoreCase);
                bool isTenantOverride = companyId > 0 && hit.CompanyId == companyId;
                double sourceBoost = ResolveSourceTypeBoost(hit.SourceType);
                double tokenOverlap = ComputeTokenOverlap(hit, queryTokens);

                // Base relevance signal normalized onto [0..1+] scale
                double semanticSignal = Math.Max(hit.VectorScore, hit.LexicalScore * 0.85d);
                double rerankScore = semanticSignal;
                if (isActiveScreen) rerankScore *= 1.45d;
                if (isTenantOverride) rerankScore *= 1.25d;
                rerankScore *= sourceBoost;
                rerankScore += tokenOverlap * 0.35d;

                bool isAuthoritativeSource = string.Equals(hit.SourceType, "BUSINESS_RULE", StringComparison.OrdinalIgnoreCase)
                    || string.Equals(hit.SourceType, "AUDITED_KNOWLEDGE", StringComparison.OrdinalIgnoreCase);

                bool passesNoiseFilter = isActiveScreen
                    ? (tokenOverlap >= 0.25d
                        || (queryTokens.Length > 0 && hit.LexicalScore >= MinGroundedLexicalScore && tokenOverlap > 0d)
                        || hit.VectorScore >= MinGroundedVectorScore)
                    : (hit.LexicalScore >= MinGroundedLexicalScore && tokenOverlap >= 0.25d)
                        || hit.VectorScore >= MinCrossScreenVectorScore;

                return (Hit: hit, RerankScore: Math.Round(rerankScore, 4), IsActiveScreen: isActiveScreen, IsAuthoritative: isAuthoritativeSource, Passes: passesNoiseFilter);
            })
            .OrderByDescending(x => x.Passes)
            .ThenByDescending(x => x.IsActiveScreen && x.Passes)
            .ThenByDescending(x => x.IsActiveScreen && x.IsAuthoritative && x.Passes)
            .ThenByDescending(x => x.RerankScore)
            .ToList();

        var passed = scored
            .Where(x => x.Passes)
            .Take(Math.Clamp(maxResults, 1, 10))
            .Select(x => x.Hit with { Score = x.RerankScore })
            .ToList();

        if (passed.Count > 0)
        {
            double topScore = passed[0].Score;
            return new RagGroundingResult(true, topScore, "GROUNDED", passed);
        }

        if (!enableAbstentionGate)
        {
            var fallback = scored
                .Take(Math.Clamp(maxResults, 1, 5))
                .Select(x => x.Hit with { Score = x.RerankScore })
                .ToList();
            return new RagGroundingResult(false, fallback[0].Score, "LOW_RELEVANCE_PASSTHROUGH", fallback);
        }

        return new RagGroundingResult(
            false,
            scored[0].RerankScore,
            "INSUFFICIENT_GROUNDED_EVIDENCE",
            Array.Empty<RagChunkHitDto>());
    }

    private static double ResolveSourceTypeBoost(string? sourceType) =>
        (sourceType ?? string.Empty).ToUpperInvariant() switch
        {
            "AUDITED_KNOWLEDGE" => 1.32d,
            "BUSINESS_RULE" => 1.24d,
            "FIELD_MANIFEST" => 1.04d,
            "SCREEN_MANIFEST" => 0.98d,
            "VISUAL_GUIDE" => 0.92d,
            _ => 1.0d
        };

    private static double ComputeTokenOverlap(RagChunkHitDto hit, string[] queryTokens)
    {
        if (queryTokens.Length == 0) return 0d;
        string hay = Normalize($"{hit.ScreenKey} {hit.TitleEs} {hit.TitleEn} {hit.ContentEs} {hit.ContentEn}");
        int matched = queryTokens.Count(t => hay.Contains(t, StringComparison.Ordinal));
        return (double)matched / queryTokens.Length;
    }

    private static string[] ExtractMeaningfulTokens(string? text)
    {
        if (string.IsNullOrWhiteSpace(text)) return Array.Empty<string>();
        string norm = Normalize(text);
        return norm
            .Split(new[] { ' ', ',', '.', '?', '!', '¿', '¡', ':', ';', '-', '_', '/', '(', ')' }, StringSplitOptions.RemoveEmptyEntries)
            .Where(t => t.Length >= 4 && !GenericQueryStopWords.Contains(t))
            .Distinct(StringComparer.Ordinal)
            .Take(12)
            .ToArray();
    }

    private static string Normalize(string text)
    {
        var decomposed = text.ToLowerInvariant().Normalize(NormalizationForm.FormD);
        var sb = new StringBuilder(decomposed.Length);
        foreach (char ch in decomposed)
        {
            if (CharUnicodeInfo.GetUnicodeCategory(ch) != UnicodeCategory.NonSpacingMark)
                sb.Append(ch);
        }
        return sb.ToString().Normalize(NormalizationForm.FormC);
    }
}
