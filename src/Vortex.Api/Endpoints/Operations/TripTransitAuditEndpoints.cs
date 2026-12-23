using System.Threading;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Routing;
using Vortex.Application.Dtos;
using Vortex.Application.Interfaces;
using Vortex.Application.Tenancy;

namespace Vortex.Api.Endpoints.Operations;

public static partial class TripTransitAuditEndpoints
{
    public static IEndpointRouteBuilder MapTripTransitAuditEndpoints(this IEndpointRouteBuilder app)
    {
        var tripTransitAuditGroup = app.MapGroup("/api/v1/trip-transit-audit").WithTags("Trip In-Transit Audit");

        tripTransitAuditGroup.MapGet("/summary", async (int? companyId, ITenantContext tenantContext, ITripInTransitAuditService service, CancellationToken ct) =>
        {
            var result = await service.GetTransitSummaryAsync(ResolveCompanyId(companyId, tenantContext), ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(new { error = result.Error });
        }).WithName("TripTransitAudit_GetSummary");

        tripTransitAuditGroup.MapGet("/modifications", async (int? companyId, int? tripAssignmentId, string? status, ITenantContext tenantContext, ITripInTransitAuditService service, CancellationToken ct) =>
        {
            var result = await service.GetModificationsAsync(ResolveCompanyId(companyId, tenantContext), tripAssignmentId, status, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(new { error = result.Error });
        }).WithName("TripTransitAudit_GetModifications");

        tripTransitAuditGroup.MapPost("/modifications/request", async (CreateTripInTransitModificationRequest request, string? user, ITenantContext tenantContext, ITripInTransitAuditService service, CancellationToken ct) =>
        {
            var currentUser = !string.IsNullOrWhiteSpace(user) ? user : "Dispatcher";
            var result = await service.RequestTripModificationAsync(request, currentUser, ct);
            return result.IsSuccess 
                ? Results.Created($"/api/v1/trip-transit-audit/modifications/{result.Value!.Id}", result.Value) 
                : Results.BadRequest(new { error = result.Error });
        }).WithName("TripTransitAudit_RequestModification");

        tripTransitAuditGroup.MapPost("/modifications/authorize", async (AuthorizeTripModificationRequest request, ITenantContext tenantContext, ITripInTransitAuditService service, CancellationToken ct) =>
        {
            var result = await service.AuthorizeTripModificationAsync(request, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(new { error = result.Error });
        }).WithName("TripTransitAudit_AuthorizeModification");

        tripTransitAuditGroup.MapPost("/trips/reopen", async (ReopenTripRequest request, int? companyId, ITenantContext tenantContext, ITripInTransitAuditService service, CancellationToken ct) =>
        {
            var result = await service.ReopenTripAsync(request, ResolveCompanyId(companyId, tenantContext), ct);
            return result.IsSuccess ? Results.Ok(new { success = true, message = "Viaje reabierto exitosamente para ajustes operativos." }) : Results.BadRequest(new { error = result.Error });
        }).WithName("TripTransitAudit_ReopenTrip");

        tripTransitAuditGroup.MapGet("/schedules", async (int? companyId, int? tripAssignmentId, ITenantContext tenantContext, ITripInTransitAuditService service, CancellationToken ct) =>
        {
            var result = await service.GetScheduleAdjustmentsAsync(ResolveCompanyId(companyId, tenantContext), tripAssignmentId, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(new { error = result.Error });
        }).WithName("TripTransitAudit_GetScheduleAdjustments");

        tripTransitAuditGroup.MapPost("/schedules/adjust", async (CreateTripScheduleAdjustmentRequest request, string? user, ITenantContext tenantContext, ITripInTransitAuditService service, CancellationToken ct) =>
        {
            var currentUser = !string.IsNullOrWhiteSpace(user) ? user : "TrafficSupervisor";
            var result = await service.AdjustTripScheduleAsync(request, currentUser, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(new { error = result.Error });
        }).WithName("TripTransitAudit_AdjustSchedule");

        tripTransitAuditGroup.MapPost("/schedules/cancel-arrival", async (CancelRealArrivalRequest request, int? companyId, ITenantContext tenantContext, ITripInTransitAuditService service, CancellationToken ct) =>
        {
            var result = await service.CancelRealArrivalAsync(request, ResolveCompanyId(companyId, tenantContext), ct);
            return result.IsSuccess ? Results.Ok(new { success = true }) : Results.BadRequest(new { error = result.Error });
        }).WithName("TripTransitAudit_CancelArrival");

        tripTransitAuditGroup.MapGet("/supplies", async (int? companyId, ITenantContext tenantContext, ITripInTransitAuditService service, CancellationToken ct) =>
        {
            var result = await service.GetRequiredSuppliesAsync(ResolveCompanyId(companyId, tenantContext), ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(new { error = result.Error });
        }).WithName("TripTransitAudit_GetSupplies");

        tripTransitAuditGroup.MapPost("/supplies", async (CreateTripRequiredSupplyRequest request, string? user, ITenantContext tenantContext, ITripInTransitAuditService service, CancellationToken ct) =>
        {
            var currentUser = !string.IsNullOrWhiteSpace(user) ? user : (tenantContext.CurrentUser ?? "WarehouseManager");
            var result = await service.CreateRequiredSupplyAsync(request, currentUser, ct);
            return result.IsSuccess 
                ? Results.Created($"/api/v1/trip-transit-audit/supplies/{result.Value!.Id}", result.Value) 
                : Results.BadRequest(new { error = result.Error });
        }).WithName("TripTransitAudit_CreateSupply");

        tripTransitAuditGroup.MapGet("/supplies/{id:int}", async (int id, int? companyId, ITenantContext tenantContext, ITripInTransitAuditService service, CancellationToken ct) =>
        {
            var result = await service.GetRequiredSupplyByIdAsync(id, ResolveCompanyId(companyId, tenantContext), ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.NotFound(new { error = result.Error });
        }).WithName("TripTransitAudit_GetSupplyById");

        tripTransitAuditGroup.MapDelete("/supplies/{id:int}", async (int id, int? companyId, string? user, ITenantContext tenantContext, ITripInTransitAuditService service, CancellationToken ct) =>
        {
            var currentUser = !string.IsNullOrWhiteSpace(user) ? user : (tenantContext.CurrentUser ?? "SYSTEM");
            var result = await service.DeleteRequiredSupplyAsync(id, ResolveCompanyId(companyId, tenantContext), currentUser, ct);
            return result.IsSuccess ? Results.Ok(new { message = "El registro se a borrado con exito" }) : Results.BadRequest(new { error = result.Error });
        }).WithName("TripTransitAudit_DeleteSupply");

        tripTransitAuditGroup.MapGet("/dispersions", async (int? companyId, int? tripAssignmentId, ITenantContext tenantContext, ITripInTransitAuditService service, CancellationToken ct) =>
        {
            var result = await service.GetSupplyDispersionsAsync(ResolveCompanyId(companyId, tenantContext), tripAssignmentId, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(new { error = result.Error });
        }).WithName("TripTransitAudit_GetDispersions");

        tripTransitAuditGroup.MapPost("/dispersions", async (DisperseSupplyToTripRequest request, ITenantContext tenantContext, ITripInTransitAuditService service, CancellationToken ct) =>
        {
            var result = await service.DisperseSupplyToTripAsync(request, ct);
            return result.IsSuccess 
                ? Results.Created($"/api/v1/trip-transit-audit/dispersions/{result.Value!.Id}", result.Value) 
                : Results.BadRequest(new { error = result.Error });
        }).WithName("TripTransitAudit_DisperseSupply");

        tripTransitAuditGroup.MapGet("/movement-types", async (int? companyId, ITenantContext tenantContext, ITripInTransitAuditService service, CancellationToken ct) =>
        {
            var result = await service.GetMovementTypesAsync(ResolveCompanyId(companyId, tenantContext), ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(new { error = result.Error });
        }).WithName("TripTransitAudit_GetMovementTypes");

        tripTransitAuditGroup.MapPost("/movement-types", async (CreateTripMovementTypeRequest request, string? user, ITenantContext tenantContext, ITripInTransitAuditService service, CancellationToken ct) =>
        {
            var currentUser = !string.IsNullOrWhiteSpace(user) ? user : "TrafficAdmin";
            var result = await service.CreateMovementTypeAsync(request, currentUser, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(new { error = result.Error });
        }).WithName("TripTransitAudit_CreateMovementType");

        tripTransitAuditGroup.MapGet("/empty-concepts", async (int? companyId, ITenantContext tenantContext, ITripInTransitAuditService service, CancellationToken ct) =>
        {
            var result = await service.GetEmptyConceptsAsync(ResolveCompanyId(companyId, tenantContext), ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(new { error = result.Error });
        }).WithName("TripTransitAudit_GetEmptyConcepts");

        tripTransitAuditGroup.MapPost("/empty-concepts", async (CreateTripEmptyConceptRequest request, string? user, ITenantContext tenantContext, ITripInTransitAuditService service, CancellationToken ct) =>
        {
            var currentUser = !string.IsNullOrWhiteSpace(user) ? user : "TrafficAdmin";
            var result = await service.CreateEmptyConceptAsync(request, currentUser, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(new { error = result.Error });
        }).WithName("TripTransitAudit_CreateEmptyConcept");

        tripTransitAuditGroup.MapGet("/empty-concepts/legacy/{id:int}", async (int id, int? companyId, ITenantContext tenantContext, ITripInTransitAuditService service, CancellationToken ct) =>
        {
            var cid = companyId is > 0 ? companyId.Value : tenantContext.CurrentCompanyId;
            var result = await service.GetEmptyConceptByIdLegacyAsync(id, cid, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.NotFound(new { error = result.Error });
        }).WithName("TripTransitAudit_GetEmptyConceptLegacyById");

        tripTransitAuditGroup.MapPost("/empty-concepts/legacy-save", async (SaveTripEmptyConceptLegacyRequest request, int? companyId, ITenantContext tenantContext, ITripInTransitAuditService service, CancellationToken ct) =>
        {
            var cid = companyId is > 0 ? companyId.Value : tenantContext.CurrentCompanyId;
            var result = await service.SaveEmptyConceptLegacyAsync(request, cid, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(new { error = result.Error });
        }).WithName("TripTransitAudit_SaveEmptyConceptLegacy");

        tripTransitAuditGroup.MapDelete("/empty-concepts/legacy/{id:int}", async (int id, string? user, int? companyId, ITenantContext tenantContext, ITripInTransitAuditService service, CancellationToken ct) =>
        {
            var cid = companyId is > 0 ? companyId.Value : tenantContext.CurrentCompanyId;
            var result = await service.DeleteEmptyConceptLegacyAsync(id, cid, user ?? tenantContext.CurrentUser, ct);
            return result.IsSuccess ? Results.Ok(new { message = result.Value }) : Results.BadRequest(new { error = result.Error });
        }).WithName("TripTransitAudit_DeleteEmptyConceptLegacy");

        tripTransitAuditGroup.MapGet("/audit-logs", async (int? companyId, int tripAssignmentId, ITenantContext tenantContext, ITripInTransitAuditService service, CancellationToken ct) =>
        {
            var result = await service.GetAuditLogsAsync(ResolveCompanyId(companyId, tenantContext), tripAssignmentId, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(new { error = result.Error });
        }).WithName("TripTransitAudit_GetAuditLogs");

        tripTransitAuditGroup.MapPost("/audit-logs", async (RecordTripAuditLogRequest request, ITenantContext tenantContext, ITripInTransitAuditService service, CancellationToken ct) =>
        {
            var result = await service.CreateAuditLogAsync(request, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(new { error = result.Error });
        }).WithName("TripTransitAudit_RecordAuditLog");

        tripTransitAuditGroup.MapPost("/resources/release", async (ReleaseTripResourceRequest request, ITenantContext tenantContext, ITripInTransitAuditService service, CancellationToken ct) =>
        {
            var result = await service.ReleaseResourceAsync(request, ct);
            return result.IsSuccess ? Results.Ok(new { success = true }) : Results.BadRequest(new { error = result.Error });
        }).WithName("TripTransitAudit_ReleaseResource");

        MapD01107MovementTypesLegacyParity(tripTransitAuditGroup);
        MapD01118BitacoraViajesImpresionLegacyParity(tripTransitAuditGroup);

        return app;
    }

    private static int ResolveCompanyId(int? companyId, ITenantContext ctx) =>
        companyId.HasValue && companyId.Value > 0 ? companyId.Value : (ctx.CurrentCompanyId > 0 ? ctx.CurrentCompanyId : 1);
}
