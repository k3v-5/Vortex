using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using Vortex.Application.Dtos;
using Vortex.Common.Results;

namespace Vortex.Application.Interfaces;

public partial interface IFreightOrderService
{
    Task<Result<IReadOnlyList<OrderChargeItemWave11Dto>>> GetOrderChargesWave11Async(int companyId, int freightOrderId, CancellationToken ct = default);
    Task<Result<OrderChargeItemWave11Dto>> ManageOrderChargeWave11Async(int companyId, ManageOrderChargeWave11Request request, string user = "system", CancellationToken ct = default);
}
