using System.Threading;
using System.Threading.Tasks;
using Vortex.Application.Dtos;
using Vortex.Common.Results;

namespace Vortex.Application.Features.AssignmentOrders.Services;

public partial interface IAssignmentOrderService
{
    Task<Result<string>> TruncateTripRouteWithReasonWave12Async(int companyId, TruncateTripRouteWave12Request request, string user = "system", CancellationToken ct = default);
    Task<Result<string>> AssignOperatorUnitAndTrailerToOrderWave12Async(int companyId, AssignOperatorToOrderWave12Request request, string user = "system", CancellationToken ct = default);
}
