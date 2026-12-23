using System.Globalization;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Security.Cryptography;
using System.Text;
using System.Text.Json;
using System.Text.RegularExpressions;
using Microsoft.Extensions.Options;
using Vortex.Integrations.Banking.Models;
using Vortex.Integrations.Banking.Services.Adapters;

namespace Vortex.Integrations.Banking.Services;

public sealed partial class BankingProviderService
{
    public static readonly string[] SupportedProviders = ["BanxicoCep", "StpSpei", "BankLayout", "Simulator"];
    private static readonly int[] ClabeWeights = [3, 7, 1, 3, 7, 1, 3, 7, 1, 3, 7, 1, 3, 7, 1, 3, 7];
    private static readonly JsonSerializerOptions JsonOptions = new(JsonSerializerDefaults.Web) { PropertyNameCaseInsensitive = true };

    [GeneratedRegex(@"^\d{18}$", RegexOptions.Compiled)]
    private static partial Regex ClabeRegex();

    private readonly HttpClient _httpClient;
    private readonly IOptionsMonitor<IntegrationServiceOptions> _options;

    public BankingProviderService(HttpClient httpClient, IOptionsMonitor<IntegrationServiceOptions> options)
    {
        _httpClient = httpClient;
        _options = options;
    }

    public static bool IsValidClabe(string? clabe)
    {
        if (string.IsNullOrWhiteSpace(clabe)) return false;
        string trimmed = clabe.Trim();
        if (!ClabeRegex().IsMatch(trimmed)) return false;
        int sum = 0;
        for (int i = 0; i < 17; i++) sum += ((trimmed[i] - '0') * ClabeWeights[i]) % 10;
        return ((10 - (sum % 10)) % 10) == (trimmed[17] - '0');
    }

    public static string? ValidateCep(SpeiCepVerifyRequest req)
    {
        if (req.CompanyId <= 0) return "CompanyId debe ser mayor a cero.";
        if (string.IsNullOrWhiteSpace(req.TrackingKey) || req.TrackingKey.Trim().Length < 6) return "TrackingKey inválida.";
        if (string.IsNullOrWhiteSpace(req.IssuingBankCode) || string.IsNullOrWhiteSpace(req.ReceivingBankCode)) return "Códigos de banco requeridos.";
        if (string.IsNullOrWhiteSpace(req.BeneficiaryAccountOrClabe)) return "Cuenta/CLABE requerida.";
        if (req.AmountMxn <= 0m) return "AmountMxn debe ser mayor a cero.";
        return null;
    }

    public static string? ValidateDisbursement(SpeiDisbursementRequest req)
    {
        if (req.CompanyId <= 0) return "CompanyId debe ser mayor a cero.";
        if (string.IsNullOrWhiteSpace(req.ReferenceCode)) return "ReferenceCode es obligatorio.";
        if (string.IsNullOrWhiteSpace(req.BeneficiaryName)) return "BeneficiaryName es obligatorio.";
        if (string.IsNullOrWhiteSpace(req.BeneficiaryRfc) || req.BeneficiaryRfc.Trim().Length is < 12 or > 13) return "BeneficiaryRfc inválido.";
        if (!IsValidClabe(req.BeneficiaryClabe)) return "BeneficiaryClabe inválida (18 dígitos y dígito verificador Banxico).";
        if (req.AmountMxn <= 0m) return "AmountMxn debe ser mayor a cero.";
        if (string.IsNullOrWhiteSpace(req.Concept)) return "Concept es obligatorio.";
        return null;
    }

    public static string? ValidateStatement(BankStatementParseRequest req)
    {
        if (req.CompanyId <= 0) return "CompanyId debe ser mayor a cero.";
        if (string.IsNullOrWhiteSpace(req.BankCode)) return "BankCode es obligatorio.";
        if (string.IsNullOrWhiteSpace(req.AccountNumber)) return "AccountNumber es obligatorio.";
        if (string.IsNullOrWhiteSpace(req.RawContent)) return "RawContent es obligatorio.";
        return null;
    }

    public async Task<(int StatusCode, object Body)> VerifyCepAsync(SpeiCepVerifyRequest req, CancellationToken ct)
    {
        var opts = _options.CurrentValue;
        string provider = ResolveProvider(req.Provider, opts);
        if (IsLiveMode(opts))
            return await ForwardPostAsync<SpeiCepVerifyRequest, SpeiCepVerifyResult>(opts, "/api/v1/banking/spei/verify-cep", req, ct);

        string key = req.TrackingKey.Trim();
        string stamp = Convert.ToHexString(SHA256.HashData(Encoding.UTF8.GetBytes($"{key}|{req.AmountMxn:F2}"))).ToLowerInvariant()[..32];
        var res = new SpeiCepVerifyResult(true, "LIQUIDADO", key, stamp, $"||CEP|{req.OperationDate:yyyyMMdd}|{key}|{req.AmountMxn:F2}||", DateTime.UtcNow, provider);
        return (StatusCodes.Status200OK, res);
    }

    public async Task<(int StatusCode, object Body)> DisburseAsync(SpeiDisbursementRequest req, CancellationToken ct)
    {
        var opts = _options.CurrentValue;
        string provider = ResolveProvider(req.Provider, opts);
        if (IsLiveMode(opts))
        {
            if (string.Equals(provider, "StpSpei", StringComparison.OrdinalIgnoreCase))
            {
                try
                {
                    return await StpSpeiAdapter.DisburseAsync(_httpClient, opts, req, ct);
                }
                catch (Exception ex) when (ex is HttpRequestException or OperationCanceledException or CryptographicException)
                {
                    return (StatusCodes.Status503ServiceUnavailable, new { errorCode = "UPSTREAM_UNAVAILABLE", error = ex.Message });
                }
            }
            return await ForwardPostAsync<SpeiDisbursementRequest, SpeiDisbursementResult>(opts, "/api/v1/banking/spei/disburse", req, ct);
        }

        uint hash = BitConverter.ToUInt32(SHA256.HashData(Encoding.UTF8.GetBytes(req.ReferenceCode)), 0);
        var res = new SpeiDisbursementResult($"VTX{DateTime.UtcNow:yyyyMMddHHmmss}{hash % 10000:D4}", "ACCEPTED", provider, req.AmountMxn, DateTime.UtcNow);
        return (StatusCodes.Status200OK, res);
    }

    public Task<(int StatusCode, object Body)> ParseStatementAsync(BankStatementParseRequest req)
    {
        var entries = new List<BankStatementEntryDto>();
        decimal balance = 0m;
        var lines = req.RawContent.Split(['\r', '\n'], StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries);
        foreach (var line in lines)
        {
            var parts = line.Split(['|', ',', ';'], StringSplitOptions.TrimEntries);
            if (parts.Length < 4) continue;
            var date = DateTime.TryParse(parts[0], CultureInfo.InvariantCulture, DateTimeStyles.AssumeUniversal, out var dt) ? dt : DateTime.UtcNow.Date;
            decimal credit = decimal.TryParse(parts[2], NumberStyles.Any, CultureInfo.InvariantCulture, out var c) ? c : 0m;
            decimal debit = decimal.TryParse(parts[3], NumberStyles.Any, CultureInfo.InvariantCulture, out var d) ? d : 0m;
            balance += credit - debit;
            entries.Add(new BankStatementEntryDto(date, parts[1], parts.Length > 4 ? parts[4] : "Movimiento", credit, debit, balance, parts.Length > 5 ? parts[5] : null));
        }

        var res = new BankStatementParseResult(req.BankCode.Trim().ToUpperInvariant(), req.AccountNumber.Trim(), entries.Count, entries.Sum(e => e.CreditAmount), entries.Sum(e => e.DebitAmount), entries);
        return Task.FromResult((StatusCodes.Status200OK, (object)res));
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

    private static bool IsLiveMode(IntegrationServiceOptions opts) =>
        string.Equals(opts.Mode, "Live", StringComparison.OrdinalIgnoreCase);

    private static string ResolveProvider(string? requested, IntegrationServiceOptions opts) =>
        !string.IsNullOrWhiteSpace(requested) ? requested.Trim() : (string.IsNullOrWhiteSpace(opts.DefaultProvider) ? "Simulator" : opts.DefaultProvider.Trim());
}
