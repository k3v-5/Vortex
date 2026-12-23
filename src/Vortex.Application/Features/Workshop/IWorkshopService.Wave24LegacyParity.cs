using Vortex.Application.Dtos;
using Vortex.Common.Results;

namespace Vortex.Application.Features.Workshop;

public partial interface IWorkshopService
{
    Task<Result<int>> ManageWorkshopOrderFamilyOrExternalCxpWave24Async(
        WorkshopOrderFamilyExternalCxpWave24Request request,
        CancellationToken cancellationToken = default);
}
