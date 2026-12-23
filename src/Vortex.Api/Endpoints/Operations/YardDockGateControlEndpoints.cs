namespace Vortex.Api.Endpoints.Operations;

using Microsoft.AspNetCore.Mvc;
using Vortex.Application.Features.YardDockGateControl.Dtos;
using Vortex.Application.Features.YardDockGateControl.Services;

public static class YardDockGateControlEndpoints
{
    public static IEndpointRouteBuilder MapYardDockGateControlEndpoints(this IEndpointRouteBuilder app)
    {
        var yardControlGroup = app.MapGroup("/api/v1/yard-control").WithTags("YardDockGateControl - Control de Patios, Rampas, Casetas y Sellos");

        yardControlGroup.MapPost("/locations", async (
            [FromBody] CreateYardLocationPayload payload,
            IYardDockGateControlService service,
            CancellationToken ct) =>
        {
            var result = await service.CreateYardLocationAsync(payload, ct);
            return result.IsSuccess ? Results.Created($"/api/v1/yard-control/locations/{result.Value!.Id}", result.Value) : Results.BadRequest(new { error = result.Error });
        }).WithName("YardControl_CreateLocation");

        yardControlGroup.MapGet("/locations", async (
            IYardDockGateControlService service,
            CancellationToken ct) =>
        {
            var result = await service.GetYardLocationsAsync(ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(new { error = result.Error });
        }).WithName("YardControl_GetLocations");

        yardControlGroup.MapPost("/docks", async (
            [FromBody] ConfigureDockBayPayload payload,
            IYardDockGateControlService service,
            CancellationToken ct) =>
        {
            var result = await service.ConfigureDockBayAsync(payload, ct);
            return result.IsSuccess ? Results.Created($"/api/v1/yard-control/docks/{result.Value!.Id}", result.Value) : Results.BadRequest(new { error = result.Error });
        }).WithName("YardControl_ConfigureDockBay");

        yardControlGroup.MapGet("/docks/{yardLocationId:int}", async (
            int yardLocationId,
            IYardDockGateControlService service,
            CancellationToken ct) =>
        {
            var result = await service.GetDockBaysAsync(yardLocationId, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(new { error = result.Error });
        }).WithName("YardControl_GetDockBays");

        yardControlGroup.MapPost("/gate/access", async (
            [FromBody] RegisterGateAccessPayload payload,
            IYardDockGateControlService service,
            CancellationToken ct) =>
        {
            var result = await service.CreateGateAccessAsync(payload, ct);
            return result.IsSuccess ? Results.Created($"/api/v1/yard-control/gate/access/{result.Value!.Id}", result.Value) : Results.BadRequest(new { error = result.Error });
        }).WithName("YardControl_RegisterGateAccess");

        yardControlGroup.MapGet("/gate/access", async (
            [FromQuery] int? yardLocationId,
            [FromQuery] int? limit,
            IYardDockGateControlService service,
            CancellationToken ct) =>
        {
            var result = await service.GetGateAccessLogsAsync(yardLocationId, limit ?? 50, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(new { error = result.Error });
        }).WithName("YardControl_GetGateAccessLogs");

        yardControlGroup.MapPost("/seals", async (
            [FromBody] RegisterSecuritySealInspectionPayload payload,
            IYardDockGateControlService service,
            CancellationToken ct) =>
        {
            var result = await service.CreateSecuritySealInspectionAsync(payload, ct);
            return result.IsSuccess ? Results.Created($"/api/v1/yard-control/seals/{result.Value!.Id}", result.Value) : Results.BadRequest(new { error = result.Error });
        }).WithName("YardControl_RegisterSecuritySeal");

        yardControlGroup.MapPost("/seals/{sealId:int}/audit", async (
            int sealId,
            [FromBody] AuditSealRequest request,
            IYardDockGateControlService service,
            CancellationToken ct) =>
        {
            var result = await service.AuditSecuritySealByMesaControlAsync(sealId, request.AuditorName, request.Notes, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(new { error = result.Error });
        }).WithName("YardControl_AuditSecuritySeal");

        yardControlGroup.MapGet("/seals", async (
            [FromQuery] int? gateAccessLogId,
            IYardDockGateControlService service,
            CancellationToken ct) =>
        {
            var result = await service.GetSecuritySealInspectionsAsync(gateAccessLogId, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(new { error = result.Error });
        }).WithName("YardControl_GetSecuritySeals");

        yardControlGroup.MapPost("/maneuvers", async (
            [FromBody] CreateYardManeuverPayload payload,
            IYardDockGateControlService service,
            CancellationToken ct) =>
        {
            var result = await service.CreateYardManeuverAsync(payload, ct);
            return result.IsSuccess ? Results.Created($"/api/v1/yard-control/maneuvers/{result.Value!.Id}", result.Value) : Results.BadRequest(new { error = result.Error });
        }).WithName("YardControl_CreateManeuver");

        yardControlGroup.MapPut("/maneuvers/{maneuverId:int}/status", async (
            int maneuverId,
            [FromBody] UpdateManeuverStatusPayload payload,
            IYardDockGateControlService service,
            CancellationToken ct) =>
        {
            if (maneuverId != payload.ManeuverId)
            {
                return Results.BadRequest(new { error = "El ID de la ruta no coincide con el payload." });
            }
            var result = await service.UpdateManeuverStatusAsync(payload, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(new { error = result.Error });
        }).WithName("YardControl_UpdateManeuverStatus");

        yardControlGroup.MapGet("/maneuvers", async (
            [FromQuery] int? yardLocationId,
            IYardDockGateControlService service,
            CancellationToken ct) =>
        {
            var result = await service.GetYardManeuversAsync(yardLocationId, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(new { error = result.Error });
        }).WithName("YardControl_GetManeuvers");

        yardControlGroup.MapPost("/demurrage", async (
            [FromBody] RecordDockDemurragePayload payload,
            IYardDockGateControlService service,
            CancellationToken ct) =>
        {
            var result = await service.CreateDockDemurrageAsync(payload, ct);
            return result.IsSuccess ? Results.Created($"/api/v1/yard-control/demurrage/{result.Value!.Id}", result.Value) : Results.BadRequest(new { error = result.Error });
        }).WithName("YardControl_RecordDemurrage");

        yardControlGroup.MapGet("/demurrage", async (
            [FromQuery] int? yardDockBayId,
            IYardDockGateControlService service,
            CancellationToken ct) =>
        {
            var result = await service.GetDockDemurrageRecordsAsync(yardDockBayId, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(new { error = result.Error });
        }).WithName("YardControl_GetDemurrageRecords");

        yardControlGroup.MapPost("/tool-inspections", async (
            [FromBody] RegisterEquipmentToolInspectionPayload payload,
            IYardDockGateControlService service,
            CancellationToken ct) =>
        {
            var result = await service.CreateEquipmentToolInspectionAsync(payload, ct);
            return result.IsSuccess ? Results.Created($"/api/v1/yard-control/tool-inspections/{result.Value!.Id}", result.Value) : Results.BadRequest(new { error = result.Error });
        }).WithName("YardControl_RegisterToolInspection");

        yardControlGroup.MapGet("/tool-inspections", async (
            [FromQuery] string? unitEconomicNumber,
            IYardDockGateControlService service,
            CancellationToken ct) =>
        {
            var result = await service.GetEquipmentToolInspectionsAsync(unitEconomicNumber, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(new { error = result.Error });
        }).WithName("YardControl_GetToolInspections");

        yardControlGroup.MapGet("/summary", async (
            [FromQuery] int? yardLocationId,
            IYardDockGateControlService service,
            CancellationToken ct) =>
        {
            var result = await service.GetYardControlSummaryAsync(yardLocationId, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(new { error = result.Error });
        }).WithName("YardControl_GetSummary");

        return app;
    }
}
