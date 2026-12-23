using Vortex.Application.Dtos;
using Vortex.Common.Results;

namespace Vortex.Application.Features.Workshop;

public partial interface IWorkshopService
{
    Task<Result<WarehousePreventiveDieselReportWave19Dto>> GetWarehousePreventiveAndDieselReportWave19Async(
        int companyId,
        CancellationToken cancellationToken = default);
}
