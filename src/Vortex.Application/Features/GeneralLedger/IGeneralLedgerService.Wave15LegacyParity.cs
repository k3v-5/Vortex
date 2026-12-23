using System.Threading;
using System.Threading.Tasks;
using Vortex.Application.Dtos;
using Vortex.Common.Results;

namespace Vortex.Application.Features.GeneralLedger;

public partial interface IGeneralLedgerService
{
    Task<Result<int>> ManageChartAccountWave15Async(
        int companyId, ChartAccountManageWave15Request request, string user = "system", CancellationToken ct = default);
}
