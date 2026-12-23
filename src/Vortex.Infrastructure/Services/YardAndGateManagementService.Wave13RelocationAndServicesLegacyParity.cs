using System.Threading;
using System.Threading.Tasks;
using Vortex.Application.Dtos;
using Vortex.Common.Results;

namespace Vortex.Infrastructure.Services;

public partial class YardAndGateManagementService
{
    public Task<Result<string>> RelocateVinInYardWave13Async(
        int companyId, RelocateYardVinWave13Request request, string user = "system", CancellationToken ct = default)
        => YardManagementService.RelocateVinInYardCoreWave13Async(_context, companyId, request, user, ct);

    public Task<Result<string>> ManageYardServiceExecutionWave13Async(
        int companyId, ManageYardServiceWave13Request request, string user = "system", CancellationToken ct = default)
        => YardManagementService.ManageYardServiceExecutionCoreWave13Async(_context, companyId, request, user, ct);
}
