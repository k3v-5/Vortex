using System.Threading;
using System.Threading.Tasks;
using Vortex.Application.Dtos;
using Vortex.Common.Results;

namespace Vortex.Infrastructure.Services;

public partial class YardAndGateManagementService
{
    public Task<Result<int>> RegisterYardGateEntryWave16Async(
        int companyId, YardGateEntryWave16Request request, string user = "system", CancellationToken ct = default)
        => YardManagementService.RegisterYardGateEntryCoreWave16Async(_context, companyId, request, user, ct);
}
