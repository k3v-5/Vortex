using System.Globalization;
using System.Text.Json;
using Vortex.Integrations.Tolls.Models;

namespace Vortex.Integrations.Tolls.Services.Adapters;

/// <summary>
/// Normalizes Mexican electronic toll statements (IAVE/CAPUFE, TeleVía, PASE)
/// from either JSON responses or CSV/pipe layout payloads.
/// </summary>
public static class TollsStatementAdapter
{
    public static TollCrossingsSyncResult ParseResponse(string raw, string provider, int companyId)
    {
        string trimmed = raw.Trim();
        if (trimmed.StartsWith('{') || trimmed.StartsWith('['))
        {
            var crossings = ParseJsonCrossings(trimmed, provider);
            return new TollCrossingsSyncResult(provider, companyId, DateTime.UtcNow, crossings.Sum(c => c.AmountMxn), crossings);
        }

        var csvCrossings = ParseDelimitedCrossings(trimmed, provider);
        return new TollCrossingsSyncResult(provider, companyId, DateTime.UtcNow, csvCrossings.Sum(c => c.AmountMxn), csvCrossings);
    }

    public static IReadOnlyList<TollCrossingRecordDto> ParseDelimitedCrossings(string raw, string provider)
    {
        var list = new List<TollCrossingRecordDto>();
        var lines = raw.Split(['\r', '\n'], StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries);
        foreach (var line in lines)
        {
            var cols = line.Split([',', '|', ';'], StringSplitOptions.TrimEntries);
            if (cols.Length < 6 || cols[0].Equals("id", StringComparison.OrdinalIgnoreCase) || cols[0].Equals("folio", StringComparison.OrdinalIgnoreCase))
                continue;

            decimal amount = decimal.TryParse(cols[4], NumberStyles.Any, CultureInfo.InvariantCulture, out var a) ? a : 0m;
            decimal tax = Math.Round(amount - (amount / 1.16m), 2);
            int axles = cols.Length > 6 && int.TryParse(cols[6], out var ax) ? ax : 5;
            DateTime ts = DateTime.TryParse(cols[5], CultureInfo.InvariantCulture, DateTimeStyles.AdjustToUniversal, out var dt) ? dt : DateTime.UtcNow;

            list.Add(new TollCrossingRecordDto(
                cols[0], cols[1].ToUpperInvariant(), provider, cols[2], cols[3], cols[3],
                amount, tax, axles, ts, cols.Length > 7 ? cols[7] : null));
        }

        return list;
    }

    private static IReadOnlyList<TollCrossingRecordDto> ParseJsonCrossings(string json, string provider)
    {
        using var doc = JsonDocument.Parse(json);
        var root = doc.RootElement;
        JsonElement items;
        if (root.ValueKind == JsonValueKind.Array)
            items = root;
        else if (root.TryGetProperty("crossings", out var c) && c.ValueKind == JsonValueKind.Array)
            items = c;
        else if (root.TryGetProperty("cruces", out var cr) && cr.ValueKind == JsonValueKind.Array)
            items = cr;
        else if (root.TryGetProperty("data", out var d) && d.ValueKind == JsonValueKind.Array)
            items = d;
        else
            return Array.Empty<TollCrossingRecordDto>();

        var result = new List<TollCrossingRecordDto>();
        foreach (var el in items.EnumerateArray())
        {
            string extId = GetStr(el, "externalCrossingId", "id", "folio", "claveCruce");
            string tag = GetStr(el, "tagNumber", "tag", "numeroTag");
            string boothCode = GetStr(el, "tollBoothCode", "boothCode", "claveCaseta");
            string boothName = GetStr(el, "tollBoothName", "boothName", "caseta");
            string highway = GetStr(el, "highwayName", "carretera", "tramo");
            decimal amount = GetDec(el, "amountMxn", "amount", "importe", "monto");
            decimal tax = GetDec(el, "taxMxn", "iva");
            if (tax == 0m && amount > 0m) tax = Math.Round(amount - (amount / 1.16m), 2);
            int axles = (int)GetDec(el, "axles", "ejes");
            if (axles <= 0) axles = 5;
            DateTime ts = GetDate(el, "crossingTimestampUtc", "timestamp", "fechaCruce");
            string? unit = GetStrOrNull(el, "unitCode", "unidad");

            result.Add(new TollCrossingRecordDto(extId, tag, provider, boothCode, boothName, highway, amount, tax, axles, ts, unit));
        }

        return result;
    }

    private static string GetStr(JsonElement el, params string[] keys) => GetStrOrNull(el, keys) ?? string.Empty;

    private static string? GetStrOrNull(JsonElement el, params string[] keys)
    {
        foreach (var k in keys)
            if (el.TryGetProperty(k, out var v) && v.ValueKind == JsonValueKind.String && !string.IsNullOrWhiteSpace(v.GetString()))
                return v.GetString()!.Trim();
        return null;
    }

    private static decimal GetDec(JsonElement el, params string[] keys)
    {
        foreach (var k in keys)
        {
            if (!el.TryGetProperty(k, out var v)) continue;
            if (v.ValueKind == JsonValueKind.Number && v.TryGetDecimal(out var d)) return d;
            if (v.ValueKind == JsonValueKind.String && decimal.TryParse(v.GetString(), NumberStyles.Any, CultureInfo.InvariantCulture, out var s)) return s;
        }
        return 0m;
    }

    private static DateTime GetDate(JsonElement el, params string[] keys)
    {
        string? raw = GetStrOrNull(el, keys);
        return raw is not null && DateTime.TryParse(raw, CultureInfo.InvariantCulture, DateTimeStyles.AdjustToUniversal, out var dt)
            ? dt
            : DateTime.UtcNow;
    }
}
