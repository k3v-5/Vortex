using Vortex.Application.Dtos;
using Vortex.Common.Results;

namespace Vortex.Application.Interfaces;

public partial interface IPettyCashService
{
    Task<Result<string>> RequestPettyCashReplenishmentWave20Async(
        PettyCashReplenishmentWave20Request request,
        CancellationToken cancellationToken = default);
}
