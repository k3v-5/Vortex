using System.Threading;
using System.Threading.Tasks;
using Vortex.Application.Dtos;
using Vortex.Common.Results;

namespace Vortex.Application.Features.Treasury.Services;

public partial interface ITreasuryService
{
    Task<Result<int>> CreateIncomeOrExpenseMovementWave17Async(
        int companyId, TreasuryIncomeExpenseWave17Request request, string user = "system", CancellationToken ct = default);
}
