using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using Vortex.Application.Dtos;
using Vortex.Common.Results;

namespace Vortex.Application.Features.Workshop;

public partial interface IWorkshopService
{
    Task<Result<IReadOnlyList<PreventiveSupplyItemWave16Dto>>> GetPreventiveSuppliesAndPartsWave16Async(
        int companyId, int? workOrderId = null, CancellationToken ct = default);
}
