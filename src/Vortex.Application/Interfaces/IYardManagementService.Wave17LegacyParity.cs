using System.Threading;
using System.Threading.Tasks;
using Vortex.Application.Dtos;
using Vortex.Common.Results;

namespace Vortex.Application.Interfaces;

public partial interface IYardManagementService
{
    Task<Result<string>> SettleYardMovementWave17Async(
        int companyId, YardMovementSettleWave17Request request, string user = "system", CancellationToken ct = default);
}
