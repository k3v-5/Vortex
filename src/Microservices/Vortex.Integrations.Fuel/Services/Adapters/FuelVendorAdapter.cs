using System.Globalization;
using System.Text.Json;
using Vortex.Integrations.Fuel.Models;

namespace Vortex.Integrations.Fuel.Services.Adapters;

/// <summary>
/// Normalizes fleet fuel card provider payloads (Edenred, Efectivale, Sí Vale)
/// handling both English and Spanish upstream field conventions.
/// </summary>
public static class FuelVendorAdapter
{
    public static FuelTransactionsSyncResult ParseTransactions(string json, string provider, int companyId)
    {
        using var doc = JsonDocument.Parse(json);
        var root = doc.RootElement;
        JsonElement items;
        if (root.ValueKind == JsonValueKind.Array)
            items = root;
        else if (root.TryGetProperty("transactions", out var t) && t.ValueKind == JsonValueKind.Array)
            items = t;
        else if (root.TryGetProperty("transacciones", out var tr) && tr.ValueKind == JsonValueKind.Array)
            items = tr;
        else if (root.TryGetProperty("data", out var d) && d.ValueKind == JsonValueKind.Array)
            items = d;
        else
            return new FuelTransactionsSyncResult(provider, companyId, 0m, 0m, Array.Empty<FuelTransactionItemDto>());

        var list = new List<FuelTransactionItemDto>();
        foreach (var el in items.EnumerateArray())
        {
            string extId = GetStr(el, "externalTransactionId", "id", "folio", "transaccionId");
            string card = GetStr(el, "cardNumber", "card", "tarjeta");
            string stCode = GetStr(el, "stationCode", "estacionCodigo", "claveEstacion");
            string stName = GetStr(el, "stationName", "estacion", "nombreEstacion");
            string fuelType = GetStr(el, "fuelType", "producto", "tipoCombustible");
            if (string.IsNullOrWhiteSpace(fuelType)) fuelType = "DIESEL_ULS";
            decimal liters = GetDec(el, "liters", "litros", "cantidad");
            decimal unitPrice = GetDec(el, "unitPriceMxn", "unitPrice", "precioLitro", "precio");
            decimal total = GetDec(el, "totalAmountMxn", "amount", "importe", "montoTotal");
            if (unitPrice == 0m && liters > 0m && total > 0m) unitPrice = Math.Round(total / liters, 2);
            decimal odometer = GetDec(el, "odometerKm", "odometer", "odometro", "kilometraje");
            DateTime ts = GetDate(el, "transactionTimestampUtc", "timestamp", "fecha");
            string? unit = GetStrOrNull(el, "unitCode", "unidad", "numeroEconomico");

            list.Add(new FuelTransactionItemDto(extId, card, provider, stCode, stName, fuelType, liters, unitPrice, total, odometer, ts, unit));
        }

        return new FuelTransactionsSyncResult(provider, companyId, list.Sum(i => i.Liters), list.Sum(i => i.TotalAmountMxn), list);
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
