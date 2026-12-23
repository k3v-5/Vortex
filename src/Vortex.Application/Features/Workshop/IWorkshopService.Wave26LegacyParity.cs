using System.Threading;
using System.Threading.Tasks;
using Vortex.Application.Dtos;
using Vortex.Common.Results;

namespace Vortex.Application.Features.Workshop;

public partial interface IWorkshopService
{
    Task<Result<int>> SavePreTripInspectionOrPartsInvoiceWave26Async(
        WorkshopPreTripInspectionPartsWave26Request request,
        CancellationToken cancellationToken = default);
}
