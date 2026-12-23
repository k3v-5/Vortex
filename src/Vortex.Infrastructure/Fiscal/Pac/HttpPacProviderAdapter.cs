using System;
using System.Collections.Generic;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Text;
using System.Text.Json;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using Vortex.Application.Common.Fiscal;
using Vortex.Common.Results;
using Vortex.PacEmulator.Models;
using Vortex.PacEmulator.Validation;

namespace Vortex.Infrastructure.Fiscal.Pac;

/// <summary>
/// Adaptador HTTP/REST desacoplado para conectar un PAC comercial o el emulador PAC vía HTTP
/// mediante configuración ("Pac:BaseUrl", "Pac:AuthScheme", credenciales vía env/secrets) con validación SAT estricta.
/// </summary>
public sealed class HttpPacProviderAdapter : IPacProviderAdapter
{
    private static readonly JsonSerializerOptions JsonOptions = new(JsonSerializerDefaults.Web)
    {
        PropertyNameCaseInsensitive = true
    };

    private static readonly HashSet<string> ValidCancelMotives = new(StringComparer.Ordinal) { "01", "02", "03", "04" };

    private readonly HttpClient _httpClient;
    private readonly IOptionsMonitor<PacGatewayOptions> _options;
    private readonly ILogger<HttpPacProviderAdapter> _logger;

    public HttpPacProviderAdapter(
        HttpClient httpClient,
        IOptionsMonitor<PacGatewayOptions> options,
        ILogger<HttpPacProviderAdapter> logger)
    {
        _httpClient = httpClient ?? throw new ArgumentNullException(nameof(httpClient));
        _options = options ?? throw new ArgumentNullException(nameof(options));
        _logger = logger ?? throw new ArgumentNullException(nameof(logger));
    }

    public string ProviderKey => "HttpRest";
    public IReadOnlyList<string> Aliases { get; } = ["SwSapien", "Digibox", "FacturaloPlus", "Finkok"];
    public bool IsSandbox => !string.Equals(_options.CurrentValue.Environment, "Production", StringComparison.OrdinalIgnoreCase);

    public bool IsConfigured(PacGatewayOptions options)
    {
        if (options == null || string.IsNullOrWhiteSpace(options.BaseUrl))
            return false;

        if (!Uri.TryCreate(options.BaseUrl.Trim(), UriKind.Absolute, out _))
            return false;

        return !string.IsNullOrWhiteSpace(options.ApiKey) ||
               (!string.IsNullOrWhiteSpace(options.Username) && !string.IsNullOrWhiteSpace(options.Password));
    }

    public async Task<Result<PacTimbradoResult>> TimbrarCfdiAsync(
        PacTimbradoRequest request,
        CancellationToken cancellationToken = default)
    {
        if (request == null)
            return Result<PacTimbradoResult>.Failure("La solicitud de timbrado PAC es obligatoria.", "VALIDATION_ERROR");

        var opts = _options.CurrentValue;
        if (opts.StrictSatValidation)
        {
            var reqValidation = SatCfdiValidator.ValidateRequest(request);
            if (reqValidation.IsFailure)
                return Result<PacTimbradoResult>.Failure(reqValidation.Error!, reqValidation.ErrorCode);
        }

        var response = await SendJsonAsync<PacTimbradoRequest, PacTimbradoResult>(
            HttpMethod.Post,
            opts.StampPath,
            request,
            opts,
            cancellationToken);

        if (response.IsFailure)
            return response;

        var stamped = response.Value!;
        if (opts.StrictSatValidation)
        {
            var resultValidation = SatCfdiValidator.ValidateResult(stamped);
            if (resultValidation.IsFailure)
                return Result<PacTimbradoResult>.Failure(resultValidation.Error!, resultValidation.ErrorCode);
        }
        else if (!stamped.Success || !Guid.TryParse(stamped.Uuid, out _) || string.IsNullOrWhiteSpace(stamped.XmlTimbrado))
        {
            return Result<PacTimbradoResult>.Failure("La respuesta del PAC no contiene un comprobante timbrado válido.", "PAC_INVALID_RESPONSE");
        }

        return response;
    }

    public async Task<Result<PacCancelacionResult>> CancelarCfdiAsync(
        PacCancelacionRequest request,
        CancellationToken cancellationToken = default)
    {
        if (request == null || string.IsNullOrWhiteSpace(request.Uuid))
            return Result<PacCancelacionResult>.Failure("El UUID del comprobante a cancelar es requerido.", "UUID_REQUIRED");

        var opts = _options.CurrentValue;
        string motive = (request.MotivoCancelacion ?? string.Empty).Trim();
        if (opts.StrictSatValidation)
        {
            if (!ValidCancelMotives.Contains(motive))
                return Result<PacCancelacionResult>.Failure($"Motivo de cancelación '{motive}' inválido (permitidos 01-04).", "MOTIVO_INVALID");
            if (motive == "01" && !Guid.TryParse(request.FolioSustitucion?.Trim(), out _))
                return Result<PacCancelacionResult>.Failure("El motivo 01 requiere un UUID válido en FolioSustitucion.", "FOLIO_SUSTITUCION_REQUIRED");
        }

        var response = await SendJsonAsync<PacCancelacionRequest, PacCancelacionResult>(
            HttpMethod.Post,
            opts.CancelPath,
            request,
            opts,
            cancellationToken);

        if (response.IsSuccess && (response.Value == null || !response.Value.Success || string.IsNullOrWhiteSpace(response.Value.AcuseCancelacionXml)))
        {
            return Result<PacCancelacionResult>.Failure("El PAC no devolvió un acuse de cancelación válido.", "PAC_INVALID_RESPONSE");
        }

        return response;
    }

    public Task<Result<PacStatusResult>> ConsultarEstatusAsync(
        string uuid,
        CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrWhiteSpace(uuid))
            return Task.FromResult(Result<PacStatusResult>.Failure("UUID no provisto.", "UUID_REQUIRED"));

        var opts = _options.CurrentValue;
        string path = (opts.StatusPath ?? "/api/cfdi40/status/{uuid}")
            .Replace("{uuid}", Uri.EscapeDataString(uuid.Trim()), StringComparison.OrdinalIgnoreCase);

        return SendJsonAsync<object, PacStatusResult>(
            HttpMethod.Get,
            path,
            null,
            opts,
            cancellationToken);
    }

    private async Task<Result<TResponse>> SendJsonAsync<TRequest, TResponse>(
        HttpMethod method,
        string relativePath,
        TRequest? payload,
        PacGatewayOptions opts,
        CancellationToken cancellationToken)
    {
        if (!IsConfigured(opts))
        {
            return Result<TResponse>.Failure(
                $"El proveedor PAC '{opts.Provider}' no está configurado (falta Pac:BaseUrl o credenciales en variables de entorno).",
                "PAC_PROVIDER_NOT_CONFIGURED");
        }

        string targetUrl = CombineUrl(opts.BaseUrl, relativePath);
        try
        {
            using var httpReq = new HttpRequestMessage(method, targetUrl);
            ApplyAuthentication(httpReq, opts);

            if (payload != null)
            {
                httpReq.Content = JsonContent.Create(payload, options: JsonOptions);
            }

            using var timeoutCts = CancellationTokenSource.CreateLinkedTokenSource(cancellationToken);
            if (opts.TimeoutSeconds > 0)
                timeoutCts.CancelAfter(TimeSpan.FromSeconds(opts.TimeoutSeconds));

            using var response = await _httpClient.SendAsync(httpReq, timeoutCts.Token);
            string rawBody = await response.Content.ReadAsStringAsync(timeoutCts.Token);

            if (!response.IsSuccessStatusCode)
            {
                _logger.LogWarning(
                    "PAC HTTP '{Provider}' respondió HTTP {StatusCode} en {Path}.",
                    opts.Provider,
                    (int)response.StatusCode,
                    relativePath);
                return Result<TResponse>.Failure(
                    $"El PAC comercial '{opts.Provider}' respondió HTTP {(int)response.StatusCode}: {TruncateError(rawBody)}",
                    "PAC_HTTP_ERROR");
            }

            var parsed = JsonSerializer.Deserialize<TResponse>(rawBody, JsonOptions);
            if (parsed == null)
            {
                return Result<TResponse>.Failure(
                    $"Respuesta JSON vacía o inválida del PAC '{opts.Provider}'.",
                    "PAC_INVALID_RESPONSE");
            }

            return Result<TResponse>.Success(parsed);
        }
        catch (HttpRequestException ex)
        {
            _logger.LogError(ex, "Error de red al invocar PAC HTTP '{Provider}'.", opts.Provider);
            return Result<TResponse>.Failure($"Error de comunicación con el PAC '{opts.Provider}': {ex.Message}", "PAC_NETWORK_ERROR");
        }
        catch (OperationCanceledException) when (!cancellationToken.IsCancellationRequested)
        {
            _logger.LogWarning("Tiempo de espera agotado al invocar PAC HTTP '{Provider}'.", opts.Provider);
            return Result<TResponse>.Failure($"Tiempo de espera agotado al invocar al PAC '{opts.Provider}'.", "PAC_TIMEOUT");
        }
        catch (JsonException ex)
        {
            _logger.LogWarning(ex, "Error deserializando respuesta JSON del PAC '{Provider}'.", opts.Provider);
            return Result<TResponse>.Failure($"Formato JSON inválido en respuesta del PAC '{opts.Provider}': {ex.Message}", "PAC_INVALID_RESPONSE");
        }
    }

    private static void ApplyAuthentication(HttpRequestMessage request, PacGatewayOptions opts)
    {
        if (opts.ExtraHeaders != null)
        {
            foreach (var kv in opts.ExtraHeaders)
            {
                if (!string.IsNullOrWhiteSpace(kv.Key) && !string.IsNullOrWhiteSpace(kv.Value))
                    request.Headers.TryAddWithoutValidation(kv.Key.Trim(), kv.Value);
            }
        }

        string scheme = (opts.AuthScheme ?? "Bearer").Trim();
        if (scheme.Equals("ApiKey", StringComparison.OrdinalIgnoreCase) && !string.IsNullOrWhiteSpace(opts.ApiKey))
        {
            string header = string.IsNullOrWhiteSpace(opts.ApiKeyHeader) ? "X-Api-Key" : opts.ApiKeyHeader.Trim();
            request.Headers.TryAddWithoutValidation(header, opts.ApiKey);
            return;
        }

        if (scheme.Equals("Basic", StringComparison.OrdinalIgnoreCase) &&
            !string.IsNullOrWhiteSpace(opts.Username) &&
            !string.IsNullOrWhiteSpace(opts.Password))
        {
            var token = Convert.ToBase64String(Encoding.UTF8.GetBytes($"{opts.Username}:{opts.Password}"));
            request.Headers.Authorization = new AuthenticationHeaderValue("Basic", token);
            return;
        }

        if (!string.IsNullOrWhiteSpace(opts.ApiKey))
        {
            request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", opts.ApiKey);
        }
        else if (!string.IsNullOrWhiteSpace(opts.Username) && !string.IsNullOrWhiteSpace(opts.Password))
        {
            var token = Convert.ToBase64String(Encoding.UTF8.GetBytes($"{opts.Username}:{opts.Password}"));
            request.Headers.Authorization = new AuthenticationHeaderValue("Basic", token);
        }
    }

    private static string CombineUrl(string baseUrl, string relativePath)
    {
        string left = baseUrl.Trim().TrimEnd('/');
        string right = string.IsNullOrWhiteSpace(relativePath) ? string.Empty : relativePath.Trim();
        if (!right.StartsWith('/'))
            right = "/" + right;
        return left + right;
    }

    private static string TruncateError(string body)
    {
        if (string.IsNullOrWhiteSpace(body))
            return "sin detalle";
        string cleaned = body.Trim();
        return cleaned.Length <= 240 ? cleaned : cleaned[..240] + "...";
    }
}
