using System.Threading;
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
    private static void MapD01179PendingDispatchQueueLegacyParity(RouteGroupBuilder group)
    {
        group.MapGet("/pending-dispatch-orders", async (
            [FromQuery] int? companyId,
            [FromQuery] string? orderFolio,
            [FromQuery] string? clientName,
            [FromQuery] string? originName,
            [FromQuery] string? destinationName,
            [FromQuery] string? tripType,
            [FromQuery] string? unitEconomicNumber,
            [FromHeader(Name = "X-Company-Id")] int? headerCompanyId,
            ITenantContext tenantContext,
            IAssignmentOrderService service,
            CancellationToken ct) =>
        {
            var cid = EndpointTenantResolver.ResolveStrictCompanyId(companyId, headerCompanyId, null, tenantContext);
            if (cid <= 0) return Results.BadRequest(new { error = "Empresa requerida." });
            var res = await service.QueryPendingDispatchQueueLegacyAsync(
                cid, orderFolio, clientName, originName, destinationName, tripType, unitEconomicNumber, ct);
            return res.IsSuccess ? Results.Ok(res.Value) : EndpointTenantResolver.MapFailure(res);
        }).RequireAuthorization().WithName("AssignmentOrders_D01179_QueryPendingDispatchQueue");

        group.MapPost("/pending-dispatch-orders", async (
            [FromBody] SavePendingDispatchOrderLegacyRequest request,
            [FromHeader(Name = "X-Company-Id")] int? headerCompanyId,
            ITenantContext tenantContext,
            IAssignmentOrderService service,
            CancellationToken ct) =>
        {
            var cid = EndpointTenantResolver.ResolveStrictCompanyId(request.CompanyId, headerCompanyId, null, tenantContext);
            if (cid <= 0) return Results.BadRequest(new { error = "Empresa requerida." });
            var res = await service.SavePendingDispatchQueueOrderLegacyAsync(request with { CompanyId = cid }, ct);
            return res.IsSuccess ? Results.Ok(res.Value) : EndpointTenantResolver.MapFailure(res);
        }).RequireAuthorization().WithName("AssignmentOrders_D01179_SavePendingDispatchQueueOrder");

        group.MapPost("/pending-dispatch-orders/{recordId:int}/clear-team", async (
            int recordId,
            [FromQuery] int? companyId,
            [FromQuery] string? user,
            [FromHeader(Name = "X-Company-Id")] int? headerCompanyId,
            ITenantContext tenantContext,
            IAssignmentOrderService service,
            CancellationToken ct) =>
        {
            var cid = EndpointTenantResolver.ResolveStrictCompanyId(companyId, headerCompanyId, null, tenantContext);
            if (cid <= 0) return Results.BadRequest(new { error = "Empresa requerida." });
            var res = await service.ClearTeamFromDispatchOrderLegacyAsync(cid, recordId, user, ct);
            return res.IsSuccess ? Results.Ok(res.Value) : EndpointTenantResolver.MapFailure(res);
        }).RequireAuthorization().WithName("AssignmentOrders_D01179_ClearTeamFromDispatchOrder");

        group.MapPost("/pending-dispatch-orders/{recordId:int}/program", async (
            int recordId,
            [FromQuery] int? companyId,
            [FromQuery] bool? validateTollsCostRule,
            [FromQuery] string? user,
            [FromHeader(Name = "X-Company-Id")] int? headerCompanyId,
            ITenantContext tenantContext,
            IAssignmentOrderService service,
            CancellationToken ct) =>
        {
            var cid = EndpointTenantResolver.ResolveStrictCompanyId(companyId, headerCompanyId, null, tenantContext);
            if (cid <= 0) return Results.BadRequest(new { error = "Empresa requerida." });
            var res = await service.ProgramDispatchOrderLegacyAsync(cid, recordId, validateTollsCostRule ?? true, user, ct);
            return res.IsSuccess ? Results.Ok(res.Value) : EndpointTenantResolver.MapFailure(res);
        }).RequireAuthorization().WithName("AssignmentOrders_D01179_ProgramDispatchOrder");

        group.MapDelete("/pending-dispatch-orders/{recordId:int}", async (
            int recordId,
            [FromQuery] int? companyId,
            [FromQuery] string? comments,
            [FromQuery] string? user,
            [FromHeader(Name = "X-Company-Id")] int? headerCompanyId,
            ITenantContext tenantContext,
            IAssignmentOrderService service,
            CancellationToken ct) =>
        {
            var cid = EndpointTenantResolver.ResolveStrictCompanyId(companyId, headerCompanyId, null, tenantContext);
            if (cid <= 0) return Results.BadRequest(new { error = "Empresa requerida." });
            var res = await service.DeletePendingDispatchOrderLegacyAsync(cid, recordId, comments ?? string.Empty, user, ct);
            return res.IsSuccess ? Results.Ok(new { deleted = res.Value }) : EndpointTenantResolver.MapFailure(res);
        }).RequireAuthorization().WithName("AssignmentOrders_D01179_DeletePendingDispatchOrder");

        group.MapPost("/pending-dispatch-orders/{recordId:int}/execute-dispatch", async (
            int recordId,
            [FromQuery] int? companyId,
            [FromQuery] bool? validateOriginContinuity,
            [FromQuery] string? user,
            [FromHeader(Name = "X-Company-Id")] int? headerCompanyId,
            ITenantContext tenantContext,
            IAssignmentOrderService service,
            CancellationToken ct) =>
        {
            var cid = EndpointTenantResolver.ResolveStrictCompanyId(companyId, headerCompanyId, null, tenantContext);
            if (cid <= 0) return Results.BadRequest(new { error = "Empresa requerida." });
            var res = await service.ExecuteDispatchOrderAndDocsLegacyAsync(cid, recordId, validateOriginContinuity ?? true, user, ct);
            return res.IsSuccess ? Results.Ok(res.Value) : EndpointTenantResolver.MapFailure(res);
        }).RequireAuthorization().WithName("AssignmentOrders_D01179_ExecuteDispatchOrderAndDocs");
    }
}
