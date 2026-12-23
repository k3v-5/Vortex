using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using Vortex.Application.Features.SupportCopilot;

namespace Vortex.Infrastructure.Services.SupportCopilot;

/// <summary>
/// Rewrites follow-up / anaphoric multi-turn user prompts for RAG retrieval without extra LLM latency.
/// </summary>
public static class CopilotQueryRewriter
{
    private static readonly string[] FollowUpMarkers =
    [
        "eso", "esa", "ese", "esos", "esas", "esto", "esta", "estos", "estas",
        "ellos", "ellas", "aquel", "aquella", "lo mismo", "y cuales", "y como",
        "y que", "y si", "dame mas", "explicame mas", "ademas", "entonces",
        "what about", "how about", "and what", "and which", "tell me more",
        "same", "those", "these", "them", "they", "that", "this", "it"
    ];

    private static readonly HashSet<string> StopWords = new(StringComparer.OrdinalIgnoreCase)
    {
        "que", "como", "cual", "cuales", "donde", "cuando", "quien", "para", "por",
        "con", "sin", "sobre", "entre", "desde", "hasta", "los", "las", "una", "uno",
        "unos", "unas", "del", "al", "eso", "esa", "ese", "esto", "esta", "estos",
        "estas", "ellos", "ellas", "mas", "pero", "porque", "aunque", "tiene", "tengo",
        "puedo", "puede", "hacer", "hace", "esta", "este", "aqui", "alli", "hoy",
        "the", "and", "for", "with", "from", "that", "this", "those", "these", "them",
        "they", "what", "which", "when", "where", "how", "why", "about", "into",
        "more", "does", "have", "has", "can", "could", "would", "should", "screen",
        "pantalla", "modulo", "module"
    };

    private static readonly (string[] Triggers, string[] Synonyms)[] DomainSynonyms =
    [
        (["camion", "tracto", "tractocamion", "unidad motriz", "tractor"], ["unidad", "tractocamion", "unit"]),
        (["chofer", "conductor", "driver"], ["operador", "operator"]),
        (["caja seca", "caja", "trailer"], ["remolque", "trailer"]),
        (["bitacora", "despacho", "viaje"], ["asignacion", "trip", "log"]),
        (["factura", "timbre", "sat"], ["cfdi", "invoice"]),
        (["odometro", "kilometraje", "km"], ["odometer", "mileage"]),
        (["llanta", "neumatico"], ["tire", "llantas"]),
        (["gasolina", "tanque", "diésel"], ["diesel", "combustible", "fuel"])
    ];

    public static string RewriteForRetrieval(
        string currentPrompt,
        IReadOnlyList<CopilotConversationTurnDto>? history,
        string screenKey,
        string? screenTitle = null)
    {
        if (string.IsNullOrWhiteSpace(currentPrompt))
            return string.Empty;

        string trimmed = currentPrompt.Trim();
        string normPrompt = Normalize(trimmed);
        var words = Tokenize(normPrompt);
        var existingSet = new HashSet<string>(words, StringComparer.OrdinalIgnoreCase);
        var contextTerms = new List<string>();

        if (history != null && history.Count > 0)
        {
            bool isFollowUp = words.Count < 6 || ContainsFollowUpMarker(normPrompt, words);
            if (isFollowUp)
            {
                var priorUserTurns = history
                    .Where(t => string.Equals(t.Role, "user", StringComparison.OrdinalIgnoreCase)
                                && !string.IsNullOrWhiteSpace(t.Content))
                    .TakeLast(2)
                    .ToList();

                foreach (var turn in priorUserTurns)
                {
                    foreach (var token in Tokenize(Normalize(turn.Content)))
                    {
                        if (token.Length < 3 || StopWords.Contains(token) || !existingSet.Add(token))
                            continue;
                        contextTerms.Add(token);
                        if (contextTerms.Count >= 6)
                            break;
                    }
                    if (contextTerms.Count >= 6)
                        break;
                }
            }
        }

        ExpandDomainSynonyms(normPrompt, existingSet, contextTerms);

        if (history != null && history.Count > 0 && (words.Count < 6 || ContainsFollowUpMarker(normPrompt, words)))
        {
            string screenHintSource = !string.IsNullOrWhiteSpace(screenTitle)
                ? screenTitle
                : (screenKey ?? string.Empty).Replace('.', ' ');
            foreach (var token in Tokenize(Normalize(screenHintSource)))
            {
                if (token.Length >= 4 && !StopWords.Contains(token) && existingSet.Add(token))
                {
                    contextTerms.Add(token);
                    if (contextTerms.Count >= 10) break;
                }
            }
        }

        return contextTerms.Count == 0
            ? trimmed
            : $"{trimmed} {string.Join(' ', contextTerms)}";
    }

    private static void ExpandDomainSynonyms(
        string normPrompt,
        HashSet<string> existingSet,
        List<string> contextTerms)
    {
        foreach (var (triggers, synonyms) in DomainSynonyms)
        {
            if (!triggers.Any(t => normPrompt.Contains(Normalize(t), StringComparison.Ordinal)))
                continue;

            foreach (var syn in synonyms)
            {
                if (existingSet.Add(syn))
                {
                    contextTerms.Add(syn);
                    if (contextTerms.Count >= 10)
                        return;
                }
            }
        }
    }

    private static bool ContainsFollowUpMarker(string normPrompt, List<string> words)
    {
        foreach (var marker in FollowUpMarkers)
        {
            if (marker.Contains(' '))
            {
                if (normPrompt.Contains(marker, StringComparison.Ordinal))
                    return true;
            }
            else if (words.Contains(marker, StringComparer.OrdinalIgnoreCase))
            {
                return true;
            }
        }
        return false;
    }

    private static List<string> Tokenize(string text)
    {
        var list = new List<string>();
        var sb = new StringBuilder();
        foreach (char ch in text)
        {
            if (char.IsLetterOrDigit(ch))
            {
                sb.Append(ch);
            }
            else if (sb.Length > 0)
            {
                list.Add(sb.ToString());
                sb.Clear();
            }
        }
        if (sb.Length > 0) list.Add(sb.ToString());
        return list;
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
