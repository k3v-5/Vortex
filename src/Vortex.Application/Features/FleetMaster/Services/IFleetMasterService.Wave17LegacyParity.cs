using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using Vortex.Application.Dtos;
using Vortex.Common.Results;

namespace Vortex.Application.Features.FleetMaster.Services;

public partial interface IFleetMasterService
{
    Task<Result<IReadOnlyList<GpsCarCarrierItemWave17Dto>>> GetGpsAndCarCarrierInventoryWave17Async(
        int companyId, string? statusFilter = null, CancellationToken ct = default);
}
