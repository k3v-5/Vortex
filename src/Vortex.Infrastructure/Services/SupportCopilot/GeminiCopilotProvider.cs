using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Net.Http.Json;
using System.Text;
using System.Text.Json;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using Vortex.Application.Features.ScreenControl;
using Vortex.Application.Features.SupportCopilot;

namespace Vortex.Infrastructure.Services.SupportCopilot;

public sealed class GeminiCopilotProvider : ICopilotAiProvider
{
    public string ProviderKey => CopilotProviders.Gemini;

    private const string DefaultBaseEndpoint = "https://generativelanguage.googleapis.com/v1beta";
    private const string DefaultModel = "gemini-2.0-flash";

    private readonly HttpClient _httpClient;
    private readonly IConfiguration _configuration;
    private readonly ILogger<GeminiCopilotProvider> _logger;
    private readonly IPiiRedactionGuard? _piiGuard;
    private readonly IOperationalRecordLookupService? _operationalLookup;
    private readonly IVortexMcpServerService? _mcpServer;
    private readonly IOptionsMonitor<CopilotLlmOptions>? _llmOptions;

    public GeminiCopilotProvider(
        HttpClient httpClient,
        IConfiguration configuration,
        ILogger<GeminiCopilotProvider> logger,
        IPiiRedactionGuard? piiGuard = null,
        IOperationalRecordLookupService? operationalLookup = null,
        IVortexMcpServerService? mcpServer = null,
        IOptionsMonitor<CopilotLlmOptions>? llmOptions = null)
    {
        _httpClient = httpClient;
        _configuration = configuration;
        _logger = logger;
        _piiGuard = piiGuard;
        _operationalLookup = operationalLookup;
        _mcpServer = mcpServer;
        _llmOptions = llmOptions;
    }

    public async Task<CopilotProviderReply> GenerateResponseAsync(
        CopilotPromptContext context,
        CancellationToken cancellationToken = default)
    {
        var sw = Stopwatch.StartNew();
        var isEnglish = string.Equals(context.Language, "en", StringComparison.OrdinalIgnoreCase);

        var opts = ResolveOptions();
        opts.TryGetProviderSettings(ProviderKey, out var cfg);

        string? ctxModel = CopilotLlmOptions.IsLegacyDefaultModel(context.ConfiguredModelName, ProviderKey)
            ? null
            : context.ConfiguredModelName?.Trim();
        string modelName = AnthropicCopilotProvider.FirstNonBlank(
            ctxModel,
            cfg?.ModelName,
            _configuration["Copilot:GeminiModelName"],
            Environment.GetEnvironmentVariable("VORTEX_GEMINI_MODEL"),
            DefaultModel)!;

        string rawEndpoint = AnthropicCopilotProvider.FirstNonBlank(
            AnthropicCopilotProvider.NonLegacyEndpoint(context.ConfiguredEndpointUrl),
            cfg?.EndpointUrl,
            _configuration["Copilot:GeminiEndpointUrl"],
            Environment.GetEnvironmentVariable("VORTEX_GEMINI_ENDPOINT"),
            DefaultBaseEndpoint)!;
        string endpoint = BuildGenerateContentUrl(rawEndpoint, modelName);

        string? apiKey = AnthropicCopilotProvider.FirstNonBlank(
            cfg?.ApiKey,
            _configuration["Copilot:GeminiApiKey"],
            _configuration["Copilot:ApiKey"],
            Environment.GetEnvironmentVariable("GEMINI_API_KEY"),
            Environment.GetEnvironmentVariable("GOOGLE_API_KEY"),
            Environment.GetEnvironmentVariable("VORTEX_GEMINI_API_KEY"));

        int maxTokens = Math.Clamp(cfg?.MaxTokens ?? 640, 128, 4096);
        double temperature = cfg?.Temperature ?? 0.2;

        if (string.IsNullOrWhiteSpace(apiKey))
        {
            sw.Stop();
            _logger.LogWarning("GeminiCopilotProvider: API key not configured. Triggering fallback.");
            return AnthropicCopilotProvider.BuildUnavailableReply(sw.ElapsedMilliseconds, isEnglish, ProviderKey,
                isEnglish
                    ? "Gemini Copilot service is not configured. Routing your request to guided support."
                    : "El servicio Gemini del asistente no está configurado. Canalizando tu consulta con soporte guiado.",
                "Gemini API key not configured; automatic handoff to fallback/support.");
        }

        int timeoutSeconds = Math.Clamp(opts.TimeoutSeconds > 0 ? opts.TimeoutSeconds : 15, 3, 60);
        using var timeoutCts = CancellationTokenSource.CreateLinkedTokenSource(cancellationToken);
        timeoutCts.CancelAfter(TimeSpan.FromSeconds(timeoutSeconds));

        try
        {
            var plan = CopilotOrchestrator.BuildPlan(context.UserPrompt, context.ActiveScreenErrors, context.ScreenKey);
            var prefetched = await AnthropicCopilotProvider.PrefetchRecordsAsync(context, plan, _operationalLookup, _logger, timeoutCts.Token);
            string systemPrompt = AnthropicCopilotProvider.BuildSystemPrompt(context, isEnglish);
            string userPrompt = AnthropicCopilotProvider.BuildUserPrompt(context, plan, prefetched, isEnglish, _piiGuard);
            var contents = BuildGeminiContents(context, userPrompt, _piiGuard);
            var functionDeclarations = prefetched.Count > 0 ? Array.Empty<object>() : BuildFunctionDeclarations(context, plan);

            var (replyText, finishReason) = await ExecuteToolLoopAsync(
                endpoint, apiKey, maxTokens, temperature, systemPrompt, contents, context, functionDeclarations, timeoutCts.Token);

            var guard = CopilotOutputGuard.Evaluate(replyText, finishReason, context.IncludeTechnicalReferences, isEnglish);
            if (guard.ShouldFallbackToRuleEngine)
            {
                sw.Stop();
                _logger.LogWarning("GeminiCopilotProvider blocked by guard ({Reason}) for {Model}.", guard.ViolationReason, modelName);
                return AnthropicCopilotProvider.BuildUnavailableReply(sw.ElapsedMilliseconds, isEnglish, ProviderKey,
                    isEnglish ? "Switching to guided screen assistance." : "Cambiando a asistencia guiada de pantalla.",
                    $"Output guardrail triggered: {guard.ViolationReason}");
            }

            string verifiedText = CopilotOrchestrator.AppendVerifiedUiActions(guard.SanitizedText, context, plan, isEnglish);
            sw.Stop();
            return new CopilotProviderReply(
                true, ProviderKey, verifiedText, 0.90m,
                $"LLM_{plan.Intent.ToString().ToUpperInvariant()}", (int)sw.ElapsedMilliseconds);
        }
        catch (Exception ex) when (ex is HttpRequestException or TaskCanceledException or InvalidOperationException or JsonException)
        {
            sw.Stop();
            _logger.LogWarning(ex, "GeminiCopilotProvider request failed at {Endpoint}", endpoint);
            return AnthropicCopilotProvider.BuildUnavailableReply(sw.ElapsedMilliseconds, isEnglish, ProviderKey,
                isEnglish ? "Gemini Copilot service is unreachable." : "El servicio Gemini no está accesible en este momento.",
                "Gemini provider connection or timeout error; automatic handoff to fallback/support.");
        }
    }

    private async Task<(string? Content, string? FinishReason)> ExecuteToolLoopAsync(
        string endpoint, string apiKey, int maxTokens, double temperature, string systemPrompt,
        List<object> contents, CopilotPromptContext context, object[] declarations, CancellationToken ct)
    {
        const int maxIterations = 2;
        bool useTools = declarations.Length > 0;

        for (int iter = 0; iter <= maxIterations; iter++)
        {
            object[]? activeDecls = useTools && iter < maxIterations ? declarations : null;
            using var res = await SendAsync(endpoint, apiKey, maxTokens, temperature, systemPrompt, contents, activeDecls, ct);

            if (res.StatusCode == HttpStatusCode.BadRequest && useTools && iter == 0)
            {
                _logger.LogWarning("Gemini endpoint rejected functionDeclarations with HTTP 400. Retrying without tools.");
                useTools = false;
                using var retry = await SendAsync(endpoint, apiKey, maxTokens, temperature, systemPrompt, contents, null, ct);
                if (!retry.IsSuccessStatusCode) return (null, null);
                return await ParseFinalTextAsync(retry, ct);
            }

            if (!res.IsSuccessStatusCode)
            {
                _logger.LogWarning("Gemini endpoint returned HTTP {StatusCode}.", res.StatusCode);
                return (null, null);
            }

            await using var stream = await res.Content.ReadAsStreamAsync(ct);
            using var doc = await JsonDocument.ParseAsync(stream, cancellationToken: ct);
            if (!TryGetFirstCandidate(doc.RootElement, out var partsArr, out var finishReason))
                return (null, finishReason);

            var calls = new List<(string Name, string ArgsJson)>();
            var textSb = new StringBuilder();
            foreach (var part in partsArr.EnumerateArray())
            {
                if (part.TryGetProperty("text", out var txt) && txt.ValueKind == JsonValueKind.String)
                    textSb.Append(txt.GetString());
                if (part.TryGetProperty("functionCall", out var fc) && fc.ValueKind == JsonValueKind.Object)
                {
                    string name = fc.TryGetProperty("name", out var nP) ? (nP.GetString() ?? string.Empty) : string.Empty;
                    string args = fc.TryGetProperty("args", out var aP) ? aP.GetRawText() : "{}";
                    calls.Add((name, args));
                }
            }

            if (!useTools || iter >= maxIterations || calls.Count == 0)
            {
                string text = textSb.ToString().Trim();
                return (string.IsNullOrWhiteSpace(text) ? null : text, finishReason);
            }

            contents.Add(new { role = "model", parts = partsArr.Clone() });
            var responseParts = new List<object>(calls.Count);
            foreach (var (name, args) in calls)
            {
                string output = await AnthropicCopilotProvider.ExecuteToolCallStaticAsync(
                    name, args, context, _operationalLookup, _mcpServer, ct);
                object responseObj = TryParseJsonObject(output, _logger);
                responseParts.Add(new { functionResponse = new { name, response = responseObj } });
            }
            contents.Add(new { role = "user", parts = responseParts });
        }

        return (null, null);
    }

    private async Task<HttpResponseMessage> SendAsync(
        string endpoint, string apiKey, int maxTokens, double temperature, string systemPrompt,
        List<object> contents, object[]? declarations, CancellationToken ct)
    {
        using var req = new HttpRequestMessage(HttpMethod.Post, endpoint);
        req.Headers.Add("x-goog-api-key", apiKey);

        var sys = new { parts = new[] { new { text = systemPrompt } } };
        var genCfg = new { temperature, maxOutputTokens = maxTokens };
        object payload = declarations is { Length: > 0 }
            ? new { systemInstruction = sys, contents, generationConfig = genCfg, tools = new[] { new { functionDeclarations = declarations } } }
            : new { systemInstruction = sys, contents, generationConfig = genCfg };

        req.Content = JsonContent.Create(payload);
        return await _httpClient.SendAsync(req, ct);
    }

    private static async Task<(string? Content, string? FinishReason)> ParseFinalTextAsync(HttpResponseMessage res, CancellationToken ct)
    {
        await using var stream = await res.Content.ReadAsStreamAsync(ct);
        using var doc = await JsonDocument.ParseAsync(stream, cancellationToken: ct);
        if (!TryGetFirstCandidate(doc.RootElement, out var partsArr, out var finishReason))
            return (null, finishReason);
        var sb = new StringBuilder();
        foreach (var p in partsArr.EnumerateArray())
            if (p.TryGetProperty("text", out var t) && t.ValueKind == JsonValueKind.String)
                sb.Append(t.GetString());
        string text = sb.ToString().Trim();
        return (string.IsNullOrWhiteSpace(text) ? null : text, finishReason);
    }

    private static bool TryGetFirstCandidate(JsonElement root, out JsonElement partsArr, out string? finishReason)
    {
        partsArr = default;
        finishReason = null;
        if (!root.TryGetProperty("candidates", out var cands) || cands.ValueKind != JsonValueKind.Array || cands.GetArrayLength() == 0)
            return false;

        var first = cands[0];
        if (first.TryGetProperty("finishReason", out var fr) && fr.ValueKind == JsonValueKind.String)
        {
            string? raw = fr.GetString();
            finishReason = string.Equals(raw, "MAX_TOKENS", StringComparison.OrdinalIgnoreCase) ? "length" : raw;
        }
        return first.TryGetProperty("content", out var content)
            && content.TryGetProperty("parts", out partsArr)
            && partsArr.ValueKind == JsonValueKind.Array;
    }

    private object[] BuildFunctionDeclarations(CopilotPromptContext context, CopilotOrchestrationPlan plan)
    {
        if (plan.Intent != CopilotIntent.LiveDataQuery || !context.AllowRecordLevelLookup || _operationalLookup == null)
            return Array.Empty<object>();
        if (_mcpServer != null)
            return _mcpServer.GetToolDescriptors().Where(t => t.Name == "vortex_query_operational_records")
                .Select(t => (object)new { name = t.Name, description = t.Description, parameters = t.InputSchema }).ToArray();
        return new object[]
        {
            new
            {
                name = "vortex_query_operational_records",
                description = "Queries live company operational records (max 10 rows) with server-side RBAC and PII redaction.",
                parameters = new
                {
                    type = "object",
                    properties = new { domain = new { type = "string" }, searchTerm = new { type = "string" }, statusFilter = new { type = "string" }, maxRows = new { type = "integer" } },
                    required = new[] { "domain" }
                }
            }
        };
    }

    private static List<object> BuildGeminiContents(CopilotPromptContext context, string userPrompt, IPiiRedactionGuard? piiGuard)
    {
        var contents = new List<object>();
        if (context.ConversationHistory is { Count: > 0 })
        {
            foreach (var h in context.ConversationHistory.TakeLast(8))
            {
                if (string.IsNullOrWhiteSpace(h.Content)) continue;
                string role = string.Equals(h.Role, "assistant", StringComparison.OrdinalIgnoreCase) ? "model" : "user";
                string text = piiGuard != null ? piiGuard.Redact(h.Content).RedactedText : h.Content;
                contents.Add(new { role, parts = new[] { new { text } } });
            }
        }
        contents.Add(new { role = "user", parts = new[] { new { text = userPrompt } } });
        return contents;
    }

    private CopilotLlmOptions ResolveOptions()
    {
        if (_llmOptions != null) return _llmOptions.CurrentValue;
        var bound = new CopilotLlmOptions();
        _configuration.GetSection(CopilotLlmOptions.SectionName).Bind(bound);
        return bound;
    }

    private static string BuildGenerateContentUrl(string rawEndpoint, string modelName)
    {
        string trimmed = rawEndpoint.Trim().TrimEnd('/');
        if (trimmed.Contains("{model}", StringComparison.OrdinalIgnoreCase))
            return trimmed.Replace("{model}", Uri.EscapeDataString(modelName), StringComparison.OrdinalIgnoreCase);
        if (trimmed.Contains(":generateContent", StringComparison.OrdinalIgnoreCase))
            return trimmed;
        if (trimmed.EndsWith("/models", StringComparison.OrdinalIgnoreCase))
            return $"{trimmed}/{Uri.EscapeDataString(modelName)}:generateContent";
        return $"{trimmed}/models/{Uri.EscapeDataString(modelName)}:generateContent";
    }

    private static object TryParseJsonObject(string json, ILogger logger)
    {
        try
        {
            using var doc = JsonDocument.Parse(json);
            if (doc.RootElement.ValueKind == JsonValueKind.Object)
                return doc.RootElement.Clone();
            return new { result = doc.RootElement.Clone() };
        }
        catch (JsonException ex)
        {
            logger.LogDebug(ex, "Tool output was not a JSON object; wrapping raw string for Gemini functionResponse.");
            return new { result = json };
        }
    }
}
