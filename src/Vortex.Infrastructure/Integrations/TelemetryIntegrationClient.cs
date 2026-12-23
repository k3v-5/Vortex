using FluentValidation;
using Vortex.Application.Common.Integrations;
using Vortex.Common.Results;

namespace Vortex.Infrastructure.Integrations;

public sealed class TelemetryIntegrationClient : ITelemetryIntegrationClient
{
    private const string DomainKey = "Telemetry";
    private readonly IntegrationHttpClientBase _http;
    private readonly IValidator<TelemetrySyncRequest> _syncValidator;
    private readonly IValidator<TelemetryWebhookPingRequest> _pingValidator;

    public TelemetryIntegrationClient(
        IntegrationHttpClientBase http,
        IValidator<TelemetrySyncRequest>? syncValidator = null,
        IValidator<TelemetryWebhookPingRequest>? pingValidator = null)
    {
        _http = http ?? throw new ArgumentNullException(nameof(http));
        _syncValidator = syncValidator ?? new TelemetrySyncRequestValidator();
        _pingValidator = pingValidator ?? new TelemetryWebhookPingRequestValidator();
    }

    public Task<Result<TelemetrySyncResult>> SyncPositionsAsync(TelemetrySyncRequest request, CancellationToken ct = default)
    {
        var validation = IntegrationValidationRunner.Validate(_syncValidator, request);
        if (validation.IsFailure)
            return Task.FromResult(Result<TelemetrySyncResult>.Failure(validation.Error, validation.ErrorCode));

        var mode = _http.ResolveEffectiveMode(DomainKey, out _);
        if (mode == IntegrationServiceMode.Disabled)
            return Task.FromResult(Result<TelemetrySyncResult>.Failure("Integración de telemetría deshabilitada.", "INTEGRATION_DISABLED"));

        if (mode == IntegrationServiceMode.InProcessSimulator)
        {
            string provider = _http.ResolveProvider(DomainKey, request.Provider);
            return Task.FromResult(Result<TelemetrySyncResult>.Success(
                InProcessIntegrationSimulatorsPart1.SimulateTelemetrySync(request, provider)));
        }

        return _http.PostAsync<TelemetrySyncRequest, TelemetrySyncResult>(
            DomainKey, "/api/integrations/telemetry/sync", request, request.CompanyId, idempotent: true, ct: ct);
    }

    public Task<Result<TelemetryUnitPositionDto>> GetUnitPositionAsync(
        int companyId, string unitCode, string? provider = null, CancellationToken ct = default)
    {
        if (companyId <= 0)
            return Task.FromResult(Result<TelemetryUnitPositionDto>.Failure("CompanyId debe ser mayor a cero.", "VALIDATION_ERROR"));
        if (string.IsNullOrWhiteSpace(unitCode))
            return Task.FromResult(Result<TelemetryUnitPositionDto>.Failure("El código de unidad es obligatorio.", "VALIDATION_ERROR"));

        var mode = _http.ResolveEffectiveMode(DomainKey, out _);
        if (mode == IntegrationServiceMode.Disabled)
            return Task.FromResult(Result<TelemetryUnitPositionDto>.Failure("Integración de telemetría deshabilitada.", "INTEGRATION_DISABLED"));

        if (mode == IntegrationServiceMode.InProcessSimulator)
        {
            string resolvedProvider = _http.ResolveProvider(DomainKey, provider);
            return Task.FromResult(Result<TelemetryUnitPositionDto>.Success(
                InProcessIntegrationSimulatorsPart1.SimulateTelemetryUnitPosition(unitCode, resolvedProvider)));
        }

        string path = $"/api/integrations/telemetry/positions/{Uri.EscapeDataString(unitCode.Trim())}";
        if (!string.IsNullOrWhiteSpace(provider))
            path += $"?provider={Uri.EscapeDataString(provider.Trim())}";

        return _http.GetAsync<TelemetryUnitPositionDto>(DomainKey, path, companyId, ct: ct);
    }

    public Task<Result<TelemetryWebhookAckDto>> IngestWebhookPingAsync(TelemetryWebhookPingRequest request, CancellationToken ct = default)
    {
        var validation = IntegrationValidationRunner.Validate(_pingValidator, request);
        if (validation.IsFailure)
            return Task.FromResult(Result<TelemetryWebhookAckDto>.Failure(validation.Error, validation.ErrorCode));

        var mode = _http.ResolveEffectiveMode(DomainKey, out _);
        if (mode == IntegrationServiceMode.Disabled)
            return Task.FromResult(Result<TelemetryWebhookAckDto>.Failure("Integración de telemetría deshabilitada.", "INTEGRATION_DISABLED"));

        if (mode == IntegrationServiceMode.InProcessSimulator)
        {
            return Task.FromResult(Result<TelemetryWebhookAckDto>.Success(
                new TelemetryWebhookAckDto(true, Guid.NewGuid().ToString("N"), request.UnitCode.Trim().ToUpperInvariant(), DateTime.UtcNow)));
        }

        return _http.PostAsync<TelemetryWebhookPingRequest, TelemetryWebhookAckDto>(
            DomainKey, "/api/integrations/telemetry/webhooks/ping", request, request.CompanyId, idempotent: false, ct: ct);
    }
}
