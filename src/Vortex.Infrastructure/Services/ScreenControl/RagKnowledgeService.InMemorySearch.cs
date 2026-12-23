using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text.Json;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using Vortex.Application.Features.Identity.DTOs;
using Vortex.Application.Features.ScreenControl.DTOs;
using Vortex.Domain.Entities;

namespace Vortex.Infrastructure.Services.ScreenControl;

public partial class RagKnowledgeService
{
    private const double InMemoryRrfK = 60.0;

    private async Task<(int TotalCandidates, int FilteredOut, int AddedRedactions, List<RagChunkHitDto> Hits)>
        ExecuteInMemorySearchAsync(
            int companyId,
            bool isSuperAdmin,
            PermissionMatrixDto? matrix,
            int callerRank,
            Dictionary<string, (int FloorRank, int? MenuNodeId)> manifestMeta,
            float[] queryVec,
            string sanitizedQuery,
            string? activeScreenKey,
            bool restrictToActiveScreen,
            int topK,
            bool piiMaskingRequired,
            CancellationToken ct)
    {
        string activeScreen = activeScreenKey?.Trim() ?? string.Empty;
        bool applyScreenFilter = restrictToActiveScreen && !string.IsNullOrEmpty(activeScreen);
        string activeScreenLower = activeScreen.ToLowerInvariant();

        // Strict SQL-level multi-tenant filter: NEVER loads chunks from other companies
        var candidatesQuery = _db.KnowledgeChunks
            .IgnoreQueryFilters()
            .AsNoTracking()
            .Where(c => !c.IsDeleted && c.IsActive && (c.CompanyId == 0 || c.CompanyId == companyId));

        if (applyScreenFilter)
        {
            candidatesQuery = candidatesQuery.Where(c => c.ScreenKey.ToLower() == activeScreenLower);
        }

        var candidates = await candidatesQuery.ToListAsync(ct);

        int totalCandidates = candidates.Count;
        var authorized = new List<KnowledgeChunk>(candidates.Count);
        int filteredOut = 0;

        foreach (var chunk in candidates)
        {
            if (!isSuperAdmin)
            {
                bool hasMeta = manifestMeta.TryGetValue(chunk.ScreenKey, out var meta);
                bool canView = HasScreenOrNodePermission(matrix, chunk.ScreenKey, hasMeta ? meta.MenuNodeId : null, "view");
                if (!canView)
                {
                    filteredOut++;
                    continue;
                }

                int chunkRank = ScreenSensitivityLevels.GetRank(chunk.SensitivityLevel);
                int screenFloorRank = hasMeta ? meta.FloorRank : 1;
                if (chunkRank > callerRank || screenFloorRank > callerRank)
                {
                    filteredOut++;
                    continue;
                }
            }

            authorized.Add(chunk);
        }

        // Tenant override wins over Global chunk for the same (ScreenKey, SourceType, SourceKey)
        var deduped = authorized
            .GroupBy(c => $"{c.ScreenKey}|{c.SourceType}|{c.SourceKey}", StringComparer.OrdinalIgnoreCase)
            .Select(g => g.OrderByDescending(x => x.CompanyId).First())
            .ToList();

        var queryTokens = ExtractQueryTokens(sanitizedQuery);
        int probeLimit = Math.Max(topK * 8, 40);

        var evaluated = deduped
            .Select(c =>
            {
                double vecScore = 0d;
                if (queryVec.Length > 0 && c.EmbeddingDimensions == queryVec.Length)
                {
                    var chunkVec = DeserializeVector(c.EmbeddingVectorJson, queryVec.Length);
                    if (chunkVec.Length == queryVec.Length)
                    {
                        vecScore = DeterministicLocalEmbeddingProvider.CosineSimilarity(queryVec, chunkVec);
                    }
                }

                string searchable = !string.IsNullOrWhiteSpace(c.SearchableTokens)
                    ? c.SearchableTokens
                    : DeterministicLocalEmbeddingProvider.NormalizeSearchTokens($"{c.ScreenKey} {c.TitleEs} {c.ContentEs} {c.TitleEn} {c.ContentEn} {c.CitationLabel}");

                double lexScore = ComputeLexicalOverlap(queryTokens, searchable);
                string key = $"{c.ScreenKey}|{c.SourceType}|{c.SourceKey}";
                return (Chunk: c, Key: key, Vec: vecScore, Lex: lexScore);
            })
            .ToList();

        var vecRanks = evaluated
            .Where(x => x.Vec > 0d)
            .OrderByDescending(x => x.Vec)
            .ThenByDescending(x => x.Chunk.CompanyId)
            .ThenBy(x => x.Chunk.Id)
            .Take(probeLimit)
            .Select((x, idx) => (x.Key, Rank: idx + 1))
            .ToDictionary(x => x.Key, x => x.Rank, StringComparer.OrdinalIgnoreCase);

        var lexRanks = evaluated
            .Where(x => x.Lex > 0d)
            .OrderByDescending(x => x.Lex)
            .ThenByDescending(x => x.Chunk.CompanyId)
            .ThenBy(x => x.Chunk.Id)
            .Take(probeLimit)
            .Select((x, idx) => (x.Key, Rank: idx + 1))
            .ToDictionary(x => x.Key, x => x.Rank, StringComparer.OrdinalIgnoreCase);

        int addedRedactions = 0;
        var hits = evaluated
            .Select(x =>
            {
                vecRanks.TryGetValue(x.Key, out int rankVec);
                lexRanks.TryGetValue(x.Key, out int rankLex);
                double baseRrf = (rankVec > 0 ? 1.0d / (InMemoryRrfK + rankVec) : 0.0d)
                    + (rankLex > 0 ? 1.0d / (InMemoryRrfK + rankLex) : 0.0d);
                bool activeScreenMatch = !string.IsNullOrEmpty(activeScreen)
                    && string.Equals(x.Chunk.ScreenKey, activeScreen, StringComparison.OrdinalIgnoreCase);
                double sourceBoost = (x.Chunk.SourceType ?? string.Empty).ToUpperInvariant() switch
                {
                    "AUDITED_KNOWLEDGE" => 1.20d,
                    "BUSINESS_RULE" => 1.15d,
                    "FIELD_MANIFEST" => 1.05d,
                    "SCREEN_MANIFEST" => 1.00d,
                    "VISUAL_GUIDE" => 0.95d,
                    _ => 1.00d
                };
                double rrfScore = Math.Round(
                    baseRrf
                    * (activeScreenMatch ? 1.45d : 1.0d)
                    * (companyId > 0 && x.Chunk.CompanyId == companyId ? 1.25d : 1.0d)
                    * sourceBoost,
                    6);

                return (x.Chunk, Score: rrfScore, ActiveScreenMatch: activeScreenMatch, Vec: Math.Round(x.Vec, 4), Lex: Math.Round(x.Lex, 4));
            })
            .Where(x => x.Score > 0d)
            .OrderByDescending(x => x.Score)
            .ThenByDescending(x => x.ActiveScreenMatch)
            .ThenByDescending(x => Math.Max(x.Vec, x.Lex))
            .ThenByDescending(x => x.Chunk.CompanyId)
            .Take(topK)
            .Select(x =>
            {
                string contentEs = x.Chunk.ContentEs;
                string contentEn = x.Chunk.ContentEn;
                bool chunkRedacted = false;

                if (piiMaskingRequired)
                {
                    var rEs = _piiGuard.Redact(contentEs);
                    var rEn = _piiGuard.Redact(contentEn);
                    if (rEs.RedactionCount > 0 || rEn.RedactionCount > 0)
                    {
                        chunkRedacted = true;
                        addedRedactions += rEs.RedactionCount + rEn.RedactionCount;
                        contentEs = rEs.RedactedText;
                        contentEn = rEn.RedactedText;
                    }
                }

                return new RagChunkHitDto(
                    x.Chunk.Id,
                    x.Chunk.CompanyId,
                    x.Chunk.ScreenKey,
                    x.Chunk.SourceType,
                    x.Chunk.SourceKey,
                    ScreenSensitivityLevels.Normalize(x.Chunk.SensitivityLevel),
                    x.Chunk.TitleEs,
                    x.Chunk.TitleEn,
                    contentEs,
                    contentEn,
                    x.Chunk.CitationLabel,
                    x.Chunk.UiActionHint,
                    x.Score,
                    x.Vec,
                    x.Lex,
                    chunkRedacted,
                    x.Chunk.UiActionHintEn);
            })
            .ToList();

        return (totalCandidates, filteredOut, addedRedactions, hits);
    }

    internal static List<string> ExtractQueryTokens(string? query)
    {
        var rawQueryTokens = DeterministicLocalEmbeddingProvider.Tokenize(query);
        var queryTokens = rawQueryTokens
            .Where(t => t.Length >= 3 && !SearchStopwords.Contains(t))
            .Select(SingularizeToken)
            .Distinct(StringComparer.OrdinalIgnoreCase)
            .ToList();

        if (queryTokens.Count == 0)
        {
            queryTokens = rawQueryTokens
                .Where(t => t.Length >= 2)
                .Distinct(StringComparer.OrdinalIgnoreCase)
                .ToList();
        }

        return queryTokens;
    }

    private static readonly HashSet<string> SearchStopwords = new(StringComparer.OrdinalIgnoreCase)
    {
        "que", "como", "cual", "cuales", "cuanto", "cuanta", "cuantos", "cuantas", "donde", "quien",
        "para", "por", "con", "sin", "sobre", "entre", "desde", "hasta", "los", "las", "del", "una",
        "uno", "unos", "unas", "este", "esta", "estos", "estas", "ese", "esa", "esos", "esas", "mis",
        "tus", "sus", "tengo", "tienes", "tiene", "tenemos", "doy", "dar", "puedo", "debo", "hay",
        "son", "esta", "estan", "ser", "hacer", "alta", "baja", "ver", "aqui", "module", "screen",
        "the", "and", "for", "with", "from", "that", "this", "what", "how", "when", "where", "which",
        "who", "many", "much", "does", "have", "has", "can", "are", "was", "were", "you", "your"
    };

    private static string SingularizeToken(string token)
    {
        if (token.Length > 5 && token.EndsWith("es", StringComparison.Ordinal) &&
            (token.EndsWith("ones", StringComparison.Ordinal) || token.EndsWith("ores", StringComparison.Ordinal) ||
             token.EndsWith("ades", StringComparison.Ordinal) || token.EndsWith("enes", StringComparison.Ordinal) ||
             token.EndsWith("ales", StringComparison.Ordinal) || token.EndsWith("eres", StringComparison.Ordinal)))
            return token[..^2];
        if (token.Length > 4 && token.EndsWith('s') && !token.EndsWith("ss", StringComparison.Ordinal))
            return token[..^1];
        return token;
    }

    private static double ComputeLexicalOverlap(IReadOnlyCollection<string> queryTokens, string searchableTokens)
    {
        if (queryTokens.Count == 0 || string.IsNullOrWhiteSpace(searchableTokens))
            return 0d;

        bool anySubstringHit = false;
        foreach (var qt in queryTokens)
        {
            if (searchableTokens.Contains(qt, StringComparison.OrdinalIgnoreCase))
            {
                anySubstringHit = true;
                break;
            }
        }
        if (!anySubstringHit)
            return 0d;

        var docTokens = searchableTokens
            .Split(' ', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries);
        var docSet = docTokens.ToHashSet(StringComparer.OrdinalIgnoreCase);

        int hits = 0;
        foreach (var qt in queryTokens)
        {
            if (docSet.Contains(qt) || docTokens.Any(d => d.StartsWith(qt, StringComparison.OrdinalIgnoreCase) || (qt.Length >= 5 && d.Contains(qt, StringComparison.OrdinalIgnoreCase))))
                hits++;
        }

        return (double)hits / queryTokens.Count;
    }

    private float[] DeserializeVector(string json, int expectedLength = 0)
    {
        if (string.IsNullOrWhiteSpace(json))
            return Array.Empty<float>();

        ReadOnlySpan<char> span = json.AsSpan().Trim();
        if (span.Length < 3 || span[0] != '[' || span[^1] != ']')
            return Array.Empty<float>();

        if (expectedLength > 0 && TryParseVectorFast(span[1..^1], expectedLength, out var fastVec))
            return fastVec;

        try
        {
            return JsonSerializer.Deserialize<float[]>(json) ?? Array.Empty<float>();
        }
        catch (JsonException ex)
        {
            _logger?.LogWarning(ex, "Invalid serialized embedding vector JSON encountered in KnowledgeChunk.");
            return Array.Empty<float>();
        }
    }

    private static bool TryParseVectorFast(ReadOnlySpan<char> inner, int expectedLength, out float[] result)
    {
        result = new float[expectedLength];
        inner = inner.Trim();
        if (inner.IsEmpty)
            return false;

        int idx = 0;
        while (!inner.IsEmpty)
        {
            if (idx >= expectedLength)
                return false;

            int comma = inner.IndexOf(',');
            ReadOnlySpan<char> token = (comma < 0 ? inner : inner[..comma]).Trim();
            if (!float.TryParse(token, NumberStyles.Float, CultureInfo.InvariantCulture, out float val))
                return false;

            result[idx++] = val;
            if (comma < 0)
                break;

            inner = inner[(comma + 1)..];
        }

        return idx == expectedLength;
    }
}
