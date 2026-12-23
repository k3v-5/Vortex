using System.Threading;
using System.Threading.Tasks;
using Vortex.Application.Dtos;
using Vortex.Common.Results;

namespace Vortex.Application.Features.Workshop;

public partial interface IWorkshopService
{
    Task<Result<int>> SaveWorkshopAppointmentsOrServiceOrderWave25Async(
        WorkshopAppointmentsExternalOrderWave25Request request,
        CancellationToken cancellationToken = default);
}
