using System.Threading;
using System.Threading.Tasks;
using Vortex.Application.Dtos;
using Vortex.Common.Results;

namespace Vortex.Application.Interfaces;

public partial interface IPettyCashService
{
    Task<Result<int>> SavePettyCashReplenishmentOrExtraordinaryWave25Async(
        PettyCashReplenishmentsExtraordinaryWave25Request request,
        CancellationToken cancellationToken = default);
}
