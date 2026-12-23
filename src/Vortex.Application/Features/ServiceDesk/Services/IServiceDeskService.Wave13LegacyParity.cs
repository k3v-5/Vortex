using System.Threading;
using System.Threading.Tasks;
using Vortex.Application.Dtos;
using Vortex.Common.Results;

namespace Vortex.Application.Features.ServiceDesk.Services;

public partial interface IServiceDeskService
{
    Task<Result<TicketMonitorResultWave13Dto>> MonitorOrCommentTicketWave13Async(
        int companyId, TicketMonitorOrCloseWave13Request request, string user = "system", CancellationToken ct = default);
}
