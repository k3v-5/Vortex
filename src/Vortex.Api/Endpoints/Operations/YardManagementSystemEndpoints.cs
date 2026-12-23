using System;
using System.Threading;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Routing;
using YardMgmt = Vortex.Application.Features.YardManagement;

namespace Vortex.Api.Endpoints.Operations;

public static class YardManagementSystemEndpoints
{
    public static IEndpointRouteBuilder MapYardManagementSystemEndpoints(this IEndpointRouteBuilder app)
    {
        var yardMgmtGroup = app.MapGroup("/api/v1/yard-management-system").WithTags("YardManagementSystem");

        yardMgmtGroup.MapGet("/yards", async (YardMgmt.IYardManagementService service, CancellationToken ct) =>
        {
            var result = await service.GetAllYardsAsync(ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(result.Error);
        }).WithName("Yard_GetAllYards");

        yardMgmtGroup.MapGet("/yards/{id:int}", async (int id, YardMgmt.IYardManagementService service, CancellationToken ct) =>
        {
            var result = await service.GetYardByIdAsync(id, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.NotFound(result.Error);
        }).WithName("Yard_GetYardById");

        yardMgmtGroup.MapPost("/yards", async (YardMgmt.CreateYardFacilityCommand command, YardMgmt.IYardManagementService service, CancellationToken ct) =>
        {
            var result = await service.CreateYardAsync(command, ct);
            return result.IsSuccess ? Results.Created($"/api/v1/yard-management-system/yards/{result.Value.Id}", result.Value) : Results.BadRequest(result.Error);
        }).WithName("Yard_CreateYard");

        yardMgmtGroup.MapPut("/yards/{id:int}", async (int id, YardMgmt.UpdateYardFacilityCommand command, YardMgmt.IYardManagementService service, CancellationToken ct) =>
        {
            if (id != command.Id) return Results.BadRequest("El ID del patio no coincide.");
            var result = await service.UpdateYardAsync(command, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(result.Error);
        }).WithName("Yard_UpdateYard");

        yardMgmtGroup.MapGet("/check-ins", async (int? yardId, YardMgmt.IYardManagementService service, CancellationToken ct) =>
        {
            var result = await service.GetCheckInsAsync(yardId, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(result.Error);
        }).WithName("Yard_GetCheckIns");

        yardMgmtGroup.MapPost("/check-ins", async (YardMgmt.RegisterGatePassCommand command, YardMgmt.IYardManagementService service, CancellationToken ct) =>
        {
            var result = await service.CreateGatePassAsync(command, ct);
            return result.IsSuccess ? Results.Created($"/api/v1/yard-management-system/check-ins/{result.Value.Id}", result.Value) : Results.BadRequest(result.Error);
        }).WithName("Yard_RegisterGatePass");

        yardMgmtGroup.MapGet("/shunt-movements", async (int? yardId, YardMgmt.IYardManagementService service, CancellationToken ct) =>
        {
            var result = await service.GetShuntMovementsAsync(yardId, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(result.Error);
        }).WithName("Yard_GetShuntMovements");

        yardMgmtGroup.MapPost("/shunt-movements", async (YardMgmt.CreateShuntMovementCommand command, YardMgmt.IYardManagementService service, CancellationToken ct) =>
        {
            var result = await service.CreateShuntMovementAsync(command, ct);
            return result.IsSuccess ? Results.Created($"/api/v1/yard-management-system/shunt-movements/{result.Value.Id}", result.Value) : Results.BadRequest(result.Error);
        }).WithName("Yard_CreateShuntMovement");

        yardMgmtGroup.MapPost("/shunt-movements/{id:int}/complete", async (int id, YardMgmt.CompleteShuntMovementCommand command, YardMgmt.IYardManagementService service, CancellationToken ct) =>
        {
            if (id != command.Id) return Results.BadRequest("El ID de maniobra no coincide.");
            var result = await service.CompleteShuntMovementAsync(command, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(result.Error);
        }).WithName("Yard_CompleteShuntMovement");

        yardMgmtGroup.MapGet("/movement-trackings", async (int? shuntMovementId, YardMgmt.IYardManagementService service, CancellationToken ct) =>
        {
            var result = await service.GetMovementTrackingsAsync(shuntMovementId, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(result.Error);
        }).WithName("Yard_GetMovementTrackings");

        yardMgmtGroup.MapPost("/movement-trackings", async (YardMgmt.RecordMovementTrackingCommand command, YardMgmt.IYardManagementService service, CancellationToken ct) =>
        {
            var result = await service.CreateMovementTrackingAsync(command, ct);
            return result.IsSuccess ? Results.Created($"/api/v1/yard-management-system/movement-trackings/{result.Value.Id}", result.Value) : Results.BadRequest(result.Error);
        }).WithName("Yard_RecordMovementTracking");

        yardMgmtGroup.MapGet("/parking-slots", async (int yardId, YardMgmt.IYardManagementService service, CancellationToken ct) =>
        {
            var result = await service.GetParkingSlotsAsync(yardId, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(result.Error);
        }).WithName("Yard_GetParkingSlots");

        yardMgmtGroup.MapPost("/parking-slots/assign", async (YardMgmt.AssignParkingSlotCommand command, YardMgmt.IYardManagementService service, CancellationToken ct) =>
        {
            var result = await service.AssignParkingSlotAsync(command, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(result.Error);
        }).WithName("Yard_AssignParkingSlot");

        yardMgmtGroup.MapPost("/parking-slots/release", async (YardMgmt.ReleaseParkingSlotCommand command, YardMgmt.IYardManagementService service, CancellationToken ct) =>
        {
            var result = await service.ReleaseParkingSlotAsync(command, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(result.Error);
        }).WithName("Yard_ReleaseParkingSlot");

        yardMgmtGroup.MapGet("/demurrage-tariffs", async (int? yardId, YardMgmt.IYardManagementService service, CancellationToken ct) =>
        {
            var result = await service.GetDemurrageTariffsAsync(yardId, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(result.Error);
        }).WithName("Yard_GetDemurrageTariffs");

        yardMgmtGroup.MapPost("/demurrage-tariffs", async (YardMgmt.SaveYardDemurrageTariffCommand command, YardMgmt.IYardManagementService service, CancellationToken ct) =>
        {
            var result = await service.UpdateDemurrageTariffAsync(command, ct);
            return result.IsSuccess ? Results.Created($"/api/v1/yard-management-system/demurrage-tariffs/{result.Value.Id}", result.Value) : Results.BadRequest(result.Error);
        }).WithName("Yard_SaveDemurrageTariff");

        yardMgmtGroup.MapGet("/demurrage/calculate", async (int yardId, int customerId, string equipmentNumber, DateTime arrivalUtc, DateTime departureUtc, YardMgmt.IYardManagementService service, CancellationToken ct) =>
        {
            var result = await service.CalculateDemurrageAsync(yardId, customerId, equipmentNumber, arrivalUtc, departureUtc, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(result.Error);
        }).WithName("Yard_CalculateDemurrage");

        yardMgmtGroup.MapGet("/kpis", async (YardMgmt.IYardManagementService service, CancellationToken ct) =>
        {
            var result = await service.GetKpisAsync(ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(result.Error);
        }).WithName("Yard_GetKpis");

        YardManagementSystemEndpointsD0188LegacyParity.MapPatiosLegacyParity(yardMgmtGroup);

        return app;
    }
}
