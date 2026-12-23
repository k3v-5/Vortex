using Vortex.Application.Dtos;
using Vortex.Common.Results;

namespace Vortex.Application.Interfaces;

public partial interface IPettyCashService
{
    Task<Result<string>> ReviewPettyCashOrTravelVouchersWave19Async(
        ReviewPettyCashOrTravelVouchersWave19Request request,
        CancellationToken cancellationToken = default);
}
