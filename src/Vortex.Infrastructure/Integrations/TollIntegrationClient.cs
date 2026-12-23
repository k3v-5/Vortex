using FluentValidation;
using Vortex.Application.Common.Integrations;
using Vortex.Common.Results;

namespace Vortex.Infrastructure.Integrations;

public sealed class TollIntegrationClient : ITollIntegrationClient
{
    private const string DomainKey = "Tolls";
    private readonly IntegrationHttpClientBase _http;
    private readonly IValidator<TollCrossingsSyncRequest> _syncValidator;
    private readonly IValidator<TollDisputeRequest> _disputeValidator;

    public TollIntegrationClient(
        IntegrationHttpClientBase http,
        IValidator<TollCrossingsSyncRequest>? syncValidator = null,
        IValidator<TollDisputeRequest>? disputeValidator = null)
    {
        _http = http ?? throw new ArgumentNullException(nameof(http));
        _syncValidator = syncValidator ?? new TollCrossingsSyncRequestValidator();
        _disputeValidator = disputeValidator ?? new TollDisputeRequestValidator();
    }

    public Task<Result<TollCrossingsSyncResult>> SyncCrossingsAsync(TollCrossingsSyncRequest request, CancellationToken ct = default)
    {
        var validation = IntegrationValidationRunner.Validate(_syncValidator, request);
        if (validation.IsFailure)
            return Task.FromResult(Result<TollCrossingsSyncResult>.Failure(validation.Error, validation.ErrorCode));

        var mode = _http.ResolveEffectiveMode(DomainKey, out _);
        if (mode == IntegrationServiceMode.Disabled)
            return Task.FromResult(Result<TollCrossingsSyncResult>.Failure("Integración de casetas deshabilitada.", "INTEGRATION_DISABLED"));

        if (mode == IntegrationServiceMode.InProcessSimulator)
        {
            string provider = _http.ResolveProvider(DomainKey, request.Provider);
            return Task.FromResult(Result<TollCrossingsSyncResult>.Success(
                InProcessIntegrationSimulatorsPart1.SimulateTollCrossingsSync(request, provider)));
        }

        return _http.PostAsync<TollCrossingsSyncRequest, TollCrossingsSyncResult>(
            DomainKey, "/api/integrations/tolls/crossings/sync", request, request.CompanyId, idempotent: true, ct: ct);
    }

    public Task<Result<TollDisputeResult>> SubmitDisputeAsync(TollDisputeRequest request, CancellationToken ct = default)
    {
        var validation = IntegrationValidationRunner.Validate(_disputeValidator, request);
        if (validation.IsFailure)
            return Task.FromResult(Result<TollDisputeResult>.Failure(validation.Error, validation.ErrorCode));

        var mode = _http.ResolveEffectiveMode(DomainKey, out _);
        if (mode == IntegrationServiceMode.Disabled)
            return Task.FromResult(Result<TollDisputeResult>.Failure("Integración de casetas deshabilitada.", "INTEGRATION_DISABLED"));

        if (mode == IntegrationServiceMode.InProcessSimulator)
        {
            string provider = _http.ResolveProvider(DomainKey, request.Provider);
            return Task.FromResult(Result<TollDisputeResult>.Success(
                InProcessIntegrationSimulatorsPart1.SimulateTollDispute(request, provider)));
        }

        return _http.PostAsync<TollDisputeRequest, TollDisputeResult>(
            DomainKey, "/api/integrations/tolls/disputes", request, request.CompanyId, idempotent: false, ct: ct);
    }

    public Task<Result<TollTagBalanceDto>> GetTagBalanceAsync(
        int companyId, string tagNumber, string? provider = null, CancellationToken ct = default)
    {
        if (companyId <= 0)
            return Task.FromResult(Result<TollTagBalanceDto>.Failure("CompanyId debe ser mayor a cero.", "VALIDATION_ERROR"));
        if (string.IsNullOrWhiteSpace(tagNumber))
            return Task.FromResult(Result<TollTagBalanceDto>.Failure("El número de Tag es obligatorio.", "VALIDATION_ERROR"));

        var mode = _http.ResolveEffectiveMode(DomainKey, out _);
        if (mode == IntegrationServiceMode.Disabled)
            return Task.FromResult(Result<TollTagBalanceDto>.Failure("Integración de casetas deshabilitada.", "INTEGRATION_DISABLED"));

        if (mode == IntegrationServiceMode.InProcessSimulator)
        {
            string resolvedProvider = _http.ResolveProvider(DomainKey, provider);
            return Task.FromResult(Result<TollTagBalanceDto>.Success(
                InProcessIntegrationSimulatorsPart1.SimulateTollTagBalance(tagNumber, resolvedProvider)));
        }

        string path = $"/api/integrations/tolls/tags/{Uri.EscapeDataString(tagNumber.Trim())}/balance";
        if (!string.IsNullOrWhiteSpace(provider))
            path += $"?provider={Uri.EscapeDataString(provider.Trim())}";

        return _http.GetAsync<TollTagBalanceDto>(DomainKey, path, companyId, ct: ct);
    }
}
