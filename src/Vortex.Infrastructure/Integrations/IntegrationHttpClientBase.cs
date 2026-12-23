using System.Globalization;
using System.Net;
using System.Net.Http.Json;
using System.Text.Json;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using Vortex.Application.Common.Integrations;
using Vortex.Common.Results;

namespace Vortex.Infrastructure.Integrations;

public sealed class IntegrationHttpClientBase
{
    private static readonly JsonSerializerOptions JsonOptions = new(JsonSerializerDefaults.Web)
    {
        PropertyNameCaseInsensitive = true
    };

    private readonly HttpClient _httpClient;
    private readonly IOptionsMonitor<IntegrationsOptions> _options;
    private readonly ILogger<IntegrationHttpClientBase> _logger;

    public IntegrationHttpClientBase(
        HttpClient httpClient,
        IOptionsMonitor<IntegrationsOptions> options,
        ILogger<IntegrationHttpClientBase> logger)
    {
        _httpClient = httpClient ?? throw new ArgumentNullException(nameof(httpClient));
        _options = options ?? throw new ArgumentNullException(nameof(options));
        _logger = logger ?? throw new ArgumentNullException(nameof(logger));
    }

    public IntegrationServiceMode ResolveEffectiveMode(string domainKey, out IntegrationEndpointOptions endpointOptions)
    {
        var root = _options.CurrentValue;
        endpointOptions = root.GetDomainOptions(domainKey);
        if (!endpointOptions.Enabled)
            return IntegrationServiceMode.Disabled;

        return endpointOptions.Mode ?? root.Mode;
    }

    public string ResolveProvider(string domainKey, string? requestedProvider)
    {
        if (!string.IsNullOrWhiteSpace(requestedProvider))
            return requestedProvider.Trim();

        var endpoint = _options.CurrentValue.GetDomainOptions(domainKey);
        return string.IsNullOrWhiteSpace(endpoint.Provider) ? "Simulator" : endpoint.Provider.Trim();
    }

    public Task<Result<TResponse>> GetAsync<TResponse>(
        string domainKey,
        string relativePath,
        int companyId,
        string? correlationId = null,
        CancellationToken ct = default)
        => SendCoreAsync<object, TResponse>(domainKey, HttpMethod.Get, relativePath, null, companyId, correlationId, idempotent: true, ct);

    public Task<Result<TResponse>> PostAsync<TRequest, TResponse>(
        string domainKey,
        string relativePath,
        TRequest payload,
        int companyId,
        bool idempotent = false,
        string? correlationId = null,
        CancellationToken ct = default)
        => SendCoreAsync<TRequest, TResponse>(domainKey, HttpMethod.Post, relativePath, payload, companyId, correlationId, idempotent, ct);

    public async Task<bool> CheckHealthAsync(string domainKey, CancellationToken ct = default)
    {
        var mode = ResolveEffectiveMode(domainKey, out var endpoint);
        if (mode == IntegrationServiceMode.Disabled)
            return false;

        if (mode == IntegrationServiceMode.InProcessSimulator)
            return true;

        if (string.IsNullOrWhiteSpace(endpoint.BaseUrl) || !Uri.TryCreate(endpoint.BaseUrl.Trim(), UriKind.Absolute, out _))
            return false;

        try
        {
            using var req = new HttpRequestMessage(HttpMethod.Get, CombineUrl(endpoint.BaseUrl, "/health"));
            using var timeoutCts = CancellationTokenSource.CreateLinkedTokenSource(ct);
            timeoutCts.CancelAfter(TimeSpan.FromSeconds(5));
            using var resp = await _httpClient.SendAsync(req, timeoutCts.Token);
            return resp.IsSuccessStatusCode;
        }
        catch (Exception ex) when (ex is HttpRequestException or OperationCanceledException)
        {
            _logger.LogWarning(ex, "Healthcheck fallido para microservicio de integración '{Domain}'.", domainKey);
            return false;
        }
    }

    private async Task<Result<TResponse>> SendCoreAsync<TRequest, TResponse>(
        string domainKey,
        HttpMethod method,
        string relativePath,
        TRequest? payload,
        int companyId,
        string? correlationId,
        bool idempotent,
        CancellationToken ct)
    {
        var root = _options.CurrentValue;
        var mode = ResolveEffectiveMode(domainKey, out var endpoint);
        if (mode == IntegrationServiceMode.Disabled)
            return Result<TResponse>.Failure($"La integración '{domainKey}' está deshabilitada.", "INTEGRATION_DISABLED");

        if (string.IsNullOrWhiteSpace(endpoint.BaseUrl) || !Uri.TryCreate(endpoint.BaseUrl.Trim(), UriKind.Absolute, out _))
        {
            return Result<TResponse>.Failure(
                $"BaseUrl no configurada o inválida para el microservicio de integración '{domainKey}'.",
                "INTEGRATION_NOT_CONFIGURED");
        }

        string targetUrl = CombineUrl(endpoint.BaseUrl, relativePath);
        string resolvedCorrelationId = string.IsNullOrWhiteSpace(correlationId) ? Guid.NewGuid().ToString("N") : correlationId.Trim();
        int timeoutSeconds = endpoint.TimeoutSeconds is > 0 ? endpoint.TimeoutSeconds.Value : Math.Max(1, root.DefaultTimeoutSeconds);
        int maxAttempts = idempotent ? Math.Max(1, 1 + Math.Clamp(root.MaxRetries, 0, 5)) : 1;

        for (int attempt = 1; attempt <= maxAttempts; attempt++)
        {
            try
            {
                using var req = new HttpRequestMessage(method, targetUrl);
                ApplyHeaders(req, root, endpoint, companyId, resolvedCorrelationId);
                if (payload is not null)
                    req.Content = JsonContent.Create(payload, options: JsonOptions);

                using var timeoutCts = CancellationTokenSource.CreateLinkedTokenSource(ct);
                timeoutCts.CancelAfter(TimeSpan.FromSeconds(timeoutSeconds));

                using var response = await _httpClient.SendAsync(req, timeoutCts.Token);
                string body = await response.Content.ReadAsStringAsync(timeoutCts.Token);

                if (response.IsSuccessStatusCode)
                {
                    var parsed = JsonSerializer.Deserialize<TResponse>(body, JsonOptions);
                    if (parsed is null)
                    {
                        return Result<TResponse>.Failure(
                            $"Respuesta JSON vacía desde microservicio '{domainKey}'.",
                            "INTEGRATION_INVALID_RESPONSE");
                    }
                    return Result<TResponse>.Success(parsed);
                }

                if (attempt < maxAttempts && IsTransientStatus(response.StatusCode))
                {
                    await DelayBackoffAsync(attempt, ct);
                    continue;
                }

                _logger.LogWarning(
                    "Microservicio '{Domain}' respondió HTTP {StatusCode} en {Path} (CorrelationId={CorrelationId}).",
                    domainKey, (int)response.StatusCode, relativePath, resolvedCorrelationId);

                return Result<TResponse>.Failure(
                    $"Microservicio '{domainKey}' respondió HTTP {(int)response.StatusCode}: {Truncate(body)}",
                    response.StatusCode == HttpStatusCode.BadRequest ? "VALIDATION_ERROR" : "INTEGRATION_HTTP_ERROR");
            }
            catch (HttpRequestException ex)
            {
                if (attempt < maxAttempts)
                {
                    await DelayBackoffAsync(attempt, ct);
                    continue;
                }
                _logger.LogError(ex, "Error de red en microservicio '{Domain}' (CorrelationId={CorrelationId}).", domainKey, resolvedCorrelationId);
                return Result<TResponse>.Failure($"Error de red al invocar '{domainKey}': {ex.Message}", "INTEGRATION_NETWORK_ERROR");
            }
            catch (OperationCanceledException) when (!ct.IsCancellationRequested)
            {
                if (attempt < maxAttempts)
                {
                    await DelayBackoffAsync(attempt, ct);
                    continue;
                }
                _logger.LogWarning("Timeout invocando microservicio '{Domain}' tras {Timeout}s.", domainKey, timeoutSeconds);
                return Result<TResponse>.Failure($"Tiempo de espera agotado al invocar '{domainKey}'.", "INTEGRATION_TIMEOUT");
            }
            catch (JsonException ex)
            {
                _logger.LogWarning(ex, "Error deserializando respuesta JSON de '{Domain}'.", domainKey);
                return Result<TResponse>.Failure($"Respuesta JSON inválida desde '{domainKey}': {ex.Message}", "INTEGRATION_INVALID_RESPONSE");
            }
        }

        return Result<TResponse>.Failure($"Error inesperado invocando '{domainKey}'.", "INTEGRATION_HTTP_ERROR");
    }

    private static void ApplyHeaders(
        HttpRequestMessage request,
        IntegrationsOptions root,
        IntegrationEndpointOptions endpoint,
        int companyId,
        string correlationId)
    {
        string headerName = !string.IsNullOrWhiteSpace(endpoint.HeaderName)
            ? endpoint.HeaderName.Trim()
            : (string.IsNullOrWhiteSpace(root.ServiceKeyHeader) ? "X-Vortex-Service-Key" : root.ServiceKeyHeader.Trim());

        string key = !string.IsNullOrWhiteSpace(endpoint.ApiKey) ? endpoint.ApiKey : root.ServiceKey;
        if (!string.IsNullOrWhiteSpace(key))
            request.Headers.TryAddWithoutValidation(headerName, key);

        if (companyId > 0)
            request.Headers.TryAddWithoutValidation("X-Company-Id", companyId.ToString(CultureInfo.InvariantCulture));

        request.Headers.TryAddWithoutValidation("X-Correlation-Id", correlationId);
    }

    private static bool IsTransientStatus(HttpStatusCode code) =>
        code is HttpStatusCode.RequestTimeout or HttpStatusCode.TooManyRequests or
        HttpStatusCode.BadGateway or HttpStatusCode.ServiceUnavailable or HttpStatusCode.GatewayTimeout;

    private static Task DelayBackoffAsync(int attempt, CancellationToken ct) =>
        Task.Delay(TimeSpan.FromMilliseconds(150 * attempt), ct);

    private static string CombineUrl(string baseUrl, string relativePath)
    {
        string left = baseUrl.Trim().TrimEnd('/');
        string right = string.IsNullOrWhiteSpace(relativePath) ? string.Empty : relativePath.Trim();
        if (!right.StartsWith('/'))
            right = "/" + right;
        return left + right;
    }

    private static string Truncate(string? value)
    {
        if (string.IsNullOrWhiteSpace(value))
            return "sin detalle";
        var trimmed = value.Trim();
        return trimmed.Length <= 240 ? trimmed : trimmed[..240] + "...";
    }
}
