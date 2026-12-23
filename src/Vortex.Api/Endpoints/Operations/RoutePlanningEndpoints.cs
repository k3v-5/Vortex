using System.Threading;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Routing;
using Vortex.Application.Dtos;
using Vortex.Application.Features.RoutePlanning;
using Vortex.Application.Interfaces;

namespace Vortex.Api.Endpoints.Operations;

public static class RoutePlanningEndpoints
{
    public static IEndpointRouteBuilder MapRoutePlanningEndpoints(this IEndpointRouteBuilder app)
    {
        var routePlanningGroup = app.MapGroup("/api/v1/route-planning").WithTags("RoutePlanning");

        routePlanningGroup.MapGet("/routes", async (IRoutePlanningService service, CancellationToken ct) =>
        {
            var result = await service.GetAllRoutesAsync(ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(result.Error);
        }).WithName("RoutePlanning_GetAllRoutes");

        routePlanningGroup.MapGet("/routes/{id:int}", async (int id, IRoutePlanningService service, CancellationToken ct) =>
        {
            var result = await service.GetRouteByIdAsync(id, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.NotFound(result.Error);
        }).WithName("RoutePlanning_GetRouteById");

        routePlanningGroup.MapPost("/routes", async (CreateMasterRouteCommand command, IRoutePlanningService service, CancellationToken ct) =>
        {
            var result = await service.CreateRouteAsync(command, ct);
            return result.IsSuccess ? Results.Created($"/api/v1/route-planning/routes/{result.Value.Id}", result.Value) : Results.BadRequest(result.Error);
        }).WithName("RoutePlanning_CreateRoute");

        routePlanningGroup.MapPut("/routes/{id:int}", async (int id, UpdateMasterRouteCommand command, IRoutePlanningService service, CancellationToken ct) =>
        {
            if (id != command.Id) return Results.BadRequest("El ID de la ruta no coincide con el cuerpo del comando.");
            var result = await service.UpdateRouteAsync(command, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(result.Error);
        }).WithName("RoutePlanning_UpdateRoute");

        routePlanningGroup.MapPost("/routes/{id:int}/approve", async (int id, ApproveRouteCommand command, IRoutePlanningService service, CancellationToken ct) =>
        {
            if (id != command.RouteId) return Results.BadRequest("El ID de la ruta no coincide con el cuerpo del comando.");
            var result = await service.ApproveRouteAsync(command, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(result.Error);
        }).WithName("RoutePlanning_ApproveRoute");

        routePlanningGroup.MapGet("/legs", async (IRoutePlanningService service, CancellationToken ct) =>
        {
            var result = await service.GetAllLegsAsync(ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(result.Error);
        }).WithName("RoutePlanning_GetAllLegs");

        routePlanningGroup.MapGet("/legs/{id:int}", async (int id, IRoutePlanningService service, CancellationToken ct) =>
        {
            var result = await service.GetLegByIdAsync(id, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.NotFound(result.Error);
        }).WithName("RoutePlanning_GetLegById");

        routePlanningGroup.MapPost("/legs", async (CreateRouteLegCommand command, IRoutePlanningService service, CancellationToken ct) =>
        {
            var result = await service.CreateLegAsync(command, ct);
            return result.IsSuccess ? Results.Created($"/api/v1/route-planning/legs/{result.Value.Id}", result.Value) : Results.BadRequest(result.Error);
        }).WithName("RoutePlanning_CreateLeg");

        routePlanningGroup.MapPut("/legs/{id:int}", async (int id, UpdateRouteLegCommand command, IRoutePlanningService service, CancellationToken ct) =>
        {
            if (id != command.Id) return Results.BadRequest("El ID del tramo no coincide.");
            var result = await service.UpdateLegAsync(command, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(result.Error);
        }).WithName("RoutePlanning_UpdateLeg");

        routePlanningGroup.MapGet("/routes/{routeId:int}/legs-sequence", async (int routeId, IRoutePlanningService service, CancellationToken ct) =>
        {
            var result = await service.GetRouteLegsSequenceAsync(routeId, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(result.Error);
        }).WithName("RoutePlanning_GetRouteLegsSequence");

        routePlanningGroup.MapPost("/routes/{routeId:int}/legs-sequence", async (int routeId, ConfigureRouteLegsSequenceCommand command, IRoutePlanningService service, CancellationToken ct) =>
        {
            if (routeId != command.MasterRouteId) return Results.BadRequest("El ID de ruta no coincide con la secuencia.");
            var result = await service.ConfigureRouteLegsSequenceAsync(command, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(result.Error);
        }).WithName("RoutePlanning_ConfigureRouteLegsSequence");

        routePlanningGroup.MapGet("/client-commercial-routes", async (int? customerId, IRoutePlanningService service, CancellationToken ct) =>
        {
            var result = await service.GetClientCommercialRoutesAsync(customerId, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(result.Error);
        }).WithName("RoutePlanning_GetClientCommercialRoutes");

        routePlanningGroup.MapPost("/client-commercial-routes", async (CreateClientCommercialRouteCommand command, IRoutePlanningService service, CancellationToken ct) =>
        {
            var result = await service.CreateClientCommercialRouteAsync(command, ct);
            return result.IsSuccess ? Results.Created($"/api/v1/route-planning/client-commercial-routes/{result.Value.Id}", result.Value) : Results.BadRequest(result.Error);
        }).WithName("RoutePlanning_CreateClientCommercialRoute");

        routePlanningGroup.MapPut("/client-commercial-routes/{id:int}", async (int id, UpdateClientCommercialRouteCommand command, IRoutePlanningService service, CancellationToken ct) =>
        {
            if (id != command.Id) return Results.BadRequest("El ID del convenio no coincide.");
            var result = await service.UpdateClientCommercialRouteAsync(command, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(result.Error);
        }).WithName("RoutePlanning_UpdateClientCommercialRoute");

        routePlanningGroup.MapGet("/routes/{routeId:int}/parameters", async (int routeId, IRoutePlanningService service, CancellationToken ct) =>
        {
            var result = await service.GetRouteParametersAsync(routeId, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(result.Error);
        }).WithName("RoutePlanning_GetRouteParameters");

        routePlanningGroup.MapPost("/routes/{routeId:int}/parameters", async (int routeId, SaveRouteOperationalParametersCommand command, IRoutePlanningService service, CancellationToken ct) =>
        {
            if (routeId != command.MasterRouteId) return Results.BadRequest("El ID de ruta no coincide.");
            var result = await service.UpdateRouteParametersAsync(command, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(result.Error);
        }).WithName("RoutePlanning_SaveRouteParameters");

        routePlanningGroup.MapGet("/leg-execution-logs", async (int? tripAssignmentId, IRoutePlanningService service, CancellationToken ct) =>
        {
            var result = await service.GetLegExecutionLogsAsync(tripAssignmentId, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(result.Error);
        }).WithName("RoutePlanning_GetLegExecutionLogs");

        routePlanningGroup.MapPost("/leg-execution-logs", async (RecordRouteLegExecutionCommand command, IRoutePlanningService service, CancellationToken ct) =>
        {
            var result = await service.CreateLegExecutionAsync(command, ct);
            return result.IsSuccess ? Results.Created($"/api/v1/route-planning/leg-execution-logs/{result.Value.Id}", result.Value) : Results.BadRequest(result.Error);
        }).WithName("RoutePlanning_RecordLegExecution");

        routePlanningGroup.MapGet("/kpis", async (IRoutePlanningService service, CancellationToken ct) =>
        {
            var result = await service.GetKpisAsync(ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(result.Error);
        }).WithName("RoutePlanning_GetKpis");

        RoutePlanningEndpointsD0188LegacyParity.MapRouteParametersLegacyParity(routePlanningGroup);
        RoutePlanningEndpointsRoutesLegacyParity.MapRoutesLegacyParity(routePlanningGroup);
        RoutePlanningEndpointsClientTariffsLegacyParity.MapClientTariffsLegacyParity(routePlanningGroup);
        RoutePlanningEndpointsD01110RouteLegsLegacyParity.MapRouteLegsCompleteLegacyParity(routePlanningGroup);

        return app;
    }
}
