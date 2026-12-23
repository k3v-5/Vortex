using System.Threading;
using System.Threading.Tasks;
using Vortex.Application.Dtos;
using Vortex.Common.Results;

namespace Vortex.Application.Features.Treasury.Services;

public partial interface ITreasuryService
{
    Task<Result<int>> ReconcileDepositOrForecastWave16Async(
        int companyId, ReconcileBankDepositWave16Request request, string user = "system", CancellationToken ct = default);
}
