namespace Vortex.Api.Endpoints.Operations;

using Microsoft.AspNetCore.Mvc;
using Vortex.Application.Features.RouteHighway.Dtos;
using Vortex.Application.Features.RouteHighway.Services;

public static partial class RouteHighwayEndpoints
{
    public static IEndpointRouteBuilder MapRouteHighwayEndpoints(this IEndpointRouteBuilder app)
    {
        var routeHighwayGroup = app.MapGroup("/api/v1/route-planning").WithTags("RouteHighway - Rutas, Tramos y Localidades");

        routeHighwayGroup.MapGet("/segments", async (
            [FromQuery] bool? isCritical,
            IRouteHighwayService service,
            CancellationToken ct) =>
        {
            var list = await service.GetSegmentsAsync(isCritical, ct);
            return Results.Ok(list);
        }).WithName("RouteHighway_GetSegments");

        routeHighwayGroup.MapGet("/segments/{id:int}", async (
            int id,
            IRouteHighwayService service,
            CancellationToken ct) =>
        {
            var result = await service.GetSegmentByIdAsync(id, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.NotFound(new { error = result.Error });
        }).WithName("RouteHighway_GetSegmentById");

        routeHighwayGroup.MapPost("/segments", async (
            CreateOrUpdateHighwaySegmentPayload payload,
            IRouteHighwayService service,
            CancellationToken ct) =>
        {
            var result = await service.CreateOrUpdateSegmentAsync(null, payload, ct);
            return result.IsSuccess ? Results.Created($"/api/v1/route-planning/segments/{result.Value!.Id}", result.Value) : Results.BadRequest(new { error = result.Error });
        }).WithName("RouteHighway_CreateSegment");

        routeHighwayGroup.MapPut("/segments/{id:int}", async (
            int id,
            CreateOrUpdateHighwaySegmentPayload payload,
            IRouteHighwayService service,
            CancellationToken ct) =>
        {
            var result = await service.CreateOrUpdateSegmentAsync(id, payload, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(new { error = result.Error });
        }).WithName("RouteHighway_UpdateSegment");

        routeHighwayGroup.MapGet("/localities", async (
            [FromQuery] string? state,
            IRouteHighwayService service,
            CancellationToken ct) =>
        {
            var list = await service.GetLocalitiesAsync(state, ct);
            return Results.Ok(list);
        }).WithName("RouteHighway_GetLocalities");

        routeHighwayGroup.MapPost("/localities", async (
            CreateOrUpdateGeographicLocalityPayload payload,
            IRouteHighwayService service,
            CancellationToken ct) =>
        {
            var result = await service.CreateOrUpdateLocalityAsync(null, payload, ct);
            return result.IsSuccess ? Results.Created($"/api/v1/route-planning/localities/{result.Value!.Id}", result.Value) : Results.BadRequest(new { error = result.Error });
        }).WithName("RouteHighway_CreateLocality");

        routeHighwayGroup.MapPut("/localities/{id:int}", async (
            int id,
            CreateOrUpdateGeographicLocalityPayload payload,
            IRouteHighwayService service,
            CancellationToken ct) =>
        {
            var result = await service.CreateOrUpdateLocalityAsync(id, payload, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(new { error = result.Error });
        }).WithName("RouteHighway_UpdateLocality");

        routeHighwayGroup.MapGet("/movement-classifications", async (
            IRouteHighwayService service,
            CancellationToken ct) =>
        {
            var list = await service.GetMovementClassificationsAsync(ct);
            return Results.Ok(list);
        }).WithName("RouteHighway_GetMovementClassifications");

        routeHighwayGroup.MapPost("/movement-classifications", async (
            RegisterMovementClassificationPayload payload,
            IRouteHighwayService service,
            CancellationToken ct) =>
        {
            var result = await service.CreateMovementClassificationAsync(payload, ct);
            return result.IsSuccess ? Results.Created($"/api/v1/route-planning/movement-classifications/{result.Value!.Id}", result.Value) : Results.BadRequest(new { error = result.Error });
        }).WithName("RouteHighway_CreateMovementClassification");

        routeHighwayGroup.MapGet("/trajectories", async (
            [FromQuery] int? segmentId,
            IRouteHighwayService service,
            CancellationToken ct) =>
        {
            var list = await service.GetTrajectoriesAsync(segmentId, ct);
            return Results.Ok(list);
        }).WithName("RouteHighway_GetTrajectories");

        routeHighwayGroup.MapPost("/trajectories", async (
            RegisterTrajectoryGeometryPayload payload,
            IRouteHighwayService service,
            CancellationToken ct) =>
        {
            var result = await service.CreateTrajectoryAsync(payload, ct);
            return result.IsSuccess ? Results.Created($"/api/v1/route-planning/trajectories/{result.Value!.Id}", result.Value) : Results.BadRequest(new { error = result.Error });
        }).WithName("RouteHighway_RegisterTrajectory");

        routeHighwayGroup.MapGet("/checkpoints", async (
            [FromQuery] int? segmentId,
            IRouteHighwayService service,
            CancellationToken ct) =>
        {
            var list = await service.GetCheckpointsAsync(segmentId, ct);
            return Results.Ok(list);
        }).WithName("RouteHighway_GetCheckpoints");

        routeHighwayGroup.MapPost("/checkpoints", async (
            CreateRouteCheckpointPayload payload,
            IRouteHighwayService service,
            CancellationToken ct) =>
        {
            var result = await service.CreateCheckpointAsync(payload, ct);
            return result.IsSuccess ? Results.Created($"/api/v1/route-planning/checkpoints/{result.Value!.Id}", result.Value) : Results.BadRequest(new { error = result.Error });
        }).WithName("RouteHighway_CreateCheckpoint");

        routeHighwayGroup.MapGet("/summary", async (
            IRouteHighwayService service,
            CancellationToken ct) =>
        {
            var summary = await service.GetSummaryAsync(ct);
            return Results.Ok(summary);
        }).WithName("RouteHighway_GetSummary");

        routeHighwayGroup.MapGet("/bodegas", async (
            [FromQuery] string? filter,
            IRouteHighwayService service,
            CancellationToken ct) =>
        {
            var list = await service.GetBodegasAsync(filter, ct);
            return Results.Ok(list);
        }).WithName("RouteHighway_GetBodegas");

        routeHighwayGroup.MapGet("/bodegas/{id:int}", async (
            int id,
            IRouteHighwayService service,
            CancellationToken ct) =>
        {
            var result = await service.GetBodegaByIdAsync(id, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.NotFound(new { error = result.Error });
        }).WithName("RouteHighway_GetBodegaById");

        routeHighwayGroup.MapPost("/bodegas", async (
            SaveTransferWarehouseBodegaRequest request,
            IRouteHighwayService service,
            CancellationToken ct) =>
        {
            var result = await service.SaveBodegaAsync(request, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(new { error = result.Error });
        }).WithName("RouteHighway_SaveBodega");

        routeHighwayGroup.MapDelete("/bodegas/{id:int}", async (
            int id,
            IRouteHighwayService service,
            CancellationToken ct) =>
        {
            var result = await service.DeleteBodegaAsync(id, ct);
            return result.IsSuccess ? Results.Ok(new { message = result.Value }) : Results.BadRequest(new { error = result.Error });
        }).WithName("RouteHighway_DeleteBodega");

        MapMovementClassificationsLegacyParity(routeHighwayGroup);
        MapLocalidadesLegacyParity(routeHighwayGroup);
        MapTrajectoriesLegacyParity(routeHighwayGroup);

        return app;
    }
}
