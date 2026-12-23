using System.Threading;
using System.Threading.Tasks;
using Vortex.Application.Dtos;
using Vortex.Common.Results;

namespace Vortex.Infrastructure.Services;

public partial class YardAndGateManagementService
{
    public Task<Result<string>> SettleYardMovementWave17Async(
        int companyId, YardMovementSettleWave17Request request, string user = "system", CancellationToken ct = default)
        => YardManagementService.SettleYardMovementCoreWave17Async(_context, companyId, request, user, ct);
}
