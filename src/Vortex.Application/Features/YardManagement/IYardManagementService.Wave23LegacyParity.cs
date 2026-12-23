using Vortex.Application.Dtos;
using Vortex.Common.Results;

namespace Vortex.Application.Features.YardManagement;

public partial interface IYardManagementService
{
    Task<Result<int>> SaveYardConfigOrGateAccessWave23Async(
        YardConfigGateEntryExitWave23Request request,
        CancellationToken cancellationToken = default);
}
