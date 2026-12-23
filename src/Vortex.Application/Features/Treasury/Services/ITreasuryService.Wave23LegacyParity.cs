using Vortex.Application.Dtos;
using Vortex.Common.Results;

namespace Vortex.Application.Features.Treasury.Services;

public partial interface ITreasuryService
{
    Task<Result<string>> ManageComplementReconcileOrAccountingWave23Async(
        TreasuryComplementReconcileAccountingWave23Request request,
        CancellationToken cancellationToken = default);
}
