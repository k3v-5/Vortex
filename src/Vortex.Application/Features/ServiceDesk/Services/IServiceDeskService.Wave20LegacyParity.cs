using Vortex.Application.Dtos;
using Vortex.Common.Results;

namespace Vortex.Application.Features.ServiceDesk.Services;

public partial interface IServiceDeskService
{
    Task<Result<string>> ProcessWorkboardPdfOrTicketActionWave20Async(
        WorkboardInspectPdfTicketWave20Request request,
        CancellationToken cancellationToken = default);
}
