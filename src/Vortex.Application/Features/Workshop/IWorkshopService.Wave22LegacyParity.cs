using Vortex.Application.Dtos;
using Vortex.Common.Results;

namespace Vortex.Application.Features.Workshop;

public partial interface IWorkshopService
{
    Task<Result<int>> RegisterSelfConsumptionOrPreventiveClassWave22Async(
        FuelSelfConsumptionPreventiveTaskWave22Request request,
        CancellationToken cancellationToken = default);
}
