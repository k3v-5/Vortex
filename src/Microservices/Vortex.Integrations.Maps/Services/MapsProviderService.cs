using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Text.Json;
using Microsoft.Extensions.Options;
using Vortex.Integrations.Maps.Models;
using Vortex.Integrations.Maps.Services.Adapters;

namespace Vortex.Integrations.Maps.Services;

public sealed class MapsProviderService
{
    public static readonly string[] SupportedProviders = ["Osrm", "MappirSct", "GoogleMaps", "Simulator"];
    private static readonly JsonSerializerOptions JsonOptions = new(JsonSerializerDefaults.Web) { PropertyNameCaseInsensitive = true };

    private readonly HttpClient _httpClient;
    private readonly IOptionsMonitor<IntegrationServiceOptions> _options;

    public MapsProviderService(HttpClient httpClient, IOptionsMonitor<IntegrationServiceOptions> options)
    {
        _httpClient = httpClient;
        _options = options;
    }

    public static string? ValidateRoute(MapsRouteRequest req)
    {
        if (req.CompanyId <= 0) return "CompanyId debe ser mayor a cero.";
        if (!IsValidLatLon(req.Origin) || !IsValidLatLon(req.Destination)) return "Coordenadas de origen o destino inválidas.";
        if (req.Axles is < 2 or > 12) return "Axles debe estar entre 2 y 12.";
        return null;
    }

    public static string? ValidateReverseGeocode(MapsReverseGeocodeRequest req)
    {
        if (req.CompanyId <= 0) return "CompanyId debe ser mayor a cero.";
        if (double.IsNaN(req.Latitude) || double.IsNaN(req.Longitude) || req.Latitude is < -90 or > 90 || req.Longitude is < -180 or > 180)
            return "Coordenadas inválidas.";
        return null;
    }

    public static string? ValidateTolls(MapsTollEstimateRequest req)
    {
        if (req.CompanyId <= 0) return "CompanyId debe ser mayor a cero.";
        if (!IsValidLatLon(req.Origin) || !IsValidLatLon(req.Destination)) return "Coordenadas inválidas.";
        if (req.Axles is < 2 or > 12) return "Axles debe estar entre 2 y 12.";
        return null;
    }

    public async Task<(int StatusCode, object Body)> CalculateRouteAsync(MapsRouteRequest req, CancellationToken ct)
    {
        var opts = _options.CurrentValue;
        string provider = ResolveProvider(req.Provider, opts);
        if (IsLiveMode(opts))
        {
            if (string.Equals(provider, "Osrm", StringComparison.OrdinalIgnoreCase))
                return await SafelyCallAsync(() => OsrmMapsAdapter.CalculateRouteAsync(_httpClient, opts, req, ct));
            if (string.Equals(provider, "GoogleMaps", StringComparison.OrdinalIgnoreCase))
                return await SafelyCallAsync(() => GoogleRoutesMapsAdapter.CalculateRouteAsync(_httpClient, opts, req, ct));
            return await ForwardPostAsync<MapsRouteRequest, MapsRouteResult>(opts, "/api/v1/maps/route/calculate", req, ct);
        }

        double km = ComputeDistanceKm(req.Origin, req.Destination, req.Waypoints);
        double duration = Math.Round((km / 74.0) * 60.0, 1);
        decimal tollCost = req.AvoidTolls ? 0m : Math.Round((decimal)km * (1.85m + (req.Axles * 0.42m)), 2);
        var res = new MapsRouteResult(
            Math.Round(km, 2),
            duration,
            tollCost,
            $"{req.Origin.Latitude:F4},{req.Origin.Longitude:F4};{req.Destination.Latitude:F4},{req.Destination.Longitude:F4}",
            req.AvoidTolls ? ["LIBRE-FEDERAL"] : ["MEX-57D", "MEX-45D"],
            provider);
        return (StatusCodes.Status200OK, res);
    }

    public async Task<(int StatusCode, object Body)> ReverseGeocodeAsync(MapsReverseGeocodeRequest req, CancellationToken ct)
    {
        var opts = _options.CurrentValue;
        string provider = ResolveProvider(req.Provider, opts);
        if (IsLiveMode(opts))
        {
            if (string.Equals(provider, "Osrm", StringComparison.OrdinalIgnoreCase) || string.Equals(provider, "Nominatim", StringComparison.OrdinalIgnoreCase))
                return await SafelyCallAsync(() => NominatimGeocodeAdapter.ReverseGeocodeAsync(_httpClient, opts, req, ct));
            return await ForwardPostAsync<MapsReverseGeocodeRequest, MapsReverseGeocodeResult>(opts, "/api/v1/maps/geocode/reverse", req, ct);
        }

        var res = new MapsReverseGeocodeResult(
            req.Latitude, req.Longitude,
            $"Corredor Carretero Km 142 ({req.Latitude:F4}, {req.Longitude:F4})",
            "El Marqués", "Querétaro", "76246", "MX", provider);
        return (StatusCodes.Status200OK, res);
    }

    public async Task<(int StatusCode, object Body)> EstimateTollsAsync(MapsTollEstimateRequest req, CancellationToken ct)
    {
        var opts = _options.CurrentValue;
        string provider = ResolveProvider(req.Provider, opts);
        if (IsLiveMode(opts))
            return await ForwardPostAsync<MapsTollEstimateRequest, MapsTollEstimateResult>(opts, "/api/v1/maps/tolls/estimate", req, ct);

        double km = HaversineKm(req.Origin.Latitude, req.Origin.Longitude, req.Destination.Latitude, req.Destination.Longitude) * 1.18;
        decimal total = Math.Round((decimal)Math.Max(km, 40.0) * (0.95m + (req.Axles * 0.35m)), 2);
        decimal first = Math.Round(total * 0.52m, 2);
        decimal second = total - first;
        var booths = new List<MapsTollBoothEstimateDto>
        {
            new("CAP-01", "Caseta Troncal Norte", first, "MEX-57D"),
            new("CAP-02", "Caseta Libramiento", second, "MEX-57D")
        };
        return (StatusCodes.Status200OK, new MapsTollEstimateResult(total, booths.Count, booths, provider));
    }

    private async Task<(int StatusCode, object Body)> ForwardPostAsync<TReq, TResp>(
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

    private static bool IsValidLatLon(MapsWaypointDto? wp) =>
        wp is not null && !double.IsNaN(wp.Latitude) && !double.IsNaN(wp.Longitude) &&
        wp.Latitude is >= -90 and <= 90 && wp.Longitude is >= -180 and <= 180;

    private static double ComputeDistanceKm(MapsWaypointDto origin, MapsWaypointDto destination, IReadOnlyList<MapsWaypointDto>? waypoints)
    {
        var pts = new List<MapsWaypointDto> { origin };
        if (waypoints is { Count: > 0 }) pts.AddRange(waypoints);
        pts.Add(destination);
        double km = 0;
        for (int i = 0; i < pts.Count - 1; i++)
            km += HaversineKm(pts[i].Latitude, pts[i].Longitude, pts[i + 1].Latitude, pts[i + 1].Longitude);
        return Math.Max(1.0, km * 1.18);
    }

    private static double HaversineKm(double lat1, double lon1, double lat2, double lon2)
    {
        const double R = 6371.0;
        double dLat = (lat2 - lat1) * Math.PI / 180.0;
        double dLon = (lon2 - lon1) * Math.PI / 180.0;
        double a = Math.Sin(dLat / 2) * Math.Sin(dLat / 2) +
                   Math.Cos(lat1 * Math.PI / 180.0) * Math.Cos(lat2 * Math.PI / 180.0) *
                   Math.Sin(dLon / 2) * Math.Sin(dLon / 2);
        return R * 2 * Math.Atan2(Math.Sqrt(a), Math.Sqrt(1 - a));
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

    private static bool IsLiveMode(IntegrationServiceOptions opts) =>
        string.Equals(opts.Mode, "Live", StringComparison.OrdinalIgnoreCase);

    private static string ResolveProvider(string? requested, IntegrationServiceOptions opts) =>
        !string.IsNullOrWhiteSpace(requested) ? requested.Trim() : (string.IsNullOrWhiteSpace(opts.DefaultProvider) ? "Simulator" : opts.DefaultProvider.Trim());
}
