using Vortex.Application.Common.Integrations;
using Vortex.Common.Results;

namespace Vortex.Infrastructure.Services;

public partial class FuelCardAndDieselVoucherService
{
    public Task<Result<FuelTransactionsSyncResult>> SyncExternalFuelTransactionsAsync(
        FuelTransactionsSyncRequest request,
        CancellationToken cancellationToken = default)
    {
        if (_fuelClient is null)
            return Task.FromResult(Result<FuelTransactionsSyncResult>.Failure(
                "El cliente de integración de combustible no está registrado.",
                "INTEGRATION_NOT_CONFIGURED"));

        return _fuelClient.SyncTransactionsAsync(request, cancellationToken);
    }

    public Task<Result<FuelCardAuthorizeResult>> AuthorizeExternalFuelCardAsync(
        FuelCardAuthorizeRequest request,
        CancellationToken cancellationToken = default)
    {
        if (_fuelClient is null)
            return Task.FromResult(Result<FuelCardAuthorizeResult>.Failure(
                "El cliente de integración de combustible no está registrado.",
                "INTEGRATION_NOT_CONFIGURED"));

        return _fuelClient.AuthorizeCardAsync(request, cancellationToken);
    }

    public Task<Result<FuelCardBalanceDto>> GetExternalFuelCardBalanceAsync(
        int companyId,
        string cardNumber,
        string? provider = null,
        CancellationToken cancellationToken = default)
    {
        if (_fuelClient is null)
            return Task.FromResult(Result<FuelCardBalanceDto>.Failure(
                "El cliente de integración de combustible no está registrado.",
                "INTEGRATION_NOT_CONFIGURED"));

        return _fuelClient.GetCardBalanceAsync(companyId > 0 ? companyId : CurrentCompanyId, cardNumber, provider, cancellationToken);
    }
}
