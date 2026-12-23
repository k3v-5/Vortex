using System.Threading;
using System.Threading.Tasks;
using Vortex.Application.Dtos;
using Vortex.Common.Results;

namespace Vortex.Application.Features.AssignmentOrders.Services;

public partial interface IAssignmentOrderService
{
    Task<Result<string>> UpdateLogisticsTrackingAndStatusWave10Async(int companyId, UpdateLogisticsTrackingWave10Request request, string user = "system", CancellationToken ct = default);
}
