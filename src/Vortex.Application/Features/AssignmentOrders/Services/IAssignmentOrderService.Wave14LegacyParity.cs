using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using Vortex.Application.Dtos;
using Vortex.Common.Results;

namespace Vortex.Application.Features.AssignmentOrders.Services;

public partial interface IAssignmentOrderService
{
    Task<Result<IReadOnlyList<TripLookupItemWave14Dto>>> LookupTripsWave14Async(
        int companyId, string? statusFilter = null, string? folioFilter = null, CancellationToken ct = default);
}
