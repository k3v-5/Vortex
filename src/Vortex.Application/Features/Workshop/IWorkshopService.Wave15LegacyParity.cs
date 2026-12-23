using System.Threading;
using System.Threading.Tasks;
using Vortex.Application.Dtos;
using Vortex.Common.Results;

namespace Vortex.Application.Features.Workshop;

public partial interface IWorkshopService
{
    Task<Result<WorkshopAppointmentsDashboardWave15Dto>> GetWorkshopAppointmentsDashboardWave15Async(
        int companyId, CancellationToken ct = default);
}
