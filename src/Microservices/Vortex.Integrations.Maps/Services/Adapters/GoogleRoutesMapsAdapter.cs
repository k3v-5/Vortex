using System.Globalization;
using System.Net.Http.Json;
using System.Text.Json;
using Vortex.Integrations.Maps.Models;

namespace Vortex.Integrations.Maps.Services.Adapters;

/// <summary>
/// Google Routes API v2 adapter (POST /directions/v2:computeRoutes).
/// Sends required X-Goog-Api-Key and X-Goog-FieldMask headers.
/// </summary>
public static class GoogleRoutesMapsAdapter
{
    private const string DefaultEndpoint = "https://routes.googleapis.com/directions/v2:computeRoutes";
    private const string FieldMask = "routes.duration,routes.distanceMeters,routes.polyline.encodedPolyline,routes.travelAdvisory.tollInfo";

    public static async Task<(int StatusCode, object Body)> CalculateRouteAsync(
        HttpClient httpClient,
        IntegrationServiceOptions opts,
        MapsRouteRequest req,
        CancellationToken ct)
    {
        if (string.IsNullOrWhiteSpace(opts.LiveProviderApiKey))
            return (StatusCodes.Status503ServiceUnavailable,
                new { errorCode = "LIVE_PROVIDER_NOT_CONFIGURED", error = "LiveProviderApiKey (X-Goog-Api-Key) no configurado para Google Routes API." });

        string url = string.IsNullOrWhiteSpace(opts.LiveProviderBaseUrl)
            ? DefaultEndpoint
            : opts.LiveProviderBaseUrl.TrimEnd('/') + (opts.LiveProviderBaseUrl.Contains(":computeRoutes", StringComparison.OrdinalIgnoreCase)
                ? string.Empty
                : "/directions/v2:computeRoutes");

        object body = new
        {
            origin = ToLocation(req.Origin),
            destination = ToLocation(req.Destination),
            intermediates = (req.Waypoints ?? Array.Empty<MapsWaypointDto>()).Select(ToLocation).ToArray(),
            travelMode = "DRIVE",
            routingPreference = "TRAFFIC_AWARE",
            routeModifiers = new { avoidTolls = req.AvoidTolls },
            extraComputations = req.AvoidTolls ? Array.Empty<string>() : new[] { "TOLLS" },
            languageCode = "es-MX",
            units = "METRIC"
        };

        using var httpReq = new HttpRequestMessage(HttpMethod.Post, url);
        httpReq.Headers.Add("X-Goog-Api-Key", opts.LiveProviderApiKey.Trim());
        httpReq.Headers.Add("X-Goog-FieldMask", FieldMask);
        httpReq.Content = JsonContent.Create(body);

        using var resp = await httpClient.SendAsync(httpReq, ct);
        string raw = await resp.Content.ReadAsStringAsync(ct);
        if (!resp.IsSuccessStatusCode)
            return ((int)resp.StatusCode, new { errorCode = "UPSTREAM_ERROR", error = raw });

        var parsed = ParseRoute(raw);
        if (parsed is null)
            return (StatusCodes.Status502BadGateway, new { errorCode = "UPSTREAM_INVALID_RESPONSE", error = "Respuesta Google Routes API inválida." });

        return (StatusCodes.Status200OK, parsed);
    }

    public static MapsRouteResult? ParseRoute(string json)
    {
        using var doc = JsonDocument.Parse(json);
        if (!doc.RootElement.TryGetProperty("routes", out var routes)
            || routes.ValueKind != JsonValueKind.Array
            || routes.GetArrayLength() == 0)
            return null;

        var first = routes[0];
        double km = first.TryGetProperty("distanceMeters", out var dm) ? Math.Round(dm.GetDouble() / 1000.0, 2) : 0;
        double durMin = first.TryGetProperty("duration", out var d) ? ParseDurationMinutes(d.GetString()) : 0;
        string polyline = first.TryGetProperty("polyline", out var pl) && pl.TryGetProperty("encodedPolyline", out var enc)
            ? (enc.GetString() ?? string.Empty)
            : string.Empty;

        decimal tollMxn = 0m;
        if (first.TryGetProperty("travelAdvisory", out var adv)
            && adv.TryGetProperty("tollInfo", out var ti)
            && ti.TryGetProperty("estimatedPrice", out var ep)
            && ep.ValueKind == JsonValueKind.Array
            && ep.GetArrayLength() > 0)
        {
            var price = ep[0];
            long units = price.TryGetProperty("units", out var u) && long.TryParse(u.GetString(), NumberStyles.Integer, CultureInfo.InvariantCulture, out var ul) ? ul : 0;
            long nanos = price.TryGetProperty("nanos", out var n) && n.ValueKind == JsonValueKind.Number ? n.GetInt64() : 0;
            tollMxn = Math.Round(units + (nanos / 1_000_000_000m), 2);
        }

        return new MapsRouteResult(km, durMin, tollMxn, polyline, Array.Empty<string>(), "GoogleMaps");
    }

    private static object ToLocation(MapsWaypointDto wp) =>
        new { location = new { latLng = new { latitude = wp.Latitude, longitude = wp.Longitude } } };

    private static double ParseDurationMinutes(string? raw)
    {
        if (string.IsNullOrWhiteSpace(raw)) return 0;
        string clean = raw.Trim().TrimEnd('s', 'S');
        return double.TryParse(clean, NumberStyles.Float, CultureInfo.InvariantCulture, out double seconds)
            ? Math.Round(seconds / 60.0, 1)
            : 0;
    }
}
