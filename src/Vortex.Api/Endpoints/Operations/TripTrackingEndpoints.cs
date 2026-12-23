using System.Threading;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Routing;
using Vortex.Application.Dtos;
using Vortex.Application.Interfaces;
using Vortex.Domain.Entities;

namespace Vortex.Api.Endpoints.Operations;

public static class TripTrackingEndpoints
{
    public static IEndpointRouteBuilder MapTripTrackingEndpoints(this IEndpointRouteBuilder app)
    {
        var tripTrackingGroup = app.MapGroup("/api/v1/trip-tracking").WithTags("TripTracking");

        tripTrackingGroup.MapGet("/active-trips", async (
            int? pageNumber,
            int? pageSize,
            TripTrackingStatus? status,
            string? search,
            string? assignmentOrderFolio,
            string? unitEconomicNumber,
            string? driverName,
            string? originCity,
            string? destinationCity,
            System.DateTime? dateFromUtc,
            System.DateTime? dateToUtc,
            bool? hasPanicOrCritical,
            bool? routeDeviationOnly,
            ITripTrackingService service,
            CancellationToken ct) =>
        {
            var filter = new TripTrackingQueryFilter(
                search, assignmentOrderFolio, unitEconomicNumber, driverName, originCity, destinationCity,
                dateFromUtc, dateToUtc, hasPanicOrCritical ?? false, routeDeviationOnly ?? false, status);
            var result = await service.GetActiveTripsAsync(pageNumber ?? 1, pageSize ?? 20, filter, ct);
            return Results.Ok(result);
        }).WithName("TripTracking_GetActiveTrips");

        tripTrackingGroup.MapPost("/checkpoints/{id:int}/operation-state", async (
            int id,
            UpdateCheckpointOperationStateRequest request,
            ITripTrackingService service,
            CancellationToken ct) =>
        {
            var result = await service.UpdateCheckpointOperationStateAsync(request with { CheckpointId = id }, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(new { error = result.Error });
        }).WithName("TripTracking_UpdateCheckpointOperationState");

        tripTrackingGroup.MapGet("/trips/{id:int}", async (int id, ITripTrackingService service, CancellationToken ct) =>
        {
            var result = await service.GetByIdAsync(id, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.NotFound(result.Error);
        }).WithName("TripTracking_GetById");

        tripTrackingGroup.MapGet("/trips/folio/{folio}", async (string folio, ITripTrackingService service, CancellationToken ct) =>
        {
            var result = await service.GetByFolioAsync(folio, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.NotFound(result.Error);
        }).WithName("TripTracking_GetByFolio");

        tripTrackingGroup.MapGet("/trips/assignment/{assignmentOrderFolio}", async (string assignmentOrderFolio, ITripTrackingService service, CancellationToken ct) =>
        {
            var result = await service.GetByAssignmentOrderFolioAsync(assignmentOrderFolio, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.NotFound(result.Error);
        }).WithName("TripTracking_GetByAssignmentOrderFolio");

        tripTrackingGroup.MapPost("/trips", async (CreateTripTrackingMasterRequest request, ITripTrackingService service, CancellationToken ct) =>
        {
            var result = await service.CreateTrackingAsync(request, ct);
            return result.IsSuccess ? Results.Created($"/api/v1/trip-tracking/trips/{result.Value.Id}", result.Value) : Results.BadRequest(result.Error);
        }).WithName("TripTracking_CreateTracking");

        tripTrackingGroup.MapPost("/checkpoints/arrival", async (RecordCheckpointArrivalRequest request, ITripTrackingService service, CancellationToken ct) =>
        {
            var result = await service.CreateCheckpointArrivalAsync(request, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(result.Error);
        }).WithName("TripTracking_RecordCheckpointArrival");

        tripTrackingGroup.MapPost("/incidents", async (ReportTrackingIncidentRequest request, ITripTrackingService service, CancellationToken ct) =>
        {
            var result = await service.ReportIncidentAsync(request, ct);
            return result.IsSuccess ? Results.Created($"/api/v1/trip-tracking/incidents/{result.Value.Id}", result.Value) : Results.BadRequest(result.Error);
        }).WithName("TripTracking_ReportIncident");

        tripTrackingGroup.MapPost("/incidents/resolve", async (ResolveTrackingIncidentRequest request, ITripTrackingService service, CancellationToken ct) =>
        {
            var result = await service.ResolveIncidentAsync(request, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(result.Error);
        }).WithName("TripTracking_ResolveIncident");

        tripTrackingGroup.MapPost("/telemetry/ping", async (IngestGpsPingRequest request, ITripTrackingService service, CancellationToken ct) =>
        {
            var result = await service.IngestGpsPingAsync(request, ct);
            return result.IsSuccess ? Results.Created($"/api/v1/trip-tracking/telemetry/ping/{result.Value.Id}", result.Value) : Results.BadRequest(result.Error);
        }).WithName("TripTracking_IngestGpsPing");

        tripTrackingGroup.MapPost("/trips/close", async (CloseTripTrackingRequest request, ITripTrackingService service, CancellationToken ct) =>
        {
            var result = await service.CloseTripTrackingAsync(request, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(result.Error);
        }).WithName("TripTracking_CloseTripTracking");

        tripTrackingGroup.MapGet("/dashboard-summary", async (ITripTrackingService service, CancellationToken ct) =>
        {
            var result = await service.GetDashboardSummaryAsync(ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(result.Error);
        }).WithName("TripTracking_GetDashboardSummary");

        return app;
    }
}
