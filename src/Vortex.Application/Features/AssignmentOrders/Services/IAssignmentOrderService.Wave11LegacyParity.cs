using System.Threading;
using System.Threading.Tasks;
using Vortex.Application.Dtos;
using Vortex.Common.Results;

namespace Vortex.Application.Features.AssignmentOrders.Services;

public partial interface IAssignmentOrderService
{
    Task<Result<string>> UpdateAssignmentTripStatusWave11Async(int companyId, UpdateTripAssignmentStatusWave11Request request, string user = "system", CancellationToken ct = default);
}
