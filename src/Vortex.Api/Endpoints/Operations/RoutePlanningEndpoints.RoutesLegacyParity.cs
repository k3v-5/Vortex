using System.Threading;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Routing;
using Vortex.Application.Dtos;
using Vortex.Application.Features.RoutePlanning;
using Vortex.Application.Tenancy;

namespace Vortex.Api.Endpoints.Operations;

public static class RoutePlanningEndpointsRoutesLegacyParity
{
    public static void MapRoutesLegacyParity(RouteGroupBuilder routePlanningGroup)
    {
        routePlanningGroup.MapGet("/legacy/routes/bases", async (
            [FromQuery] int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? companyIdHeader,
            ITenantContext tenantContext,
            IRoutePlanningService service,
            CancellationToken ct) =>
        {
            var cid = ResolveStrictTenantId(0, companyId, companyIdHeader, tenantContext);
            if (cid <= 0) return Results.BadRequest(new { error = "Empresa requerida." });
            var res = await service.ListMasterRouteBasesLegacyAsync(cid, ct);
            return res.IsSuccess ? Results.Ok(res.Value) : Results.BadRequest(new { error = res.Error });
        }).WithName("RoutePlanning_ListMasterRouteBasesLegacy");

        routePlanningGroup.MapGet("/legacy/routes/{id:int}", async (
            int id,
            [FromQuery] int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? companyIdHeader,
            ITenantContext tenantContext,
            IRoutePlanningService service,
            CancellationToken ct) =>
        {
            var cid = ResolveStrictTenantId(0, companyId, companyIdHeader, tenantContext);
            if (cid <= 0) return Results.BadRequest(new { error = "Empresa requerida." });
            var res = await service.GetMasterRouteLegacyByIdAsync(cid, id, ct);
            return res.IsSuccess ? Results.Ok(res.Value) : Results.NotFound(new { error = res.Error });
        }).WithName("RoutePlanning_GetMasterRouteLegacyById");

        routePlanningGroup.MapPost("/legacy/routes", async (
            [FromBody] SaveMasterRouteLegacyRequest request,
            [FromQuery] int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? companyIdHeader,
            ITenantContext tenantContext,
            IRoutePlanningService service,
            CancellationToken ct) =>
        {
            var cid = ResolveStrictTenantId(request.CompanyId, companyId, companyIdHeader, tenantContext);
            if (cid <= 0) return Results.BadRequest(new { error = "Empresa requerida." });
            var actor = tenantContext.CurrentUser ?? "SYSTEM";
            var res = await service.SaveMasterRouteLegacyAsync(cid, request, actor, ct);
            return res.IsSuccess ? Results.Ok(res.Value) : Results.BadRequest(new { error = res.Error });
        }).WithName("RoutePlanning_SaveMasterRouteLegacy");

        routePlanningGroup.MapPost("/legacy/rutas-maestras-v2", async (
            [FromBody] SaveMasterRouteLegacyRequest request,
            [FromQuery] int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? companyIdHeader,
            ITenantContext tenantContext,
            IRoutePlanningService service,
            CancellationToken ct) =>
        {
            var cid = ResolveStrictTenantId(request.CompanyId, companyId, companyIdHeader, tenantContext);
            if (cid <= 0) return Results.BadRequest(new { error = "Empresa requerida." });
            var actor = tenantContext.CurrentUser ?? "SYSTEM";
            var res = await service.SaveMasterRouteLegacyAsync(cid, request with { RouteVersion = "V2" }, actor, ct);
            return res.IsSuccess ? Results.Ok(res.Value) : Results.BadRequest(new { error = res.Error });
        }).WithName("RoutePlanning_SaveMasterRouteV2Legacy");

        routePlanningGroup.MapDelete("/legacy/routes/{id:int}", async (
            int id,
            [FromQuery] string? user,
            [FromQuery] int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? companyIdHeader,
            ITenantContext tenantContext,
            IRoutePlanningService service,
            CancellationToken ct) =>
        {
            var cid = ResolveStrictTenantId(0, companyId, companyIdHeader, tenantContext);
            if (cid <= 0) return Results.BadRequest(new { error = "Empresa requerida." });
            var actor = !string.IsNullOrWhiteSpace(user) ? user : (tenantContext.CurrentUser ?? "SYSTEM");
            var res = await service.DeleteMasterRouteLegacyAsync(cid, id, actor, ct);
            return res.IsSuccess ? Results.Ok(new { message = res.Value }) : Results.BadRequest(new { error = res.Error });
        }).WithName("RoutePlanning_DeleteMasterRouteLegacy");

        routePlanningGroup.MapGet("/legacy/routes/{routeId:int}/segments", async (
            int routeId,
            [FromQuery] int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? companyIdHeader,
            ITenantContext tenantContext,
            IRoutePlanningService service,
            CancellationToken ct) =>
        {
            var cid = ResolveStrictTenantId(0, companyId, companyIdHeader, tenantContext);
            if (cid <= 0) return Results.BadRequest(new { error = "Empresa requerida." });
            var res = await service.GetMasterRouteSegmentsDetailLegacyAsync(cid, routeId, ct);
            return res.IsSuccess ? Results.Ok(res.Value) : Results.BadRequest(new { error = res.Error });
        }).WithName("RoutePlanning_GetMasterRouteSegmentsDetailLegacy");

        routePlanningGroup.MapPost("/legacy/routes/{routeId:int}/segments", async (
            int routeId,
            [FromBody] AddMasterRouteSegmentLegacyRequest request,
            [FromQuery] int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? companyIdHeader,
            ITenantContext tenantContext,
            IRoutePlanningService service,
            CancellationToken ct) =>
        {
            var cid = ResolveStrictTenantId(request.CompanyId, companyId, companyIdHeader, tenantContext);
            if (cid <= 0) return Results.BadRequest(new { error = "Empresa requerida." });
            var actor = tenantContext.CurrentUser ?? "SYSTEM";
            var res = await service.AddMasterRouteSegmentLegacyAsync(cid, request with { RouteId = routeId }, actor, ct);
            return res.IsSuccess ? Results.Ok(new { message = res.Value }) : Results.BadRequest(new { error = res.Error });
        }).WithName("RoutePlanning_AddMasterRouteSegmentLegacy");

        routePlanningGroup.MapDelete("/legacy/routes/{routeId:int}/segments/{segmentLinkId:int}", async (
            int routeId,
            int segmentLinkId,
            [FromQuery] string? user,
            [FromQuery] int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? companyIdHeader,
            ITenantContext tenantContext,
            IRoutePlanningService service,
            CancellationToken ct) =>
        {
            var cid = ResolveStrictTenantId(0, companyId, companyIdHeader, tenantContext);
            if (cid <= 0) return Results.BadRequest(new { error = "Empresa requerida." });
            var actor = !string.IsNullOrWhiteSpace(user) ? user : (tenantContext.CurrentUser ?? "SYSTEM");
            var res = await service.DeleteMasterRouteSegmentLegacyAsync(cid, routeId, segmentLinkId, actor, ct);
            return res.IsSuccess ? Results.Ok(new { message = res.Value }) : Results.BadRequest(new { error = res.Error });
        }).WithName("RoutePlanning_DeleteMasterRouteSegmentLegacy");

        routePlanningGroup.MapPost("/legacy/routes/{routeId:int}/authorize", async (
            int routeId,
            [FromBody] AuthorizeMasterRouteLegacyRequest request,
            [FromQuery] int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? companyIdHeader,
            ITenantContext tenantContext,
            IRoutePlanningService service,
            CancellationToken ct) =>
        {
            var cid = ResolveStrictTenantId(request.CompanyId, companyId, companyIdHeader, tenantContext);
            if (cid <= 0) return Results.BadRequest(new { error = "Empresa requerida." });
            var actor = !string.IsNullOrWhiteSpace(request.User) ? request.User! : (tenantContext.CurrentUser ?? "SYSTEM");
            var res = await service.AuthorizeMasterRouteLegacyAsync(cid, routeId, request.Autorizado, actor, ct);
            return res.IsSuccess ? Results.Ok(res.Value) : Results.BadRequest(new { error = res.Error });
        }).WithName("RoutePlanning_AuthorizeMasterRouteLegacy");
    }

    private static int ResolveStrictTenantId(
        int bodyCompanyId, int? queryCompanyId, int? headerCompanyId, ITenantContext tenantContext)
    {
        if (bodyCompanyId > 0) return bodyCompanyId;
        if (queryCompanyId is > 0) return queryCompanyId.Value;
        if (headerCompanyId is > 0) return headerCompanyId.Value;
        return tenantContext.CurrentCompanyId > 0 ? tenantContext.CurrentCompanyId : 0;
    }
}
