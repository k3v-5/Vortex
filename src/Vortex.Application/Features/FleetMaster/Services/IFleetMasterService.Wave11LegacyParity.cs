using System.Threading;
using System.Threading.Tasks;
using Vortex.Application.Dtos;
using Vortex.Common.Results;

namespace Vortex.Application.Features.FleetMaster.Services;

public partial interface IFleetMasterService
{
    Task<Result<int>> SelectUsedTireForRetreadWave11Async(int companyId, SelectUsedTireForRetreadWave11Request request, string user = "system", CancellationToken ct = default);
    Task<Result<string>> UpdateUnitModemGpsWave11Async(int companyId, UpdateUnitModemGpsWave11Request request, string user = "system", CancellationToken ct = default);
}
