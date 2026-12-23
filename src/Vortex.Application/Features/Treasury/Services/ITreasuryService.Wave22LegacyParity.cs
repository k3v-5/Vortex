using Vortex.Application.Dtos;
using Vortex.Common.Results;

namespace Vortex.Application.Features.Treasury.Services;

public partial interface ITreasuryService
{
    Task<Result<string>> RegisterCgiCardOrTeamAdvanceWave22Async(
        CgiAndTeamAdvanceCollectionWave22Request request,
        CancellationToken cancellationToken = default);
}
