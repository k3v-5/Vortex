using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using Vortex.Application.Features.ScreenControl.DTOs;
using Vortex.Common.Results;

namespace Vortex.Application.Features.ScreenControl;

public enum EmbeddingInputKind
{
    Document = 0,
    Query = 1
}

public sealed record EmbeddingVectorResult(
    float[] Vector,
    string ModelName,
    int Dimensions,
    bool IsDegradedFallback);

public interface ITextEmbeddingProvider
{
    string ProviderType => "LOCAL_HASH";
    string ModelName { get; }
    int Dimensions { get; }
    float[] GenerateEmbedding(string text);

    Task<float[]> GenerateEmbeddingAsync(string text, CancellationToken ct = default) =>
        Task.FromResult(GenerateEmbedding(text));

    async Task<IReadOnlyList<float[]>> GenerateEmbeddingsBatchAsync(
        IReadOnlyList<string> texts,
        CancellationToken ct = default)
    {
        var results = new List<float[]>(texts.Count);
        foreach (var text in texts)
        {
            results.Add(await GenerateEmbeddingAsync(text, ct));
        }
        return results;
    }

    async Task<EmbeddingVectorResult> GenerateEmbeddingDetailedAsync(
        string text,
        EmbeddingInputKind inputKind,
        CancellationToken ct = default)
    {
        var vec = await GenerateEmbeddingAsync(text, ct);
        bool isDegraded = ModelName.StartsWith("VORTEX_LOCAL_HASH", StringComparison.OrdinalIgnoreCase)
            && !string.Equals(ProviderType, "LOCAL_HASH", StringComparison.OrdinalIgnoreCase);
        return new EmbeddingVectorResult(
            vec,
            ModelName,
            vec.Length > 0 ? vec.Length : Dimensions,
            isDegraded);
    }

    async Task<IReadOnlyList<EmbeddingVectorResult>> GenerateEmbeddingsBatchDetailedAsync(
        IReadOnlyList<string> texts,
        EmbeddingInputKind inputKind,
        CancellationToken ct = default)
    {
        var vectors = await GenerateEmbeddingsBatchAsync(texts, ct);
        bool isDegraded = ModelName.StartsWith("VORTEX_LOCAL_HASH", StringComparison.OrdinalIgnoreCase)
            && !string.Equals(ProviderType, "LOCAL_HASH", StringComparison.OrdinalIgnoreCase);
        var results = new List<EmbeddingVectorResult>(vectors.Count);
        foreach (var vec in vectors)
        {
            results.Add(new EmbeddingVectorResult(
                vec,
                ModelName,
                vec.Length > 0 ? vec.Length : Dimensions,
                isDegraded));
        }
        return results;
    }
}

public interface IPiiRedactionGuard
{
    PiiRedactionResult Redact(string? input);
}

public interface IRagKnowledgeService
{
    Task<Result<RagSearchResponseDto>> SearchAsync(
        int userId,
        int companyId,
        RagSearchRequest request,
        bool isSuperAdmin,
        IReadOnlyCollection<string> roles,
        CancellationToken ct = default);

    Task<Result<RagIndexRunResultDto>> ReindexAsync(
        int? companyId,
        string actorUsername,
        CancellationToken ct = default);

    Task<Result<RagIndexStatusDto>> GetIndexStatusAsync(
        int companyId,
        CancellationToken ct = default);
}
