using System;
using System.Collections.Generic;
using System.Net;
using System.Net.Http;
using System.Net.Http.Json;
using System.Text.Json;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.Extensions.Logging;
using Vortex.Application.Features.ScreenControl;
using Vortex.Application.Features.SupportCopilot;

namespace Vortex.Infrastructure.Services.SupportCopilot;

public partial class OpenAiCompatibleCopilotProvider
{
    private static readonly object[] OperationalToolsDefinition =
    [
        new
        {
            type = "function",
            function = new
            {
                name = "vortex_query_operational_records",
                description = "Queries live company operational records (max 10 rows) with server-side RBAC, sensitivity masking, and PII redaction.",
                parameters = new
                {
                    type = "object",
                    properties = new
                    {
                        domain = new
                        {
                            type = "string",
                            description = "Operational domain: assignment_orders, units, work_orders, invoices, trip_settlements, employees, fuel_tanks, customers, trip_logs, purchase_orders, tires, or bank_movements."
                        },
                        searchTerm = new { type = "string", description = "Optional folio, code, or name filter." },
                        statusFilter = new { type = "string", description = "Optional status filter." },
                        maxRows = new { type = "integer", description = "Maximum rows to return (1-10)." }
                    },
                    required = new[] { "domain" }
                }
            }
        }
    ];

    private async Task<(string? Content, string? FinishReason)> ExecuteCompletionWithToolLoopAsync(
        string endpoint,
        string? apiKey,
        bool isAzureEndpoint,
        string modelName,
        List<object> messages,
        CopilotPromptContext context,
        object[] toolDefinitions,
        CancellationToken ct)
    {
        const int maxToolIterations = 2;
        bool useTools = toolDefinitions.Length > 0;

        for (int iteration = 0; iteration <= maxToolIterations; iteration++)
        {
            object[]? sendTools = useTools && iteration < maxToolIterations ? toolDefinitions : null;
            using var response = await SendChatRequestAsync(endpoint, apiKey, isAzureEndpoint, modelName, messages, sendTools, ct);

            if (response.StatusCode == HttpStatusCode.BadRequest && useTools && iteration == 0)
            {
                _logger.LogWarning("Upstream LLM endpoint rejected tools definition with HTTP 400. Retrying without tools.");
                useTools = false;
                using var retryResponse = await SendChatRequestAsync(endpoint, apiKey, isAzureEndpoint, modelName, messages, null, ct);
                if (!retryResponse.IsSuccessStatusCode)
                {
                    _logger.LogWarning("Upstream LLM provider returned HTTP {StatusCode} after toolless retry.", retryResponse.StatusCode);
                    return (null, null);
                }
                return await ExtractFinalOrToolResponseAsync(retryResponse, messages, context, allowToolCalls: false, ct);
            }

            if (!response.IsSuccessStatusCode)
            {
                _logger.LogWarning("Upstream LLM provider returned HTTP {StatusCode}", response.StatusCode);
                return (null, null);
            }

            using var doc = await JsonDocument.ParseAsync(await response.Content.ReadAsStreamAsync(ct), cancellationToken: ct);
            if (!TryGetFirstChoiceMessage(doc.RootElement, out var messageElem, out var finishReason))
                return (null, null);

            JsonElement toolCallsProp = default;
            bool hasToolCalls = useTools && iteration < maxToolIterations
                && messageElem.TryGetProperty("tool_calls", out toolCallsProp)
                && toolCallsProp.ValueKind == JsonValueKind.Array
                && toolCallsProp.GetArrayLength() > 0;

            if (!hasToolCalls)
            {
                return (ExtractMessageContent(messageElem), finishReason);
            }

            var toolCallsPayload = new List<object>();
            var toolResponses = new List<(string ToolCallId, string ResultJson)>();

            foreach (var callElem in toolCallsProp.EnumerateArray())
            {
                string callId = callElem.TryGetProperty("id", out var idProp) && idProp.ValueKind == JsonValueKind.String
                    ? (idProp.GetString() ?? Guid.NewGuid().ToString("N"))
                    : Guid.NewGuid().ToString("N");

                string fnName = string.Empty;
                string fnArgsRaw = "{}";
                if (callElem.TryGetProperty("function", out var fnElem) && fnElem.ValueKind == JsonValueKind.Object)
                {
                    fnName = fnElem.TryGetProperty("name", out var nProp) ? (nProp.GetString() ?? string.Empty) : string.Empty;
                    if (fnElem.TryGetProperty("arguments", out var aProp))
                    {
                        fnArgsRaw = aProp.ValueKind == JsonValueKind.String
                            ? (aProp.GetString() ?? "{}")
                            : aProp.GetRawText();
                    }
                }

                toolCallsPayload.Add(new
                {
                    id = callId,
                    type = "function",
                    function = new { name = fnName, arguments = fnArgsRaw }
                });

                string toolOutputJson = await ExecuteToolCallAsync(fnName, fnArgsRaw, context, ct);
                toolResponses.Add((callId, toolOutputJson));
            }

            messages.Add(new
            {
                role = "assistant",
                content = ExtractMessageContentOrNull(messageElem),
                tool_calls = toolCallsPayload
            });

            foreach (var (toolCallId, resultJson) in toolResponses)
            {
                messages.Add(new
                {
                    role = "tool",
                    tool_call_id = toolCallId,
                    content = resultJson
                });
            }
        }

        return (null, null);
    }

    private async Task<HttpResponseMessage> SendChatRequestAsync(
        string endpoint,
        string? apiKey,
        bool isAzureEndpoint,
        string modelName,
        List<object> messages,
        object[]? toolsDefinition,
        CancellationToken ct)
    {
        using var request = new HttpRequestMessage(HttpMethod.Post, endpoint);
        if (!string.IsNullOrWhiteSpace(apiKey))
        {
            if (isAzureEndpoint)
                request.Headers.Add("api-key", apiKey);
            else
                request.Headers.Add("Authorization", $"Bearer {apiKey}");
        }

        object payload = toolsDefinition is { Length: > 0 }
            ? new
            {
                model = modelName,
                messages,
                tools = toolsDefinition,
                tool_choice = "auto",
                max_tokens = 640,
                temperature = 0.2
            }
            : new
            {
                model = modelName,
                messages,
                max_tokens = 640,
                temperature = 0.2
            };

        request.Content = JsonContent.Create(payload);
        return await _httpClient.SendAsync(request, ct);
    }

    private async Task<string> ExecuteToolCallAsync(
        string functionName,
        string rawArgumentsJson,
        CopilotPromptContext context,
        CancellationToken ct)
    {
        if (!string.Equals(functionName, "vortex_query_operational_records", StringComparison.OrdinalIgnoreCase))
        {
            if (_mcpServer != null)
            {
                try
                {
                    var argsDict = JsonSerializer.Deserialize<Dictionary<string, object?>>(
                        string.IsNullOrWhiteSpace(rawArgumentsJson) ? "{}" : rawArgumentsJson) ?? new Dictionary<string, object?>();
                    if (!argsDict.TryGetValue("screenKey", out var skObj)
                        || skObj == null
                        || !skObj.ToString()!.Contains('.'))
                    {
                        if (!string.IsNullOrWhiteSpace(context.ScreenKey))
                            argsDict["screenKey"] = context.ScreenKey;
                    }
                    var safeArgsElem = JsonSerializer.SerializeToElement(argsDict);
                    var rpcReq = new Vortex.Application.Features.ScreenControl.DTOs.McpJsonRpcRequest(
                        "2.0",
                        Guid.NewGuid().ToString("N"),
                        "tools/call",
                        JsonSerializer.SerializeToElement(new { name = functionName, arguments = safeArgsElem }));
                    var rpcRes = await _mcpServer.HandleJsonRpcAsync(
                        context.UserId,
                        context.CompanyId,
                        context.Username,
                        context.IsSuperAdmin,
                        context.Roles ?? Array.Empty<string>(),
                        rpcReq,
                        ct);
                    return JsonSerializer.Serialize(rpcRes.Error != null ? rpcRes.Error : rpcRes.Result);
                }
                catch (Exception ex)
                {
                    return JsonSerializer.Serialize(new { error = "MCP_TOOL_FAILED", message = ex.Message });
                }
            }
            return JsonSerializer.Serialize(new { error = "UNKNOWN_TOOL", message = $"Unsupported tool '{functionName}'." });
        }

        if (_operationalLookup == null)
        {
            return JsonSerializer.Serialize(new { error = "SERVICE_UNAVAILABLE", message = "Operational lookup service is unavailable." });
        }

        string domain = string.Empty;
        string? searchTerm = null;
        string? statusFilter = null;
        int maxRows = 10;

        try
        {
            using var argsDoc = JsonDocument.Parse(string.IsNullOrWhiteSpace(rawArgumentsJson) ? "{}" : rawArgumentsJson);
            var root = argsDoc.RootElement;
            if (root.TryGetProperty("domain", out var dProp) && dProp.ValueKind == JsonValueKind.String)
                domain = dProp.GetString() ?? string.Empty;
            if (root.TryGetProperty("searchTerm", out var sProp) && sProp.ValueKind == JsonValueKind.String)
                searchTerm = sProp.GetString();
            if (root.TryGetProperty("statusFilter", out var stProp) && stProp.ValueKind == JsonValueKind.String)
                statusFilter = stProp.GetString();
            if (root.TryGetProperty("maxRows", out var mProp) && mProp.TryGetInt32(out int parsedMax))
                maxRows = parsedMax;
        }
        catch (JsonException ex)
        {
            return JsonSerializer.Serialize(new { error = "INVALID_ARGUMENTS", message = ex.Message });
        }

        var lookupRes = await _operationalLookup.QueryRecordsAsync(
            context.UserId,
            context.CompanyId,
            context.IsSuperAdmin,
            context.Roles ?? Array.Empty<string>(),
            new OperationalRecordLookupRequest(domain, searchTerm, statusFilter, maxRows),
            ct);

        if (!lookupRes.IsSuccess)
        {
            return JsonSerializer.Serialize(new { error = lookupRes.ErrorCode ?? "LOOKUP_FAILED", message = lookupRes.Error });
        }

        return JsonSerializer.Serialize(lookupRes.Value);
    }

    private static async Task<(string? Content, string? FinishReason)> ExtractFinalOrToolResponseAsync(
        HttpResponseMessage response,
        List<object> messages,
        CopilotPromptContext context,
        bool allowToolCalls,
        CancellationToken ct)
    {
        using var doc = await JsonDocument.ParseAsync(await response.Content.ReadAsStreamAsync(ct), cancellationToken: ct);
        return TryGetFirstChoiceMessage(doc.RootElement, out var msgElem, out var finishReason)
            ? (ExtractMessageContent(msgElem), finishReason)
            : (null, null);
    }

    private static bool TryGetFirstChoiceMessage(JsonElement root, out JsonElement messageElem, out string? finishReason)
    {
        messageElem = default;
        finishReason = null;
        if (!root.TryGetProperty("choices", out var choicesProp)
            || choicesProp.ValueKind != JsonValueKind.Array
            || choicesProp.GetArrayLength() == 0)
            return false;

        var firstChoice = choicesProp[0];
        if (firstChoice.TryGetProperty("finish_reason", out var frProp) && frProp.ValueKind == JsonValueKind.String)
            finishReason = frProp.GetString();

        return firstChoice.TryGetProperty("message", out messageElem)
            && messageElem.ValueKind == JsonValueKind.Object;
    }

    private static string? ExtractMessageContentOrNull(JsonElement messageElem) =>
        messageElem.TryGetProperty("content", out var contentProp) && contentProp.ValueKind == JsonValueKind.String
            ? contentProp.GetString()
            : null;

    private static string? ExtractMessageContent(JsonElement messageElem)
    {
        var content = ExtractMessageContentOrNull(messageElem);
        return string.IsNullOrWhiteSpace(content) ? null : content;
    }
}
