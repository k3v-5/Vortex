using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using Vortex.Application.Dtos;
using Vortex.Common.Results;

namespace Vortex.Application.Features.AssignmentOrders.Services;

public partial interface IAssignmentOrderService
{
    Task<Result<string>> AssignTrailerOrTeamWave13Async(
        int companyId, AssignTrailerOrTeamWave13Request request, string user = "system", CancellationToken ct = default);

    Task<Result<IReadOnlyList<DepartureRevItemWave13Dto>>> GetDeparturesAndRevWave13Async(
        int companyId, string? statusFilter = null, string? folioFilter = null, CancellationToken ct = default);

    Task<Result<string>> ManageTripTrackingBitacoraWave13Async(
        int companyId, TripTrackingBitacoraWave13Request request, string user = "system", CancellationToken ct = default);
}
