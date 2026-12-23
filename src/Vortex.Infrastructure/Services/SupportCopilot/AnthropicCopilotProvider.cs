using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Net.Http.Json;
using System.Text;
using System.Text.Json;
using System.Text.RegularExpressions;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using Vortex.Application.Features.ScreenControl;
using Vortex.Application.Features.ScreenControl.DTOs;
using Vortex.Application.Features.SupportCopilot;

namespace Vortex.Infrastructure.Services.SupportCopilot;

public sealed class AnthropicCopilotProvider : ICopilotAiProvider
{
    public string ProviderKey => CopilotProviders.Anthropic;

    private const string DefaultEndpoint = "https://api.anthropic.com/v1/messages";
    private const string DefaultModel = "claude-sonnet-4-20250514";
    private const string DefaultApiVersion = "2023-06-01";

    private readonly HttpClient _httpClient;
    private readonly IConfiguration _configuration;
    private readonly ILogger<AnthropicCopilotProvider> _logger;
    private readonly IPiiRedactionGuard? _piiGuard;
    private readonly IOperationalRecordLookupService? _operationalLookup;
    private readonly IVortexMcpServerService? _mcpServer;
    private readonly IOptionsMonitor<CopilotLlmOptions>? _llmOptions;

    public AnthropicCopilotProvider(
        HttpClient httpClient,
        IConfiguration configuration,
        ILogger<AnthropicCopilotProvider> logger,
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
        bool isEnglish = string.Equals(context.Language, "en", StringComparison.OrdinalIgnoreCase);

        var opts = ResolveOptions();
        opts.TryGetProviderSettings(ProviderKey, out var cfg);

        string endpoint = FirstNonBlank(NonLegacyEndpoint(context.ConfiguredEndpointUrl), cfg?.EndpointUrl,
            _configuration["Copilot:AnthropicEndpointUrl"], Environment.GetEnvironmentVariable("VORTEX_ANTHROPIC_ENDPOINT"), DefaultEndpoint)!;
        string? apiKey = FirstNonBlank(cfg?.ApiKey, _configuration["Copilot:AnthropicApiKey"], _configuration["Copilot:ApiKey"],
            Environment.GetEnvironmentVariable("ANTHROPIC_API_KEY"), Environment.GetEnvironmentVariable("VORTEX_ANTHROPIC_API_KEY"));
        string? ctxModel = CopilotLlmOptions.IsLegacyDefaultModel(context.ConfiguredModelName, ProviderKey) ? null : context.ConfiguredModelName?.Trim();
        string modelName = FirstNonBlank(ctxModel, cfg?.ModelName, _configuration["Copilot:AnthropicModelName"],
            Environment.GetEnvironmentVariable("VORTEX_ANTHROPIC_MODEL"), DefaultModel)!;
        string apiVersion = FirstNonBlank(cfg?.ApiVersion, _configuration["Copilot:AnthropicVersion"], DefaultApiVersion)!;
        int maxTokens = Math.Clamp(cfg?.MaxTokens ?? 640, 128, 4096);
        double temperature = cfg?.Temperature ?? 0.2;

        if (string.IsNullOrWhiteSpace(apiKey))
        {
            sw.Stop();
            _logger.LogWarning("AnthropicCopilotProvider: API key not configured. Triggering fallback.");
            return BuildUnavailableReply(sw.ElapsedMilliseconds, isEnglish, ProviderKey,
                isEnglish
                    ? "Anthropic Copilot service is not configured. Routing your request to guided support."
                    : "El servicio Anthropic del asistente no está configurado. Canalizando tu consulta con soporte guiado.",
                "Anthropic API key not configured; automatic handoff to fallback/support.");
        }

        int timeoutSeconds = Math.Clamp(opts.TimeoutSeconds > 0 ? opts.TimeoutSeconds : 15, 3, 60);
        using var timeoutCts = CancellationTokenSource.CreateLinkedTokenSource(cancellationToken);
        timeoutCts.CancelAfter(TimeSpan.FromSeconds(timeoutSeconds));

        try
        {
            var plan = CopilotOrchestrator.BuildPlan(context.UserPrompt, context.ActiveScreenErrors, context.ScreenKey);
            var prefetched = await PrefetchRecordsAsync(context, plan, _operationalLookup, _logger, timeoutCts.Token);
            string systemPrompt = BuildSystemPrompt(context, isEnglish);
            string userPrompt = BuildUserPrompt(context, plan, prefetched, isEnglish, _piiGuard);
            var messages = BuildAlternatingMessages(context, userPrompt, _piiGuard);
            var tools = prefetched.Count > 0 ? Array.Empty<object>() : BuildAnthropicTools(context, plan, _operationalLookup, _mcpServer);

            var (replyText, finishReason) = await ExecuteToolLoopAsync(
                endpoint, apiKey, apiVersion, modelName, maxTokens, temperature,
                systemPrompt, messages, context, tools, timeoutCts.Token);

            var guard = CopilotOutputGuard.Evaluate(replyText, finishReason, context.IncludeTechnicalReferences, isEnglish);
            if (guard.ShouldFallbackToRuleEngine)
            {
                sw.Stop();
                _logger.LogWarning("AnthropicCopilotProvider blocked by guard ({Reason}) for {Model}.", guard.ViolationReason, modelName);
                return BuildUnavailableReply(sw.ElapsedMilliseconds, isEnglish, ProviderKey,
                    isEnglish ? "Switching to guided screen assistance." : "Cambiando a asistencia guiada de pantalla.",
                    $"Output guardrail triggered: {guard.ViolationReason}");
            }

            string verifiedText = CopilotOrchestrator.AppendVerifiedUiActions(guard.SanitizedText, context, plan, isEnglish);
            sw.Stop();
            return new CopilotProviderReply(true, ProviderKey, verifiedText, 0.90m,
                $"LLM_{plan.Intent.ToString().ToUpperInvariant()}", (int)sw.ElapsedMilliseconds);
        }
        catch (Exception ex) when (ex is HttpRequestException or TaskCanceledException or InvalidOperationException or JsonException)
        {
            sw.Stop();
            _logger.LogWarning(ex, "AnthropicCopilotProvider request failed at {Endpoint}", endpoint);
            return BuildUnavailableReply(sw.ElapsedMilliseconds, isEnglish, ProviderKey,
                isEnglish ? "Anthropic Copilot service is unreachable." : "El servicio Anthropic no está accesible en este momento.",
                "Anthropic provider connection or timeout error; automatic handoff to fallback/support.");
        }
    }

    private async Task<(string? Content, string? FinishReason)> ExecuteToolLoopAsync(
        string endpoint, string apiKey, string apiVersion, string modelName, int maxTokens, double temperature,
        string systemPrompt, List<object> messages, CopilotPromptContext context, object[] tools, CancellationToken ct)
    {
        const int maxIterations = 2;
        bool useTools = tools.Length > 0;

        for (int iter = 0; iter <= maxIterations; iter++)
        {
            object[]? activeTools = useTools && iter < maxIterations ? tools : null;
            using var res = await SendAsync(endpoint, apiKey, apiVersion, modelName, maxTokens, temperature, systemPrompt, messages, activeTools, ct);

            if (res.StatusCode == HttpStatusCode.BadRequest && useTools && iter == 0)
            {
                _logger.LogWarning("Anthropic endpoint rejected tools with HTTP 400. Retrying without tools.");
                useTools = false;
                using var retry = await SendAsync(endpoint, apiKey, apiVersion, modelName, maxTokens, temperature, systemPrompt, messages, null, ct);
                if (!retry.IsSuccessStatusCode) return (null, null);
                var (retryText, retryFinish, _, _) = await ParseResponseAsync(retry, ct);
                return (retryText, retryFinish);
            }

            if (!res.IsSuccessStatusCode)
            {
                _logger.LogWarning("Anthropic endpoint returned HTTP {StatusCode}.", res.StatusCode);
                return (null, null);
            }

            var (text, finishReason, contentClone, toolUses) = await ParseResponseAsync(res, ct);
            if (!useTools || iter >= maxIterations || toolUses.Count == 0 || contentClone == null)
                return (text, finishReason);

            messages.Add(new { role = "assistant", content = contentClone.Value });
            var toolResults = new List<object>(toolUses.Count);
            foreach (var (id, name, args) in toolUses)
            {
                string output = await ExecuteToolCallStaticAsync(name, args, context, _operationalLookup, _mcpServer, ct);
                toolResults.Add(new { type = "tool_result", tool_use_id = id, content = output });
            }
            messages.Add(new { role = "user", content = toolResults });
        }

        return (null, null);
    }

    private async Task<HttpResponseMessage> SendAsync(
        string endpoint, string apiKey, string apiVersion, string modelName, int maxTokens, double temperature,
        string systemPrompt, List<object> messages, object[]? tools, CancellationToken ct)
    {
        using var req = new HttpRequestMessage(HttpMethod.Post, endpoint);
        req.Headers.Add("x-api-key", apiKey);
        req.Headers.Add("anthropic-version", apiVersion);

        object payload = tools is { Length: > 0 }
            ? new { model = modelName, max_tokens = maxTokens, temperature, system = systemPrompt, messages, tools }
            : new { model = modelName, max_tokens = maxTokens, temperature, system = systemPrompt, messages };

        req.Content = JsonContent.Create(payload);
        return await _httpClient.SendAsync(req, ct);
    }

    private static async Task<(string? Text, string? FinishReason, JsonElement? ContentClone, List<(string Id, string Name, string ArgsJson)> ToolUses)>
        ParseResponseAsync(HttpResponseMessage res, CancellationToken ct)
    {
        var toolUses = new List<(string Id, string Name, string ArgsJson)>();
        await using var stream = await res.Content.ReadAsStreamAsync(ct);
        using var doc = await JsonDocument.ParseAsync(stream, cancellationToken: ct);
        var root = doc.RootElement;
        string? stopReason = root.TryGetProperty("stop_reason", out var sr) && sr.ValueKind == JsonValueKind.String ? sr.GetString() : null;
        string? finish = string.Equals(stopReason, "max_tokens", StringComparison.OrdinalIgnoreCase) ? "length" : stopReason;

        if (!root.TryGetProperty("content", out var arr) || arr.ValueKind != JsonValueKind.Array)
            return (null, finish, null, toolUses);

        var sb = new StringBuilder();
        foreach (var block in arr.EnumerateArray())
        {
            string type = block.TryGetProperty("type", out var t) ? (t.GetString() ?? string.Empty) : string.Empty;
            if (type == "text" && block.TryGetProperty("text", out var txt))
                sb.Append(txt.GetString());
            else if (type == "tool_use")
            {
                string id = block.TryGetProperty("id", out var idP) ? (idP.GetString() ?? Guid.NewGuid().ToString("N")) : Guid.NewGuid().ToString("N");
                string name = block.TryGetProperty("name", out var nP) ? (nP.GetString() ?? string.Empty) : string.Empty;
                string args = block.TryGetProperty("input", out var inP) ? inP.GetRawText() : "{}";
                toolUses.Add((id, name, args));
            }
        }
        string text = sb.ToString().Trim();
        return (string.IsNullOrWhiteSpace(text) ? null : text, finish, arr.Clone(), toolUses);
    }

    private CopilotLlmOptions ResolveOptions()
    {
        if (_llmOptions != null) return _llmOptions.CurrentValue;
        var bound = new CopilotLlmOptions();
        _configuration.GetSection(CopilotLlmOptions.SectionName).Bind(bound);
        return bound;
    }

    private static List<object> BuildAlternatingMessages(CopilotPromptContext context, string userPrompt, IPiiRedactionGuard? piiGuard)
    {
        var turns = new List<(string Role, string Text)>();
        if (context.ConversationHistory is { Count: > 0 })
        {
            foreach (var h in context.ConversationHistory.TakeLast(8))
            {
                if (string.IsNullOrWhiteSpace(h.Content)) continue;
                string role = string.Equals(h.Role, "assistant", StringComparison.OrdinalIgnoreCase) ? "assistant" : "user";
                string text = piiGuard != null ? piiGuard.Redact(h.Content).RedactedText : h.Content;
                if (turns.Count == 0 && role == "assistant") continue;
                if (turns.Count > 0 && turns[^1].Role == role) turns[^1] = (role, $"{turns[^1].Text}\n\n{text}");
                else turns.Add((role, text));
            }
        }
        if (turns.Count > 0 && turns[^1].Role == "user") turns[^1] = ("user", $"{turns[^1].Text}\n\n{userPrompt}");
        else turns.Add(("user", userPrompt));
        return turns.Select(t => (object)new { role = t.Role, content = t.Text }).ToList();
    }

    internal static async Task<IReadOnlyList<OperationalRecordItemDto>> PrefetchRecordsAsync(
        CopilotPromptContext context, CopilotOrchestrationPlan plan,
        IOperationalRecordLookupService? lookup, ILogger logger, CancellationToken ct)
    {
        if (plan.Intent != CopilotIntent.LiveDataQuery || !context.AllowRecordLevelLookup || lookup == null
            || (!string.IsNullOrWhiteSpace(context.UserPrompt) && Regex.IsMatch(context.UserPrompt, @"\b[A-Za-z]{2,8}-\d{2,}\b")))
            return Array.Empty<OperationalRecordItemDto>();

        string? domain = CopilotOrchestrator.ResolveOperationalLookupDomain(context.UserPrompt, context.ScreenKey);
        if (string.IsNullOrWhiteSpace(domain)) return Array.Empty<OperationalRecordItemDto>();
        try
        {
            var res = await lookup.QueryRecordsAsync(context.UserId, context.CompanyId, context.IsSuperAdmin,
                context.Roles ?? Array.Empty<string>(), new OperationalRecordLookupRequest(domain, MaxRows: 6), ct);
            return res.IsSuccess ? res.Value.Records : Array.Empty<OperationalRecordItemDto>();
        }
        catch (Exception ex) when (ex is InvalidOperationException or TimeoutException)
        {
            logger.LogDebug(ex, "Retrieve-first prefetch skipped for domain {Domain}.", domain);
            return Array.Empty<OperationalRecordItemDto>();
        }
    }

    internal static string BuildSystemPrompt(CopilotPromptContext context, bool isEnglish)
    {
        string tpl = (context.SystemPromptTemplate ?? string.Empty)
            .Replace("accurately in English.", "accurately in the active user language.", StringComparison.OrdinalIgnoreCase)
            .Replace("in English.", "in the active user language.", StringComparison.OrdinalIgnoreCase)
            .Replace("en español.", "in the active user language.", StringComparison.OrdinalIgnoreCase);
        string dir = isEnglish
            ? "\nIMPORTANT: Respond strictly in English using end-user product language (screens, fields, and buttons only). Be concise (at most 4 short bullet points) and finish every sentence completely. Never mention database tables, SQL, commands, code blocks, internal function names, bracket tags, or architecture jargon."
            : "\nIMPORTANTE: Responde estrictamente en español usando lenguaje de usuario final (solo pantallas, campos y botones). Sé conciso (máximo 4 viñetas cortas) y termina siempre cada oración. Nunca menciones tablas de base de datos, SQL, comandos, bloques de código, nombres internos de funciones, etiquetas entre corchetes ni jerga técnica.";
        return tpl + dir;
    }

    internal static string BuildUserPrompt(
        CopilotPromptContext context, CopilotOrchestrationPlan plan,
        IReadOnlyList<OperationalRecordItemDto> prefetched, bool isEnglish, IPiiRedactionGuard? piiGuard)
    {
        string Redact(string? s) => string.IsNullOrEmpty(s) ? string.Empty : (piiGuard != null ? piiGuard.Redact(s).RedactedText : s);
        var sb = new StringBuilder();
        sb.AppendLine(context.IncludeTechnicalReferences
            ? (isEnglish ? $"Screen: {context.ScreenKey} ({context.ScreenTitle})" : $"Pantalla: {context.ScreenKey} ({context.ScreenTitle})")
            : (isEnglish ? $"Screen: {context.ScreenTitle}" : $"Pantalla: {context.ScreenTitle}"));
        sb.AppendLine(isEnglish ? $"Question: {Redact(context.UserPrompt)}" : $"Consulta del usuario: {Redact(context.UserPrompt)}");
        foreach (var err in context.ActiveScreenErrors.Take(4))
            sb.AppendLine($"- {err.FieldLabel}: {Redact(err.ErrorMessage)}");
        if (plan.Intent == CopilotIntent.ScreenHowTo && context.ScreenMetadata != null)
            foreach (var step in (isEnglish ? context.ScreenMetadata.WorkflowStepsEn : context.ScreenMetadata.WorkflowStepsEs).Take(5))
                sb.AppendLine(step);
        if (context.ActiveUserPermissions is { Count: > 0 } && plan.IncludePermissionsInPrompt)
            foreach (var perm in context.ActiveUserPermissions) sb.AppendLine($"- {perm}");
        if (prefetched.Count > 0)
            foreach (var rec in prefetched) sb.AppendLine($"- {rec.Identifier}: {rec.PrimaryLabel} ({rec.Status})");
        else if (context.RagHits is { Count: > 0 })
        {
            sb.AppendLine(isEnglish ? "Verified Sources:" : "Fuentes verificadas:");
            foreach (var h in context.RagHits.Take(4))
            {
                string label = FormatSourceLabel(h.CitationLabel, context.IncludeTechnicalReferences, isEnglish);
                string content = Redact(isEnglish ? h.ContentEn : h.ContentEs);
                sb.AppendLine(string.IsNullOrWhiteSpace(label) ? $"- {content}" : $"- {label}: {content}");
            }
        }
        return sb.ToString();
    }

    private static string FormatSourceLabel(string? label, bool includeTechnicalReferences, bool isEnglish)
    {
        if (string.IsNullOrWhiteSpace(label)) return isEnglish ? "Guide" : "Guía";
        if (includeTechnicalReferences) return label;
        string clean = label.Trim();
        foreach (var prefix in new[] { "Regla Global · ", "Regla Empresa ", "Campo · ", "Manifiesto · ", "Base Auditada · ", "Guía Visual · " })
            if (clean.StartsWith(prefix, StringComparison.OrdinalIgnoreCase))
                clean = clean[prefix.Length..].Trim();
        return clean.Contains('_') && clean == clean.ToUpperInvariant()
            ? (isEnglish ? "Policy" : "Política")
            : clean;
    }

    internal static object[] BuildAnthropicTools(
        CopilotPromptContext context, CopilotOrchestrationPlan plan,
        IOperationalRecordLookupService? lookup, IVortexMcpServerService? mcp)
    {
        if (plan.Intent != CopilotIntent.LiveDataQuery || !context.AllowRecordLevelLookup || lookup == null)
            return Array.Empty<object>();
        if (mcp != null)
            return mcp.GetToolDescriptors().Where(t => t.Name == "vortex_query_operational_records")
                .Select(t => (object)new { name = t.Name, description = t.Description, input_schema = t.InputSchema }).ToArray();
        return new object[]
        {
            new
            {
                name = "vortex_query_operational_records",
                description = "Queries live company operational records (max 10 rows) with server-side RBAC and PII redaction.",
                input_schema = new
                {
                    type = "object",
                    properties = new { domain = new { type = "string" }, searchTerm = new { type = "string" }, statusFilter = new { type = "string" }, maxRows = new { type = "integer" } },
                    required = new[] { "domain" }
                }
            }
        };
    }

    internal static async Task<string> ExecuteToolCallStaticAsync(
        string functionName, string rawArgumentsJson, CopilotPromptContext context,
        IOperationalRecordLookupService? lookup, IVortexMcpServerService? mcp, CancellationToken ct)
    {
        if (!string.Equals(functionName, "vortex_query_operational_records", StringComparison.OrdinalIgnoreCase))
        {
            if (mcp == null) return JsonSerializer.Serialize(new { error = "UNKNOWN_TOOL" });
            var argsDict = JsonSerializer.Deserialize<Dictionary<string, object?>>(string.IsNullOrWhiteSpace(rawArgumentsJson) ? "{}" : rawArgumentsJson) ?? new();
            if (!argsDict.ContainsKey("screenKey") && !string.IsNullOrWhiteSpace(context.ScreenKey)) argsDict["screenKey"] = context.ScreenKey;
            var rpcRes = await mcp.HandleJsonRpcAsync(context.UserId, context.CompanyId, context.Username, context.IsSuperAdmin,
                context.Roles ?? Array.Empty<string>(), new McpJsonRpcRequest("2.0", Guid.NewGuid().ToString("N"), "tools/call",
                JsonSerializer.SerializeToElement(new { name = functionName, arguments = argsDict })), ct);
            return JsonSerializer.Serialize(rpcRes.Error ?? rpcRes.Result);
        }
        if (lookup == null) return JsonSerializer.Serialize(new { error = "SERVICE_UNAVAILABLE" });
        string domain = string.Empty;
        string? search = null, status = null;
        int maxRows = 10;
        try
        {
            using var doc = JsonDocument.Parse(string.IsNullOrWhiteSpace(rawArgumentsJson) ? "{}" : rawArgumentsJson);
            var r = doc.RootElement;
            if (r.TryGetProperty("domain", out var d) && d.ValueKind == JsonValueKind.String) domain = d.GetString() ?? string.Empty;
            if (r.TryGetProperty("searchTerm", out var s) && s.ValueKind == JsonValueKind.String) search = s.GetString();
            if (r.TryGetProperty("statusFilter", out var st) && st.ValueKind == JsonValueKind.String) status = st.GetString();
            if (r.TryGetProperty("maxRows", out var m) && m.TryGetInt32(out int mx)) maxRows = mx;
        }
        catch (JsonException ex)
        {
            return JsonSerializer.Serialize(new { error = "INVALID_ARGUMENTS", message = ex.Message });
        }
        var res = await lookup.QueryRecordsAsync(context.UserId, context.CompanyId, context.IsSuperAdmin,
            context.Roles ?? Array.Empty<string>(), new OperationalRecordLookupRequest(domain, search, status, maxRows), ct);
        return res.IsSuccess ? JsonSerializer.Serialize(res.Value) : JsonSerializer.Serialize(new { error = res.ErrorCode, message = res.Error });
    }

    internal static string? NonLegacyEndpoint(string? url) =>
        string.IsNullOrWhiteSpace(url) || CopilotLlmOptions.IsLegacyDefaultEndpoint(url, CopilotProviders.Anthropic) ? null : url.Trim();

    internal static string? FirstNonBlank(params string?[] candidates) =>
        candidates.FirstOrDefault(c => !string.IsNullOrWhiteSpace(c))?.Trim();

    internal static CopilotProviderReply BuildUnavailableReply(long ms, bool isEn, string key, string reply, string reason) =>
        new(false, key, reply, 0.0m, null, (int)ms, true, reason);
}
