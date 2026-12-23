using System.Threading;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Routing;
using Vortex.Application.Dtos;
using Vortex.Application.Interfaces;

namespace Vortex.Api.Endpoints.Operations;

public static partial class OperationalRoutesEndpoints
{
    public static IEndpointRouteBuilder MapOperationalRoutesEndpoints(this IEndpointRouteBuilder app)
    {
        var routesGroup = app.MapGroup("/api/v1/routes")
            .WithTags("Rutas Operativas y Geocercas");

        routesGroup.MapGet("/", async (
            int? page,
            int? pageSize,
            string? searchTerm,
            bool? isSecurityCorridor,
            IRouteOperationService service,
            CancellationToken ct) =>
        {
            var paged = await service.GetAllPagedAsync(page ?? 1, pageSize ?? 20, searchTerm, isSecurityCorridor, ct);
            return Results.Ok(paged);
        }).WithName("Routes_GetAllPaged");

        routesGroup.MapGet("/summary", async (IRouteOperationService service, CancellationToken ct) =>
        {
            var result = await service.GetAuditSummaryAsync(ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(result.Error);
        }).WithName("Routes_GetAuditSummary");

        routesGroup.MapGet("/{id:int}", async (int id, IRouteOperationService service, CancellationToken ct) =>
        {
            var result = await service.GetByIdAsync(id, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.NotFound(result.Error);
        }).WithName("Routes_GetById");

        routesGroup.MapPost("/", async (CreateOperationalRouteRequest request, IRouteOperationService service, CancellationToken ct) =>
        {
            var result = await service.CreateAsync(request, ct);
            return result.IsSuccess ? Results.Created($"/api/v1/routes/{result.Value.Id}", result.Value) : Results.BadRequest(result.Error);
        }).WithName("Routes_Create");

        routesGroup.MapPut("/{id:int}", async (int id, UpdateOperationalRouteRequest request, IRouteOperationService service, CancellationToken ct) =>
        {
            var result = await service.UpdateAsync(id, request, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(result.Error);
        }).WithName("Routes_Update");

        routesGroup.MapDelete("/{id:int}", async (int id, IRouteOperationService service, CancellationToken ct) =>
        {
            var result = await service.DeleteAsync(id, ct);
            return result.IsSuccess ? Results.Ok(new { success = true }) : Results.BadRequest(result.Error);
        }).WithName("Routes_Delete");

        routesGroup.MapPost("/{id:int}/certify", async (int id, IRouteOperationService service, CancellationToken ct) =>
        {
            var result = await service.CertifyRouteAsync(id, "SECURITY_AUDITOR", ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(result.Error);
        }).WithName("Routes_Certify");

        routesGroup.MapGet("/{id:int}/subsegments", async (int id, IRouteOperationService service, CancellationToken ct) =>
        {
            var result = await service.GetSubSegmentsAsync(id, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(result.Error);
        }).WithName("Routes_GetSubSegments");

        routesGroup.MapPost("/{id:int}/subsegments", async (int id, CreateRouteSubSegmentRequest request, IRouteOperationService service, CancellationToken ct) =>
        {
            var adjustedRequest = request with { RouteId = id };
            var result = await service.CreateSubSegmentAsync(adjustedRequest, ct);
            return result.IsSuccess ? Results.Created($"/api/v1/routes/{id}/subsegments/{result.Value.Id}", result.Value) : Results.BadRequest(result.Error);
        }).WithName("Routes_AddSubSegment");

        routesGroup.MapDelete("/{id:int}/subsegments/{segmentId:int}", async (int id, int segmentId, IRouteOperationService service, CancellationToken ct) =>
        {
            var result = await service.DeleteSubSegmentAsync(segmentId, ct);
            return result.IsSuccess ? Results.Ok(new { success = true }) : Results.BadRequest(result.Error);
        }).WithName("Routes_DeleteSubSegment");

        routesGroup.MapGet("/{id:int}/checkpoints", async (int id, IRouteOperationService service, CancellationToken ct) =>
        {
            var result = await service.GetCheckpointsAsync(id, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(result.Error);
        }).WithName("Routes_GetCheckpoints");

        routesGroup.MapPost("/{id:int}/checkpoints", async (int id, CreateRouteCheckpointRequest request, IRouteOperationService service, CancellationToken ct) =>
        {
            var adjustedRequest = request with { RouteId = id };
            var result = await service.CreateCheckpointAsync(adjustedRequest, ct);
            return result.IsSuccess ? Results.Created($"/api/v1/routes/{id}/checkpoints/{result.Value.Id}", result.Value) : Results.BadRequest(result.Error);
        }).WithName("Routes_AddCheckpoint");

        routesGroup.MapDelete("/{id:int}/checkpoints/{checkpointId:int}", async (int id, int checkpointId, IRouteOperationService service, CancellationToken ct) =>
        {
            var result = await service.DeleteCheckpointAsync(checkpointId, ct);
            return result.IsSuccess ? Results.Ok(new { success = true }) : Results.BadRequest(result.Error);
        }).WithName("Routes_DeleteCheckpoint");

        routesGroup.MapGet("/{id:int}/geofences", async (int id, IRouteOperationService service, CancellationToken ct) =>
        {
            var result = await service.GetGeofencesAsync(id, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(result.Error);
        }).WithName("Routes_GetGeofences");

        routesGroup.MapPost("/{id:int}/geofences", async (int id, CreateRouteGeofenceRequest request, IRouteOperationService service, CancellationToken ct) =>
        {
            var adjustedRequest = request with { RouteId = id };
            var result = await service.CreateGeofenceAsync(adjustedRequest, ct);
            return result.IsSuccess ? Results.Created($"/api/v1/routes/{id}/geofences/{result.Value.Id}", result.Value) : Results.BadRequest(result.Error);
        }).WithName("Routes_AddGeofence");

        routesGroup.MapDelete("/{id:int}/geofences/{geofenceId:int}", async (int id, int geofenceId, IRouteOperationService service, CancellationToken ct) =>
        {
            var result = await service.DeleteGeofenceAsync(geofenceId, ct);
            return result.IsSuccess ? Results.Ok(new { success = true }) : Results.BadRequest(result.Error);
        }).WithName("Routes_DeleteGeofence");

        routesGroup.MapGet("/{id:int}/transit-times", async (int id, IRouteOperationService service, CancellationToken ct) =>
        {
            var result = await service.GetTransitTimeMatricesAsync(id, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(result.Error);
        }).WithName("Routes_GetTransitTimes");

        routesGroup.MapPost("/{id:int}/transit-times", async (int id, CreateRouteTransitTimeMatrixRequest request, IRouteOperationService service, CancellationToken ct) =>
        {
            var adjustedRequest = request with { RouteId = id };
            var result = await service.CreateTransitTimeMatrixAsync(adjustedRequest, ct);
            return result.IsSuccess ? Results.Created($"/api/v1/routes/{id}/transit-times/{result.Value.Id}", result.Value) : Results.BadRequest(result.Error);
        }).WithName("Routes_AddTransitTime");

        routesGroup.MapGet("/{id:int}/safety-restrictions", async (int id, IRouteOperationService service, CancellationToken ct) =>
        {
            var result = await service.GetSafetyRestrictionsAsync(id, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(result.Error);
        }).WithName("Routes_GetSafetyRestrictions");

        routesGroup.MapPost("/{id:int}/safety-restrictions", async (int id, CreateRouteSafetyRestrictionRequest request, IRouteOperationService service, CancellationToken ct) =>
        {
            var adjustedRequest = request with { RouteId = id };
            var result = await service.CreateSafetyRestrictionAsync(adjustedRequest, ct);
            return result.IsSuccess ? Results.Created($"/api/v1/routes/{id}/safety-restrictions/{result.Value.Id}", result.Value) : Results.BadRequest(result.Error);
        }).WithName("Routes_AddSafetyRestriction");

        routesGroup.MapPost("/verify-compliance", async (VerifyRouteComplianceRequest request, IRouteOperationService service, CancellationToken ct) =>
        {
            var result = await service.VerifyComplianceAsync(request, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(result.Error);
        }).WithName("Routes_VerifyCompliance");

        MapGeocercasLegacyParity(routesGroup);

        return app;
    }
}
