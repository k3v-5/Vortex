using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using Vortex.Application.Dtos;
using Vortex.Common.Results;

namespace Vortex.Application.Features.Governance.Services;

public partial interface ICorporateGovernanceService
{
    // Wave 3 (L1177-L1180 Rutas, RutasClientes, PuntosIntermedios, TiemposTransito)
    Task<Result<IReadOnlyList<MasterRouteBrowseItemWave03Dto>>> QueryMasterRoutesBrowseWave03Async(int companyId, string? routeSearch = null, bool? activeOnly = null, CancellationToken ct = default);
    Task<Result<IReadOnlyList<ClientRouteBrowseItemWave03Dto>>> QueryClientRoutesBrowseWave03Async(int companyId, string? customerSearch = null, bool? activeOnly = null, CancellationToken ct = default);
    Task<Result<IReadOnlyList<RouteCheckpointBrowseItemWave03Dto>>> QueryRouteCheckpointsBrowseWave03Async(int companyId, int? routeId = null, string? checkpointSearch = null, CancellationToken ct = default);
    Task<Result<IReadOnlyList<RouteTransitTimeBrowseItemWave03Dto>>> QueryRouteTransitTimesBrowseWave03Async(int companyId, int? routeId = null, string? vehicleConfig = null, CancellationToken ct = default);
}
