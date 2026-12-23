using System.Threading;
using System.Threading.Tasks;
using Vortex.Application.Dtos;
using Vortex.Common.Results;

namespace Vortex.Application.Features.FuelDiesel.Services;

public partial interface IFuelDieselService
{
    Task<Result<int>> ReconcileFuelChargeToVoucherWave16Async(
        int companyId, ReconcileDieselVoucherWave16Request request, string user = "system", CancellationToken ct = default);
}
