using System.Threading;
using System.Threading.Tasks;
using Vortex.Application.Dtos;
using Vortex.Common.Results;

namespace Vortex.Application.Interfaces;

public partial interface IYardManagementService
{
    Task<Result<string>> RelocateVinInYardWave13Async(
        int companyId, RelocateYardVinWave13Request request, string user = "system", CancellationToken ct = default);

    Task<Result<string>> ManageYardServiceExecutionWave13Async(
        int companyId, ManageYardServiceWave13Request request, string user = "system", CancellationToken ct = default);
}
