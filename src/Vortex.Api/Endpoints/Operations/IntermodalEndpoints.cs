namespace Vortex.Api.Endpoints.Operations;

using Microsoft.AspNetCore.Mvc;
using Vortex.Application.Features.Intermodal.Dtos;
using Vortex.Application.Features.Intermodal.Services;

public static class IntermodalEndpoints
{
    public static IEndpointRouteBuilder MapIntermodalEndpoints(this IEndpointRouteBuilder app)
    {
        var intermodalGroup = app.MapGroup("/api/v1/intermodal").WithTags("Intermodal - Contenedores, Cajas Extranjeras y Team Drivers");

        intermodalGroup.MapGet("/containers", async (
            [FromQuery] string? status,
            IIntermodalService service,
            CancellationToken ct) =>
        {
            var list = await service.GetContainersAsync(status, ct);
            return Results.Ok(list);
        }).WithName("Intermodal_GetContainers");

        intermodalGroup.MapGet("/containers/{id:int}", async (
            int id,
            IIntermodalService service,
            CancellationToken ct) =>
        {
            var result = await service.GetContainerByIdAsync(id, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.NotFound(new { error = result.Error });
        }).WithName("Intermodal_GetContainerById");

        intermodalGroup.MapPost("/containers", async (
            CreateOrUpdateContainerPayload payload,
            IIntermodalService service,
            CancellationToken ct) =>
        {
            var result = await service.CreateOrUpdateContainerAsync(null, payload, ct);
            return result.IsSuccess ? Results.Created($"/api/v1/intermodal/containers/{result.Value!.Id}", result.Value) : Results.BadRequest(new { error = result.Error });
        }).WithName("Intermodal_CreateContainer");

        intermodalGroup.MapPut("/containers/{id:int}", async (
            int id,
            CreateOrUpdateContainerPayload payload,
            IIntermodalService service,
            CancellationToken ct) =>
        {
            var result = await service.CreateOrUpdateContainerAsync(id, payload, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(new { error = result.Error });
        }).WithName("Intermodal_UpdateContainer");

        intermodalGroup.MapGet("/foreign-units", async (
            [FromQuery] string? status,
            IIntermodalService service,
            CancellationToken ct) =>
        {
            var list = await service.GetForeignUnitsAsync(status, ct);
            return Results.Ok(list);
        }).WithName("Intermodal_GetForeignUnits");

        intermodalGroup.MapGet("/foreign-units/{id:int}", async (
            int id,
            IIntermodalService service,
            CancellationToken ct) =>
        {
            var result = await service.GetForeignUnitByIdAsync(id, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.NotFound(new { error = result.Error });
        }).WithName("Intermodal_GetForeignUnitById");

        intermodalGroup.MapPost("/foreign-units", async (
            CreateOrUpdateForeignUnitPayload payload,
            IIntermodalService service,
            CancellationToken ct) =>
        {
            var result = await service.CreateOrUpdateForeignUnitAsync(null, payload, ct);
            return result.IsSuccess ? Results.Created($"/api/v1/intermodal/foreign-units/{result.Value!.Id}", result.Value) : Results.BadRequest(new { error = result.Error });
        }).WithName("Intermodal_CreateForeignUnit");

        intermodalGroup.MapPut("/foreign-units/{id:int}", async (
            int id,
            CreateOrUpdateForeignUnitPayload payload,
            IIntermodalService service,
            CancellationToken ct) =>
        {
            var result = await service.CreateOrUpdateForeignUnitAsync(id, payload, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(new { error = result.Error });
        }).WithName("Intermodal_UpdateForeignUnit");

        intermodalGroup.MapGet("/movements", async (
            [FromQuery] string? movementType,
            IIntermodalService service,
            CancellationToken ct) =>
        {
            var list = await service.GetMovementsAsync(movementType, ct);
            return Results.Ok(list);
        }).WithName("Intermodal_GetMovements");

        intermodalGroup.MapPost("/movements", async (
            RegisterForeignBoxMovementPayload payload,
            IIntermodalService service,
            CancellationToken ct) =>
        {
            var result = await service.CreateMovementAsync(payload, ct);
            return result.IsSuccess ? Results.Created($"/api/v1/intermodal/movements/{result.Value!.Id}", result.Value) : Results.BadRequest(new { error = result.Error });
        }).WithName("Intermodal_RegisterMovement");

        intermodalGroup.MapGet("/team-crews", async (
            [FromQuery] bool? isActive,
            IIntermodalService service,
            CancellationToken ct) =>
        {
            var list = await service.GetTeamCrewsAsync(isActive, ct);
            return Results.Ok(list);
        }).WithName("Intermodal_GetTeamCrews");

        intermodalGroup.MapGet("/team-crews/{id:int}", async (
            int id,
            IIntermodalService service,
            CancellationToken ct) =>
        {
            var result = await service.GetTeamCrewByIdAsync(id, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.NotFound(new { error = result.Error });
        }).WithName("Intermodal_GetTeamCrewById");

        intermodalGroup.MapPost("/team-crews", async (
            CreateOrUpdateTeamCrewPayload payload,
            IIntermodalService service,
            CancellationToken ct) =>
        {
            var result = await service.CreateOrUpdateTeamCrewAsync(null, payload, ct);
            return result.IsSuccess ? Results.Created($"/api/v1/intermodal/team-crews/{result.Value!.Id}", result.Value) : Results.BadRequest(new { error = result.Error });
        }).WithName("Intermodal_CreateTeamCrew");

        intermodalGroup.MapPut("/team-crews/{id:int}", async (
            int id,
            CreateOrUpdateTeamCrewPayload payload,
            IIntermodalService service,
            CancellationToken ct) =>
        {
            var result = await service.CreateOrUpdateTeamCrewAsync(id, payload, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(new { error = result.Error });
        }).WithName("Intermodal_UpdateTeamCrew");

        intermodalGroup.MapGet("/dolly-links", async (
            [FromQuery] bool? isActive,
            IIntermodalService service,
            CancellationToken ct) =>
        {
            var list = await service.GetDollyLinksAsync(isActive, ct);
            return Results.Ok(list);
        }).WithName("Intermodal_GetDollyLinks");

        intermodalGroup.MapPost("/dolly-links", async (
            CreateOrUpdateDollyLinkPayload payload,
            IIntermodalService service,
            CancellationToken ct) =>
        {
            var result = await service.CreateOrUpdateDollyLinkAsync(null, payload, ct);
            return result.IsSuccess ? Results.Created($"/api/v1/intermodal/dolly-links/{result.Value!.Id}", result.Value) : Results.BadRequest(new { error = result.Error });
        }).WithName("Intermodal_CreateDollyLink");

        intermodalGroup.MapGet("/summary", async (
            IIntermodalService service,
            CancellationToken ct) =>
        {
            var summary = await service.GetSummaryAsync(ct);
            return Results.Ok(summary);
        }).WithName("Intermodal_GetSummary");

        return app;
    }
}
