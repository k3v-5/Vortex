using System.Threading;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Routing;
using Vortex.Application.Dtos;
using Vortex.Application.Interfaces;

namespace Vortex.Api.Endpoints.Operations;

public static partial class YardOperationsEndpoints
{
    public static IEndpointRouteBuilder MapYardOperationsEndpoints(this IEndpointRouteBuilder app)
    {
        var yardOpsGroup = app.MapGroup("/api/v1/yard-operations").WithTags("YardOperations");

        yardOpsGroup.MapGet("/dashboard-summary", async (
            int? yardLocationId,
            int? companyId,
            IYardOperationsService service,
            CancellationToken ct) =>
        {
            var summary = await service.GetDashboardSummaryAsync(yardLocationId, companyId, ct);
            return Results.Ok(summary);
        }).WithName("GetYardOpsDashboardSummary");

        yardOpsGroup.MapGet("/terminals", async (
            int? companyId,
            string? status,
            IYardOperationsService service,
            CancellationToken ct) =>
        {
            var list = await service.GetYardLocationsAsync(companyId, status, ct);
            return Results.Ok(list);
        }).WithName("GetYardOpsTerminals");

        yardOpsGroup.MapGet("/terminals/{id:int}", async (
            int id,
            int? companyId,
            IYardOperationsService service,
            CancellationToken ct) =>
        {
            var yard = await service.GetYardLocationByIdAsync(id, companyId, ct);
            return yard != null ? Results.Ok(yard) : Results.NotFound(new { message = $"Patio logístico #{id} no encontrado." });
        }).WithName("GetYardOpsTerminalById");

        yardOpsGroup.MapPost("/terminals", async (
            CreateYardBayTerminalDto dto,
            int? companyId,
            IYardOperationsService service,
            CancellationToken ct) =>
        {
            var created = await service.CreateYardLocationAsync(dto, companyId, ct);
            return Results.Created($"/api/v1/yard-operations/terminals/{created.Id}", created);
        }).WithName("CreateYardOpsTerminal");

        yardOpsGroup.MapPut("/terminals/{id:int}", async (
            int id,
            UpdateYardBayTerminalDto dto,
            int? companyId,
            IYardOperationsService service,
            CancellationToken ct) =>
        {
            var updated = await service.UpdateYardLocationAsync(id, dto, companyId, ct);
            return Results.Ok(updated);
        }).WithName("UpdateYardOpsTerminal");

        yardOpsGroup.MapGet("/slots", async (
            int yardLocationId,
            int? companyId,
            string? slotType,
            string? occupancyStatus,
            IYardOperationsService service,
            CancellationToken ct) =>
        {
            var slots = await service.GetYardBaySlotsAsync(yardLocationId, companyId, slotType, occupancyStatus, ct);
            return Results.Ok(slots);
        }).WithName("GetYardOpsSlots");

        yardOpsGroup.MapGet("/slots/{id:int}", async (
            int id,
            int? companyId,
            IYardOperationsService service,
            CancellationToken ct) =>
        {
            var slot = await service.GetYardBaySlotByIdAsync(id, companyId, ct);
            return slot != null ? Results.Ok(slot) : Results.NotFound(new { message = $"Bahía/cajón #{id} no encontrado." });
        }).WithName("GetYardOpsSlotById");

        yardOpsGroup.MapPost("/slots", async (
            CreateYardBaySlotDto dto,
            int? companyId,
            IYardOperationsService service,
            CancellationToken ct) =>
        {
            var created = await service.CreateYardBaySlotAsync(dto, companyId, ct);
            return Results.Created($"/api/v1/yard-operations/slots/{created.Id}", created);
        }).WithName("CreateYardOpsSlot");

        yardOpsGroup.MapPut("/slots/{id:int}", async (
            int id,
            UpdateYardBaySlotDto dto,
            int? companyId,
            IYardOperationsService service,
            CancellationToken ct) =>
        {
            var updated = await service.UpdateYardBaySlotAsync(id, dto, companyId, ct);
            return Results.Ok(updated);
        }).WithName("UpdateYardOpsSlot");

        yardOpsGroup.MapPost("/slots/{id:int}/assign", async (
            int id,
            AssignSlotOccupantDto dto,
            int? companyId,
            IYardOperationsService service,
            CancellationToken ct) =>
        {
            var updated = await service.AssignSlotOccupantAsync(id, dto, companyId, ct);
            return Results.Ok(updated);
        }).WithName("AssignYardOpsSlot");

        yardOpsGroup.MapPost("/slots/{id:int}/release", async (
            int id,
            int? companyId,
            IYardOperationsService service,
            CancellationToken ct) =>
        {
            var updated = await service.ReleaseSlotAsync(id, companyId, ct);
            return Results.Ok(updated);
        }).WithName("ReleaseYardOpsSlot");

        yardOpsGroup.MapGet("/gate-accesses", async (
            int? yardLocationId,
            int? companyId,
            string? accessType,
            IYardOperationsService service,
            CancellationToken ct) =>
        {
            var list = await service.GetGateAccessesAsync(yardLocationId, companyId, accessType, ct);
            return Results.Ok(list);
        }).WithName("GetYardOpsGateAccesses");

        yardOpsGroup.MapGet("/gate-accesses/{id:int}", async (
            int id,
            int? companyId,
            IYardOperationsService service,
            CancellationToken ct) =>
        {
            var gate = await service.GetGateAccessByIdAsync(id, companyId, ct);
            return gate != null ? Results.Ok(gate) : Results.NotFound(new { message = $"Registro de acceso #{id} no encontrado." });
        }).WithName("GetYardOpsGateAccessById");

        yardOpsGroup.MapPost("/gate-accesses", async (
            CreateYardGateAccessDto dto,
            int? companyId,
            IYardOperationsService service,
            CancellationToken ct) =>
        {
            var created = await service.CreateGateAccessAsync(dto, companyId, ct);
            return Results.Created($"/api/v1/yard-operations/gate-accesses/{created.Id}", created);
        }).WithName("CreateYardOpsGateAccess");

        yardOpsGroup.MapGet("/movements", async (
            int? yardLocationId,
            int? companyId,
            string? status,
            IYardOperationsService service,
            CancellationToken ct) =>
        {
            var list = await service.GetMovementOrdersAsync(yardLocationId, companyId, status, ct);
            return Results.Ok(list);
        }).WithName("GetYardOpsMovements");

        yardOpsGroup.MapGet("/movements/{id:int}", async (
            int id,
            int? companyId,
            IYardOperationsService service,
            CancellationToken ct) =>
        {
            var move = await service.GetMovementOrderByIdAsync(id, companyId, ct);
            return move != null ? Results.Ok(move) : Results.NotFound(new { message = $"Orden de movimiento #{id} no encontrada." });
        }).WithName("GetYardOpsMovementById");

        yardOpsGroup.MapPost("/movements", async (
            CreateYardMovementOrderDto dto,
            int? companyId,
            IYardOperationsService service,
            CancellationToken ct) =>
        {
            var created = await service.CreateMovementOrderAsync(dto, companyId, ct);
            return Results.Created($"/api/v1/yard-operations/movements/{created.Id}", created);
        }).WithName("CreateYardOpsMovement");

        yardOpsGroup.MapPost("/movements/{id:int}/start", async (
            int id,
            StartMovementOrderDto dto,
            int? companyId,
            IYardOperationsService service,
            CancellationToken ct) =>
        {
            var started = await service.StartMovementOrderAsync(id, dto, companyId, ct);
            return Results.Ok(started);
        }).WithName("StartYardOpsMovement");

        yardOpsGroup.MapPost("/movements/{id:int}/complete", async (
            int id,
            CompleteMovementOrderDto dto,
            int? companyId,
            IYardOperationsService service,
            CancellationToken ct) =>
        {
            var completed = await service.CompleteMovementOrderAsync(id, dto, companyId, ct);
            return Results.Ok(completed);
        }).WithName("CompleteYardOpsMovement");

        yardOpsGroup.MapPost("/movements/{id:int}/cancel", async (
            int id,
            string? reason,
            int? companyId,
            IYardOperationsService service,
            CancellationToken ct) =>
        {
            var canceled = await service.CancelMovementOrderAsync(id, reason, companyId, ct);
            return Results.Ok(canceled);
        }).WithName("CancelYardOpsMovement");

        yardOpsGroup.MapGet("/rates", async (
            int? companyId,
            string? status,
            IYardOperationsService service,
            CancellationToken ct) =>
        {
            var rates = await service.GetManeuverRatesAsync(companyId, status, ct);
            return Results.Ok(rates);
        }).WithName("GetYardOpsRates");

        yardOpsGroup.MapPost("/rates", async (
            CreateYardManeuverRateDto dto,
            int? companyId,
            IYardOperationsService service,
            CancellationToken ct) =>
        {
            var created = await service.CreateManeuverRateAsync(dto, companyId, ct);
            return Results.Created($"/api/v1/yard-operations/rates/{created.Id}", created);
        }).WithName("CreateYardOpsRate");

        MapWave01YardMovementsReportLegacyParity(yardOpsGroup);
        MapWave03TrackingAndServicesLegacyParity(yardOpsGroup);

        return app;
    }
}
