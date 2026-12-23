using Vortex.Application.Dtos;
using Vortex.Common.Results;

namespace Vortex.Application.Features.AssignmentOrders.Services;

public partial interface IAssignmentOrderService
{
    Task<Result<int>> ManageTripConceptDollyOrUnitStatusWave23Async(
        FleetTripConceptsDollyStatusWave23Request request,
        CancellationToken cancellationToken = default);
}
