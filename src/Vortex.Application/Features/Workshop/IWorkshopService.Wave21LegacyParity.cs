using Vortex.Application.Dtos;
using Vortex.Common.Results;

namespace Vortex.Application.Features.Workshop;

public partial interface IWorkshopService
{
    Task<Result<int>> ManageAccessoriesFixedAssetOrStoreWave21Async(
        WorkshopAccessoriesFixedAssetStoreWave21Request request,
        CancellationToken cancellationToken = default);
}
