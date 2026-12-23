using Vortex.Application.Dtos;
using Vortex.Common.Results;

namespace Vortex.Application.Features.Workshop;

public partial interface IWorkshopService
{
    Task<Result<int>> RegisterEcmDieselOrWarehouseEntryWave23Async(
        WorkshopEcmDieselWarehouseEntryWave23Request request,
        CancellationToken cancellationToken = default);
}
