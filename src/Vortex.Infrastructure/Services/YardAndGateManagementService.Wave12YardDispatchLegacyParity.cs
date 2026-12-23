using System.Threading;
using System.Threading.Tasks;
using Vortex.Application.Dtos;
using Vortex.Common.Results;

namespace Vortex.Infrastructure.Services;

public partial class YardAndGateManagementService
{
    public Task<Result<string>> DispatchOrCancelYardAssignmentWave12Async(
        int companyId, YardDispatchOrCancelWave12Request request, string user = "system", CancellationToken ct = default)
        => YardManagementService.DispatchOrCancelYardCoreWave12Async(_context, companyId, request, user, ct);
}
