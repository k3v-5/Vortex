using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using Vortex.Application.Dtos;
using Vortex.Common.Results;
using Vortex.Domain.Entities;

namespace Vortex.Application.Interfaces;

public interface ITripDispatchService
{
    Task<Result<TripDispatchSummaryDto>> GetSummaryAsync(int companyId, CancellationToken ct = default);
    Task<Result<List<TripDispatchAuthorizationDto>>> GetDispatchesAsync(int companyId, TripDispatchStatus? status = null, int? driverId = null, CancellationToken ct = default);
    Task<Result<TripDispatchAuthorizationDto>> GetDispatchByIdAsync(int id, CancellationToken ct = default);
    Task<Result<TripDispatchAuthorizationDto>> CreateDispatchAsync(CreateTripDispatchAuthorizationDto dto, CancellationToken ct = default);
    Task<Result<TripDispatchAuthorizationDto>> AuthorizeDispatchAsync(AuthorizeTripDispatchDto dto, CancellationToken ct = default);
    Task<Result<TripDispatchAuthorizationDto>> ReleaseDispatchAtGateAsync(ReleaseTripDispatchDto dto, CancellationToken ct = default);
    Task<Result<bool>> CancelDispatchAsync(int id, string reason, string user, CancellationToken ct = default);

    Task<Result<List<DispatchDocumentRequirementDto>>> GetDocumentRequirementsAsync(int companyId, CancellationToken ct = default);
    Task<Result<DispatchDocumentRequirementDto>> UpdateDocumentRequirementAsync(SaveDispatchDocumentRequirementDto dto, CancellationToken ct = default);

    Task<Result<List<TripRouteStretchLogDto>>> GetRouteStretchesAsync(int dispatchId, CancellationToken ct = default);
    Task<Result<TripRouteStretchLogDto>> CreateRouteStretchAsync(AddTripRouteStretchDto dto, CancellationToken ct = default);
    Task<Result<TripRouteStretchLogDto>> CreateCheckpointArrivalAsync(RecordCheckpointArrivalDto dto, CancellationToken ct = default);

    Task<Result<List<TripDispatchExceptionDto>>> GetExceptionsAsync(int companyId, int? dispatchId = null, bool? onlyUnresolved = null, CancellationToken ct = default);
    Task<Result<TripDispatchExceptionDto>> ReportExceptionAsync(ReportDispatchExceptionDto dto, CancellationToken ct = default);
    Task<Result<TripDispatchExceptionDto>> ResolveExceptionAsync(ResolveDispatchExceptionDto dto, CancellationToken ct = default);

    Task<Result<List<YardExpressDepartureDto>>> GetYardExpressDeparturesAsync(int companyId, CancellationToken ct = default);
    Task<Result<YardExpressDepartureDto>> CreateYardExpressDepartureAsync(RegisterYardExpressDepartureDto dto, CancellationToken ct = default);
}
