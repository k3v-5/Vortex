using System.Threading;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Routing;
using Vortex.Application.Dtos;
using Vortex.Application.Features.SpecializedDispatch.Services;
using Vortex.Application.Tenancy;

namespace Vortex.Api.Endpoints.Operations;

public static partial class SpecializedDispatchEndpoints
{
    private static void MapSpecialRoutesLegacyParity(RouteGroupBuilder group)
    {
        group.MapGet("/special-routes/legacy/bases", async (
            [FromQuery] int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? companyIdHeader,
            ITenantContext tenantContext,
            ISpecializedDispatchService service,
            CancellationToken ct) =>
        {
            var cid = ResolveStrictSpecialRouteCid(0, companyId, companyIdHeader, tenantContext);
            if (cid <= 0) return Results.BadRequest(new { error = "Empresa requerida." });
            var res = await service.ListSpecialRouteBasesLegacyAsync(cid, ct);
            return res.IsSuccess ? Results.Ok(res.Value) : Results.BadRequest(new { error = res.Error });
        }).WithName("SpecializedDispatch_ListSpecialRouteBasesLegacy");

        group.MapGet("/special-routes/legacy/{id:int}", async (
            int id,
            [FromQuery] int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? companyIdHeader,
            ITenantContext tenantContext,
            ISpecializedDispatchService service,
            CancellationToken ct) =>
        {
            var cid = ResolveStrictSpecialRouteCid(0, companyId, companyIdHeader, tenantContext);
            if (cid <= 0) return Results.BadRequest(new { error = "Empresa requerida." });
            var res = await service.GetSpecialRouteLegacyByIdAsync(cid, id, ct);
            return res.IsSuccess ? Results.Ok(res.Value) : Results.NotFound(new { error = res.Error });
        }).WithName("SpecializedDispatch_GetSpecialRouteLegacyById");

        group.MapPost("/special-routes/legacy", async (
            [FromBody] SaveSpecialRouteLegacyRequest request,
            [FromQuery] int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? companyIdHeader,
            ITenantContext tenantContext,
            ISpecializedDispatchService service,
            CancellationToken ct) =>
        {
            var cid = ResolveStrictSpecialRouteCid(request.CompanyId, companyId, companyIdHeader, tenantContext);
            if (cid <= 0) return Results.BadRequest(new { error = "Empresa requerida." });
            var actor = string.IsNullOrWhiteSpace(tenantContext.CurrentUser) ? "SYSTEM" : tenantContext.CurrentUser;
            var res = await service.SaveSpecialRouteLegacyAsync(cid, request, actor, ct);
            return res.IsSuccess ? Results.Ok(res.Value) : Results.BadRequest(new { error = res.Error });
        }).WithName("SpecializedDispatch_SaveSpecialRouteLegacy");

        group.MapDelete("/special-routes/legacy/{id:int}", async (
            int id,
            [FromQuery] string? user,
            [FromQuery] int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? companyIdHeader,
            ITenantContext tenantContext,
            ISpecializedDispatchService service,
            CancellationToken ct) =>
        {
            var cid = ResolveStrictSpecialRouteCid(0, companyId, companyIdHeader, tenantContext);
            if (cid <= 0) return Results.BadRequest(new { error = "Empresa requerida." });
            var actor = !string.IsNullOrWhiteSpace(user) ? user : (tenantContext.CurrentUser ?? "SYSTEM");
            var res = await service.DeleteSpecialRouteLegacyAsync(cid, id, actor, ct);
            return res.IsSuccess ? Results.Ok(new { message = res.Value }) : Results.BadRequest(new { error = res.Error });
        }).WithName("SpecializedDispatch_DeleteSpecialRouteLegacy");

        group.MapGet("/special-routes/legacy/{routeId:int}/segments", async (
            int routeId,
            [FromQuery] int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? companyIdHeader,
            ITenantContext tenantContext,
            ISpecializedDispatchService service,
            CancellationToken ct) =>
        {
            var cid = ResolveStrictSpecialRouteCid(0, companyId, companyIdHeader, tenantContext);
            if (cid <= 0) return Results.BadRequest(new { error = "Empresa requerida." });
            var res = await service.GetSpecialRouteSegmentsDetailLegacyAsync(cid, routeId, ct);
            return res.IsSuccess ? Results.Ok(res.Value) : Results.BadRequest(new { error = res.Error });
        }).WithName("SpecializedDispatch_GetSpecialRouteSegmentsDetailLegacy");

        group.MapPost("/special-routes/legacy/{routeId:int}/segments", async (
            int routeId,
            [FromBody] AddSpecialRouteSegmentLegacyRequest request,
            [FromQuery] int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? companyIdHeader,
            ITenantContext tenantContext,
            ISpecializedDispatchService service,
            CancellationToken ct) =>
        {
            var cid = ResolveStrictSpecialRouteCid(request.CompanyId, companyId, companyIdHeader, tenantContext);
            if (cid <= 0) return Results.BadRequest(new { error = "Empresa requerida." });
            var actor = string.IsNullOrWhiteSpace(tenantContext.CurrentUser) ? "SYSTEM" : tenantContext.CurrentUser;
            var res = await service.AddSpecialRouteSegmentLegacyAsync(cid, request with { RouteId = routeId }, actor, ct);
            return res.IsSuccess ? Results.Ok(res.Value) : Results.BadRequest(new { error = res.Error });
        }).WithName("SpecializedDispatch_AddSpecialRouteSegmentLegacy");

        group.MapDelete("/special-routes/legacy/{routeId:int}/segments/{segmentLinkId:int}", async (
            int routeId,
            int segmentLinkId,
            [FromQuery] string? user,
            [FromQuery] int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? companyIdHeader,
            ITenantContext tenantContext,
            ISpecializedDispatchService service,
            CancellationToken ct) =>
        {
            var cid = ResolveStrictSpecialRouteCid(0, companyId, companyIdHeader, tenantContext);
            if (cid <= 0) return Results.BadRequest(new { error = "Empresa requerida." });
            var actor = !string.IsNullOrWhiteSpace(user) ? user : (tenantContext.CurrentUser ?? "SYSTEM");
            var res = await service.DeleteSpecialRouteSegmentLegacyAsync(cid, routeId, segmentLinkId, actor, ct);
            return res.IsSuccess ? Results.Ok(new { message = res.Value }) : Results.BadRequest(new { error = res.Error });
        }).WithName("SpecializedDispatch_DeleteSpecialRouteSegmentLegacy");

        group.MapGet("/special-routes/legacy/{routeId:int}/extra-diesel-benchmark", async (
            int routeId,
            [FromQuery] decimal extraDieselKm,
            [FromQuery] int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? companyIdHeader,
            ITenantContext tenantContext,
            ISpecializedDispatchService service,
            CancellationToken ct) =>
        {
            var cid = ResolveStrictSpecialRouteCid(0, companyId, companyIdHeader, tenantContext);
            if (cid <= 0) return Results.BadRequest(new { error = "Empresa requerida." });
            var res = await service.CalculateExtraDieselByFamilyLegacyAsync(cid, routeId, extraDieselKm, ct);
            return res.IsSuccess ? Results.Ok(res.Value) : Results.BadRequest(new { error = res.Error });
        }).WithName("SpecializedDispatch_CalculateExtraDieselByFamilyLegacy");
    }

    private static int ResolveStrictSpecialRouteCid(
        int bodyCompanyId, int? queryCompanyId, int? headerCompanyId, ITenantContext tenant)
    {
        if (bodyCompanyId > 0) return bodyCompanyId;
        if (queryCompanyId is > 0) return queryCompanyId.Value;
        if (headerCompanyId is > 0) return headerCompanyId.Value;
        return tenant.CurrentCompanyId > 0 ? tenant.CurrentCompanyId : 0;
    }
}
