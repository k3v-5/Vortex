using Vortex.Application.Dtos;
using Vortex.Common.Results;

namespace Vortex.Application.Features.AssignmentOrders.Services;

public partial interface IAssignmentOrderService
{
    Task<Result<string>> UpdateBitacoraLoadingOrUnloadingWave19Async(
        BitacoraTrackingStatusWave19Request request,
        CancellationToken cancellationToken = default);
}
