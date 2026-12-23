using Vortex.Application.Dtos;
using Vortex.Common.Results;

namespace Vortex.Application.Features.Workshop;

public partial interface IWorkshopService
{
    Task<Result<int>> DispatchWorkshopOperatorPartOrObservationWave20Async(
        WorkshopOperatorPartsWave20Request request,
        CancellationToken cancellationToken = default);
}
