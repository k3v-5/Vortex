using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using Vortex.Application.Dtos;
using Vortex.Common.Results;

namespace Vortex.Application.Interfaces;

public partial interface IPettyCashService
{
    Task<Result<IReadOnlyList<PettyCashFundBalanceWave16Dto>>> GetPettyCashFundBalancesWave16Async(
        int companyId, CancellationToken ct = default);
}
