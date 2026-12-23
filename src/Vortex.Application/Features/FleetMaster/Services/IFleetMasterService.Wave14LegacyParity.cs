using System.Threading;
using System.Threading.Tasks;
using Vortex.Application.Dtos;
using Vortex.Common.Results;

namespace Vortex.Application.Features.FleetMaster.Services;

public partial interface IFleetMasterService
{
    Task<Result<string>> UpdateUnitAttachmentValidityWave14Async(
        int companyId, UpdateUnitAttachmentValidityWave14Request request, string user = "system", CancellationToken ct = default);
}
