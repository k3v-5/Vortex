using Vortex.Application.Common.Integrations;
using Vortex.Common.Results;

namespace Vortex.Infrastructure.Services;

public partial class TollBoothAndIaveService
{
    public Task<Result<TollCrossingsSyncResult>> SyncExternalCrossingsAsync(
        TollCrossingsSyncRequest request,
        CancellationToken cancellationToken = default)
    {
        if (_tollClient is null)
            return Task.FromResult(Result<TollCrossingsSyncResult>.Failure(
                "El cliente de integración de casetas/IAVE no está registrado.",
                "INTEGRATION_NOT_CONFIGURED"));

        return _tollClient.SyncCrossingsAsync(request, cancellationToken);
    }

    public Task<Result<TollDisputeResult>> SubmitExternalDisputeAsync(
        TollDisputeRequest request,
        CancellationToken cancellationToken = default)
    {
        if (_tollClient is null)
            return Task.FromResult(Result<TollDisputeResult>.Failure(
                "El cliente de integración de casetas/IAVE no está registrado.",
                "INTEGRATION_NOT_CONFIGURED"));

        return _tollClient.SubmitDisputeAsync(request, cancellationToken);
    }

    public Task<Result<TollTagBalanceDto>> GetExternalTagBalanceAsync(
        int companyId,
        string tagNumber,
        string? provider = null,
        CancellationToken cancellationToken = default)
    {
        if (_tollClient is null)
            return Task.FromResult(Result<TollTagBalanceDto>.Failure(
                "El cliente de integración de casetas/IAVE no está registrado.",
                "INTEGRATION_NOT_CONFIGURED"));

        return _tollClient.GetTagBalanceAsync(EffectiveCompanyId(companyId), tagNumber, provider, cancellationToken);
    }
}
