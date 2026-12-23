using System.Threading;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Routing;
using Vortex.Application.Dtos;
using Vortex.Application.Features.RoutePlanning;
using Vortex.Application.Tenancy;

namespace Vortex.Api.Endpoints.Operations;

public static class RoutePlanningEndpointsD0188LegacyParity
{
    public static void MapRouteParametersLegacyParity(RouteGroupBuilder routePlanningGroup)
    {
        routePlanningGroup.MapGet("/legacy/route-parameters", async (
            [FromQuery] int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? companyIdHeader,
            ITenantContext tenantContext,
            IRoutePlanningService service,
            CancellationToken ct) =>
        {
            var cid = ResolveStrictTenantId(companyId, companyIdHeader, null, tenantContext);
            if (cid <= 0) return Results.BadRequest(new { error = "Empresa requerida." });

            var result = await service.ListCompanyRouteParametersLegacyAsync(cid, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(new { error = result.Error });
        }).WithName("RoutePlanning_ListCompanyRouteParametersLegacy");

        routePlanningGroup.MapGet("/legacy/route-parameters/{id:int}", async (
            int id,
            [FromQuery] int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? companyIdHeader,
            ITenantContext tenantContext,
            IRoutePlanningService service,
            CancellationToken ct) =>
        {
            var cid = ResolveStrictTenantId(companyId, companyIdHeader, null, tenantContext);
            if (cid <= 0) return Results.BadRequest(new { error = "Empresa requerida." });

            var result = await service.GetCompanyRouteParameterByIdLegacyAsync(cid, id, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.NotFound(new { error = result.Error });
        }).WithName("RoutePlanning_GetCompanyRouteParameterByIdLegacy");

        routePlanningGroup.MapPost("/legacy/route-parameters", async (
            [FromQuery] int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? companyIdHeader,
            [FromBody] SaveCompanyRouteParameterLegacyRequest request,
            ITenantContext tenantContext,
            IRoutePlanningService service,
            CancellationToken ct) =>
        {
            var cid = ResolveStrictTenantId(companyId, companyIdHeader, request.CompanyId, tenantContext);
            if (cid <= 0) return Results.BadRequest(new { error = "Empresa requerida." });

            var result = await service.SaveCompanyRouteParameterLegacyAsync(request with { CompanyId = cid }, ct);
            return result.IsSuccess
                ? Results.Ok(new { message = result.Value.Message, data = result.Value.Data })
                : Results.BadRequest(new { error = result.Error });
        }).WithName("RoutePlanning_SaveCompanyRouteParameterLegacy");

        routePlanningGroup.MapDelete("/legacy/route-parameters/{id:int}", async (
            int id,
            [FromQuery] int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? companyIdHeader,
            [FromQuery] string? user,
            ITenantContext tenantContext,
            IRoutePlanningService service,
            CancellationToken ct) =>
        {
            var cid = ResolveStrictTenantId(companyId, companyIdHeader, null, tenantContext);
            if (cid <= 0) return Results.BadRequest(new { error = "Empresa requerida." });

            var actor = !string.IsNullOrWhiteSpace(user) ? user : (tenantContext.CurrentUser ?? "SYSTEM");
            var result = await service.DeleteCompanyRouteParameterLegacyAsync(cid, id, actor, ct);
            return result.IsSuccess
                ? Results.Ok(new { message = result.Value })
                : Results.BadRequest(new { error = result.Error });
        }).WithName("RoutePlanning_DeleteCompanyRouteParameterLegacy");
    }

    private static int ResolveStrictTenantId(
        int? queryCompanyId,
        int? headerCompanyId,
        int? bodyCompanyId,
        ITenantContext tenantContext)
    {
        if (queryCompanyId is > 0) return queryCompanyId.Value;
        if (headerCompanyId is > 0) return headerCompanyId.Value;
        if (bodyCompanyId is > 0) return bodyCompanyId.Value;
        return tenantContext.CurrentCompanyId > 0 ? tenantContext.CurrentCompanyId : 0;
    }
}
