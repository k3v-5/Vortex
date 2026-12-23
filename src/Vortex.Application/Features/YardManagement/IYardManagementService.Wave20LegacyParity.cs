using Vortex.Application.Dtos;
using Vortex.Common.Results;

namespace Vortex.Application.Features.YardManagement;

public partial interface IYardManagementService
{
    Task<Result<string>> UpdateYardVinServiceScheduleWave20Async(
        YardVinServiceScheduleWave20Request request,
        CancellationToken cancellationToken = default);
}
