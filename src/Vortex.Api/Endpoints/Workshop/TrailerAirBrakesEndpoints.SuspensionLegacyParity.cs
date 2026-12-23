using System.Threading;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Routing;
using Vortex.Application.Dtos;
using Vortex.Application.Services;
using Vortex.Application.Tenancy;

namespace Vortex.Api.Endpoints.Workshop;

public static partial class TrailerAirBrakesEndpoints
{
    private static long ResolveStrictTrailerCompanyId(
        long? queryCompanyId,
        long? headerCompanyId,
        long? bodyCompanyId,
        ITenantContext ctx) =>
        queryCompanyId is > 0 ? queryCompanyId.Value
        : headerCompanyId is > 0 ? headerCompanyId.Value
        : bodyCompanyId is > 0 ? bodyCompanyId.Value
        : ctx.CurrentCompanyId > 0 ? ctx.CurrentCompanyId : 0;

    private static void MapSuspensionLegacyParityEndpoints(RouteGroupBuilder group)
    {
        group.MapPost("/suspensions/legacy", async (
            [FromBody] SaveSuspensionCalibrationLegacyRequest request,
            [FromQuery] long? companyId,
            [FromHeader(Name = "X-Company-Id")] long? companyIdHeader,
            ITenantContext tenantContext,
            ITrailerAirBrakeAndSuspensionService service,
            CancellationToken ct) =>
        {
            var cid = ResolveStrictTrailerCompanyId(companyId, companyIdHeader, request.CompanyId, tenantContext);
            if (cid <= 0) return Results.BadRequest(new { error = "Empresa requerida." });
            var actor = string.IsNullOrWhiteSpace(tenantContext.CurrentUser) ? "SYSTEM" : tenantContext.CurrentUser;
            var res = await service.SaveSuspensionCalibrationLegacyAsync(cid, request, actor, ct);
            return res.IsSuccess ? Results.Ok(res.Value) : Results.BadRequest(new { error = res.Error });
        }).WithName("TrailerMtto_SaveSuspensionCalibrationLegacy");

        group.MapDelete("/suspensions/legacy/{id:long}", async (
            long id,
            [FromQuery] long? companyId,
            [FromHeader(Name = "X-Company-Id")] long? companyIdHeader,
            ITenantContext tenantContext,
            ITrailerAirBrakeAndSuspensionService service,
            CancellationToken ct) =>
        {
            var cid = ResolveStrictTrailerCompanyId(companyId, companyIdHeader, null, tenantContext);
            if (cid <= 0) return Results.BadRequest(new { error = "Empresa requerida." });
            var actor = string.IsNullOrWhiteSpace(tenantContext.CurrentUser) ? "SYSTEM" : tenantContext.CurrentUser;
            var res = await service.DeleteSuspensionCalibrationLegacyAsync(cid, id, actor, ct);
            return res.IsSuccess ? Results.Ok(new { message = res.Value }) : Results.BadRequest(new { error = res.Error });
        }).WithName("TrailerMtto_DeleteSuspensionCalibrationLegacy");
    }
}
