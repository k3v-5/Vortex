using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using Vortex.Application.Features.OperationalTracking.Dtos;
using Vortex.Common.Results;

namespace Vortex.Application.Features.OperationalTracking.Services;

public interface IOperationalTrackingService
{
    Task<Result<List<TripLogDto>>> GetActiveTripLogsAsync(int companyId, CancellationToken cancellationToken = default);
    Task<Result<TripLogDetailDto>> GetTripLogDetailAsync(int tripLogId, CancellationToken cancellationToken = default);
    Task<Result<TripLogDto>> CreateTripLogAsync(CreateTripLogRequest request, CancellationToken cancellationToken = default);
    Task<Result<TripLogCheckpointDto>> CreateCheckpointAsync(AddTripCheckpointRequest request, CancellationToken cancellationToken = default);
    Task<Result<TripLogObservationDto>> CreateObservationAsync(AddTripObservationRequest request, CancellationToken cancellationToken = default);
    Task<Result<bool>> ResolveObservationAsync(int observationId, string resolutionNotes, CancellationToken cancellationToken = default);
    Task<Result<TripRouteDeviationDto>> CreateRouteDeviationAsync(RecordRouteDeviationRequest request, CancellationToken cancellationToken = default);
    Task<Result<bool>> TruncateRouteAsync(TruncateRouteRequest request, CancellationToken cancellationToken = default);
    Task<Result<bool>> FinishRouteAsync(FinishRouteRequest request, CancellationToken cancellationToken = default);
    Task<Result<bool>> UpdateLoadingStatusAsync(UpdateLoadingStatusRequest request, CancellationToken cancellationToken = default);
    Task<Result<bool>> UpdateUnloadingStatusAsync(UpdateUnloadingStatusRequest request, CancellationToken cancellationToken = default);
    Task<Result<OperationalTrackingSummaryDto>> GetTrackingSummaryAsync(int companyId, CancellationToken cancellationToken = default);
}
