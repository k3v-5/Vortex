using System.Threading;
using System.Threading.Tasks;
using Vortex.Application.Dtos;
using Vortex.Common.Results;

namespace Vortex.Application.Features.YardManagement;

public partial interface IYardManagementService
{
    Task<Result<int>> SaveYardOriginsOrTraceabilityHistoryWave25Async(
        YardOriginsDestHistoryWave25Request request,
        CancellationToken cancellationToken = default);
}
