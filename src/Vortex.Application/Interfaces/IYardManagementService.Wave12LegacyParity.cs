using System.Threading;
using System.Threading.Tasks;
using Vortex.Application.Dtos;
using Vortex.Common.Results;

namespace Vortex.Application.Interfaces;

public partial interface IYardManagementService
{
    Task<Result<string>> DispatchOrCancelYardAssignmentWave12Async(int companyId, YardDispatchOrCancelWave12Request request, string user = "system", CancellationToken ct = default);
}
