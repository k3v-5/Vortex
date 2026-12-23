using System.Threading;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Routing;
using Vortex.Application.Dtos;
using Vortex.Application.Interfaces;
using Vortex.Application.Tenancy;
using Vortex.Domain.Entities;

namespace Vortex.Api.Endpoints.Operations;

public static class TripDispatchEndpoints
{
    public static IEndpointRouteBuilder MapTripDispatchEndpoints(this IEndpointRouteBuilder app)
    {
        var tripDispatchGroup = app.MapGroup("/api/v1/trip-dispatch").WithTags("Trip Dispatch & Route Bitacoras");

        tripDispatchGroup.MapGet("/summary", async (int? companyId, ITripDispatchService service, ITenantContext tenantContext, CancellationToken ct) =>
        {
            var cid = companyId.HasValue && companyId.Value > 0 ? companyId.Value : (tenantContext.CurrentCompanyId > 0 ? tenantContext.CurrentCompanyId : 1);
            var result = await service.GetSummaryAsync(cid, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(result.Error);
        }).WithName("TripDispatch_GetSummary");

        tripDispatchGroup.MapGet("/dispatches", async (int? companyId, TripDispatchStatus? status, int? driverId, ITripDispatchService service, ITenantContext tenantContext, CancellationToken ct) =>
        {
            var cid = companyId.HasValue && companyId.Value > 0 ? companyId.Value : (tenantContext.CurrentCompanyId > 0 ? tenantContext.CurrentCompanyId : 1);
            var result = await service.GetDispatchesAsync(cid, status, driverId, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(result.Error);
        }).WithName("TripDispatch_GetDispatches");

        tripDispatchGroup.MapGet("/dispatches/{id:int}", async (int id, ITripDispatchService service, CancellationToken ct) =>
        {
            var result = await service.GetDispatchByIdAsync(id, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.NotFound(result.Error);
        }).WithName("TripDispatch_GetDispatchById");

        tripDispatchGroup.MapPost("/dispatches", async (CreateTripDispatchAuthorizationDto request, ITripDispatchService service, CancellationToken ct) =>
        {
            var result = await service.CreateDispatchAsync(request, ct);
            return result.IsSuccess ? Results.Created($"/api/v1/trip-dispatch/dispatches/{result.Value.Id}", result.Value) : Results.BadRequest(result.Error);
        }).WithName("TripDispatch_CreateDispatch");

        tripDispatchGroup.MapPost("/dispatches/authorize", async (AuthorizeTripDispatchDto request, ITripDispatchService service, CancellationToken ct) =>
        {
            var result = await service.AuthorizeDispatchAsync(request, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(result.Error);
        }).WithName("TripDispatch_AuthorizeDispatch");

        tripDispatchGroup.MapPost("/dispatches/release", async (ReleaseTripDispatchDto request, ITripDispatchService service, CancellationToken ct) =>
        {
            var result = await service.ReleaseDispatchAtGateAsync(request, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(result.Error);
        }).WithName("TripDispatch_ReleaseDispatch");

        tripDispatchGroup.MapPost("/dispatches/{id:int}/cancel", async (int id, string? reason, string? user, ITripDispatchService service, ITenantContext tenantContext, CancellationToken ct) =>
        {
            var currentUser = !string.IsNullOrWhiteSpace(user) ? user : (!string.IsNullOrWhiteSpace(tenantContext.CurrentUser) ? tenantContext.CurrentUser : "admin");
            var result = await service.CancelDispatchAsync(id, reason ?? "Cancelado por supervisión", currentUser, ct);
            return result.IsSuccess ? Results.Ok(new { cancelled = true }) : Results.BadRequest(result.Error);
        }).WithName("TripDispatch_CancelDispatch");

        tripDispatchGroup.MapGet("/requirements", async (int? companyId, ITripDispatchService service, ITenantContext tenantContext, CancellationToken ct) =>
        {
            var cid = companyId.HasValue && companyId.Value > 0 ? companyId.Value : (tenantContext.CurrentCompanyId > 0 ? tenantContext.CurrentCompanyId : 1);
            var result = await service.GetDocumentRequirementsAsync(cid, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(result.Error);
        }).WithName("TripDispatch_GetRequirements");

        tripDispatchGroup.MapPost("/requirements", async (SaveDispatchDocumentRequirementDto request, ITripDispatchService service, CancellationToken ct) =>
        {
            var result = await service.UpdateDocumentRequirementAsync(request, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(result.Error);
        }).WithName("TripDispatch_SaveRequirement");

        tripDispatchGroup.MapGet("/dispatches/{dispatchId:int}/stretches", async (int dispatchId, ITripDispatchService service, CancellationToken ct) =>
        {
            var result = await service.GetRouteStretchesAsync(dispatchId, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(result.Error);
        }).WithName("TripDispatch_GetStretches");

        tripDispatchGroup.MapPost("/stretches", async (AddTripRouteStretchDto request, ITripDispatchService service, CancellationToken ct) =>
        {
            var result = await service.CreateRouteStretchAsync(request, ct);
            return result.IsSuccess ? Results.Created($"/api/v1/trip-dispatch/stretches/{result.Value.Id}", result.Value) : Results.BadRequest(result.Error);
        }).WithName("TripDispatch_AddStretch");

        tripDispatchGroup.MapPost("/stretches/checkpoint", async (RecordCheckpointArrivalDto request, ITripDispatchService service, CancellationToken ct) =>
        {
            var result = await service.CreateCheckpointArrivalAsync(request, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(result.Error);
        }).WithName("TripDispatch_RecordCheckpoint");

        tripDispatchGroup.MapGet("/exceptions", async (int? companyId, int? dispatchId, bool? onlyUnresolved, ITripDispatchService service, ITenantContext tenantContext, CancellationToken ct) =>
        {
            var cid = companyId.HasValue && companyId.Value > 0 ? companyId.Value : (tenantContext.CurrentCompanyId > 0 ? tenantContext.CurrentCompanyId : 1);
            var result = await service.GetExceptionsAsync(cid, dispatchId, onlyUnresolved, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(result.Error);
        }).WithName("TripDispatch_GetExceptions");

        tripDispatchGroup.MapPost("/exceptions", async (ReportDispatchExceptionDto request, ITripDispatchService service, CancellationToken ct) =>
        {
            var result = await service.ReportExceptionAsync(request, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(result.Error);
        }).WithName("TripDispatch_ReportException");

        tripDispatchGroup.MapPost("/exceptions/resolve", async (ResolveDispatchExceptionDto request, ITripDispatchService service, CancellationToken ct) =>
        {
            var result = await service.ResolveExceptionAsync(request, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(result.Error);
        }).WithName("TripDispatch_ResolveException");

        tripDispatchGroup.MapGet("/express-departures", async (int? companyId, ITripDispatchService service, ITenantContext tenantContext, CancellationToken ct) =>
        {
            var cid = companyId.HasValue && companyId.Value > 0 ? companyId.Value : (tenantContext.CurrentCompanyId > 0 ? tenantContext.CurrentCompanyId : 1);
            var result = await service.GetYardExpressDeparturesAsync(cid, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(result.Error);
        }).WithName("TripDispatch_GetExpressDepartures");

        tripDispatchGroup.MapPost("/express-departures", async (RegisterYardExpressDepartureDto request, ITripDispatchService service, CancellationToken ct) =>
        {
            var result = await service.CreateYardExpressDepartureAsync(request, ct);
            return result.IsSuccess ? Results.Created($"/api/v1/trip-dispatch/express-departures/{result.Value.Id}", result.Value) : Results.BadRequest(result.Error);
        }).WithName("TripDispatch_RegisterExpressDeparture");

        return app;
    }
}
