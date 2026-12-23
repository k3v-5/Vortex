using Vortex.Application.Dtos;
using Vortex.Common.Results;

namespace Vortex.Application.Features.ServiceDesk.Services;

public partial interface IServiceDeskService
{
    Task<Result<IReadOnlyList<ErrorTicketReportItemWave19Dto>>> GetProjectErrorTicketsReportWave19Async(
        int companyId,
        string? titleFilter = null,
        CancellationToken cancellationToken = default);
}
