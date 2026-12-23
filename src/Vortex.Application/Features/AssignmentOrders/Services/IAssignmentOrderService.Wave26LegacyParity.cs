using System.Threading;
using System.Threading.Tasks;
using Vortex.Application.Dtos;
using Vortex.Common.Results;

namespace Vortex.Application.Features.AssignmentOrders.Services;

public partial interface IAssignmentOrderService
{
    Task<Result<int>> SaveVinsRoutesFuelOrDeliveryLinksWave26Async(
        AssignmentVinsRoutesFuelDeliveryWave26Request request,
        CancellationToken cancellationToken = default);
}
