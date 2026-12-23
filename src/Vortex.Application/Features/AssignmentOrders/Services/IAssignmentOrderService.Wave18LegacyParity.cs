using Vortex.Common.Results;
using Vortex.Application.Dtos;

namespace Vortex.Application.Features.AssignmentOrders.Services;

public partial interface IAssignmentOrderService
{
    Task<Result<string>> ReopenTripOrEditDatesWave18Async(
        ReopenTripOrEditDatesWave18Request request,
        CancellationToken cancellationToken = default);
}
