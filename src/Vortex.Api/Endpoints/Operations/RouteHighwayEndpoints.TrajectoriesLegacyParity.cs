using System.Threading;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Routing;
using Vortex.Application.Dtos;
using Vortex.Application.Features.RouteHighway.Services;
using Vortex.Application.Tenancy;

namespace Vortex.Api.Endpoints.Operations;

public static partial class RouteHighwayEndpoints
{
    private static void MapTrajectoriesLegacyParity(RouteGroupBuilder routeHighwayGroup)
    {
        routeHighwayGroup.MapGet("/legacy/segments/{segmentId:int}/trajectory-info", async (
            int segmentId,
            [FromQuery] int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? companyIdHeader,
            ITenantContext tenantContext,
            IRouteHighwayService service,
            CancellationToken ct) =>
        {
            var cid = ResolveStrictTrajectoryCid(0, companyId, companyIdHeader, tenantContext);
            if (cid <= 0) return Results.BadRequest(new { error = "Empresa requerida." });
            var res = await service.GetSegmentTrajectoryFullInfoLegacyAsync(cid, segmentId, ct);
            return res.IsSuccess ? Results.Ok(res.Value) : Results.NotFound(new { error = res.Error });
        }).WithName("RouteHighway_GetSegmentTrajectoryFullInfoLegacy");

        routeHighwayGroup.MapPost("/legacy/segments/{segmentId:int}/trajectory-info", async (
            int segmentId,
            [FromBody] SaveSegmentTrajectoryLegacyRequest request,
            [FromQuery] int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? companyIdHeader,
            ITenantContext tenantContext,
            IRouteHighwayService service,
            CancellationToken ct) =>
        {
            var cid = ResolveStrictTrajectoryCid(request.CompanyId, companyId, companyIdHeader, tenantContext);
            if (cid <= 0) return Results.BadRequest(new { error = "Empresa requerida." });
            var actor = tenantContext.CurrentUser ?? "SYSTEM";
            var res = await service.SaveSegmentTrajectoryFullInfoLegacyAsync(cid, segmentId, request, actor, ct);
            return res.IsSuccess ? Results.Ok(res.Value) : Results.BadRequest(new { error = res.Error });
        }).WithName("RouteHighway_SaveSegmentTrajectoryFullInfoLegacy");

        routeHighwayGroup.MapDelete("/legacy/segments/{segmentId:int}/trajectory-info", async (
            int segmentId,
            [FromQuery] string? user,
            [FromQuery] int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? companyIdHeader,
            ITenantContext tenantContext,
            IRouteHighwayService service,
            CancellationToken ct) =>
        {
            var cid = ResolveStrictTrajectoryCid(0, companyId, companyIdHeader, tenantContext);
            if (cid <= 0) return Results.BadRequest(new { error = "Empresa requerida." });
            var actor = !string.IsNullOrWhiteSpace(user) ? user : (tenantContext.CurrentUser ?? "SYSTEM");
            var res = await service.DeleteSegmentTrajectoryLegacyAsync(cid, segmentId, actor, ct);
            return res.IsSuccess ? Results.Ok(new { message = res.Value }) : Results.BadRequest(new { error = res.Error });
        }).WithName("RouteHighway_DeleteSegmentTrajectoryLegacy");
    }

    private static int ResolveStrictTrajectoryCid(
        int bodyCompanyId, int? queryCompanyId, int? headerCompanyId, ITenantContext tenant)
    {
        if (bodyCompanyId > 0) return bodyCompanyId;
        if (queryCompanyId is > 0) return queryCompanyId.Value;
        if (headerCompanyId is > 0) return headerCompanyId.Value;
        return tenant.CurrentCompanyId > 0 ? tenant.CurrentCompanyId : 0;
    }
}
