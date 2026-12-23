using Vortex.Application.Dtos;
using Vortex.Common.Results;

namespace Vortex.Application.Features.AssignmentOrders.Services;

public partial interface IAssignmentOrderService
{
    Task<Result<string>> SaveEmptyTripOrTollCategoryWave22Async(
        EmptyTripTollYieldCategoryWave22Request request,
        CancellationToken cancellationToken = default);
}
