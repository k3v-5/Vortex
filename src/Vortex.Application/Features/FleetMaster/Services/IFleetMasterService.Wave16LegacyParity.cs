using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using Vortex.Application.Dtos;
using Vortex.Common.Results;

namespace Vortex.Application.Features.FleetMaster.Services;

public partial interface IFleetMasterService
{
    Task<Result<IReadOnlyList<UnitTelemetryAvailabilityWave16Dto>>> GetUnitAvailabilityAndTelemetryWave16Async(
        int companyId, string? statusFilter = null, string? economicFilter = null, CancellationToken ct = default);
}
