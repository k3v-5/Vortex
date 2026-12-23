using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Security.Cryptography;
using System.Text;
using System.Text.Json;
using Microsoft.Extensions.Options;
using Vortex.Integrations.Fuel.Models;
using Vortex.Integrations.Fuel.Services.Adapters;

namespace Vortex.Integrations.Fuel.Services;

public sealed class FuelProviderService
{
    public static readonly string[] SupportedProviders = ["Edenred", "Efectivale", "SiVale", "Simulator"];
    private static readonly JsonSerializerOptions JsonOptions = new(JsonSerializerDefaults.Web) { PropertyNameCaseInsensitive = true };

    private readonly HttpClient _httpClient;
    private readonly IOptionsMonitor<IntegrationServiceOptions> _options;

    public FuelProviderService(HttpClient httpClient, IOptionsMonitor<IntegrationServiceOptions> options)
    {
        _httpClient = httpClient;
        _options = options;
    }

    public static string? ValidateSync(FuelTransactionsSyncRequest req)
    {
        if (req.CompanyId <= 0) return "CompanyId debe ser mayor a cero.";
        if (req.ToUtc < req.FromUtc) return "ToUtc debe ser mayor o igual a FromUtc.";
        if (!string.IsNullOrWhiteSpace(req.Provider) && !SupportedProviders.Contains(req.Provider.Trim(), StringComparer.OrdinalIgnoreCase))
            return $"Proveedor de combustible no soportado: '{req.Provider}'.";
        return null;
    }

    public static string? ValidateAuthorize(FuelCardAuthorizeRequest req)
    {
        if (req.CompanyId <= 0) return "CompanyId debe ser mayor a cero.";
        if (string.IsNullOrWhiteSpace(req.CardNumber)) return "CardNumber es obligatorio.";
        if (string.IsNullOrWhiteSpace(req.UnitCode)) return "UnitCode es obligatorio.";
        if (req.MaxAmountMxn <= 0m || req.MaxLiters <= 0m) return "MaxAmountMxn y MaxLiters deben ser mayores a cero.";
        return null;
    }

    public async Task<(int StatusCode, object Body)> SyncAsync(FuelTransactionsSyncRequest req, CancellationToken ct)
    {
        var opts = _options.CurrentValue;
        string provider = ResolveProvider(req.Provider, opts);
        if (IsLiveMode(opts))
            return await ForwardNormalizedTransactionsAsync(opts, "/api/v1/fuel/transactions/sync", req, provider, ct);

        string card = string.IsNullOrWhiteSpace(req.CardNumber) ? "4915-0000-1122-3344" : req.CardNumber.Trim();
        uint hash = BitConverter.ToUInt32(SHA256.HashData(Encoding.UTF8.GetBytes(card)), 0);
        var items = new List<FuelTransactionItemDto>
        {
            new($"FUEL-{hash:X8}-01", card, provider, "PEMEX-QRO-104", "Estación Parador Querétaro", "DIESEL_ULS", 245.50m, 25.40m, 6_235.70m, 184_500m, DateTime.UtcNow.AddHours(-2))
        };

        return (StatusCodes.Status200OK, new FuelTransactionsSyncResult(provider, req.CompanyId, items.Sum(i => i.Liters), items.Sum(i => i.TotalAmountMxn), items));
    }

    public async Task<(int StatusCode, object Body)> AuthorizeAsync(FuelCardAuthorizeRequest req, CancellationToken ct)
    {
        var opts = _options.CurrentValue;
        string provider = ResolveProvider(req.Provider, opts);
        if (IsLiveMode(opts))
            return await ForwardAsync<FuelCardAuthorizeRequest, FuelCardAuthorizeResult>(opts, HttpMethod.Post, "/api/v1/fuel/cards/authorize", req, ct);

        uint hash = BitConverter.ToUInt32(SHA256.HashData(Encoding.UTF8.GetBytes(req.CardNumber + req.UnitCode)), 0);
        return (StatusCodes.Status200OK, new FuelCardAuthorizeResult($"AUTH-{hash:X6}", true, "AUTHORIZED", req.MaxAmountMxn, DateTime.UtcNow.AddHours(4), provider));
    }

    public async Task<(int StatusCode, object Body)> GetBalanceAsync(string cardNumber, string? provider, CancellationToken ct)
    {
        if (string.IsNullOrWhiteSpace(cardNumber))
            return (StatusCodes.Status400BadRequest, new { errorCode = "VALIDATION_ERROR", error = "cardNumber es obligatorio." });

        var opts = _options.CurrentValue;
        string resolvedProvider = ResolveProvider(provider, opts);
        if (IsLiveMode(opts))
            return await ForwardAsync<object, FuelCardBalanceDto>(opts, HttpMethod.Get, $"/api/v1/fuel/cards/{Uri.EscapeDataString(cardNumber.Trim())}/balance", null, ct);

        return (StatusCodes.Status200OK, new FuelCardBalanceDto(cardNumber.Trim(), resolvedProvider, "ACTIVE", 32_500.00m, 45_000.00m, DateTime.UtcNow));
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

    private async Task<(int StatusCode, object Body)> ForwardNormalizedTransactionsAsync(
        IntegrationServiceOptions opts, string path, FuelTransactionsSyncRequest req, string provider, CancellationToken ct)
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

            return (StatusCodes.Status200OK, FuelVendorAdapter.ParseTransactions(raw, provider, req.CompanyId));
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
