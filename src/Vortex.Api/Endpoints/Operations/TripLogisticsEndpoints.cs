using System.Threading;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Routing;
using Vortex.Application.Features.TripLogistics.DTOs;
using Vortex.Application.Features.TripLogistics.Services;

namespace Vortex.Api.Endpoints.Operations;

public static partial class TripLogisticsEndpoints
{
    public static IEndpointRouteBuilder MapTripLogisticsEndpoints(this IEndpointRouteBuilder app)
    {
        var tripLogisticsGroup = app.MapGroup("/api/v1/trip-logistics").WithTags("TripLogistics");

        tripLogisticsGroup.MapGet("/summary", async (
            ITripLogisticsService service,
            CancellationToken ct) =>
        {
            var result = await service.GetSummaryAsync(ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(new { error = result.Error });
        }).WithName("TripLogistics_GetSummary");

        tripLogisticsGroup.MapGet("/master-logs", async (
            ITripLogisticsService service,
            CancellationToken ct) =>
        {
            var result = await service.GetMasterLogsAsync(ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(new { error = result.Error });
        }).WithName("TripLogistics_GetMasterLogs");

        tripLogisticsGroup.MapGet("/master-logs/{id:int}", async (
            int id,
            ITripLogisticsService service,
            CancellationToken ct) =>
        {
            var result = await service.GetMasterLogByIdAsync(id, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.NotFound(new { error = result.Error });
        }).WithName("TripLogistics_GetMasterLogById");

        tripLogisticsGroup.MapPost("/master-logs", async (
            [FromBody] CreateTripMasterLogRequest request,
            ITripLogisticsService service,
            CancellationToken ct) =>
        {
            var result = await service.CreateMasterLogAsync(request, ct);
            return result.IsSuccess ? Results.Created($"/api/v1/trip-logistics/master-logs/{result.Value.Id}", result.Value) : Results.BadRequest(new { error = result.Error });
        }).WithName("TripLogistics_CreateMasterLog");

        tripLogisticsGroup.MapPut("/master-logs/{id:int}/status", async (
            int id,
            [FromBody] UpdateTripMasterLogStatusRequest request,
            ITripLogisticsService service,
            CancellationToken ct) =>
        {
            var result = await service.UpdateMasterLogStatusAsync(id, request, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(new { error = result.Error });
        }).WithName("TripLogistics_UpdateMasterLogStatus");

        tripLogisticsGroup.MapGet("/tracking", async (
            [FromQuery] int? tripMasterLogId,
            ITripLogisticsService service,
            CancellationToken ct) =>
        {
            var result = await service.GetTrackingRecordsByTripIdAsync(tripMasterLogId ?? 0, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(new { error = result.Error });
        }).WithName("TripLogistics_GetTrackingRecords");

        tripLogisticsGroup.MapPost("/tracking", async (
            [FromBody] CreateTripTrackingRecordRequest request,
            ITripLogisticsService service,
            CancellationToken ct) =>
        {
            var result = await service.CreateTrackingRecordAsync(request, ct);
            return result.IsSuccess ? Results.Created($"/api/v1/trip-logistics/tracking/{result.Value.Id}", result.Value) : Results.BadRequest(new { error = result.Error });
        }).WithName("TripLogistics_CreateTrackingRecord");

        tripLogisticsGroup.MapGet("/lashing", async (
            [FromQuery] int? tripMasterLogId,
            ITripLogisticsService service,
            CancellationToken ct) =>
        {
            var result = await service.GetLashingAssignmentsByTripIdAsync(tripMasterLogId ?? 0, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(new { error = result.Error });
        }).WithName("TripLogistics_GetLashingAssignments");

        tripLogisticsGroup.MapPost("/lashing", async (
            [FromBody] CreateCargoLashingAssignmentRequest request,
            ITripLogisticsService service,
            CancellationToken ct) =>
        {
            var result = await service.CreateLashingAssignmentAsync(request, ct);
            return result.IsSuccess ? Results.Created($"/api/v1/trip-logistics/lashing/{result.Value.Id}", result.Value) : Results.BadRequest(new { error = result.Error });
        }).WithName("TripLogistics_CreateLashingAssignment");

        tripLogisticsGroup.MapGet("/empty-legs", async (
            [FromQuery] int? tripMasterLogId,
            ITripLogisticsService service,
            CancellationToken ct) =>
        {
            var result = await service.GetEmptyLegsByTripIdAsync(tripMasterLogId ?? 0, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(new { error = result.Error });
        }).WithName("TripLogistics_GetEmptyLegs");

        tripLogisticsGroup.MapPost("/empty-legs", async (
            [FromBody] CreateTripEmptyLegRequest request,
            ITripLogisticsService service,
            CancellationToken ct) =>
        {
            var result = await service.CreateEmptyLegAsync(request, ct);
            return result.IsSuccess ? Results.Created($"/api/v1/trip-logistics/empty-legs/{result.Value.Id}", result.Value) : Results.BadRequest(new { error = result.Error });
        }).WithName("TripLogistics_CreateEmptyLeg");

        tripLogisticsGroup.MapPut("/empty-legs/{id:int}/authorize", async (
            int id,
            [FromBody] AuthorizeTripEmptyLegRequest request,
            ITripLogisticsService service,
            CancellationToken ct) =>
        {
            var result = await service.AuthorizeEmptyLegAsync(id, request, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(new { error = result.Error });
        }).WithName("TripLogistics_AuthorizeEmptyLeg");

        tripLogisticsGroup.MapGet("/cancellations", async (
            ITripLogisticsService service,
            CancellationToken ct) =>
        {
            var result = await service.GetCancellationsAsync(ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(new { error = result.Error });
        }).WithName("TripLogistics_GetCancellations");

        tripLogisticsGroup.MapPost("/cancellations", async (
            [FromBody] CreateTripCancellationRequest request,
            ITripLogisticsService service,
            CancellationToken ct) =>
        {
            var result = await service.CreateCancellationAsync(request, ct);
            return result.IsSuccess ? Results.Created($"/api/v1/trip-logistics/cancellations/{result.Value.Id}", result.Value) : Results.BadRequest(new { error = result.Error });
        }).WithName("TripLogistics_CreateCancellation");

        tripLogisticsGroup.MapPut("/cancellations/{id:int}/dictamine", async (
            int id,
            [FromBody] DictamineTripCancellationRequest request,
            ITripLogisticsService service,
            CancellationToken ct) =>
        {
            var result = await service.DictamineCancellationAsync(id, request, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(new { error = result.Error });
        }).WithName("TripLogistics_DictamineCancellation");

        tripLogisticsGroup.MapGet("/fuel-conciliations", async (
            [FromQuery] int? tripMasterLogId,
            ITripLogisticsService service,
            CancellationToken ct) =>
        {
            var result = await service.GetFuelConciliationsByTripIdAsync(tripMasterLogId ?? 0, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(new { error = result.Error });
        }).WithName("TripLogistics_GetFuelConciliations");

        tripLogisticsGroup.MapPost("/fuel-conciliations", async (
            [FromBody] CreateTripFuelConciliationRequest request,
            ITripLogisticsService service,
            CancellationToken ct) =>
        {
            var result = await service.CreateFuelConciliationAsync(request, ct);
            return result.IsSuccess ? Results.Created($"/api/v1/trip-logistics/fuel-conciliations/{result.Value.Id}", result.Value) : Results.BadRequest(new { error = result.Error });
        }).WithName("TripLogistics_CreateFuelConciliation");

        tripLogisticsGroup.MapGet("/customer-orders", async (
            [FromQuery] int? tripMasterLogId,
            ITripLogisticsService service,
            CancellationToken ct) =>
        {
            var result = await service.GetCustomerOrderLinksByTripIdAsync(tripMasterLogId ?? 0, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(new { error = result.Error });
        }).WithName("TripLogistics_GetCustomerOrders");

        tripLogisticsGroup.MapPost("/customer-orders", async (
            [FromBody] CreateTripCustomerOrderLinkRequest request,
            ITripLogisticsService service,
            CancellationToken ct) =>
        {
            var result = await service.CreateCustomerOrderLinkAsync(request, ct);
            return result.IsSuccess ? Results.Created($"/api/v1/trip-logistics/customer-orders/{result.Value.Id}", result.Value) : Results.BadRequest(new { error = result.Error });
        }).WithName("TripLogistics_CreateCustomerOrder");

        tripLogisticsGroup.MapGet("/observations", async (
            [FromQuery] int? tripMasterLogId,
            ITripLogisticsService service,
            CancellationToken ct) =>
        {
            var result = await service.GetObservationsByTripIdAsync(tripMasterLogId ?? 0, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(new { error = result.Error });
        }).WithName("TripLogistics_GetObservations");

        tripLogisticsGroup.MapPost("/observations", async (
            [FromBody] CreateTripEventObservationRequest request,
            ITripLogisticsService service,
            CancellationToken ct) =>
        {
            var result = await service.CreateObservationAsync(request, ct);
            return result.IsSuccess ? Results.Created($"/api/v1/trip-logistics/observations/{result.Value.Id}", result.Value) : Results.BadRequest(new { error = result.Error });
        }).WithName("TripLogistics_CreateObservation");

        tripLogisticsGroup.MapGet("/empty-dispatch-logs", async (
            ITripLogisticsService service,
            CancellationToken ct) =>
        {
            var result = await service.GetEmptyTripDispatchLogsAsync(ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(new { error = result.Error });
        }).WithName("TripLogistics_GetEmptyDispatchLogs");

        tripLogisticsGroup.MapGet("/empty-dispatch-logs/{id:int}", async (
            int id,
            ITripLogisticsService service,
            CancellationToken ct) =>
        {
            var result = await service.GetEmptyTripDispatchLogByIdAsync(id, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.NotFound(new { error = result.Error });
        }).WithName("TripLogistics_GetEmptyDispatchLogById");

        tripLogisticsGroup.MapPost("/empty-dispatch-logs", async (
            [FromBody] SaveEmptyTripDispatchLogRequest request,
            ITripLogisticsService service,
            CancellationToken ct) =>
        {
            var result = await service.SaveEmptyTripDispatchLogAsync(request, ct);
            return result.IsSuccess ? Results.Created($"/api/v1/trip-logistics/empty-dispatch-logs/{result.Value.Id}", result.Value) : Results.BadRequest(new { error = result.Error });
        }).WithName("TripLogistics_SaveEmptyDispatchLog");

        tripLogisticsGroup.MapPost("/empty-dispatch-logs/{id:int}/generate-docs", async (
            int id,
            [FromQuery] bool withoutRouteStretchesMode,
            ITripLogisticsService service,
            CancellationToken ct) =>
        {
            var result = await service.GenerateEmptyTripDocumentationAsync(id, withoutRouteStretchesMode, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(new { error = result.Error });
        }).WithName("TripLogistics_GenerateEmptyTripDocs");

        MapD01190FuelLoadsAndOrderLinksLegacyParity(tripLogisticsGroup);
        MapD01191DeliveryAttachmentsLegacyParity(tripLogisticsGroup);

        return app;
    }
}
