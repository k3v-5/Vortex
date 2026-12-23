using System.Threading;
using System.Threading.Tasks;
using Vortex.Application.Dtos;
using Vortex.Common.Results;

namespace Vortex.Application.Features.FleetMaster.Services;

public partial interface IFleetMasterService
{
    Task<Result<string>> DismountUnitTireWave09Async(int companyId, DismountUnitTireWave09Request request, string user = "system", CancellationToken ct = default);
}
