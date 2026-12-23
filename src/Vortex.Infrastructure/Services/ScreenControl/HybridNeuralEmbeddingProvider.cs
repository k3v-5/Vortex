using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http;
using System.Net.Http.Json;
using System.Text.Json;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using Vortex.Application.Features.ScreenControl;

namespace Vortex.Infrastructure.Services.ScreenControl;

/// <summary>
/// Configurable hybrid embedding provider (LOCAL_HASH, OLLAMA, OPENAI_COMPATIBLE, GEMINI)
/// preserving native/Matryoshka neural dimensions with task prefixes and honest fallback labeling.
/// </summary>
public sealed class HybridNeuralEmbeddingProvider : ITextEmbeddingProvider
{
    public const string ModeLocalHash = "LOCAL_HASH";
    public const string ModeOllama = "OLLAMA";
    public const string ModeOpenAiCompatible = "OPENAI_COMPATIBLE";
    public const string ModeGemini = "GEMINI";

    private static readonly HttpClient SharedHttpClient = new(
        new SocketsHttpHandler { PooledConnectionLifetime = TimeSpan.FromMinutes(2) });

    private readonly DeterministicLocalEmbeddingProvider _localFallback;
    private readonly ILogger<HybridNeuralEmbeddingProvider> _logger;
    private readonly HttpClient _httpClient;
    private readonly string _providerMode;
    private readonly string _endpointUrl;
    private readonly string _configuredModel;
    private readonly string? _apiKey;
    private readonly int _dimensions;
    private readonly bool _hasExplicitDimensions;
    private readonly bool _useTaskPrefixes;
    private readonly int _batchSize;
    private readonly TimeSpan _requestTimeout;
    private readonly object _circuitGate = new();
    private int _consecutiveFailures;
    private DateTime? _circuitOpenUntilUtc;
    private static readonly TimeSpan CircuitCooldown = TimeSpan.FromSeconds(30);

    public HybridNeuralEmbeddingProvider(
        IConfiguration configuration,
        DeterministicLocalEmbeddingProvider localFallback,
        ILogger<HybridNeuralEmbeddingProvider> logger)
        : this(configuration, localFallback, logger, null) { }

    public static HybridNeuralEmbeddingProvider CreateWithHttpClient(
        IConfiguration configuration,
        DeterministicLocalEmbeddingProvider localFallback,
        ILogger<HybridNeuralEmbeddingProvider> logger,
        HttpClient httpClient) =>
        new(configuration, localFallback, logger, httpClient ?? throw new ArgumentNullException(nameof(httpClient)));

    private HybridNeuralEmbeddingProvider(
        IConfiguration configuration,
        DeterministicLocalEmbeddingProvider localFallback,
        ILogger<HybridNeuralEmbeddingProvider> logger,
        HttpClient? httpClient)
    {
        _localFallback = localFallback ?? throw new ArgumentNullException(nameof(localFallback));
        _logger = logger ?? throw new ArgumentNullException(nameof(logger));

        _providerMode = NormalizeMode(configuration["Embeddings:Provider"] ?? Environment.GetEnvironmentVariable("VORTEX_EMBEDDINGS_PROVIDER"));
        _configuredModel = FirstNonBlank(configuration["Embeddings:ModelName"], Environment.GetEnvironmentVariable("VORTEX_EMBEDDINGS_MODEL"),
            _providerMode switch { ModeOllama => "nomic-embed-text", ModeGemini => "text-embedding-004", _ => "text-embedding-3-small" })!;
        _endpointUrl = FirstNonBlank(configuration["Embeddings:EndpointUrl"], Environment.GetEnvironmentVariable("VORTEX_EMBEDDINGS_ENDPOINT"),
            _providerMode switch
            {
                ModeOllama => "http://127.0.0.1:11434/api/embed",
                ModeGemini => "https://generativelanguage.googleapis.com/v1beta",
                _ => "https://api.openai.com/v1/embeddings"
            })!;
        _apiKey = FirstNonBlank(configuration["Embeddings:ApiKey"], Environment.GetEnvironmentVariable("VORTEX_EMBEDDINGS_API_KEY"),
            _providerMode == ModeGemini
                ? (configuration["Copilot:GeminiApiKey"] ?? Environment.GetEnvironmentVariable("GEMINI_API_KEY"))
                : (configuration["Copilot:ApiKey"] ?? Environment.GetEnvironmentVariable("OPENAI_API_KEY")));

        string? rawDim = configuration["Embeddings:Dimensions"] ?? Environment.GetEnvironmentVariable("VORTEX_EMBEDDINGS_DIMENSIONS");
        if (int.TryParse(rawDim, out int parsedDim) && parsedDim > 0)
        {
            _dimensions = Math.Clamp(parsedDim, 64, 4096);
            _hasExplicitDimensions = true;
        }
        else { _dimensions = ResolveDefaultDimensions(_providerMode, _configuredModel); _hasExplicitDimensions = false; }

        _useTaskPrefixes = bool.TryParse(configuration["Embeddings:UseTaskPrefixes"], out bool parsedPrefixes)
            ? parsedPrefixes
            : (_providerMode == ModeOllama || _configuredModel.Contains("nomic", StringComparison.OrdinalIgnoreCase));
        int timeoutSec = int.TryParse(configuration["Embeddings:TimeoutSeconds"], out int parsedTimeout) ? Math.Clamp(parsedTimeout, 1, 30) : 4;
        _requestTimeout = TimeSpan.FromSeconds(timeoutSec);
        _batchSize = int.TryParse(configuration["Embeddings:BatchSize"], out int parsedBatch) ? Math.Clamp(parsedBatch, 1, 64) : 24;
        _httpClient = httpClient ?? SharedHttpClient;
    }

    public string ProviderType => _providerMode;
    public int Dimensions => _dimensions;

    public string ModelName => _providerMode switch
    {
        ModeOllama => $"ollama:{_configuredModel}@{_dimensions}",
        ModeOpenAiCompatible => $"openai:{_configuredModel}@{_dimensions}",
        ModeGemini => $"gemini:{_configuredModel}@{_dimensions}",
        _ => _localFallback.ModelName
    };

    public float[] GenerateEmbedding(string text) =>
        _providerMode == ModeLocalHash
            ? _localFallback.GenerateEmbedding(text)
            : throw new NotSupportedException("Use GenerateEmbeddingAsync / GenerateEmbeddingDetailedAsync for asynchronous embedding providers.");

    public async Task<float[]> GenerateEmbeddingAsync(string text, CancellationToken ct = default) =>
        (await GenerateEmbeddingDetailedAsync(text, EmbeddingInputKind.Query, ct)).Vector;

    public async Task<IReadOnlyList<float[]>> GenerateEmbeddingsBatchAsync(IReadOnlyList<string> texts, CancellationToken ct = default) =>
        (await GenerateEmbeddingsBatchDetailedAsync(texts, EmbeddingInputKind.Document, ct)).Select(d => d.Vector).ToList();

    public async Task<EmbeddingVectorResult> GenerateEmbeddingDetailedAsync(
        string text, EmbeddingInputKind inputKind, CancellationToken ct = default)
    {
        if (_providerMode == ModeLocalHash) return LocalResult(text, isDegradedFallback: false);
        if (string.IsNullOrWhiteSpace(text)) return LocalResult(text, isDegradedFallback: true);
        var batch = await GenerateEmbeddingsBatchDetailedAsync(new[] { text }, inputKind, ct);
        return batch[0];
    }

    public async Task<IReadOnlyList<EmbeddingVectorResult>> GenerateEmbeddingsBatchDetailedAsync(
        IReadOnlyList<string> texts, EmbeddingInputKind inputKind, CancellationToken ct = default)
    {
        if (texts.Count == 0) return Array.Empty<EmbeddingVectorResult>();
        if (_providerMode == ModeLocalHash) return texts.Select(t => LocalResult(t, isDegradedFallback: false)).ToList();

        var output = new List<EmbeddingVectorResult>(texts.Count);
        string activeModel = ModelName;

        for (int offset = 0; offset < texts.Count; offset += _batchSize)
        {
            int count = Math.Min(_batchSize, texts.Count - offset);
            var slice = texts.Skip(offset).Take(count).ToList();
            if (IsCircuitOpen())
            {
                foreach (var item in slice) output.Add(LocalResult(item, isDegradedFallback: true));
                continue;
            }
            var prefixedInputs = slice.Select(t => ApplyTaskPrefix(t, inputKind)).ToList();

            var sliceVectors = _providerMode switch
            {
                ModeOllama => await TryEmbedOllamaBatchAsync(prefixedInputs, ct),
                ModeGemini => await TryEmbedGeminiBatchAsync(prefixedInputs, inputKind, ct),
                _ => await TryEmbedOpenAiBatchAsync(prefixedInputs, ct)
            };

            if (sliceVectors == null || sliceVectors.Count != slice.Count)
            {
                _logger.LogWarning(
                    "Neural embedding provider {Mode} ({Endpoint}) unavailable for batch of {Count}; falling back to {Fallback}.",
                    _providerMode, _endpointUrl, slice.Count, _localFallback.ModelName);
                foreach (var item in slice) output.Add(LocalResult(item, isDegradedFallback: true));
                continue;
            }
            RecordCircuitSuccess();

            for (int i = 0; i < slice.Count; i++)
            {
                var vec = sliceVectors[i];
                output.Add(vec == null || vec.Length != _dimensions
                    ? LocalResult(slice[i], isDegradedFallback: true)
                    : new EmbeddingVectorResult(vec, activeModel, vec.Length, IsDegradedFallback: false));
            }
        }

        return output;
    }

    private EmbeddingVectorResult LocalResult(string text, bool isDegradedFallback) =>
        new(_localFallback.GenerateEmbedding(text), _localFallback.ModelName, _localFallback.Dimensions, isDegradedFallback);

    private async Task<List<float[]?>?> TryEmbedOllamaBatchAsync(IReadOnlyList<string> inputs, CancellationToken ct)
    {
        using var doc = await PostJsonAsync(_endpointUrl, new { model = _configuredModel, input = inputs }, useBearer: false, useGoogKey: false, ct);
        if (doc == null || !doc.RootElement.TryGetProperty("embeddings", out var embeddingsProp) || embeddingsProp.ValueKind != JsonValueKind.Array)
            return null;

        var list = new List<float[]?>(inputs.Count);
        foreach (var row in embeddingsProp.EnumerateArray())
        {
            if (row.ValueKind != JsonValueKind.Array) return null;
            list.Add(ValidateAndNormalizeNative(ReadFloatArray(row)));
        }
        return list;
    }

    private async Task<List<float[]?>?> TryEmbedOpenAiBatchAsync(IReadOnlyList<string> inputs, CancellationToken ct)
    {
        object payload = _hasExplicitDimensions
            ? new { model = _configuredModel, input = inputs, dimensions = _dimensions }
            : new { model = _configuredModel, input = inputs };

        using var doc = await PostJsonAsync(_endpointUrl, payload, useBearer: true, useGoogKey: false, ct);
        if (doc == null || !doc.RootElement.TryGetProperty("data", out var dataProp) || dataProp.ValueKind != JsonValueKind.Array)
            return null;

        var indexed = new SortedDictionary<int, float[]?>();
        int seq = 0;
        foreach (var item in dataProp.EnumerateArray())
        {
            int idx = item.TryGetProperty("index", out var idxProp) && idxProp.TryGetInt32(out int parsedIdx) ? parsedIdx : seq;
            if (!item.TryGetProperty("embedding", out var embProp) || embProp.ValueKind != JsonValueKind.Array)
                return null;
            indexed[idx] = ValidateAndNormalizeNative(ReadFloatArray(embProp));
            seq++;
        }
        return indexed.Values.ToList();
    }

    private async Task<List<float[]?>?> TryEmbedGeminiBatchAsync(
        IReadOnlyList<string> inputs, EmbeddingInputKind inputKind, CancellationToken ct)
    {
        if (string.IsNullOrWhiteSpace(_apiKey))
        {
            _logger.LogWarning("Gemini embedding provider requires an API key.");
            return null;
        }

        string url = BuildGeminiBatchUrl(_endpointUrl, _configuredModel);
        string modelResource = _configuredModel.StartsWith("models/", StringComparison.OrdinalIgnoreCase)
            ? _configuredModel : $"models/{_configuredModel}";
        string taskType = inputKind == EmbeddingInputKind.Query ? "RETRIEVAL_QUERY" : "RETRIEVAL_DOCUMENT";

        var requests = inputs.Select(text =>
        {
            var item = new Dictionary<string, object>
            {
                ["model"] = modelResource,
                ["content"] = new { parts = new[] { new { text } } },
                ["taskType"] = taskType
            };
            if (_hasExplicitDimensions) item["outputDimensionality"] = _dimensions;
            return item;
        }).ToArray();

        using var doc = await PostJsonAsync(url, new { requests }, useBearer: false, useGoogKey: true, ct);
        if (doc == null) return null;

        if (doc.RootElement.TryGetProperty("embeddings", out var embeddingsProp) && embeddingsProp.ValueKind == JsonValueKind.Array)
        {
            var list = new List<float[]?>(inputs.Count);
            foreach (var item in embeddingsProp.EnumerateArray())
            {
                if (!item.TryGetProperty("values", out var valuesProp) || valuesProp.ValueKind != JsonValueKind.Array)
                    return null;
                list.Add(ValidateAndNormalizeNative(ReadFloatArray(valuesProp)));
            }
            return list;
        }

        if (inputs.Count == 1
            && doc.RootElement.TryGetProperty("embedding", out var singleEmb)
            && singleEmb.TryGetProperty("values", out var singleValues)
            && singleValues.ValueKind == JsonValueKind.Array)
        {
            return new List<float[]?> { ValidateAndNormalizeNative(ReadFloatArray(singleValues)) };
        }

        return null;
    }

    private async Task<JsonDocument?> PostJsonAsync(
        string url, object payload, bool useBearer, bool useGoogKey, CancellationToken ct)
    {
        try
        {
            using var req = new HttpRequestMessage(HttpMethod.Post, url) { Content = JsonContent.Create(payload) };
            if (useBearer && !string.IsNullOrWhiteSpace(_apiKey)) req.Headers.Add("Authorization", $"Bearer {_apiKey}");
            if (useGoogKey && !string.IsNullOrWhiteSpace(_apiKey)) req.Headers.Add("x-goog-api-key", _apiKey);

            using var timeoutCts = CancellationTokenSource.CreateLinkedTokenSource(ct);
            timeoutCts.CancelAfter(_requestTimeout);
            using var res = await _httpClient.SendAsync(req, timeoutCts.Token);
            if (!res.IsSuccessStatusCode)
            {
                _logger.LogWarning("{Provider} embedding endpoint returned HTTP {StatusCode}.", _providerMode, res.StatusCode);
                RecordCircuitFailure(openImmediately: false);
                return null;
            }

            await using var stream = await res.Content.ReadAsStreamAsync(timeoutCts.Token);
            return await JsonDocument.ParseAsync(stream, cancellationToken: timeoutCts.Token);
        }
        catch (OperationCanceledException ex) when (!ct.IsCancellationRequested)
        {
            _logger.LogWarning(ex, "{Provider} embedding call timed out after {TimeoutSeconds}s at {Endpoint}. Opening fast fallback circuit.", _providerMode, _requestTimeout.TotalSeconds, url);
            RecordCircuitFailure(openImmediately: true);
            return null;
        }
        catch (Exception ex) when (ex is HttpRequestException or JsonException or InvalidOperationException)
        {
            _logger.LogWarning(ex, "{Provider} embedding call failed at {Endpoint}.", _providerMode, url);
            RecordCircuitFailure(openImmediately: false);
            return null;
        }
    }

    private bool IsCircuitOpen()
    {
        lock (_circuitGate)
        {
            if (_circuitOpenUntilUtc == null) return false;
            if (DateTime.UtcNow < _circuitOpenUntilUtc.Value) return true;
            _circuitOpenUntilUtc = null;
            _consecutiveFailures = 1;
            return false;
        }
    }

    private void RecordCircuitSuccess() { lock (_circuitGate) { _consecutiveFailures = 0; _circuitOpenUntilUtc = null; } }

    private void RecordCircuitFailure(bool openImmediately)
    {
        lock (_circuitGate)
        {
            _consecutiveFailures++;
            if (openImmediately || _consecutiveFailures >= 2) _circuitOpenUntilUtc = DateTime.UtcNow.Add(CircuitCooldown);
        }
    }

    private float[]? ValidateAndNormalizeNative(float[] raw)
    {
        if (raw.Length == 0) return null;
        if (raw.Length != _dimensions)
        {
            _logger.LogError("Embedding dimension mismatch for {Model}: expected {ExpectedDimensions} dims, received {ActualDimensions}. Degrading item to {Fallback}.", _configuredModel, _dimensions, raw.Length, _localFallback.ModelName);
            return null;
        }
        double sumSq = 0d;
        for (int i = 0; i < raw.Length; i++) sumSq += raw[i] * raw[i];
        if (sumSq > 1e-12) { float inv = (float)(1.0 / Math.Sqrt(sumSq)); for (int i = 0; i < raw.Length; i++) raw[i] *= inv; }
        return raw;
    }

    private string ApplyTaskPrefix(string text, EmbeddingInputKind inputKind)
    {
        if (!_useTaskPrefixes || string.IsNullOrWhiteSpace(text)) return text;
        if (text.StartsWith("search_document:", StringComparison.OrdinalIgnoreCase) || text.StartsWith("search_query:", StringComparison.OrdinalIgnoreCase)) return text;
        return (inputKind == EmbeddingInputKind.Query ? "search_query: " : "search_document: ") + text;
    }

    private static int ResolveDefaultDimensions(string providerMode, string modelName)
    {
        if (providerMode == ModeLocalHash) return DeterministicLocalEmbeddingProvider.VectorDimensions;
        string lower = (modelName ?? string.Empty).Trim().ToLowerInvariant();
        if (providerMode == ModeOllama)
        {
            if (lower.Contains("mxbai-embed-large", StringComparison.Ordinal) || lower.Contains("bge-m3", StringComparison.Ordinal) || lower.Contains("snowflake-arctic-embed", StringComparison.Ordinal)) return 1024;
            return lower.Contains("all-minilm", StringComparison.Ordinal) ? 384 : 768;
        }
        if (providerMode == ModeGemini) return lower.Contains("gemini-embedding-001", StringComparison.Ordinal) ? 3072 : 768;
        return lower.Contains("text-embedding-3-large", StringComparison.Ordinal) ? 3072 : 1536;
    }

    private static string BuildGeminiBatchUrl(string rawEndpoint, string modelName)
    {
        string trimmed = rawEndpoint.Trim().TrimEnd('/');
        if (trimmed.Contains("{model}", StringComparison.OrdinalIgnoreCase)) trimmed = trimmed.Replace("{model}", Uri.EscapeDataString(modelName), StringComparison.OrdinalIgnoreCase);
        if (trimmed.EndsWith(":batchEmbedContents", StringComparison.OrdinalIgnoreCase)) return trimmed;
        if (trimmed.EndsWith(":embedContent", StringComparison.OrdinalIgnoreCase)) return trimmed[..^":embedContent".Length] + ":batchEmbedContents";
        if (trimmed.EndsWith("/models", StringComparison.OrdinalIgnoreCase)) return $"{trimmed}/{Uri.EscapeDataString(modelName)}:batchEmbedContents";
        return $"{trimmed}/models/{Uri.EscapeDataString(modelName)}:batchEmbedContents";
    }

    private static float[] ReadFloatArray(JsonElement arr)
    {
        var result = new float[arr.GetArrayLength()];
        int i = 0;
        foreach (var el in arr.EnumerateArray()) result[i++] = el.GetSingle();
        return result;
    }

    private static string NormalizeMode(string? raw) => string.IsNullOrWhiteSpace(raw) ? ModeLocalHash : raw.Trim().ToUpperInvariant() switch
    {
        ModeOllama => ModeOllama,
        ModeOpenAiCompatible or "OPENAI" => ModeOpenAiCompatible,
        ModeGemini or "GOOGLE" => ModeGemini,
        _ => ModeLocalHash
    };

    private static string? FirstNonBlank(params string?[] candidates) => candidates.FirstOrDefault(c => !string.IsNullOrWhiteSpace(c))?.Trim();
}
