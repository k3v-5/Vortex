using System.Threading;
using System.Threading.Tasks;
using Vortex.Application.Dtos;
using Vortex.Common.Results;

namespace Vortex.Application.Features.Workshop;

public partial interface IWorkshopService
{
    Task<Result<string>> ManageMaintenanceIncidentWave13Async(
        int companyId, ManageWorkshopIncidentWave13Request request, string user = "system", CancellationToken ct = default);

    Task<Result<string>> AuthorizeOrUpdateAppointmentTripWave13Async(
        int companyId, AuthorizeWorkshopTripWave13Request request, string user = "system", CancellationToken ct = default);
}
