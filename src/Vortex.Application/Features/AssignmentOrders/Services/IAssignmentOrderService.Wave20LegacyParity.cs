using Vortex.Application.Dtos;
using Vortex.Common.Results;

namespace Vortex.Application.Features.AssignmentOrders.Services;

public partial interface IAssignmentOrderService
{
    Task<Result<string>> ManageLogisticsTrackingOrCutoverWave20Async(
        TrackingLogisticsCutoverTariffWave20Request request,
        CancellationToken cancellationToken = default);
}
