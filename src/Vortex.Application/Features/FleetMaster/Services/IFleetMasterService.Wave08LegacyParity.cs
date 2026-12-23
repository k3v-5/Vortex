using System.Threading;
using System.Threading.Tasks;
using Vortex.Application.Dtos;
using Vortex.Common.Results;

namespace Vortex.Application.Features.FleetMaster.Services;

public partial interface IFleetMasterService
{
    Task<Result<QuickCreateTrailerUnitWave08Response>> QuickCreateTrailerUnitWave08Async(int companyId, QuickCreateTrailerUnitWave08Request request, string user = "system", CancellationToken ct = default);
}
