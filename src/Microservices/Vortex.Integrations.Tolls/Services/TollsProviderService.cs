using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Security.Cryptography;
using System.Text;
using System.Text.Json;
using Microsoft.Extensions.Options;
using Vortex.Integrations.Tolls.Models;
using Vortex.Integrations.Tolls.Services.Adapters;

namespace Vortex.Integrations.Tolls.Services;

public sealed class TollsProviderService
{
    public static readonly string[] SupportedProviders = ["IAVE", "TeleVia", "PASE", "Capufe", "Simulator"];
    private static readonly JsonSerializerOptions JsonOptions = new(JsonSerializerDefaults.Web) { PropertyNameCaseInsensitive = true };

    private readonly HttpClient _httpClient;
    private readonly IOptionsMonitor<IntegrationServiceOptions> _options;

    public TollsProviderService(HttpClient httpClient, IOptionsMonitor<IntegrationServiceOptions> options)
    {
        _httpClient = httpClient;
        _options = options;
    }

    public static string? ValidateSync(TollCrossingsSyncRequest req)
    {
        if (req.CompanyId <= 0) return "CompanyId debe ser mayor a cero.";
        if (req.ToUtc < req.FromUtc) return "ToUtc debe ser mayor o igual a FromUtc.";
        if (!string.IsNullOrWhiteSpace(req.Provider) && !SupportedProviders.Contains(req.Provider.Trim(), StringComparer.OrdinalIgnoreCase))
            return $"Proveedor de casetas no soportado: '{req.Provider}'.";
        return null;
    }

    public static string? ValidateDispute(TollDisputeRequest req)
    {
        if (req.CompanyId <= 0) return "CompanyId debe ser mayor a cero.";
        if (string.IsNullOrWhiteSpace(req.ExternalCrossingId)) return "ExternalCrossingId es obligatorio.";
        if (string.IsNullOrWhiteSpace(req.TagNumber)) return "TagNumber es obligatorio.";
        if (string.IsNullOrWhiteSpace(req.ReasonCode)) return "ReasonCode es obligatorio.";
        if (string.IsNullOrWhiteSpace(req.Description)) return "Description es obligatorio.";
        if (req.ClaimedAmountMxn <= 0m) return "ClaimedAmountMxn debe ser mayor a cero.";
        return null;
    }

    public async Task<(int StatusCode, object Body)> SyncCrossingsAsync(TollCrossingsSyncRequest req, CancellationToken ct)
    {
        var opts = _options.CurrentValue;
        string provider = ResolveProvider(req.Provider, opts);
        if (IsLiveMode(opts))
            return await ForwardNormalizedCrossingsAsync(opts, "/api/v1/tolls/crossings/sync", req, provider, ct);

        string tag = string.IsNullOrWhiteSpace(req.TagNumber) ? "IMDM00123456" : req.TagNumber.Trim().ToUpperInvariant();
        uint hash = BitConverter.ToUInt32(SHA256.HashData(Encoding.UTF8.GetBytes(tag)), 0);
        var crossings = new List<TollCrossingRecordDto>
        {
            new($"TOLL-{hash:X8}-01", tag, provider, "CAP-TEPOZ-01", "Caseta Tepotzotlán", "México - Querétaro (MEX-57D)", 412.00m, 56.83m, 5, req.ToUtc.AddMinutes(-90)),
            new($"TOLL-{hash:X8}-02", tag, provider, "CAP-PALM-02", "Caseta Palmillas", "México - Querétaro (MEX-57D)", 388.00m, 53.52m, 5, req.ToUtc.AddMinutes(-30))
        };

        return (StatusCodes.Status200OK, new TollCrossingsSyncResult(provider, req.CompanyId, DateTime.UtcNow, crossings.Sum(c => c.AmountMxn), crossings));
    }

    public async Task<(int StatusCode, object Body)> SubmitDisputeAsync(TollDisputeRequest req, CancellationToken ct)
    {
        var opts = _options.CurrentValue;
        string provider = ResolveProvider(req.Provider, opts);
        if (IsLiveMode(opts))
            return await ForwardAsync<TollDisputeRequest, TollDisputeResult>(opts, HttpMethod.Post, "/api/v1/tolls/disputes", req, ct);

        uint hash = BitConverter.ToUInt32(SHA256.HashData(Encoding.UTF8.GetBytes(req.ExternalCrossingId)), 0);
        var res = new TollDisputeResult($"DSP-{DateTime.UtcNow:yyyyMMdd}-{hash:X6}", "SUBMITTED", provider, DateTime.UtcNow);
        return (StatusCodes.Status200OK, res);
    }

    public async Task<(int StatusCode, object Body)> GetTagBalanceAsync(string tagNumber, string? provider, CancellationToken ct)
    {
        if (string.IsNullOrWhiteSpace(tagNumber))
            return (StatusCodes.Status400BadRequest, new { errorCode = "VALIDATION_ERROR", error = "tagNumber es obligatorio." });

        var opts = _options.CurrentValue;
        string resolvedProvider = ResolveProvider(provider, opts);
        if (IsLiveMode(opts))
            return await ForwardAsync<object, TollTagBalanceDto>(opts, HttpMethod.Get, $"/api/v1/tolls/tags/{Uri.EscapeDataString(tagNumber.Trim())}/balance", null, ct);

        return (StatusCodes.Status200OK, new TollTagBalanceDto(tagNumber.Trim().ToUpperInvariant(), resolvedProvider, "ACTIVE", 14_850.00m, 50_000.00m, DateTime.UtcNow));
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
            {
                if (!string.IsNullOrWhiteSpace(opts.AuthHeaderName))
                    reqMsg.Headers.TryAddWithoutValidation(opts.AuthHeaderName.Trim(), opts.LiveProviderApiKey.Trim());
                else
                    reqMsg.Headers.Authorization = new AuthenticationHeaderValue("Bearer", opts.LiveProviderApiKey.Trim());
            }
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

    private async Task<(int StatusCode, object Body)> ForwardNormalizedCrossingsAsync(
        IntegrationServiceOptions opts, string path, TollCrossingsSyncRequest req, string provider, CancellationToken ct)
    {
        if (string.IsNullOrWhiteSpace(opts.LiveProviderBaseUrl))
            return (StatusCodes.Status503ServiceUnavailable, new { errorCode = "LIVE_PROVIDER_NOT_CONFIGURED", error = "LiveProviderBaseUrl no configurado para modo Live." });

        try
        {
            using var reqMsg = new HttpRequestMessage(HttpMethod.Post, opts.LiveProviderBaseUrl.TrimEnd('/') + path);
            if (!string.IsNullOrWhiteSpace(opts.LiveProviderApiKey))
            {
                if (!string.IsNullOrWhiteSpace(opts.AuthHeaderName))
                    reqMsg.Headers.TryAddWithoutValidation(opts.AuthHeaderName.Trim(), opts.LiveProviderApiKey.Trim());
                else
                    reqMsg.Headers.Authorization = new AuthenticationHeaderValue("Bearer", opts.LiveProviderApiKey.Trim());
            }
            reqMsg.Content = JsonContent.Create(req, options: JsonOptions);
            using var resp = await _httpClient.SendAsync(reqMsg, ct);
            string raw = await resp.Content.ReadAsStringAsync(ct);
            if (!resp.IsSuccessStatusCode)
                return ((int)resp.StatusCode, new { errorCode = "UPSTREAM_ERROR", error = raw });

            return (StatusCodes.Status200OK, TollsStatementAdapter.ParseResponse(raw, provider, req.CompanyId));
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
