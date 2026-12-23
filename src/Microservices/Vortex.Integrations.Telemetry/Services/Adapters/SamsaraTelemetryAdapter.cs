using System.Globalization;
using System.Net.Http.Headers;
using System.Text.Json;
using Vortex.Integrations.Telemetry.Models;

namespace Vortex.Integrations.Telemetry.Services.Adapters;

/// <summary>
/// Samsara REST API adapter (GET /fleet/vehicles/stats?types=gps,fuelPercent,obdOdometerMeters).
/// Requires Bearer API token in IntegrationServiceOptions.LiveProviderApiKey.
/// </summary>
public static class SamsaraTelemetryAdapter
{
    private const string DefaultBaseUrl = "https://api.samsara.com";
    private const double MilesToKm = 1.609344;

    public static async Task<(int StatusCode, object Body)> FetchVehicleStatsAsync(
        HttpClient httpClient,
        IntegrationServiceOptions opts,
        int companyId,
        string? unitCode,
        CancellationToken ct)
    {
        if (string.IsNullOrWhiteSpace(opts.LiveProviderApiKey))
            return (StatusCodes.Status503ServiceUnavailable,
                new { errorCode = "LIVE_PROVIDER_NOT_CONFIGURED", error = "LiveProviderApiKey (Bearer token Samsara) no configurado." });

        string baseUrl = string.IsNullOrWhiteSpace(opts.LiveProviderBaseUrl)
            ? DefaultBaseUrl
            : opts.LiveProviderBaseUrl.TrimEnd('/');
        string url = $"{baseUrl}/fleet/vehicles/stats?types=gps,fuelPercent,obdOdometerMeters";

        using var req = new HttpRequestMessage(HttpMethod.Get, url);
        req.Headers.Authorization = new AuthenticationHeaderValue("Bearer", opts.LiveProviderApiKey.Trim());
        req.Headers.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));

        using var resp = await httpClient.SendAsync(req, ct);
        string raw = await resp.Content.ReadAsStringAsync(ct);
        if (!resp.IsSuccessStatusCode)
            return ((int)resp.StatusCode, new { errorCode = "UPSTREAM_ERROR", error = raw });

        var positions = ParsePositions(raw, unitCode);
        return (StatusCodes.Status200OK, new TelemetrySyncResult("Samsara", companyId, DateTime.UtcNow, positions));
    }

    public static IReadOnlyList<TelemetryUnitPositionDto> ParsePositions(string json, string? unitCodeFilter)
    {
        using var doc = JsonDocument.Parse(json);
        if (!doc.RootElement.TryGetProperty("data", out var data) || data.ValueKind != JsonValueKind.Array)
            return Array.Empty<TelemetryUnitPositionDto>();

        var result = new List<TelemetryUnitPositionDto>();
        foreach (var item in data.EnumerateArray())
        {
            string name = item.TryGetProperty("name", out var n) ? (n.GetString() ?? string.Empty) : string.Empty;
            string id = item.TryGetProperty("id", out var i) ? (i.GetString() ?? name) : name;
            string resolvedCode = string.IsNullOrWhiteSpace(name) ? id : name.Trim();
            if (!string.IsNullOrWhiteSpace(unitCodeFilter)
                && !string.Equals(resolvedCode, unitCodeFilter.Trim(), StringComparison.OrdinalIgnoreCase)
                && !string.Equals(id, unitCodeFilter.Trim(), StringComparison.OrdinalIgnoreCase))
                continue;

            var gps = GetLatestObject(item, "gps");
            if (gps is null) continue;

            double lat = GetDouble(gps.Value, "latitude");
            double lon = GetDouble(gps.Value, "longitude");
            double mph = GetDouble(gps.Value, "speedMilesPerHour");
            double speedKmh = Math.Round(mph * MilesToKm, 2);
            double heading = GetDouble(gps.Value, "heading");
            DateTime fixTime = gps.Value.TryGetProperty("time", out var t)
                && DateTime.TryParse(t.GetString(), CultureInfo.InvariantCulture, DateTimeStyles.AdjustToUniversal, out var parsedDt)
                ? parsedDt
                : DateTime.UtcNow;

            var odoObj = GetLatestObject(item, "obdOdometerMeters") ?? GetLatestObject(item, "gpsOdometerMeters");
            double odoKm = odoObj.HasValue ? Math.Round(GetDouble(odoObj.Value, "value") / 1000.0, 2) : 0;

            var fuelObj = GetLatestObject(item, "fuelPercent");
            double fuelPct = fuelObj.HasValue ? GetDouble(fuelObj.Value, "value") : 0;

            result.Add(new TelemetryUnitPositionDto(
                resolvedCode.ToUpperInvariant(), "Samsara", lat, lon, speedKmh, heading,
                odoKm, fuelPct, null, null, speedKmh > 0, fixTime, null));
        }

        return result;
    }

    private static JsonElement? GetLatestObject(JsonElement parent, string propertyName)
    {
        if (!parent.TryGetProperty(propertyName, out var prop)) return null;
        if (prop.ValueKind == JsonValueKind.Object) return prop;
        if (prop.ValueKind == JsonValueKind.Array && prop.GetArrayLength() > 0)
            return prop[prop.GetArrayLength() - 1];
        return null;
    }

    private static double GetDouble(JsonElement el, string prop) =>
        el.TryGetProperty(prop, out var v) && v.ValueKind == JsonValueKind.Number ? v.GetDouble() : 0;
}
