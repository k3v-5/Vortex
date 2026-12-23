namespace Vortex.Api.Endpoints.Fleet;

using Microsoft.AspNetCore.Mvc;
using Vortex.Application.Features.FleetTires.Dtos;
using Vortex.Application.Features.FleetTires.Services;
using Vortex.Application.Tenancy;

public static class FleetTiresEndpoints
{
    public static IEndpointRouteBuilder MapFleetTiresEndpoints(this IEndpointRouteBuilder app)
    {
        var fleetTiresGroup = app.MapGroup("/api/v1/fleet-tires").WithTags("Fleet Tires - Neumáticos, Renovado e Inspecciones");

        fleetTiresGroup.MapGet("/tires", async (
            [FromQuery] string? status,
            [FromQuery] string? search,
            IFleetTireService service,
            CancellationToken ct) =>
        {
            var tires = await service.GetTiresAsync(status, search, ct);
            return Results.Ok(tires);
        }).WithName("FleetTires_GetTires");

        fleetTiresGroup.MapGet("/tires/{id:int}", async (
            int id,
            IFleetTireService service,
            CancellationToken ct) =>
        {
            var result = await service.GetTireByIdAsync(id, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.NotFound(new { error = result.Error });
        }).WithName("FleetTires_GetTireById");

        fleetTiresGroup.MapPost("/tires", async (
            CreateOrUpdateTirePayload payload,
            IFleetTireService service,
            CancellationToken ct) =>
        {
            var result = await service.CreateOrUpdateTireAsync(null, payload, ct);
            return result.IsSuccess ? Results.Created($"/api/v1/fleet-tires/tires/{result.Value!.Id}", result.Value) : Results.BadRequest(new { error = result.Error });
        }).WithName("FleetTires_CreateTire");

        fleetTiresGroup.MapPut("/tires/{id:int}", async (
            int id,
            CreateOrUpdateTirePayload payload,
            IFleetTireService service,
            CancellationToken ct) =>
        {
            var result = await service.CreateOrUpdateTireAsync(id, payload, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(new { error = result.Error });
        }).WithName("FleetTires_UpdateTire");

        fleetTiresGroup.MapGet("/assignments", async (
            [FromQuery] int? tireId,
            [FromQuery] int? unitId,
            [FromQuery] bool? activeOnly,
            IFleetTireService service,
            CancellationToken ct) =>
        {
            var assignments = await service.GetAssignmentsAsync(tireId, unitId, activeOnly, ct);
            return Results.Ok(assignments);
        }).WithName("FleetTires_GetAssignments");

        fleetTiresGroup.MapPost("/assignments/mount", async (
            AssignTirePayload payload,
            IFleetTireService service,
            CancellationToken ct) =>
        {
            var result = await service.MountTireAsync(payload, ct);
            return result.IsSuccess ? Results.Created($"/api/v1/fleet-tires/assignments/{result.Value!.Id}", result.Value) : Results.BadRequest(new { error = result.Error });
        }).WithName("FleetTires_MountTire");

        fleetTiresGroup.MapPost("/assignments/dismount", async (
            DismountTirePayload payload,
            IFleetTireService service,
            CancellationToken ct) =>
        {
            var result = await service.DismountTireAsync(payload, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(new { error = result.Error });
        }).WithName("FleetTires_DismountTire");

        fleetTiresGroup.MapGet("/inspections", async (
            [FromQuery] int? tireId,
            [FromQuery] int? unitId,
            [FromQuery] string? semaphoreStatus,
            IFleetTireService service,
            CancellationToken ct) =>
        {
            var inspections = await service.GetInspectionsAsync(tireId, unitId, semaphoreStatus, ct);
            return Results.Ok(inspections);
        }).WithName("FleetTires_GetInspections");

        fleetTiresGroup.MapPost("/inspections", async (
            RegisterInspectionPayload payload,
            IFleetTireService service,
            CancellationToken ct) =>
        {
            var result = await service.CreateInspectionAsync(payload, ct);
            return result.IsSuccess ? Results.Created($"/api/v1/fleet-tires/inspections/{result.Value!.Id}", result.Value) : Results.BadRequest(new { error = result.Error });
        }).WithName("FleetTires_RegisterInspection");

        fleetTiresGroup.MapGet("/retreads", async (
            [FromQuery] string? status,
            IFleetTireService service,
            CancellationToken ct) =>
        {
            var retreads = await service.GetRetreadOrdersAsync(status, ct);
            return Results.Ok(retreads);
        }).WithName("FleetTires_GetRetreads");

        fleetTiresGroup.MapPost("/retreads", async (
            CreateRetreadOrderPayload payload,
            IFleetTireService service,
            CancellationToken ct) =>
        {
            var result = await service.CreateRetreadOrderAsync(payload, ct);
            return result.IsSuccess ? Results.Created($"/api/v1/fleet-tires/retreads/{result.Value!.Id}", result.Value) : Results.BadRequest(new { error = result.Error });
        }).WithName("FleetTires_CreateRetreadOrder");

        fleetTiresGroup.MapPost("/retreads/{id:int}/receive", async (
            int id,
            [FromBody] ReceiveRetreadRequest req,
            IFleetTireService service,
            CancellationToken ct) =>
        {
            var result = await service.ReceiveRetreadOrderAsync(id, req.NewTreadDepthMm, req.PassedInspection, req.Remarks, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(new { error = result.Error });
        }).WithName("FleetTires_ReceiveRetread");

        fleetTiresGroup.MapGet("/scraps", async (
            IFleetTireService service,
            CancellationToken ct) =>
        {
            var scraps = await service.GetScrapRecordsAsync(ct);
            return Results.Ok(scraps);
        }).WithName("FleetTires_GetScraps");

        fleetTiresGroup.MapPost("/scraps", async (
            RegisterScrapPayload payload,
            IFleetTireService service,
            CancellationToken ct) =>
        {
            var result = await service.CreateScrapAsync(payload, ct);
            return result.IsSuccess ? Results.Created($"/api/v1/fleet-tires/scraps/{result.Value!.Id}", result.Value) : Results.BadRequest(new { error = result.Error });
        }).WithName("FleetTires_RegisterScrap");

        fleetTiresGroup.MapGet("/summary", async (
            IFleetTireService service,
            CancellationToken ct) =>
        {
            var summary = await service.GetSummaryAsync(ct);
            return Results.Ok(summary);
        }).WithName("FleetTires_GetSummary");

        fleetTiresGroup.MapPost("/units/{unitId:int}/rotate", async (
            int unitId,
            RotateUnitTiresPayload payload,
            ITenantContext tenantContext,
            IFleetTireService service,
            CancellationToken ct) =>
        {
            var adjustedPayload = payload with { UnitId = unitId };
            var result = await service.RotateUnitTiresAsync(adjustedPayload, tenantContext.CurrentUser ?? "SYSTEM", ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(new { error = result.Error });
        }).WithName("FleetTires_RotateUnitTires");

        fleetTiresGroup.MapPost("/units/{unitId:int}/update-depth", async (
            int unitId,
            UpdateUnitTireDepthPayload payload,
            ITenantContext tenantContext,
            IFleetTireService service,
            CancellationToken ct) =>
        {
            var adjustedPayload = payload with { UnitId = unitId };
            var result = await service.UpdateUnitTireDepthAsync(adjustedPayload, tenantContext.CurrentUser ?? "SYSTEM", ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(new { error = result.Error });
        }).WithName("FleetTires_UpdateUnitTireDepth");

        fleetTiresGroup.MapPost("/units/{unitId:int}/assign-spare", async (
            int unitId,
            AssignSpareTirePayload payload,
            ITenantContext tenantContext,
            IFleetTireService service,
            CancellationToken ct) =>
        {
            var adjustedPayload = payload with { UnitId = unitId };
            var result = await service.AssignSpareTireAsync(adjustedPayload, tenantContext.CurrentUser ?? "SYSTEM", ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(new { error = result.Error });
        }).WithName("FleetTires_AssignSpareTire");

        return app;
    }
}
