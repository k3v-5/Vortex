using System.Collections.Concurrent;
using System.Globalization;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Security.Cryptography;
using System.Text;
using System.Text.Json;
using Microsoft.Extensions.Options;
using Vortex.Integrations.Edi.Models;
using Vortex.Integrations.Edi.Services.Adapters;

namespace Vortex.Integrations.Edi.Services;

public sealed class EdiProviderService
{
    public static readonly string[] SupportedProviders = ["HyundaiEdi", "X12_204", "X12_214", "Edifact", "Simulator"];
    private static readonly JsonSerializerOptions JsonOptions = new(JsonSerializerDefaults.Web) { PropertyNameCaseInsensitive = true };

    private readonly HttpClient _httpClient;
    private readonly IOptionsMonitor<IntegrationServiceOptions> _options;
    private readonly ConcurrentDictionary<string, EdiBatchStatusDto> _batches = new(StringComparer.OrdinalIgnoreCase);

    public EdiProviderService(HttpClient httpClient, IOptionsMonitor<IntegrationServiceOptions> options)
    {
        _httpClient = httpClient;
        _options = options;
    }

    public static string? ValidateOutbound(EdiOutboundDispatchRequest req)
    {
        if (req.CompanyId <= 0) return "CompanyId debe ser mayor a cero.";
        if (string.IsNullOrWhiteSpace(req.TradingPartnerCode)) return "TradingPartnerCode es obligatorio.";
        if (string.IsNullOrWhiteSpace(req.TransactionSet)) return "TransactionSet es obligatorio.";
        if (string.IsNullOrWhiteSpace(req.ControlNumber)) return "ControlNumber es obligatorio.";
        if (req.VinsOrItems is null || req.VinsOrItems.Count == 0) return "Debe incluir al menos un VIN o ítem EDI.";
        return null;
    }

    public static string? ValidateInbound(EdiInboundParseRequest req)
    {
        if (req.CompanyId <= 0) return "CompanyId debe ser mayor a cero.";
        if (string.IsNullOrWhiteSpace(req.TradingPartnerCode)) return "TradingPartnerCode es obligatorio.";
        if (string.IsNullOrWhiteSpace(req.TransactionSet)) return "TransactionSet es obligatorio.";
        if (string.IsNullOrWhiteSpace(req.RawPayload)) return "RawPayload es obligatorio.";
        return null;
    }

    public async Task<(int StatusCode, object Body)> DispatchOutboundAsync(EdiOutboundDispatchRequest req, CancellationToken ct)
    {
        var opts = _options.CurrentValue;
        string provider = ResolveProvider(req.Provider, opts);
        if (IsLiveMode(opts))
            return await ForwardAsync<EdiOutboundDispatchRequest, EdiOutboundDispatchResult>(opts, HttpMethod.Post, "/api/v1/edi/outbound/dispatch", req, ct);

        uint hash = BitConverter.ToUInt32(SHA256.HashData(Encoding.UTF8.GetBytes(req.ControlNumber)), 0);
        string batchId = $"EDI-{DateTime.UtcNow:yyyyMMddHHmmss}-{hash:X6}";
        string txSet = req.TransactionSet.Trim().ToUpperInvariant();
        string payload = !string.IsNullOrWhiteSpace(req.RawPayload)
            ? req.RawPayload
            : EdiX12Serializer.BuildEnvelope(req, batchId, txSet, opts.SenderQualifier, opts.SenderId, opts.ReceiverQualifier);

        _batches[batchId] = new EdiBatchStatusDto(batchId, "ACKNOWLEDGED_997", req.TradingPartnerCode.Trim(), txSet, req.VinsOrItems.Count, 0, DateTime.UtcNow);
        return (StatusCodes.Status200OK, new EdiOutboundDispatchResult(batchId, "DISPATCHED", txSet, payload, DateTime.UtcNow, provider));
    }

    public async Task<(int StatusCode, object Body)> ParseInboundAsync(EdiInboundParseRequest req, CancellationToken ct)
    {
        var opts = _options.CurrentValue;
        string provider = ResolveProvider(req.Provider, opts);
        if (IsLiveMode(opts))
            return await ForwardAsync<EdiInboundParseRequest, EdiInboundParseResult>(opts, HttpMethod.Post, "/api/v1/edi/inbound/parse", req, ct);

        string batchId = $"EDI-IN-{DateTime.UtcNow:yyyyMMddHHmmss}";
        var (isValid, parsed) = EdiX12Serializer.Parse(req.RawPayload);
        var res = new EdiInboundParseResult(batchId, req.TransactionSet.Trim().ToUpperInvariant(), isValid, parsed.Count, parsed, provider);
        return (StatusCodes.Status200OK, res);
    }

    public async Task<(int StatusCode, object Body)> GetBatchStatusAsync(string batchId, CancellationToken ct)
    {
        if (string.IsNullOrWhiteSpace(batchId))
            return (StatusCodes.Status400BadRequest, new { errorCode = "VALIDATION_ERROR", error = "batchId es obligatorio." });

        var opts = _options.CurrentValue;
        if (IsLiveMode(opts))
            return await ForwardAsync<object, EdiBatchStatusDto>(opts, HttpMethod.Get, $"/api/v1/edi/batches/{Uri.EscapeDataString(batchId.Trim())}/status", null, ct);

        var status = _batches.GetValueOrDefault(batchId.Trim())
            ?? new EdiBatchStatusDto(batchId.Trim(), "ACKNOWLEDGED_997", "HYUNDAI_MX", "214", 1, 0, DateTime.UtcNow);
        return (StatusCodes.Status200OK, status);
    }

    private async Task<(int StatusCode, object Body)> ForwardAsync<TReq, TResp>(
        IntegrationServiceOptions opts, HttpMethod method, string path, TReq? payload, CancellationToken ct)
    {
        if (string.IsNullOrWhiteSpace(opts.LiveProviderBaseUrl))
            return (StatusCodes.Status503ServiceUnavailable, new { errorCode = "LIVE_PROVIDER_NOT_CONFIGURED", error = "LiveProviderBaseUrl no configurado para modo Live." });

        try
        {
            using var reqMsg = new HttpRequestMessage(method, opts.LiveProviderBaseUrl.TrimEnd('/') + path);
            if (!string.IsNullOrWhiteSpace(opts.LiveProviderApiKey))
                reqMsg.Headers.Authorization = new AuthenticationHeaderValue("Bearer", opts.LiveProviderApiKey);
            if (payload is not null)
                reqMsg.Content = JsonContent.Create(payload, options: JsonOptions);

            using var resp = await _httpClient.SendAsync(reqMsg, ct);
            var raw = await resp.Content.ReadAsStringAsync(ct);
            if (!resp.IsSuccessStatusCode)
                return ((int)resp.StatusCode, new { errorCode = "UPSTREAM_ERROR", error = raw });
            var parsed = JsonSerializer.Deserialize<TResp>(raw, JsonOptions);
            if (parsed is null)
                return (StatusCodes.Status502BadGateway, new { errorCode = "UPSTREAM_INVALID_RESPONSE", error = "Respuesta vacía del proveedor." });
            return (StatusCodes.Status200OK, parsed);
        }
        catch (Exception ex) when (ex is HttpRequestException or OperationCanceledException or JsonException)
        {
            return (StatusCodes.Status503ServiceUnavailable, new { errorCode = "UPSTREAM_UNAVAILABLE", error = ex.Message });
        }
    }

    private static bool IsLiveMode(IntegrationServiceOptions opts) =>
        string.Equals(opts.Mode, "Live", StringComparison.OrdinalIgnoreCase);

    private static string ResolveProvider(string? requested, IntegrationServiceOptions opts) =>
        !string.IsNullOrWhiteSpace(requested) ? requested.Trim() : (string.IsNullOrWhiteSpace(opts.DefaultProvider) ? "Simulator" : opts.DefaultProvider.Trim());
}
