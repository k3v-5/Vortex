using System.Threading;
using System.Threading.Tasks;
using Vortex.Application.Dtos;
using Vortex.Common.Results;

namespace Vortex.Application.Features.Workshop;

public partial interface IWorkshopService
{
    Task<Result<string>> ConfirmSparePartQuantityWave09Async(int companyId, ConfirmSparePartQuantityWave09Request request, string user = "system", CancellationToken ct = default);
}
