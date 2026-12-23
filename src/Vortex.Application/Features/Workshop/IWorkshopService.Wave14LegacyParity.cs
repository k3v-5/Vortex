using System.Threading;
using System.Threading.Tasks;
using Vortex.Application.Dtos;
using Vortex.Common.Results;

namespace Vortex.Application.Features.Workshop;

public partial interface IWorkshopService
{
    Task<Result<string>> AssignOrRemoveTaskWorkerWave14Async(
        int companyId, AssignWorkshopTaskWorkerWave14Request request, string user = "system", CancellationToken ct = default);

    Task<Result<string>> AssignOrClearRequisitionReceiverWave14Async(
        int companyId, AssignRequisitionReceiverWave14Request request, string user = "system", CancellationToken ct = default);
}
