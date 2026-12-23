using System.Threading;
using System.Threading.Tasks;
using Vortex.Application.Dtos;
using Vortex.Common.Results;

namespace Vortex.Infrastructure.Services;

public partial class YardAndGateManagementService
{
    public Task<Result<string>> RegisterYardVinOrDamageWave14Async(
        int companyId, RegisterYardVinDamageWave14Request request, string user = "system", CancellationToken ct = default)
        => YardManagementService.RegisterYardVinOrDamageCoreWave14Async(_context, companyId, request, user, ct);
}
