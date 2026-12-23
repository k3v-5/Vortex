using System.Threading;
using System.Threading.Tasks;
using Vortex.Common.Results;
using Vortex.Application.Dtos;
using Vortex.Domain.Entities;

namespace Vortex.Application.Interfaces;

public interface ITripTrackingService
{
    Task<Result<TripTrackingControlMasterDto>> CreateTrackingAsync(CreateTripTrackingMasterRequest request, CancellationToken cancellationToken = default);
    Task<Result<TripTrackingControlMasterDto>> GetByIdAsync(int id, CancellationToken cancellationToken = default);
    Task<Result<TripTrackingControlMasterDto>> GetByFolioAsync(string folio, CancellationToken cancellationToken = default);
    Task<Result<TripTrackingControlMasterDto>> GetByAssignmentOrderFolioAsync(string assignmentOrderFolio, CancellationToken cancellationToken = default);
    Task<PagedResult<TripTrackingControlMasterDto>> GetActiveTripsAsync(int pageNumber = 1, int pageSize = 20, TripTrackingStatus? status = null, CancellationToken cancellationToken = default);
    Task<PagedResult<TripTrackingControlMasterDto>> GetActiveTripsAsync(int pageNumber, int pageSize, TripTrackingQueryFilter filter, CancellationToken cancellationToken = default);
    Task<Result<TripTrackingRouteCheckpointDto>> UpdateCheckpointOperationStateAsync(UpdateCheckpointOperationStateRequest request, CancellationToken cancellationToken = default);
    Task<Result<TripTrackingRouteCheckpointDto>> CreateCheckpointArrivalAsync(RecordCheckpointArrivalRequest request, CancellationToken cancellationToken = default);
    Task<Result<TripTrackingIncidentLogDto>> ReportIncidentAsync(ReportTrackingIncidentRequest request, CancellationToken cancellationToken = default);
    Task<Result<TripTrackingIncidentLogDto>> ResolveIncidentAsync(ResolveTrackingIncidentRequest request, CancellationToken cancellationToken = default);
    Task<Result<TripTrackingGpsPositionDto>> IngestGpsPingAsync(IngestGpsPingRequest request, CancellationToken cancellationToken = default);
    Task<Result<TripTrackingControlMasterDto>> CloseTripTrackingAsync(CloseTripTrackingRequest request, CancellationToken cancellationToken = default);
    Task<Result<TripTrackingDashboardSummaryDto>> GetDashboardSummaryAsync(CancellationToken cancellationToken = default);
}
