using System.Collections.Concurrent;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Security.Cryptography;
using System.Text;
using System.Text.Json;
using Microsoft.Extensions.Options;
using Vortex.Integrations.Telemetry.Models;
using Vortex.Integrations.Telemetry.Services.Adapters;

namespace Vortex.Integrations.Telemetry.Services;

public sealed class TelemetryProviderService
{
    public static readonly string[] SupportedProviders = ["MyScania", "Samsara", "Geotab", "Omnitracs", "Simulator"];
    private static readonly JsonSerializerOptions JsonOptions = new(JsonSerializerDefaults.Web) { PropertyNameCaseInsensitive = true };

    private readonly HttpClient _httpClient;
    private readonly IOptionsMonitor<IntegrationServiceOptions> _options;
    private readonly ConcurrentDictionary<string, TelemetryUnitPositionDto> _latestPositions = new(StringComparer.OrdinalIgnoreCase);

    public TelemetryProviderService(HttpClient httpClient, IOptionsMonitor<IntegrationServiceOptions> options)
    {
        _httpClient = httpClient;
        _options = options;
    }

    public static string? ValidateSync(TelemetrySyncRequest req)
    {
        if (req.CompanyId <= 0) return "CompanyId debe ser mayor a cero.";
        if (req.ToUtc < req.FromUtc) return "ToUtc debe ser mayor o igual a FromUtc.";
        if (!string.IsNullOrWhiteSpace(req.Provider) && !SupportedProviders.Contains(req.Provider.Trim(), StringComparer.OrdinalIgnoreCase))
            return $"Proveedor de telemetría no soportado: '{req.Provider}'.";
        return null;
    }

    public static string? ValidatePing(TelemetryWebhookPingRequest req)
    {
        if (req.CompanyId <= 0) return "CompanyId debe ser mayor a cero.";
        if (string.IsNullOrWhiteSpace(req.UnitCode)) return "UnitCode es obligatorio.";
        if (string.IsNullOrWhiteSpace(req.Provider)) return "Provider es obligatorio.";
        if (double.IsNaN(req.Latitude) || double.IsNaN(req.Longitude) || req.Latitude is < -90 or > 90 || req.Longitude is < -180 or > 180)
            return "Coordenadas GPS fuera de rango válido.";
        if (req.SpeedKmh is < 0 or > 260) return "SpeedKmh fuera de rango (0-260).";
        if (req.FuelLevelPercent is < 0 or > 100) return "FuelLevelPercent fuera de rango (0-100).";
        return null;
    }

    public async Task<(int StatusCode, object Body)> SyncAsync(TelemetrySyncRequest req, CancellationToken ct)
    {
        var opts = _options.CurrentValue;
        string provider = ResolveProvider(req.Provider, opts);
        if (IsLiveMode(opts))
        {
            if (string.Equals(provider, "Samsara", StringComparison.OrdinalIgnoreCase))
                return await SafelyCallAsync(() => SamsaraTelemetryAdapter.FetchVehicleStatsAsync(_httpClient, opts, req.CompanyId, req.UnitCode, ct));
            if (string.Equals(provider, "Geotab", StringComparison.OrdinalIgnoreCase))
                return await SafelyCallAsync(() => GeotabTelemetryAdapter.FetchDeviceStatusAsync(_httpClient, opts, req.CompanyId, req.UnitCode, ct));
            return await ForwardLivePostAsync<TelemetrySyncRequest, TelemetrySyncResult>(opts, "/api/v1/telemetry/sync", req, ct);
        }

        string unit = string.IsNullOrWhiteSpace(req.UnitCode) ? "TRK-101" : req.UnitCode.Trim().ToUpperInvariant();
        var pos = _latestPositions.GetOrAdd($"{req.CompanyId}:{unit}", _ => BuildPosition(unit, provider));
        var result = new TelemetrySyncResult(provider, req.CompanyId, DateTime.UtcNow, [pos with { Provider = provider }]);
        return (StatusCodes.Status200OK, result);
    }

    public async Task<(int StatusCode, object Body)> GetPositionAsync(int companyId, string unitCode, string? provider, CancellationToken ct)
    {
        if (companyId <= 0)
            return (StatusCodes.Status400BadRequest, new { errorCode = "VALIDATION_ERROR", error = "X-Company-Id o companyId inválido." });
        if (string.IsNullOrWhiteSpace(unitCode))
            return (StatusCodes.Status400BadRequest, new { errorCode = "VALIDATION_ERROR", error = "unitCode es obligatorio." });

        var opts = _options.CurrentValue;
        string resolvedProvider = ResolveProvider(provider, opts);
        if (IsLiveMode(opts))
        {
            if (string.Equals(resolvedProvider, "Samsara", StringComparison.OrdinalIgnoreCase))
                return await GetSingleFromVendorAsync(() => SamsaraTelemetryAdapter.FetchVehicleStatsAsync(_httpClient, opts, companyId, unitCode, ct), unitCode);
            if (string.Equals(resolvedProvider, "Geotab", StringComparison.OrdinalIgnoreCase))
                return await GetSingleFromVendorAsync(() => GeotabTelemetryAdapter.FetchDeviceStatusAsync(_httpClient, opts, companyId, unitCode, ct), unitCode);
            return await ForwardLiveGetAsync<TelemetryUnitPositionDto>(opts, $"/api/v1/telemetry/positions/{Uri.EscapeDataString(unitCode.Trim())}", ct);
        }

        string unit = unitCode.Trim().ToUpperInvariant();
        var pos = _latestPositions.GetOrAdd($"{companyId}:{unit}", _ => BuildPosition(unit, resolvedProvider));
        return (StatusCodes.Status200OK, pos with { Provider = resolvedProvider });
    }

    public Task<(int StatusCode, object Body)> IngestPingAsync(TelemetryWebhookPingRequest req, string correlationId, CancellationToken ct)
    {
        string unit = req.UnitCode.Trim().ToUpperInvariant();
        var pos = new TelemetryUnitPositionDto(
            unit, req.Provider.Trim(), req.Latitude, req.Longitude, req.SpeedKmh, 0,
            req.OdometerKm, req.FuelLevelPercent, 1350, 86.0, req.SpeedKmh > 0, req.FixTimestampUtc, req.AlertCode);
        _latestPositions[$"{req.CompanyId}:{unit}"] = pos;

        var ack = new TelemetryWebhookAckDto(true, correlationId, unit, DateTime.UtcNow);
        return Task.FromResult((StatusCodes.Status200OK, (object)ack));
    }

    private async Task<(int StatusCode, object Body)> ForwardLivePostAsync<TReq, TResp>(
        IntegrationServiceOptions opts, string path, TReq payload, CancellationToken ct)
    {
        if (string.IsNullOrWhiteSpace(opts.LiveProviderBaseUrl))
            return (StatusCodes.Status503ServiceUnavailable, new { errorCode = "LIVE_PROVIDER_NOT_CONFIGURED", error = "LiveProviderBaseUrl no configurado para modo Live." });

        try
        {
            using var reqMsg = new HttpRequestMessage(HttpMethod.Post, opts.LiveProviderBaseUrl.TrimEnd('/') + path);
            if (!string.IsNullOrWhiteSpace(opts.LiveProviderApiKey))
                reqMsg.Headers.Authorization = new AuthenticationHeaderValue("Bearer", opts.LiveProviderApiKey);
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

    private async Task<(int StatusCode, object Body)> ForwardLiveGetAsync<TResp>(
        IntegrationServiceOptions opts, string path, CancellationToken ct)
    {
        if (string.IsNullOrWhiteSpace(opts.LiveProviderBaseUrl))
            return (StatusCodes.Status503ServiceUnavailable, new { errorCode = "LIVE_PROVIDER_NOT_CONFIGURED", error = "LiveProviderBaseUrl no configurado para modo Live." });

        try
        {
            using var reqMsg = new HttpRequestMessage(HttpMethod.Get, opts.LiveProviderBaseUrl.TrimEnd('/') + path);
            if (!string.IsNullOrWhiteSpace(opts.LiveProviderApiKey))
                reqMsg.Headers.Authorization = new AuthenticationHeaderValue("Bearer", opts.LiveProviderApiKey);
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

    private static async Task<(int StatusCode, object Body)> SafelyCallAsync(Func<Task<(int StatusCode, object Body)>> call)
    {
        try
        {
            return await call();
        }
        catch (Exception ex) when (ex is HttpRequestException or OperationCanceledException or JsonException)
        {
            return (StatusCodes.Status503ServiceUnavailable, new { errorCode = "UPSTREAM_UNAVAILABLE", error = ex.Message });
        }
    }

    private static async Task<(int StatusCode, object Body)> GetSingleFromVendorAsync(
        Func<Task<(int StatusCode, object Body)>> call, string unitCode)
    {
        var (code, body) = await SafelyCallAsync(call);
        if (code != StatusCodes.Status200OK || body is not TelemetrySyncResult sync)
            return (code, body);
        var match = sync.Positions.FirstOrDefault();
        return match is not null
            ? (StatusCodes.Status200OK, match)
            : (StatusCodes.Status404NotFound, new { errorCode = "UNIT_NOT_FOUND", error = $"No se encontró telemetría para '{unitCode}'." });
    }

    private static bool IsLiveMode(IntegrationServiceOptions opts) =>
        string.Equals(opts.Mode, "Live", StringComparison.OrdinalIgnoreCase);

    private static string ResolveProvider(string? requested, IntegrationServiceOptions opts) =>
        !string.IsNullOrWhiteSpace(requested) ? requested.Trim() : (string.IsNullOrWhiteSpace(opts.DefaultProvider) ? "Simulator" : opts.DefaultProvider.Trim());

    private static TelemetryUnitPositionDto BuildPosition(string unit, string provider)
    {
        uint seed = BitConverter.ToUInt32(SHA256.HashData(Encoding.UTF8.GetBytes(unit)), 0);
        return new TelemetryUnitPositionDto(
            unit, provider,
            Math.Round(19.4326 + ((seed % 500) / 100.0), 6),
            Math.Round(-99.1332 - ((seed % 350) / 100.0), 6),
            76.5, 310.0, 195_120.0 + (seed % 400), 69.5, 1410, 88.0, true, DateTime.UtcNow, null);
    }
}
