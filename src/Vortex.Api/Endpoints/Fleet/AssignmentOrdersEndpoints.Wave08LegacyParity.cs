using System.Threading;
using FluentValidation;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Routing;
using Vortex.Api.Extensions;
using Vortex.Application.Dtos;
using Vortex.Application.Features.AssignmentOrders.Services;
using Vortex.Application.Tenancy;

namespace Vortex.Api.Endpoints.Fleet;

public static partial class AssignmentOrdersEndpoints
{
    private static void MapWave08AssignmentOrdersPickEndpoints(RouteGroupBuilder group)
    {
        group.MapPost("/wave08/finalize-route", async (
            [FromBody] FinalizeTripRouteWave08Request request,
            [FromQuery] int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? headerCompanyId,
            ITenantContext tenantContext,
            IValidator<FinalizeTripRouteWave08Request> validator,
            IAssignmentOrderService service,
            CancellationToken ct) =>
        {
            var val = await validator.ValidateAsync(request, ct);
            if (!val.IsValid) return Results.ValidationProblem(val.ToDictionary());
            var cid = EndpointTenantResolver.ResolveStrictCompanyId(companyId, headerCompanyId, null, tenantContext);
            var res = await service.FinalizeTripRouteWave08Async(cid, request, tenantContext.CurrentUser ?? "system", ct);
            return res.IsSuccess ? Results.Ok(res.Value) : EndpointTenantResolver.MapFailure(res);
        }).RequireAuthorization().WithName("AssignmentOrders_Wave08FinalizeRoute");

        group.MapPost("/wave08/billing-only", async (
            [FromBody] ToggleTripBillingOnlyWave08Request request,
            [FromQuery] int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? headerCompanyId,
            ITenantContext tenantContext,
            IAssignmentOrderService service,
            CancellationToken ct) =>
        {
            var cid = EndpointTenantResolver.ResolveStrictCompanyId(companyId, headerCompanyId, null, tenantContext);
            var res = await service.ToggleBillingOnlyWave08Async(cid, request, tenantContext.CurrentUser ?? "system", ct);
            return res.IsSuccess ? Results.Ok(new { message = res.Value }) : EndpointTenantResolver.MapFailure(res);
        }).RequireAuthorization().WithName("AssignmentOrders_Wave08ToggleBillingOnly");

        group.MapPost("/wave08/corridor-reference", async (
            [FromBody] UpdateTripCorridorOrRefWave08Request request,
            [FromQuery] int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? headerCompanyId,
            ITenantContext tenantContext,
            IAssignmentOrderService service,
            CancellationToken ct) =>
        {
            var cid = EndpointTenantResolver.ResolveStrictCompanyId(companyId, headerCompanyId, null, tenantContext);
            var res = await service.UpdateTripCorridorOrReferenceWave08Async(cid, request, tenantContext.CurrentUser ?? "system", ct);
            return res.IsSuccess ? Results.Ok(new { message = res.Value }) : EndpointTenantResolver.MapFailure(res);
        }).RequireAuthorization().WithName("AssignmentOrders_Wave08UpdateCorridorRef");

        group.MapGet("/wave08/observations/{tripLogId:int}", async (
            int tripLogId,
            [FromQuery] bool? yardOnly,
            [FromQuery] int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? headerCompanyId,
            ITenantContext tenantContext,
            IAssignmentOrderService service,
            CancellationToken ct) =>
        {
            var cid = EndpointTenantResolver.ResolveStrictCompanyId(companyId, headerCompanyId, null, tenantContext);
            var res = await service.GetTripTrackingObservationsWave08Async(cid, tripLogId, yardOnly == true, ct);
            return res.IsSuccess ? Results.Ok(res.Value) : EndpointTenantResolver.MapFailure(res);
        }).RequireAuthorization().WithName("AssignmentOrders_Wave08GetObservations");

        group.MapPost("/wave08/observations/manage", async (
            [FromBody] AddTripTrackingObservationWave08Request request,
            [FromQuery] int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? headerCompanyId,
            ITenantContext tenantContext,
            IAssignmentOrderService service,
            CancellationToken ct) =>
        {
            var cid = EndpointTenantResolver.ResolveStrictCompanyId(companyId, headerCompanyId, null, tenantContext);
            var res = await service.ManageTripTrackingObservationWave08Async(cid, request, tenantContext.CurrentUser ?? "system", ct);
            return res.IsSuccess ? Results.Ok(res.Value) : EndpointTenantResolver.MapFailure(res);
        }).RequireAuthorization().WithName("AssignmentOrders_Wave08ManageObservation");

        group.MapGet("/wave08/reconciled-tolls", async (
            [FromQuery] string? query,
            [FromQuery] int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? headerCompanyId,
            ITenantContext tenantContext,
            IAssignmentOrderService service,
            CancellationToken ct) =>
        {
            var cid = EndpointTenantResolver.ResolveStrictCompanyId(companyId, headerCompanyId, null, tenantContext);
            var res = await service.GetReconciledTollsCatalogWave08Async(cid, query, ct);
            return res.IsSuccess ? Results.Ok(res.Value) : EndpointTenantResolver.MapFailure(res);
        }).RequireAuthorization().WithName("AssignmentOrders_Wave08ReconciledTolls");
    }
}
