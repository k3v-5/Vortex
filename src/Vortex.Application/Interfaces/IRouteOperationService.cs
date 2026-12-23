using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using Vortex.Application.Dtos;
using Vortex.Common.Results;

namespace Vortex.Application.Interfaces;

public interface IRouteOperationService
{
    Task<Result<OperationalRouteDto>> GetByIdAsync(int id, CancellationToken cancellationToken = default);
    Task<PagedResult<OperationalRouteDto>> GetAllPagedAsync(int pageNumber, int pageSize, string? searchTerm = null, bool? isSecurityCorridor = null, CancellationToken cancellationToken = default);
    Task<Result<OperationalRouteDto>> CreateAsync(CreateOperationalRouteRequest request, CancellationToken cancellationToken = default);
    Task<Result<OperationalRouteDto>> UpdateAsync(int id, UpdateOperationalRouteRequest request, CancellationToken cancellationToken = default);
    Task<Result<bool>> DeleteAsync(int id, CancellationToken cancellationToken = default);
    Task<Result<OperationalRouteDto>> CertifyRouteAsync(int id, string certifiedBy, CancellationToken cancellationToken = default);

    Task<Result<IReadOnlyList<RouteSubSegmentDto>>> GetSubSegmentsAsync(int routeId, CancellationToken cancellationToken = default);
    Task<Result<RouteSubSegmentDto>> CreateSubSegmentAsync(CreateRouteSubSegmentRequest request, CancellationToken cancellationToken = default);
    Task<Result<bool>> DeleteSubSegmentAsync(int id, CancellationToken cancellationToken = default);

    Task<Result<IReadOnlyList<RouteCheckpointDto>>> GetCheckpointsAsync(int routeId, CancellationToken cancellationToken = default);
    Task<Result<RouteCheckpointDto>> CreateCheckpointAsync(CreateRouteCheckpointRequest request, CancellationToken cancellationToken = default);
    Task<Result<bool>> DeleteCheckpointAsync(int id, CancellationToken cancellationToken = default);

    Task<Result<IReadOnlyList<RouteGeofenceDto>>> GetGeofencesAsync(int routeId, CancellationToken cancellationToken = default);
    Task<Result<RouteGeofenceDto>> CreateGeofenceAsync(CreateRouteGeofenceRequest request, CancellationToken cancellationToken = default);
    Task<Result<bool>> DeleteGeofenceAsync(int id, CancellationToken cancellationToken = default);

    Task<Result<IReadOnlyList<RouteTransitTimeMatrixDto>>> GetTransitTimeMatricesAsync(int routeId, CancellationToken cancellationToken = default);
    Task<Result<RouteTransitTimeMatrixDto>> CreateTransitTimeMatrixAsync(CreateRouteTransitTimeMatrixRequest request, CancellationToken cancellationToken = default);

    Task<Result<IReadOnlyList<RouteSafetyRestrictionDto>>> GetSafetyRestrictionsAsync(int routeId, CancellationToken cancellationToken = default);
    Task<Result<RouteSafetyRestrictionDto>> CreateSafetyRestrictionAsync(CreateRouteSafetyRestrictionRequest request, CancellationToken cancellationToken = default);

    Task<Result<RouteTelemetryComplianceResultDto>> VerifyComplianceAsync(VerifyRouteComplianceRequest request, CancellationToken cancellationToken = default);
    Task<Result<RouteAuditSummaryDto>> GetAuditSummaryAsync(CancellationToken cancellationToken = default);
    Task<Result<IReadOnlyList<GeoPointGeofenceLegacyDto>>> GetGeofencesByCompanyLegacyAsync(int? companyId, int? clientId, int? routeId, string? filter, CancellationToken ct = default);
    Task<Result<GeoPointGeofenceLegacyDto>> GetGeoPointLegacyByIdAsync(int id, int? companyId, CancellationToken ct = default);
    Task<Result<GeoPointGeofenceLegacyDto>> SaveGeoPointLegacyAsync(SaveGeoPointLegacyRequest request, CancellationToken ct = default);
    Task<Result<GeoPointGeofenceLegacyDto>> SaveGeofencePolygonLegacyAsync(SaveGeofencePolygonLegacyRequest request, CancellationToken ct = default);
    Task<Result<DeleteGeofenceVerticesResultDto>> DeleteGeofenceVerticesLegacyAsync(int id, int? companyId, string? user, CancellationToken ct = default);
}
