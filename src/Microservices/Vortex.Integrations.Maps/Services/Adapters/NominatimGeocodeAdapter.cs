using System.Globalization;
using System.Text.Json;
using Vortex.Integrations.Maps.Models;

namespace Vortex.Integrations.Maps.Services.Adapters;

/// <summary>
/// OpenStreetMap Nominatim reverse geocoding adapter (GET /reverse?format=jsonv2&amp;lat=...&amp;lon=...&amp;addressdetails=1).
/// Sends required User-Agent header per Nominatim usage policy.
/// </summary>
public static class NominatimGeocodeAdapter
{
    private const string DefaultBaseUrl = "https://nominatim.openstreetmap.org";

    public static async Task<(int StatusCode, object Body)> ReverseGeocodeAsync(
        HttpClient httpClient,
        IntegrationServiceOptions opts,
        MapsReverseGeocodeRequest req,
        CancellationToken ct)
    {
        string baseUrl = !string.IsNullOrWhiteSpace(opts.GeocodeBaseUrl)
            ? opts.GeocodeBaseUrl.TrimEnd('/')
            : (!string.IsNullOrWhiteSpace(opts.LiveProviderBaseUrl) ? opts.LiveProviderBaseUrl.TrimEnd('/') : DefaultBaseUrl);

        string url = string.Create(CultureInfo.InvariantCulture,
            $"{baseUrl}/reverse?format=jsonv2&lat={req.Latitude:F6}&lon={req.Longitude:F6}&addressdetails=1");

        using var httpReq = new HttpRequestMessage(HttpMethod.Get, url);
        httpReq.Headers.TryAddWithoutValidation("User-Agent", string.IsNullOrWhiteSpace(opts.UserAgent) ? "VortexERP/1.0" : opts.UserAgent.Trim());

        using var resp = await httpClient.SendAsync(httpReq, ct);
        string raw = await resp.Content.ReadAsStringAsync(ct);
        if (!resp.IsSuccessStatusCode)
            return ((int)resp.StatusCode, new { errorCode = "UPSTREAM_ERROR", error = raw });

        var parsed = Parse(raw, req.Latitude, req.Longitude);
        return (StatusCodes.Status200OK, parsed);
    }

    public static MapsReverseGeocodeResult Parse(string json, double reqLat, double reqLon)
    {
        using var doc = JsonDocument.Parse(json);
        var root = doc.RootElement;
        string display = root.TryGetProperty("display_name", out var dn) ? (dn.GetString() ?? string.Empty) : string.Empty;
        string municipality = string.Empty, state = string.Empty, postal = string.Empty, country = "MX";

        if (root.TryGetProperty("address", out var addr) && addr.ValueKind == JsonValueKind.Object)
        {
            municipality = FirstString(addr, "city", "town", "municipality", "county", "village");
            state = FirstString(addr, "state", "region");
            postal = FirstString(addr, "postcode");
            string cc = FirstString(addr, "country_code");
            if (!string.IsNullOrWhiteSpace(cc)) country = cc.ToUpperInvariant();
        }

        return new MapsReverseGeocodeResult(reqLat, reqLon, display, municipality, state, postal, country, "Nominatim");
    }

    private static string FirstString(JsonElement obj, params string[] keys)
    {
        foreach (var k in keys)
            if (obj.TryGetProperty(k, out var v) && v.ValueKind == JsonValueKind.String && !string.IsNullOrWhiteSpace(v.GetString()))
                return v.GetString()!.Trim();
        return string.Empty;
    }
}
