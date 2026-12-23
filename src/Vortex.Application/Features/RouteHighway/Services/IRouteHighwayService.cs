using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using Vortex.Application.Dtos;
using Vortex.Application.Features.RouteHighway.Dtos;
using Vortex.Common.Results;

namespace Vortex.Application.Features.RouteHighway.Services;

public interface IRouteHighwayService
{
    Task<IReadOnlyList<HighwaySegmentDto>> GetSegmentsAsync(bool? isCritical, CancellationToken ct = default);
    Task<Result<HighwaySegmentDto>> GetSegmentByIdAsync(int id, CancellationToken ct = default);
    Task<Result<HighwaySegmentDto>> CreateOrUpdateSegmentAsync(int? id, CreateOrUpdateHighwaySegmentPayload payload, CancellationToken ct = default);

    Task<IReadOnlyList<GeographicLocalityDto>> GetLocalitiesAsync(string? state, CancellationToken ct = default);
    Task<Result<GeographicLocalityDto>> CreateOrUpdateLocalityAsync(int? id, CreateOrUpdateGeographicLocalityPayload payload, CancellationToken ct = default);

    Task<IReadOnlyList<SegmentMovementClassificationDto>> GetMovementClassificationsAsync(CancellationToken ct = default);
    Task<Result<SegmentMovementClassificationDto>> CreateMovementClassificationAsync(RegisterMovementClassificationPayload payload, CancellationToken ct = default);
    Task<Result<LegacySegmentMovementClassificationResultDto>> GetLegacyMovementClassificationByIdAsync(int id, CancellationToken ct = default);
    Task<Result<LegacySegmentMovementClassificationResultDto>> SaveLegacyMovementClassificationAsync(SaveLegacySegmentMovementClassificationRequest request, string user, CancellationToken ct = default);
    Task<Result<string>> DeleteLegacyMovementClassificationAsync(int id, string user, CancellationToken ct = default);

    Task<IReadOnlyList<RouteTrajectoryGeometryDto>> GetTrajectoriesAsync(int? segmentId, CancellationToken ct = default);
    Task<Result<RouteTrajectoryGeometryDto>> CreateTrajectoryAsync(RegisterTrajectoryGeometryPayload payload, CancellationToken ct = default);

    Task<IReadOnlyList<RouteMapCheckpointDto>> GetCheckpointsAsync(int? segmentId, CancellationToken ct = default);
    Task<Result<RouteMapCheckpointDto>> CreateCheckpointAsync(CreateRouteCheckpointPayload payload, CancellationToken ct = default);

    Task<RoutePlanningSummaryDto> GetSummaryAsync(CancellationToken ct = default);

    Task<IReadOnlyList<TransferWarehouseBodegaDto>> GetBodegasAsync(string? filter, CancellationToken ct = default);
    Task<Result<TransferWarehouseBodegaDto>> GetBodegaByIdAsync(int id, CancellationToken ct = default);
    Task<Result<TransferWarehouseBodegaDto>> SaveBodegaAsync(SaveTransferWarehouseBodegaRequest request, CancellationToken ct = default);
    Task<Result<string>> DeleteBodegaAsync(int id, CancellationToken ct = default);

    Task<Result<ValidateLocalityNameLegacyResponse>> ValidateLocalityNameLegacyAsync(int companyId, int localityId, string name, CancellationToken ct = default);
    Task<Result<GeographicLocalityLegacyDto>> GetLocalityLegacyByIdAsync(int companyId, int id, CancellationToken ct = default);
    Task<Result<IReadOnlyList<GeographicLocalityLegacyDto>>> ListLocalitiesLegacyAsync(int companyId, string? filter, CancellationToken ct = default);
    Task<Result<GeographicLocalityLegacyDto>> SaveLocalityLegacyAsync(int companyId, SaveGeographicLocalityLegacyRequest request, string user, CancellationToken ct = default);
    Task<Result<string>> DeleteLocalityLegacyAsync(int companyId, int localityId, string user, CancellationToken ct = default);
    Task<Result<IReadOnlyList<LocalityPostalCodeItemDto>>> ListLocalityPostalCodesLegacyAsync(int companyId, int localityId, string? municipality, string? postalCode, CancellationToken ct = default);
    Task<Result<LocalityPostalCodeItemDto>> AddLocalityPostalCodeLegacyAsync(int companyId, SaveLocalityPostalCodeItemRequest request, string user, CancellationToken ct = default);
    Task<Result<string>> DeleteLocalityPostalCodeLegacyAsync(int companyId, int localityId, string postalCode, string user, int? id, CancellationToken ct = default);
    Task<Result<LocalityMapViewerDto>> GetLocalityMapViewerInfoAsync(int companyId, int routeContractId, int history, string user, CancellationToken ct = default);

    Task<Result<SegmentTrajectoryFullInfoLegacyDto>> GetSegmentTrajectoryFullInfoLegacyAsync(int companyId, int segmentId, CancellationToken ct = default);
    Task<Result<SegmentTrajectoryFullInfoLegacyDto>> SaveSegmentTrajectoryFullInfoLegacyAsync(int companyId, int segmentId, SaveSegmentTrajectoryLegacyRequest request, string user, CancellationToken ct = default);
    Task<Result<string>> DeleteSegmentTrajectoryLegacyAsync(int companyId, int segmentId, string user, CancellationToken ct = default);
}
