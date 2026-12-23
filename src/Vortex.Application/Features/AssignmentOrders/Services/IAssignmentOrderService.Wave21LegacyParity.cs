using Vortex.Application.Dtos;
using Vortex.Common.Results;

namespace Vortex.Application.Features.AssignmentOrders.Services;

public partial interface IAssignmentOrderService
{
    Task<Result<string>> ManageOdometerUnitStatusOrTeamWave21Async(
        FleetOdometerUnitStatusTeamWave21Request request,
        CancellationToken cancellationToken = default);
}
