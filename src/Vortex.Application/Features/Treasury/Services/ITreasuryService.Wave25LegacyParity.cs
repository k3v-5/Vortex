using System.Threading;
using System.Threading.Tasks;
using Vortex.Application.Dtos;
using Vortex.Common.Results;

namespace Vortex.Application.Features.Treasury.Services;

public partial interface ITreasuryService
{
    Task<Result<int>> SaveTreasuryLayoutsLedgersOrDepositsWave25Async(
        TreasuryLayoutsLedgersDepositsWave25Request request,
        CancellationToken cancellationToken = default);
}
