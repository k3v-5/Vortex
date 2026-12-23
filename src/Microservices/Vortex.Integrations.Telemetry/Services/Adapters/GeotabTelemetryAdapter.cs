using System.Globalization;
using System.Net.Http.Json;
using System.Text.Json;
using Vortex.Integrations.Telemetry.Models;

namespace Vortex.Integrations.Telemetry.Services.Adapters;

/// <summary>
/// MyGeotab JSON-RPC 2.0 adapter (POST /apiv1 Get DeviceStatusInfo / Authenticate).
/// Uses LiveProviderDatabase, LiveProviderUserName, and LiveProviderApiKey (sessionId) or LiveProviderPassword.
/// </summary>
public static class GeotabTelemetryAdapter
{
    private const string DefaultBaseUrl = "https://my.geotab.com";

    public static async Task<(int StatusCode, object Body)> FetchDeviceStatusAsync(
        HttpClient httpClient,
        IntegrationServiceOptions opts,
        int companyId,
        string? unitCode,
        CancellationToken ct)
    {
        if (string.IsNullOrWhiteSpace(opts.LiveProviderDatabase) || string.IsNullOrWhiteSpace(opts.LiveProviderUserName))
            return (StatusCodes.Status503ServiceUnavailable,
                new { errorCode = "LIVE_PROVIDER_NOT_CONFIGURED", error = "LiveProviderDatabase y LiveProviderUserName son obligatorios para Geotab." });

        string endpoint = NormalizeEndpoint(opts.LiveProviderBaseUrl);
        string? sessionId = string.IsNullOrWhiteSpace(opts.LiveProviderApiKey) ? null : opts.LiveProviderApiKey.Trim();

        if (string.IsNullOrWhiteSpace(sessionId))
        {
            if (string.IsNullOrWhiteSpace(opts.LiveProviderPassword))
                return (StatusCodes.Status503ServiceUnavailable,
                    new { errorCode = "LIVE_PROVIDER_NOT_CONFIGURED", error = "Configure LiveProviderApiKey (sessionId) o LiveProviderPassword para Geotab." });

            var authResult = await AuthenticateAsync(httpClient, endpoint, opts, ct);
            if (authResult.Error is not null)
                return authResult.Error.Value;
            sessionId = authResult.SessionId;
            if (!string.IsNullOrWhiteSpace(authResult.ServerPath) && !string.Equals(authResult.ServerPath, "ThisServer", StringComparison.OrdinalIgnoreCase))
                endpoint = NormalizeEndpoint($"https://{authResult.ServerPath}");
        }

        object payload = new
        {
            method = "Get",
            @params = new
            {
                typeName = "DeviceStatusInfo",
                credentials = new
                {
                    database = opts.LiveProviderDatabase.Trim(),
                    sessionId,
                    userName = opts.LiveProviderUserName.Trim()
                }
            },
            id = 2
        };

        using var resp = await httpClient.PostAsJsonAsync(endpoint, payload, ct);
        string raw = await resp.Content.ReadAsStringAsync(ct);
        if (!resp.IsSuccessStatusCode)
            return ((int)resp.StatusCode, new { errorCode = "UPSTREAM_ERROR", error = raw });

        var positions = ParseDeviceStatus(raw, unitCode);
        return (StatusCodes.Status200OK, new TelemetrySyncResult("Geotab", companyId, DateTime.UtcNow, positions));
    }

    public static IReadOnlyList<TelemetryUnitPositionDto> ParseDeviceStatus(string json, string? unitCodeFilter)
    {
        using var doc = JsonDocument.Parse(json);
        if (!doc.RootElement.TryGetProperty("result", out var arr) || arr.ValueKind != JsonValueKind.Array)
            return Array.Empty<TelemetryUnitPositionDto>();

        var result = new List<TelemetryUnitPositionDto>();
        foreach (var item in arr.EnumerateArray())
        {
            string deviceId = item.TryGetProperty("device", out var dev) && dev.TryGetProperty("id", out var dId)
                ? (dId.GetString() ?? string.Empty)
                : (item.TryGetProperty("id", out var i) ? (i.GetString() ?? string.Empty) : string.Empty);

            if (string.IsNullOrWhiteSpace(deviceId)) continue;
            if (!string.IsNullOrWhiteSpace(unitCodeFilter)
                && !string.Equals(deviceId, unitCodeFilter.Trim(), StringComparison.OrdinalIgnoreCase))
                continue;

            double lat = GetSafeDouble(item, "latitude");
            double lon = GetSafeDouble(item, "longitude");
            double speedKmh = GetSafeDouble(item, "speed");
            double bearing = GetSafeDouble(item, "bearing");
            bool isDriving = item.TryGetProperty("isDriving", out var drv) && drv.ValueKind == JsonValueKind.True;
            DateTime dt = item.TryGetProperty("dateTime", out var ts)
                && DateTime.TryParse(ts.GetString(), CultureInfo.InvariantCulture, DateTimeStyles.AdjustToUniversal, out var parsed)
                ? parsed
                : DateTime.UtcNow;

            result.Add(new TelemetryUnitPositionDto(
                deviceId.ToUpperInvariant(), "Geotab", lat, lon, speedKmh, bearing,
                0, 0, null, null, isDriving || speedKmh > 0, dt, null));
        }

        return result;
    }

    private static async Task<(string? SessionId, string? ServerPath, (int StatusCode, object Body)? Error)> AuthenticateAsync(
        HttpClient httpClient, string endpoint, IntegrationServiceOptions opts, CancellationToken ct)
    {
        object authPayload = new
        {
            method = "Authenticate",
            @params = new
            {
                database = opts.LiveProviderDatabase.Trim(),
                userName = opts.LiveProviderUserName.Trim(),
                password = opts.LiveProviderPassword
            },
            id = 1
        };

        using var resp = await httpClient.PostAsJsonAsync(endpoint, authPayload, ct);
        string raw = await resp.Content.ReadAsStringAsync(ct);
        if (!resp.IsSuccessStatusCode)
            return (null, null, ((int)resp.StatusCode, new { errorCode = "UPSTREAM_ERROR", error = raw }));

        using var doc = JsonDocument.Parse(raw);
        if (doc.RootElement.TryGetProperty("result", out var res)
            && res.TryGetProperty("credentials", out var creds)
            && creds.TryGetProperty("sessionId", out var sid))
        {
            string? path = res.TryGetProperty("path", out var p) ? p.GetString() : null;
            return (sid.GetString(), path, null);
        }

        return (null, null, (StatusCodes.Status502BadGateway, new { errorCode = "GEOTAB_AUTH_FAILED", error = "No se obtuvo sessionId de MyGeotab." }));
    }

    private static string NormalizeEndpoint(string? baseUrl)
    {
        string trimmed = string.IsNullOrWhiteSpace(baseUrl) ? DefaultBaseUrl : baseUrl.Trim().TrimEnd('/');
        return trimmed.EndsWith("/apiv1", StringComparison.OrdinalIgnoreCase) ? trimmed : $"{trimmed}/apiv1";
    }

    private static double GetSafeDouble(JsonElement el, string prop)
    {
        if (!el.TryGetProperty(prop, out var v) || v.ValueKind != JsonValueKind.Number) return 0;
        double d = v.GetDouble();
        return double.IsNaN(d) || double.IsInfinity(d) ? 0 : d;
    }
}
