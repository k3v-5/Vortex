using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using Vortex.Application.Features.ScreenControl;

namespace Vortex.Infrastructure.Services.ScreenControl;

/// <summary>
/// Fast, zero-dependency deterministic 256-dimension feature-hashed dense embedding generator
/// combining whole word tokens and character trigrams for Spanish/English hybrid retrieval.
/// </summary>
public sealed class DeterministicLocalEmbeddingProvider : ITextEmbeddingProvider
{
    public const int VectorDimensions = 256;

    public string ProviderType => "LOCAL_HASH";
    public string ModelName => "VORTEX_LOCAL_HASH_256";
    public int Dimensions => VectorDimensions;

    public Task<EmbeddingVectorResult> GenerateEmbeddingDetailedAsync(
        string text,
        EmbeddingInputKind inputKind,
        CancellationToken ct = default)
    {
        return Task.FromResult(new EmbeddingVectorResult(
            GenerateEmbedding(text),
            ModelName,
            VectorDimensions,
            IsDegradedFallback: false));
    }

    public Task<IReadOnlyList<EmbeddingVectorResult>> GenerateEmbeddingsBatchDetailedAsync(
        IReadOnlyList<string> texts,
        EmbeddingInputKind inputKind,
        CancellationToken ct = default)
    {
        IReadOnlyList<EmbeddingVectorResult> results = texts
            .Select(t => new EmbeddingVectorResult(
                GenerateEmbedding(t),
                ModelName,
                VectorDimensions,
                IsDegradedFallback: false))
            .ToList();
        return Task.FromResult(results);
    }

    public float[] GenerateEmbedding(string text)
    {
        var vec = new float[VectorDimensions];
        var tokens = Tokenize(text);
        if (tokens.Count == 0)
            return vec;

        foreach (var token in tokens)
        {
            uint h = Fnv1aHash(token);
            int idx = (int)(h % VectorDimensions);
            vec[idx] += 2.0f;

            if (token.Length >= 4)
            {
                for (int i = 0; i <= token.Length - 3; i++)
                {
                    string tri = token.Substring(i, 3);
                    uint th = Fnv1aHash(tri);
                    vec[(int)(th % VectorDimensions)] += 0.6f;
                }
            }
        }

        NormalizeL2(vec);
        return vec;
    }

    public static string NormalizeSearchTokens(string? input) =>
        string.Join(' ', Tokenize(input).Distinct());

    public static List<string> Tokenize(string? input)
    {
        if (string.IsNullOrWhiteSpace(input))
            return [];

        string decomposed = input.Normalize(NormalizationForm.FormD);
        var sb = new StringBuilder(decomposed.Length);
        foreach (char c in decomposed)
        {
            if (CharUnicodeInfo.GetUnicodeCategory(c) == UnicodeCategory.NonSpacingMark)
                continue;
            sb.Append(char.IsLetterOrDigit(c) ? char.ToLowerInvariant(c) : ' ');
        }

        return sb.ToString()
            .Split(' ', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries)
            .Where(t => t.Length >= 2)
            .ToList();
    }

    public static double CosineSimilarity(IReadOnlyList<float> a, IReadOnlyList<float> b)
    {
        if (a.Count == 0 || a.Count != b.Count)
            return 0d;

        double dot = 0d;
        for (int i = 0; i < a.Count; i++)
        {
            dot += a[i] * b[i];
        }
        return Math.Max(0d, Math.Min(1d, dot));
    }

    private static uint Fnv1aHash(string text)
    {
        const uint offsetBasis = 2166136261u;
        const uint prime = 16777619u;
        uint hash = offsetBasis;
        foreach (char ch in text)
        {
            hash ^= ch;
            hash *= prime;
        }
        return hash;
    }

    private static void NormalizeL2(float[] vec)
    {
        double sumSq = 0d;
        for (int i = 0; i < vec.Length; i++)
            sumSq += vec[i] * vec[i];

        if (sumSq <= 1e-12) return;
        float invNorm = (float)(1.0 / Math.Sqrt(sumSq));
        for (int i = 0; i < vec.Length; i++)
            vec[i] *= invNorm;
    }
}
