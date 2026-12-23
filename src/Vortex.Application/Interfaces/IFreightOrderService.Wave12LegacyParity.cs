using System.Threading;
using System.Threading.Tasks;
using Vortex.Application.Dtos;
using Vortex.Common.Results;

namespace Vortex.Application.Interfaces;

public partial interface IFreightOrderService
{
    Task<Result<string>> RecordCpDeliveryDateWave12Async(int companyId, RecordCpDeliveryDateWave12Request request, string user = "system", CancellationToken ct = default);
    Task<Result<int>> UpsertOrderCargoOrPickupWave12Async(int companyId, UpsertOrderCargoOrPickupWave12Request request, string user = "system", CancellationToken ct = default);
}
