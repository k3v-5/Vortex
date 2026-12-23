using Vortex.Application.Dtos;
using Vortex.Common.Results;

namespace Vortex.Application.Features.AssignmentOrders.Services;

public partial interface IAssignmentOrderService
{
    Task<Result<int>> CreateQuickAssignmentOrderWave24Async(
        AssignmentOrderCreateUpdateWave24Request request,
        CancellationToken cancellationToken = default);
}
