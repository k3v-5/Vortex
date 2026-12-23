using System.Threading;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Routing;
using Vortex.Application.Dtos;
using Vortex.Application.Features.Security.Services;
using Vortex.Application.Tenancy;

namespace Vortex.Api.Endpoints.Security;

public static class SecurityEscortEndpointsD0198SiniestroLegacyParity
{
    public static void MapSiniestroDetalleLegacyParity(RouteGroupBuilder securityGroup)
    {
        securityGroup.MapGet("/legacy/siniestro-detalle", async (
            [FromQuery] int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? companyIdHeader,
            [FromQuery] int? assignmentOrderId,
            ITenantContext tenantContext,
            ISecurityEscortService service,
            CancellationToken ct) =>
        {
            var cid = ResolveStrictTenantId(companyId, companyIdHeader, null, tenantContext);
            if (cid <= 0) return Results.BadRequest(new { error = "Empresa requerida." });
            var res = await service.ListTripRouteSiniestroLogsLegacyAsync(cid, assignmentOrderId, ct);
            return res.IsSuccess ? Results.Ok(res.Value) : Results.BadRequest(new { error = res.Error });
        }).WithName("Security_ListTripRouteSiniestroLogsLegacy");

        securityGroup.MapGet("/legacy/siniestro-detalle/{id:int}", async (
            int id,
            [FromQuery] int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? companyIdHeader,
            ITenantContext tenantContext,
            ISecurityEscortService service,
            CancellationToken ct) =>
        {
            var cid = ResolveStrictTenantId(companyId, companyIdHeader, null, tenantContext);
            if (cid <= 0) return Results.BadRequest(new { error = "Empresa requerida." });
            var res = await service.GetTripRouteSiniestroLogLegacyByIdAsync(cid, id, ct);
            return res.IsSuccess ? Results.Ok(res.Value) : Results.NotFound(new { error = res.Error });
        }).WithName("Security_GetTripRouteSiniestroLogLegacyById");

        securityGroup.MapPost("/legacy/siniestro-detalle", async (
            [FromBody] SaveTripRouteSiniestroStatusLegacyRequest request,
            [FromQuery] int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? companyIdHeader,
            ITenantContext tenantContext,
            ISecurityEscortService service,
            CancellationToken ct) =>
        {
            var cid = ResolveStrictTenantId(companyId, companyIdHeader, request.CompanyId, tenantContext);
            if (cid <= 0) return Results.BadRequest(new { error = "Empresa requerida." });
            var actor = !string.IsNullOrWhiteSpace(request.User) ? request.User : tenantContext.CurrentUser;
            var res = await service.SaveTripRouteSiniestroStatusLegacyAsync(
                request with { CompanyId = cid, User = actor }, ct);
            return res.IsSuccess ? Results.Ok(res.Value) : Results.BadRequest(new { error = res.Error });
        }).WithName("Security_SaveTripRouteSiniestroStatusLegacy");
    }

    private static int ResolveStrictTenantId(
        int? queryCompanyId,
        int? headerCompanyId,
        int? bodyCompanyId,
        ITenantContext ctx)
    {
        if (queryCompanyId is > 0) return queryCompanyId.Value;
        if (headerCompanyId is > 0) return headerCompanyId.Value;
        if (bodyCompanyId is > 0) return bodyCompanyId.Value;
        return ctx.CurrentCompanyId > 0 ? ctx.CurrentCompanyId : 0;
    }
}
