using Vortex.Application.Dtos;
using Vortex.Common.Results;

namespace Vortex.Application.Features.YardManagement;

public partial interface IYardManagementService
{
    Task<Result<int>> ManageYardServiceOrDockCatalogWave22Async(
        YardServiceAndDockCatalogWave22Request request,
        CancellationToken cancellationToken = default);
}
