using System.Threading;
using System.Threading.Tasks;
using Vortex.Application.Dtos;
using Vortex.Common.Results;

namespace Vortex.Application.Features.FuelDiesel.Services;

public partial interface IFuelDieselService
{
    Task<Result<FuelLoadResultWave15Dto>> RegisterFuelStationLayoutOrLoadWave15Async(
        int companyId, FuelStationLayoutOrLoadWave15Request request, string user = "system", CancellationToken ct = default);
}
