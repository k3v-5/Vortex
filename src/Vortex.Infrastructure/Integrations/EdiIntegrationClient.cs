using FluentValidation;
using Vortex.Application.Common.Integrations;
using Vortex.Common.Results;

namespace Vortex.Infrastructure.Integrations;

public sealed class EdiIntegrationClient : IEdiIntegrationClient
{
    private const string DomainKey = "Edi";
    private readonly IntegrationHttpClientBase _http;
    private readonly IValidator<EdiOutboundDispatchRequest> _outboundValidator;
    private readonly IValidator<EdiInboundParseRequest> _inboundValidator;

    public EdiIntegrationClient(
        IntegrationHttpClientBase http,
        IValidator<EdiOutboundDispatchRequest>? outboundValidator = null,
        IValidator<EdiInboundParseRequest>? inboundValidator = null)
    {
        _http = http ?? throw new ArgumentNullException(nameof(http));
        _outboundValidator = outboundValidator ?? new EdiOutboundDispatchRequestValidator();
        _inboundValidator = inboundValidator ?? new EdiInboundParseRequestValidator();
    }

    public Task<Result<EdiOutboundDispatchResult>> DispatchOutboundAsync(EdiOutboundDispatchRequest request, CancellationToken ct = default)
    {
        var validation = IntegrationValidationRunner.Validate(_outboundValidator, request);
        if (validation.IsFailure)
            return Task.FromResult(Result<EdiOutboundDispatchResult>.Failure(validation.Error, validation.ErrorCode));

        var mode = _http.ResolveEffectiveMode(DomainKey, out _);
        if (mode == IntegrationServiceMode.Disabled)
            return Task.FromResult(Result<EdiOutboundDispatchResult>.Failure("Integración EDI deshabilitada.", "INTEGRATION_DISABLED"));

        if (mode == IntegrationServiceMode.InProcessSimulator)
        {
            string provider = _http.ResolveProvider(DomainKey, request.Provider);
            return Task.FromResult(Result<EdiOutboundDispatchResult>.Success(
                InProcessIntegrationSimulatorsPart2.SimulateEdiOutbound(request, provider)));
        }

        return _http.PostAsync<EdiOutboundDispatchRequest, EdiOutboundDispatchResult>(
            DomainKey, "/api/integrations/edi/outbound/dispatch", request, request.CompanyId, idempotent: false, ct: ct);
    }

    public Task<Result<EdiInboundParseResult>> ParseInboundAsync(EdiInboundParseRequest request, CancellationToken ct = default)
    {
        var validation = IntegrationValidationRunner.Validate(_inboundValidator, request);
        if (validation.IsFailure)
            return Task.FromResult(Result<EdiInboundParseResult>.Failure(validation.Error, validation.ErrorCode));

        var mode = _http.ResolveEffectiveMode(DomainKey, out _);
        if (mode == IntegrationServiceMode.Disabled)
            return Task.FromResult(Result<EdiInboundParseResult>.Failure("Integración EDI deshabilitada.", "INTEGRATION_DISABLED"));

        if (mode == IntegrationServiceMode.InProcessSimulator)
        {
            string provider = _http.ResolveProvider(DomainKey, request.Provider);
            return Task.FromResult(Result<EdiInboundParseResult>.Success(
                InProcessIntegrationSimulatorsPart2.SimulateEdiInbound(request, provider)));
        }

        return _http.PostAsync<EdiInboundParseRequest, EdiInboundParseResult>(
            DomainKey, "/api/integrations/edi/inbound/parse", request, request.CompanyId, idempotent: true, ct: ct);
    }

    public Task<Result<EdiBatchStatusDto>> GetBatchStatusAsync(
        int companyId, string batchId, string? provider = null, CancellationToken ct = default)
    {
        if (companyId <= 0)
            return Task.FromResult(Result<EdiBatchStatusDto>.Failure("CompanyId debe ser mayor a cero.", "VALIDATION_ERROR"));
        if (string.IsNullOrWhiteSpace(batchId))
            return Task.FromResult(Result<EdiBatchStatusDto>.Failure("El BatchId es obligatorio.", "VALIDATION_ERROR"));

        var mode = _http.ResolveEffectiveMode(DomainKey, out _);
        if (mode == IntegrationServiceMode.Disabled)
            return Task.FromResult(Result<EdiBatchStatusDto>.Failure("Integración EDI deshabilitada.", "INTEGRATION_DISABLED"));

        if (mode == IntegrationServiceMode.InProcessSimulator)
        {
            return Task.FromResult(Result<EdiBatchStatusDto>.Success(
                InProcessIntegrationSimulatorsPart2.SimulateEdiBatchStatus(batchId)));
        }

        string path = $"/api/integrations/edi/batches/{Uri.EscapeDataString(batchId.Trim())}/status";
        if (!string.IsNullOrWhiteSpace(provider))
            path += $"?provider={Uri.EscapeDataString(provider.Trim())}";

        return _http.GetAsync<EdiBatchStatusDto>(DomainKey, path, companyId, ct: ct);
    }
}
