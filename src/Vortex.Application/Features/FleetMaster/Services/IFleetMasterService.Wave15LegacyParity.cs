using System.Threading;
using System.Threading.Tasks;
using Vortex.Application.Dtos;
using Vortex.Common.Results;

namespace Vortex.Application.Features.FleetMaster.Services;

public partial interface IFleetMasterService
{
    Task<Result<YardPortalSummaryWave15Dto>> GetYardPortalSummaryWave15Async(
        int companyId, CancellationToken ct = default);
}
