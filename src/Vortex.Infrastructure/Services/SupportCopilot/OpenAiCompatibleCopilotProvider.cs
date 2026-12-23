using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using Vortex.Application.Features.ScreenControl;
using Vortex.Application.Features.SupportCopilot;

namespace Vortex.Infrastructure.Services.SupportCopilot;

public partial class OpenAiCompatibleCopilotProvider : ICopilotAiProvider
{
    public string ProviderKey => CopilotProviders.OpenAiCompatible;

    private readonly HttpClient _httpClient;
    private readonly IConfiguration _configuration;
    private readonly ILogger<OpenAiCompatibleCopilotProvider> _logger;
    private readonly IPiiRedactionGuard? _piiGuard;
    private readonly IOperationalRecordLookupService? _operationalLookup;
    private readonly IVortexMcpServerService? _mcpServer;
    private readonly IOptionsMonitor<CopilotLlmOptions>? _llmOptions;

    public OpenAiCompatibleCopilotProvider(
        HttpClient httpClient,
        IConfiguration configuration,
        ILogger<OpenAiCompatibleCopilotProvider> logger,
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

        var opts = ResolveCurrentOptions();
        string requestedKey = ResolveRequestedProviderKey(context, opts);
        var (endpoint, apiKey, modelName, isAzureEndpoint, requiresApiKey) = ResolveConnection(context, opts, requestedKey);
        string replyProviderKey = string.IsNullOrWhiteSpace(requestedKey) ? ProviderKey : requestedKey;

        if (string.IsNullOrWhiteSpace(endpoint) || (requiresApiKey && string.IsNullOrWhiteSpace(apiKey)))
        {
            sw.Stop();
            _logger.LogWarning(
                "OpenAiCompatibleCopilotProvider ({Provider}): Endpoint or required API key not configured. Triggering fallback.",
                replyProviderKey);
            return BuildUnavailableReply(sw.ElapsedMilliseconds, isEnglish, replyProviderKey,
                isEnglish
                    ? "External LLM Copilot service is currently not configured or unavailable. Seamlessly routing your screen issue to a company support executive."
                    : "El servicio del asistente inteligente no está configurado o no está disponible. Canalizando tu consulta con un ejecutivo de soporte.",
                isEnglish
                    ? "LLM provider endpoint/key not configured; automatic handoff to company support executive."
                    : "Proveedor LLM no configurado; transferencia automática a ejecutivo de soporte.");
        }

        int timeoutSeconds = Math.Clamp(
            opts.TimeoutSeconds > 0 ? opts.TimeoutSeconds : (_configuration.GetValue<int?>("Copilot:TimeoutSeconds") ?? 15),
            3,
            60);
        using var timeoutCts = CancellationTokenSource.CreateLinkedTokenSource(cancellationToken);
        timeoutCts.CancelAfter(TimeSpan.FromSeconds(timeoutSeconds));

        try
        {
            var plan = CopilotOrchestrator.BuildPlan(context.UserPrompt, context.ActiveScreenErrors, context.ScreenKey);
            var prefetchedRecords = await TryPrefetchOperationalRecordsAsync(context, plan, timeoutCts.Token);
            var messages = BuildInitialMessages(context, plan, prefetchedRecords, isEnglish);
            object[] toolDefinitions = prefetchedRecords.Count > 0
                ? Array.Empty<object>()
                : ResolveToolDefinitions(context, plan);

            var (replyText, finishReason) = await ExecuteCompletionWithToolLoopAsync(
                endpoint,
                apiKey,
                isAzureEndpoint,
                modelName,
                messages,
                context,
                toolDefinitions,
                timeoutCts.Token);

            var guard = CopilotOutputGuard.Evaluate(
                replyText,
                finishReason,
                context.IncludeTechnicalReferences,
                isEnglish);

            if (guard.ShouldFallbackToRuleEngine)
            {
                sw.Stop();
                _logger.LogWarning(
                    "OpenAiCompatibleCopilotProvider ({Provider}) output blocked by guard ({Violation}) for model {Model}. Falling back.",
                    replyProviderKey, guard.ViolationReason, modelName);
                return BuildUnavailableReply(sw.ElapsedMilliseconds, isEnglish, replyProviderKey,
                    isEnglish
                        ? "Switching to guided screen assistance for a clearer answer."
                        : "Cambiando a asistencia guiada de pantalla para ofrecer una respuesta más clara.",
                    $"Output guardrail triggered: {guard.ViolationReason}");
            }

            string verifiedText = CopilotOrchestrator.AppendVerifiedUiActions(
                guard.SanitizedText, context, plan, isEnglish);

            sw.Stop();
            return new CopilotProviderReply(
                IsAvailable: true,
                ProviderKey: replyProviderKey,
                ReplyText: verifiedText,
                ConfidenceScore: 0.88m,
                MatchedRuleOrTopicCode: $"LLM_{plan.Intent.ToString().ToUpperInvariant()}",
                LatencyMs: (int)sw.ElapsedMilliseconds);
        }
        catch (Exception ex) when (ex is HttpRequestException or OperationCanceledException or InvalidOperationException or System.Text.Json.JsonException)
        {
            sw.Stop();
            _logger.LogWarning(ex, "Failed to call LLM provider {Provider} at endpoint {Endpoint}", replyProviderKey, endpoint);
            return BuildUnavailableReply(sw.ElapsedMilliseconds, isEnglish, replyProviderKey,
                isEnglish
                    ? "LLM Copilot service is currently unreachable."
                    : "El servicio del asistente inteligente no está accesible en este momento.",
                "LLM provider connection or timeout error; automatic handoff to fallback/support.");
        }
    }

    private CopilotLlmOptions ResolveCurrentOptions()
    {
        if (_llmOptions != null)
            return _llmOptions.CurrentValue;

        var bound = new CopilotLlmOptions();
        _configuration.GetSection(CopilotLlmOptions.SectionName).Bind(bound);
        return bound;
    }

    private static string ResolveRequestedProviderKey(CopilotPromptContext context, CopilotLlmOptions opts)
    {
        string ctxKey = CopilotProviders.Normalize(context.ConfiguredProviderKey);
        if (!string.IsNullOrWhiteSpace(ctxKey) && CopilotProviders.IsOpenAiCompatibleFamily(ctxKey))
            return ctxKey;

        string globalKey = CopilotProviders.Normalize(opts.ActiveProvider);
        if (!string.IsNullOrWhiteSpace(globalKey) && CopilotProviders.IsOpenAiCompatibleFamily(globalKey))
            return globalKey;

        return CopilotProviders.OpenAiCompatible;
    }

    private (string? Endpoint, string? ApiKey, string ModelName, bool IsAzureEndpoint, bool RequiresApiKey) ResolveConnection(
        CopilotPromptContext context,
        CopilotLlmOptions opts,
        string requestedKey)
    {
        opts.TryGetProviderSettings(requestedKey, out var providerCfg);
        bool isAzureKey = string.Equals(requestedKey, CopilotProviders.AzureOpenAi, StringComparison.OrdinalIgnoreCase);
        bool isOpenAiKey = string.Equals(requestedKey, CopilotProviders.OpenAi, StringComparison.OrdinalIgnoreCase);
        bool isOllamaKey = string.Equals(requestedKey, CopilotProviders.OllamaLocal, StringComparison.OrdinalIgnoreCase);

        bool hasRemoteOpenAiCompatConfig = !string.IsNullOrWhiteSpace(NonOllama(context.ConfiguredEndpointUrl))
            || !string.IsNullOrWhiteSpace(providerCfg?.EndpointUrl)
            || !string.IsNullOrWhiteSpace(opts.EndpointUrl)
            || !string.IsNullOrWhiteSpace(_configuration["Copilot:EndpointUrl"])
            || !string.IsNullOrWhiteSpace(Environment.GetEnvironmentVariable("VORTEX_COPILOT_ENDPOINT"));

        string effectiveMode = context.ActiveLlmMode?.Trim() ?? string.Empty;
        bool useLocalLlm = isOllamaKey || (!isAzureKey && !isOpenAiKey && !hasRemoteOpenAiCompatConfig
            && string.Equals(effectiveMode, "LOCAL_LLM", StringComparison.OrdinalIgnoreCase));

        if (useLocalLlm && !isOllamaKey)
        {
            opts.TryGetProviderSettings(CopilotProviders.OllamaLocal, out var localCfg);
            providerCfg ??= localCfg;
        }

        string? endpoint = useLocalLlm
            ? FirstNonBlank(
                context.ConfiguredEndpointUrl,
                providerCfg?.EndpointUrl,
                opts.LocalEndpointUrl,
                _configuration["Copilot:LocalEndpointUrl"],
                Environment.GetEnvironmentVariable("VORTEX_LOCAL_LLM_ENDPOINT"),
                "http://127.0.0.1:11434/v1/chat/completions")
            : FirstNonBlank(
                NonOllama(context.ConfiguredEndpointUrl),
                providerCfg?.EndpointUrl,
                opts.EndpointUrl,
                _configuration["Copilot:EndpointUrl"],
                Environment.GetEnvironmentVariable("VORTEX_COPILOT_ENDPOINT"),
                isOpenAiKey ? "https://api.openai.com/v1/chat/completions" : null);

        bool isAzureEndpoint = isAzureKey || (!string.IsNullOrWhiteSpace(endpoint)
            && endpoint.Contains(".openai.azure.com", StringComparison.OrdinalIgnoreCase));

        if (isAzureEndpoint && !string.IsNullOrWhiteSpace(endpoint)
            && !endpoint.Contains("api-version=", StringComparison.OrdinalIgnoreCase))
        {
            string apiVersion = FirstNonBlank(providerCfg?.ApiVersion, _configuration["Copilot:AzureApiVersion"]) ?? "2024-06-01";
            endpoint = endpoint.Contains('?') ? $"{endpoint}&api-version={apiVersion}" : $"{endpoint}?api-version={apiVersion}";
        }

        string? apiKey = useLocalLlm
            ? FirstNonBlank(
                providerCfg?.ApiKey,
                opts.LocalApiKey,
                _configuration["Copilot:LocalApiKey"],
                Environment.GetEnvironmentVariable("VORTEX_LOCAL_LLM_API_KEY"))
            : FirstNonBlank(
                providerCfg?.ApiKey,
                opts.ApiKey,
                _configuration["Copilot:ApiKey"],
                Environment.GetEnvironmentVariable("VORTEX_COPILOT_API_KEY"),
                isOpenAiKey ? Environment.GetEnvironmentVariable("OPENAI_API_KEY") : null);

        string? contextModel = CopilotLlmOptions.IsLegacyDefaultModel(
            context.ConfiguredModelName,
            useLocalLlm ? CopilotProviders.OllamaLocal : requestedKey)
            ? null
            : context.ConfiguredModelName?.Trim();

        string modelName = useLocalLlm
            ? FirstNonBlank(
                contextModel,
                providerCfg?.ModelName,
                opts.LocalModelName,
                _configuration["Copilot:LocalModelName"],
                Environment.GetEnvironmentVariable("VORTEX_LOCAL_LLM_MODEL"),
                "qwen2.5:3b")!
            : FirstNonBlank(
                contextModel,
                providerCfg?.ModelName,
                opts.ModelName,
                _configuration["Copilot:ModelName"],
                Environment.GetEnvironmentVariable("VORTEX_COPILOT_MODEL"),
                "gpt-4o-mini")!;

        bool requiresApiKey = !useLocalLlm && (isOpenAiKey || isAzureEndpoint);
        return (endpoint, apiKey, modelName, isAzureEndpoint, requiresApiKey);
    }

    private object[] ResolveToolDefinitions(CopilotPromptContext context, CopilotOrchestrationPlan plan)
    {
        if (plan.Intent != CopilotIntent.LiveDataQuery
            || !context.AllowRecordLevelLookup
            || _operationalLookup == null)
        {
            return Array.Empty<object>();
        }

        if (_mcpServer != null)
        {
            var lookupOnlyPlan = plan with
            {
                AllowedMcpTools = new[] { "vortex_query_operational_records" }
            };
            return CopilotOrchestrator.BuildOpenAiToolDefinitions(lookupOnlyPlan, _mcpServer);
        }

        return OperationalToolsDefinition;
    }

    private string RedactIfAvailable(string? text) =>
        string.IsNullOrEmpty(text)
            ? string.Empty
            : (_piiGuard != null ? _piiGuard.Redact(text).RedactedText : text);

    private static string? NonOllama(string? endpointUrl) =>
        string.IsNullOrWhiteSpace(endpointUrl) || CopilotLlmOptions.IsLegacyDefaultEndpoint(endpointUrl, CopilotProviders.OpenAi)
            ? null
            : endpointUrl.Trim();

    private static string? FirstNonBlank(params string?[] candidates)
    {
        foreach (var candidate in candidates)
        {
            if (!string.IsNullOrWhiteSpace(candidate))
                return candidate.Trim();
        }
        return null;
    }

    private static CopilotProviderReply BuildUnavailableReply(
        long latencyMs,
        bool isEnglish,
        string providerKey,
        string replyText,
        string reason) =>
        new(
            IsAvailable: false,
            ProviderKey: providerKey,
            ReplyText: replyText,
            ConfidenceScore: 0.0m,
            MatchedRuleOrTopicCode: null,
            LatencyMs: (int)latencyMs,
            RecommendExecutiveEscalation: true,
            EscalationReason: reason);
}
