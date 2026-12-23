using Vortex.Common.Results;
using Vortex.Application.Dtos;

namespace Vortex.Application.Features.ServiceDesk.Services;

public partial interface IServiceDeskService
{
    Task<Result<string>> QuickCreateTicketAndAlertWave18Async(
        QuickCreateTicketWave18Request request,
        CancellationToken cancellationToken = default);
}
