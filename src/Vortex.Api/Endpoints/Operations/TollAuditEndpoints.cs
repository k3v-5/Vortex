using System.Threading;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Routing;
using Vortex.Application.Dtos;
using Vortex.Application.Features.TollAudit;
using Vortex.Application.Interfaces;
using Vortex.Domain.Entities;

namespace Vortex.Api.Endpoints.Operations;

public static class TollAuditEndpoints
{
    public static IEndpointRouteBuilder MapTollAuditEndpoints(this IEndpointRouteBuilder app)
    {
        var tollAuditGroup = app.MapGroup("/api/v1/toll-audit").WithTags("TollAudit");

        tollAuditGroup.MapGet("/booths", async (ITollAuditService service, CancellationToken ct) =>
        {
            var result = await service.GetAllBoothsAsync(ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(result.Error);
        }).WithName("TollAudit_GetAllBooths");

        tollAuditGroup.MapGet("/booths/{id:int}", async (int id, ITollAuditService service, CancellationToken ct) =>
        {
            var result = await service.GetBoothByIdAsync(id, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.NotFound(result.Error);
        }).WithName("TollAudit_GetBoothById");

        tollAuditGroup.MapPost("/booths", async (CreateTollBoothCommand command, ITollAuditService service, CancellationToken ct) =>
        {
            var result = await service.CreateBoothAsync(command, ct);
            return result.IsSuccess ? Results.Created($"/api/v1/toll-audit/booths/{result.Value.Id}", result.Value) : Results.BadRequest(result.Error);
        }).WithName("TollAudit_CreateBooth");

        tollAuditGroup.MapPut("/booths/{id:int}", async (int id, UpdateTollBoothCommand command, ITollAuditService service, CancellationToken ct) =>
        {
            if (id != command.Id) return Results.BadRequest("El ID de la ruta no coincide con el cuerpo del comando.");
            var result = await service.UpdateBoothAsync(command, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(result.Error);
        }).WithName("TollAudit_UpdateBooth");

        tollAuditGroup.MapGet("/tags", async (ITollAuditService service, CancellationToken ct) =>
        {
            var result = await service.GetAllTagsAsync(ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(result.Error);
        }).WithName("TollAudit_GetAllTags");

        tollAuditGroup.MapPost("/tags", async (RegisterTollTagCommand command, ITollAuditService service, CancellationToken ct) =>
        {
            var result = await service.CreateTagAsync(command, ct);
            return result.IsSuccess ? Results.Created($"/api/v1/toll-audit/tags/{result.Value.Id}", result.Value) : Results.BadRequest(result.Error);
        }).WithName("TollAudit_RegisterTag");

        tollAuditGroup.MapGet("/vehicle-assignments", async (int? vehicleId, ITollAuditService service, CancellationToken ct) =>
        {
            var result = await service.GetVehicleTagAssignmentsAsync(vehicleId, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(result.Error);
        }).WithName("TollAudit_GetVehicleAssignments");

        tollAuditGroup.MapPost("/vehicle-assignments", async (AssignTagToVehicleCommand command, ITollAuditService service, CancellationToken ct) =>
        {
            var result = await service.AssignTagToVehicleAsync(command, ct);
            return result.IsSuccess ? Results.Created($"/api/v1/toll-audit/vehicle-assignments/{result.Value.Id}", result.Value) : Results.BadRequest(result.Error);
        }).WithName("TollAudit_AssignTagToVehicle");

        tollAuditGroup.MapPost("/crossings/import", async (ImportTollCrossingsCommand command, ITollAuditService service, CancellationToken ct) =>
        {
            var result = await service.ImportCrossingsAsync(command, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(result.Error);
        }).WithName("TollAudit_ImportCrossings");

        tollAuditGroup.MapGet("/crossings", async (TollCrossingStatus? status, string? economicNumber, ITollAuditService service, CancellationToken ct) =>
        {
            var result = await service.GetCrossingsAsync(status, economicNumber, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(result.Error);
        }).WithName("TollAudit_GetCrossings");

        tollAuditGroup.MapPost("/crossings/reconcile", async (ReconcileTollCrossingCommand command, ITollAuditService service, CancellationToken ct) =>
        {
            var result = await service.ReconcileCrossingAsync(command, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(result.Error);
        }).WithName("TollAudit_ReconcileCrossing");

        tollAuditGroup.MapGet("/discrepancies", async (TollDiscrepancyResolution? resolution, ITollAuditService service, CancellationToken ct) =>
        {
            var result = await service.GetDiscrepanciesAsync(resolution, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(result.Error);
        }).WithName("TollAudit_GetDiscrepancies");

        tollAuditGroup.MapPost("/discrepancies/resolve", async (ResolveDiscrepancyCommand command, ITollAuditService service, CancellationToken ct) =>
        {
            var result = await service.ResolveDiscrepancyAsync(command, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(result.Error);
        }).WithName("TollAudit_ResolveDiscrepancy");

        tollAuditGroup.MapGet("/statements", async (ITollAuditService service, CancellationToken ct) =>
        {
            var result = await service.GetStatementsAsync(ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(result.Error);
        }).WithName("TollAudit_GetStatements");

        tollAuditGroup.MapPost("/statements", async (CreateConcessionaireStatementCommand command, ITollAuditService service, CancellationToken ct) =>
        {
            var result = await service.CreateStatementAsync(command, ct);
            return result.IsSuccess ? Results.Created($"/api/v1/toll-audit/statements/{result.Value.Id}", result.Value) : Results.BadRequest(result.Error);
        }).WithName("TollAudit_CreateStatement");

        tollAuditGroup.MapPost("/statements/reconcile", async (ReconcileStatementWithInvoiceCommand command, ITollAuditService service, CancellationToken ct) =>
        {
            var result = await service.ReconcileStatementAsync(command, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(result.Error);
        }).WithName("TollAudit_ReconcileStatement");

        tollAuditGroup.MapGet("/kpis", async (ITollAuditService service, CancellationToken ct) =>
        {
            var result = await service.GetKpisAsync(ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(result.Error);
        }).WithName("TollAudit_GetKpis");

        return app;
    }
}
