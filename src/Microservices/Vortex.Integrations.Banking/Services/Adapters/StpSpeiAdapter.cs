using System.Globalization;
using System.Net.Http.Json;
using System.Security.Cryptography;
using System.Text;
using System.Text.Json;
using Vortex.Integrations.Banking.Models;

namespace Vortex.Integrations.Banking.Services.Adapters;

/// <summary>
/// STP SPEI ordenPago REST adapter and original-string RSA-SHA256 signer.
/// Builds the canonical STP payload (claveRastreo, monto, tipoCuentaBeneficiario=40, cuentaBeneficiario,
/// nombreBeneficiario, rfcCurpBeneficiario, conceptoPago, referenciaNumerica, empresa, firma).
/// </summary>
public static class StpSpeiAdapter
{
    public static async Task<(int StatusCode, object Body)> DisburseAsync(
        HttpClient httpClient,
        IntegrationServiceOptions opts,
        SpeiDisbursementRequest req,
        CancellationToken ct)
    {
        if (string.IsNullOrWhiteSpace(opts.LiveProviderBaseUrl))
            return (StatusCodes.Status503ServiceUnavailable,
                new { errorCode = "LIVE_PROVIDER_NOT_CONFIGURED", error = "LiveProviderBaseUrl no configurado para STP SPEI." });

        string trackingKey = BuildTrackingKey(req.ReferenceCode);
        long numericRef = BuildNumericReference(req.ReferenceCode);
        string empresa = string.IsNullOrWhiteSpace(opts.CompanyCode) ? "VORTEX" : opts.CompanyCode.Trim().ToUpperInvariant();
        string originalString = BuildOriginalString(trackingKey, req, empresa, numericRef);
        string firma = SignIfKeyProvided(originalString, opts.PrivateKeyPem);

        var payload = new Dictionary<string, object?>
        {
            ["claveRastreo"] = trackingKey,
            ["monto"] = req.AmountMxn.ToString("F2", CultureInfo.InvariantCulture),
            ["tipoCuentaBeneficiario"] = 40,
            ["cuentaBeneficiario"] = req.BeneficiaryClabe.Trim(),
            ["nombreBeneficiario"] = req.BeneficiaryName.Trim(),
            ["rfcCurpBeneficiario"] = req.BeneficiaryRfc.Trim().ToUpperInvariant(),
            ["conceptoPago"] = req.Concept.Trim(),
            ["referenciaNumerica"] = numericRef,
            ["empresa"] = empresa,
            ["firma"] = firma
        };

        string url = opts.LiveProviderBaseUrl.TrimEnd('/') + "/efws/API/ordenPago/registra";
        using var httpReq = new HttpRequestMessage(HttpMethod.Put, url)
        {
            Content = JsonContent.Create(payload)
        };
        if (!string.IsNullOrWhiteSpace(opts.LiveProviderApiKey))
            httpReq.Headers.TryAddWithoutValidation("Authorization", $"Bearer {opts.LiveProviderApiKey.Trim()}");

        using var resp = await httpClient.SendAsync(httpReq, ct);
        string raw = await resp.Content.ReadAsStringAsync(ct);
        if (!resp.IsSuccessStatusCode)
            return ((int)resp.StatusCode, new { errorCode = "UPSTREAM_ERROR", error = raw });

        var status = ParseDisbursementStatus(raw);
        return (StatusCodes.Status200OK, new SpeiDisbursementResult(trackingKey, status, "StpSpei", req.AmountMxn, DateTime.UtcNow));
    }

    public static string BuildOriginalString(string trackingKey, SpeiDisbursementRequest req, string empresa, long numericRef) =>
        string.Create(CultureInfo.InvariantCulture,
            $"||{trackingKey}|{req.AmountMxn:F2}|40|{req.BeneficiaryClabe.Trim()}|{req.BeneficiaryName.Trim()}|{req.BeneficiaryRfc.Trim().ToUpperInvariant()}|{req.Concept.Trim()}|{numericRef}|{empresa}||");

    public static string SignIfKeyProvided(string originalString, string? privateKeyPem)
    {
        if (string.IsNullOrWhiteSpace(privateKeyPem))
            return string.Empty;

        using var rsa = RSA.Create();
        rsa.ImportFromPem(privateKeyPem);
        byte[] sig = rsa.SignData(Encoding.UTF8.GetBytes(originalString), HashAlgorithmName.SHA256, RSASignaturePadding.Pkcs1);
        return Convert.ToBase64String(sig);
    }

    private static string BuildTrackingKey(string referenceCode)
    {
        string clean = new(referenceCode.Where(char.IsLetterOrDigit).ToArray());
        uint hash = BitConverter.ToUInt32(SHA256.HashData(Encoding.UTF8.GetBytes(referenceCode)), 0);
        string key = $"VTX{DateTime.UtcNow:yyyyMMdd}{clean}{hash % 10000:D4}".ToUpperInvariant();
        return key.Length > 30 ? key[..30] : key;
    }

    private static long BuildNumericReference(string referenceCode)
    {
        uint hash = BitConverter.ToUInt32(SHA256.HashData(Encoding.UTF8.GetBytes(referenceCode)), 0);
        return (hash % 8_999_999) + 1_000_000;
    }

    private static string ParseDisbursementStatus(string raw)
    {
        if (string.IsNullOrWhiteSpace(raw)) return "SUBMITTED";
        try
        {
            using var doc = JsonDocument.Parse(raw);
            if (doc.RootElement.TryGetProperty("resultado", out var res) && res.TryGetProperty("id", out var id))
                return id.GetInt32() > 0 ? "ACCEPTED" : "REJECTED";
            if (doc.RootElement.TryGetProperty("status", out var st) && st.ValueKind == JsonValueKind.String)
                return st.GetString()!.ToUpperInvariant();
        }
        catch (JsonException)
        {
            // Keep default SUBMITTED status when upstream returns plain acknowledgement text.
        }
        return "SUBMITTED";
    }
}
