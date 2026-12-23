using System.Globalization;
using System.Text.Json;
using Vortex.Integrations.Maps.Models;

namespace Vortex.Integrations.Maps.Services.Adapters;

/// <summary>
/// OSRM HTTP API v1 adapter (GET /route/v1/driving/{lon},{lat};{lon},{lat}).
/// Coordinates are formatted strictly as longitude,latitude per OSRM specification.
/// </summary>
public static class OsrmMapsAdapter
{
    private const string DefaultBaseUrl = "https://router.project-osrm.org";

    public static async Task<(int StatusCode, object Body)> CalculateRouteAsync(
        HttpClient httpClient,
        IntegrationServiceOptions opts,
        MapsRouteRequest req,
        CancellationToken ct)
    {
        string baseUrl = string.IsNullOrWhiteSpace(opts.LiveProviderBaseUrl)
            ? DefaultBaseUrl
            : opts.LiveProviderBaseUrl.TrimEnd('/');

        var pts = new List<MapsWaypointDto> { req.Origin };
        if (req.Waypoints is { Count: > 0 }) pts.AddRange(req.Waypoints);
        pts.Add(req.Destination);

        string coords = string.Join(';', pts.Select(p =>
            string.Create(CultureInfo.InvariantCulture, $"{p.Longitude:F6},{p.Latitude:F6}")));
        string url = $"{baseUrl}/route/v1/driving/{coords}?overview=full";

        using var httpReq = new HttpRequestMessage(HttpMethod.Get, url);
        if (!string.IsNullOrWhiteSpace(opts.UserAgent))
            httpReq.Headers.TryAddWithoutValidation("User-Agent", opts.UserAgent.Trim());

        using var resp = await httpClient.SendAsync(httpReq, ct);
        string raw = await resp.Content.ReadAsStringAsync(ct);
        if (!resp.IsSuccessStatusCode)
            return ((int)resp.StatusCode, new { errorCode = "UPSTREAM_ERROR", error = raw });

        var parsed = ParseRoute(raw, req.Axles, req.AvoidTolls);
        if (parsed is null)
            return (StatusCodes.Status502BadGateway, new { errorCode = "UPSTREAM_INVALID_RESPONSE", error = "Respuesta OSRM inválida o sin ruta." });

        return (StatusCodes.Status200OK, parsed);
    }

    public static MapsRouteResult? ParseRoute(string json, int axles, bool avoidTolls)
    {
        using var doc = JsonDocument.Parse(json);
        if (!doc.RootElement.TryGetProperty("code", out var code)
            || !string.Equals(code.GetString(), "Ok", StringComparison.OrdinalIgnoreCase))
            return null;

        if (!doc.RootElement.TryGetProperty("routes", out var routes)
            || routes.ValueKind != JsonValueKind.Array
            || routes.GetArrayLength() == 0)
            return null;

        var first = routes[0];
        double distanceKm = first.TryGetProperty("distance", out var d) ? Math.Round(d.GetDouble() / 1000.0, 2) : 0;
        double durationMin = first.TryGetProperty("duration", out var dur) ? Math.Round(dur.GetDouble() / 60.0, 1) : 0;
        string polyline = first.TryGetProperty("geometry", out var g) && g.ValueKind == JsonValueKind.String ? (g.GetString() ?? string.Empty) : string.Empty;
        decimal estToll = avoidTolls ? 0m : Math.Round((decimal)distanceKm * (1.85m + (axles * 0.42m)), 2);
        return new MapsRouteResult(distanceKm, durationMin, estToll, polyline, Array.Empty<string>(), "Osrm");
    }
}
