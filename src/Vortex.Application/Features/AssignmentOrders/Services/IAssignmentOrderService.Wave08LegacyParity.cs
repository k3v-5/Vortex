using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using Vortex.Application.Dtos;
using Vortex.Common.Results;

namespace Vortex.Application.Features.AssignmentOrders.Services;

public partial interface IAssignmentOrderService
{
    Task<Result<FinalizeTripRouteWave08Response>> FinalizeTripRouteWave08Async(int companyId, FinalizeTripRouteWave08Request request, string user = "system", CancellationToken ct = default);
    Task<Result<string>> ToggleBillingOnlyWave08Async(int companyId, ToggleTripBillingOnlyWave08Request request, string user = "system", CancellationToken ct = default);
    Task<Result<string>> UpdateTripCorridorOrReferenceWave08Async(int companyId, UpdateTripCorridorOrRefWave08Request request, string user = "system", CancellationToken ct = default);
    Task<Result<IReadOnlyList<TripTrackingObservationWave08Dto>>> GetTripTrackingObservationsWave08Async(int companyId, int tripLogId, bool yardOnly = false, CancellationToken ct = default);
    Task<Result<TripTrackingObservationWave08Dto>> ManageTripTrackingObservationWave08Async(int companyId, AddTripTrackingObservationWave08Request request, string user = "system", CancellationToken ct = default);
    Task<Result<IReadOnlyList<ReconciledTollWave08Dto>>> GetReconciledTollsCatalogWave08Async(int companyId, string? query = null, CancellationToken ct = default);
}
