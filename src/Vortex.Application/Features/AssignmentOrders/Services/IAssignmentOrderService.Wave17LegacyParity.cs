using System.Threading;
using System.Threading.Tasks;
using Vortex.Application.Dtos;
using Vortex.Common.Results;

namespace Vortex.Application.Features.AssignmentOrders.Services;

public partial interface IAssignmentOrderService
{
    Task<Result<string>> SetTripLiquidationReadinessWave17Async(
        int companyId, TripLiquidationFlagWave17Request request, string user = "system", CancellationToken ct = default);
}
