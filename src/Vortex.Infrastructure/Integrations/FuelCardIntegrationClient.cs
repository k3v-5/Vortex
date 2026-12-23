using FluentValidation;
using Vortex.Application.Common.Integrations;
using Vortex.Common.Results;

namespace Vortex.Infrastructure.Integrations;

public sealed class FuelCardIntegrationClient : IFuelCardIntegrationClient
{
    private const string DomainKey = "Fuel";
    private readonly IntegrationHttpClientBase _http;
    private readonly IValidator<FuelTransactionsSyncRequest> _syncValidator;
    private readonly IValidator<FuelCardAuthorizeRequest> _authValidator;

    public FuelCardIntegrationClient(
        IntegrationHttpClientBase http,
        IValidator<FuelTransactionsSyncRequest>? syncValidator = null,
        IValidator<FuelCardAuthorizeRequest>? authValidator = null)
    {
        _http = http ?? throw new ArgumentNullException(nameof(http));
        _syncValidator = syncValidator ?? new FuelTransactionsSyncRequestValidator();
        _authValidator = authValidator ?? new FuelCardAuthorizeRequestValidator();
    }

    public Task<Result<FuelTransactionsSyncResult>> SyncTransactionsAsync(FuelTransactionsSyncRequest request, CancellationToken ct = default)
    {
        var validation = IntegrationValidationRunner.Validate(_syncValidator, request);
        if (validation.IsFailure)
            return Task.FromResult(Result<FuelTransactionsSyncResult>.Failure(validation.Error, validation.ErrorCode));

        var mode = _http.ResolveEffectiveMode(DomainKey, out _);
        if (mode == IntegrationServiceMode.Disabled)
            return Task.FromResult(Result<FuelTransactionsSyncResult>.Failure("Integración de tarjetas de combustible deshabilitada.", "INTEGRATION_DISABLED"));

        if (mode == IntegrationServiceMode.InProcessSimulator)
        {
            string provider = _http.ResolveProvider(DomainKey, request.Provider);
            return Task.FromResult(Result<FuelTransactionsSyncResult>.Success(
                InProcessIntegrationSimulatorsPart1.SimulateFuelSync(request, provider)));
        }

        return _http.PostAsync<FuelTransactionsSyncRequest, FuelTransactionsSyncResult>(
            DomainKey, "/api/integrations/fuel/transactions/sync", request, request.CompanyId, idempotent: true, ct: ct);
    }

    public Task<Result<FuelCardAuthorizeResult>> AuthorizeCardAsync(FuelCardAuthorizeRequest request, CancellationToken ct = default)
    {
        var validation = IntegrationValidationRunner.Validate(_authValidator, request);
        if (validation.IsFailure)
            return Task.FromResult(Result<FuelCardAuthorizeResult>.Failure(validation.Error, validation.ErrorCode));

        var mode = _http.ResolveEffectiveMode(DomainKey, out _);
        if (mode == IntegrationServiceMode.Disabled)
            return Task.FromResult(Result<FuelCardAuthorizeResult>.Failure("Integración de tarjetas de combustible deshabilitada.", "INTEGRATION_DISABLED"));

        if (mode == IntegrationServiceMode.InProcessSimulator)
        {
            string provider = _http.ResolveProvider(DomainKey, request.Provider);
            return Task.FromResult(Result<FuelCardAuthorizeResult>.Success(
                InProcessIntegrationSimulatorsPart1.SimulateFuelAuthorize(request, provider)));
        }

        return _http.PostAsync<FuelCardAuthorizeRequest, FuelCardAuthorizeResult>(
            DomainKey, "/api/integrations/fuel/cards/authorize", request, request.CompanyId, idempotent: false, ct: ct);
    }

    public Task<Result<FuelCardBalanceDto>> GetCardBalanceAsync(
        int companyId, string cardNumber, string? provider = null, CancellationToken ct = default)
    {
        if (companyId <= 0)
            return Task.FromResult(Result<FuelCardBalanceDto>.Failure("CompanyId debe ser mayor a cero.", "VALIDATION_ERROR"));
        if (string.IsNullOrWhiteSpace(cardNumber))
            return Task.FromResult(Result<FuelCardBalanceDto>.Failure("El número de tarjeta es obligatorio.", "VALIDATION_ERROR"));

        var mode = _http.ResolveEffectiveMode(DomainKey, out _);
        if (mode == IntegrationServiceMode.Disabled)
            return Task.FromResult(Result<FuelCardBalanceDto>.Failure("Integración de tarjetas de combustible deshabilitada.", "INTEGRATION_DISABLED"));

        if (mode == IntegrationServiceMode.InProcessSimulator)
        {
            string resolvedProvider = _http.ResolveProvider(DomainKey, provider);
            return Task.FromResult(Result<FuelCardBalanceDto>.Success(
                InProcessIntegrationSimulatorsPart1.SimulateFuelBalance(cardNumber, resolvedProvider)));
        }

        string path = $"/api/integrations/fuel/cards/{Uri.EscapeDataString(cardNumber.Trim())}/balance";
        if (!string.IsNullOrWhiteSpace(provider))
            path += $"?provider={Uri.EscapeDataString(provider.Trim())}";

        return _http.GetAsync<FuelCardBalanceDto>(DomainKey, path, companyId, ct: ct);
    }
}
