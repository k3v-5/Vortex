using System.Threading;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Routing;
using Vortex.Application.Dtos;
using Vortex.Application.Interfaces;
using Vortex.Application.Tenancy;

namespace Vortex.Api.Endpoints.Fleet;

public static partial class TireLifecycleTelemetryEndpoints
{
    private static int ResolveStrictTireCompanyId(
        int? queryCompanyId,
        int? headerCompanyId,
        int? bodyCompanyId,
        ITenantContext ctx) =>
        queryCompanyId is > 0 ? queryCompanyId.Value
        : headerCompanyId is > 0 ? headerCompanyId.Value
        : bodyCompanyId is > 0 ? bodyCompanyId.Value
        : ctx.CurrentCompanyId > 0 ? ctx.CurrentCompanyId : 0;

    private static void MapRoadsideTalachasLegacyParity(RouteGroupBuilder group)
    {
        group.MapGet("/roadside-services/legacy/repair-types", async (
            [FromQuery] int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? companyIdHeader,
            ITenantContext tenantContext,
            ITireLifecycleTelemetryService service,
            CancellationToken ct) =>
        {
            var cid = ResolveStrictTireCompanyId(companyId, companyIdHeader, null, tenantContext);
            if (cid <= 0) return Results.BadRequest(new { error = "Empresa requerida." });
            var res = await service.ListTirePatchRepairTypesLegacyAsync(cid, ct);
            return res.IsSuccess ? Results.Ok(res.Value) : Results.BadRequest(new { error = res.Error });
        }).WithName("TireLifecycle_ListPatchRepairTypesLegacy");

        group.MapPost("/roadside-services/legacy/repair-types", async (
            [FromBody] SaveTirePatchRepairTypeRequest request,
            [FromQuery] int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? companyIdHeader,
            ITenantContext tenantContext,
            ITireLifecycleTelemetryService service,
            CancellationToken ct) =>
        {
            var cid = ResolveStrictTireCompanyId(companyId, companyIdHeader, request.CompanyId, tenantContext);
            if (cid <= 0) return Results.BadRequest(new { error = "Empresa requerida." });
            var actor = string.IsNullOrWhiteSpace(request.User)
                ? (tenantContext.CurrentUser ?? "SYSTEM")
                : request.User.Trim();
            var res = await service.SaveTirePatchRepairTypeLegacyAsync(cid, request, actor, ct);
            return res.IsSuccess ? Results.Ok(res.Value) : Results.BadRequest(new { error = res.Error });
        }).WithName("TireLifecycle_SavePatchRepairTypeLegacy");

        group.MapGet("/roadside-services/legacy", async (
            [FromQuery] int? operatorId,
            [FromQuery] int? supplierId,
            [FromQuery] int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? companyIdHeader,
            ITenantContext tenantContext,
            ITireLifecycleTelemetryService service,
            CancellationToken ct) =>
        {
            var cid = ResolveStrictTireCompanyId(companyId, companyIdHeader, null, tenantContext);
            if (cid <= 0) return Results.BadRequest(new { error = "Empresa requerida." });
            var res = await service.ListRoadsideRepairsLegacyAsync(cid, operatorId, supplierId, ct);
            return res.IsSuccess ? Results.Ok(res.Value) : Results.BadRequest(new { error = res.Error });
        }).WithName("TireLifecycle_ListRoadsideRepairsLegacy");

        group.MapGet("/roadside-services/legacy/{id:int}", async (
            int id,
            [FromQuery] int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? companyIdHeader,
            ITenantContext tenantContext,
            ITireLifecycleTelemetryService service,
            CancellationToken ct) =>
        {
            var cid = ResolveStrictTireCompanyId(companyId, companyIdHeader, null, tenantContext);
            if (cid <= 0) return Results.BadRequest(new { error = "Empresa requerida." });
            var res = await service.GetRoadsideRepairLegacyByIdAsync(cid, id, ct);
            return res.IsSuccess ? Results.Ok(res.Value) : Results.NotFound(new { error = res.Error });
        }).WithName("TireLifecycle_GetRoadsideRepairLegacyById");

        group.MapPost("/roadside-services/legacy", async (
            [FromBody] SaveTireRoadsideRepairLegacyRequest request,
            [FromQuery] int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? companyIdHeader,
            ITenantContext tenantContext,
            ITireLifecycleTelemetryService service,
            CancellationToken ct) =>
        {
            var cid = ResolveStrictTireCompanyId(companyId, companyIdHeader, request.CompanyId, tenantContext);
            if (cid <= 0) return Results.BadRequest(new { error = "Empresa requerida." });
            var actor = string.IsNullOrWhiteSpace(request.User)
                ? (tenantContext.CurrentUser ?? "SYSTEM")
                : request.User.Trim();
            var res = await service.SaveRoadsideRepairLegacyAsync(cid, request, actor, ct);
            return res.IsSuccess ? Results.Ok(res.Value) : Results.BadRequest(new { error = res.Error });
        }).WithName("TireLifecycle_SaveRoadsideRepairLegacy");

        group.MapDelete("/roadside-services/legacy/{id:int}", async (
            int id,
            [FromQuery] int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? companyIdHeader,
            ITenantContext tenantContext,
            ITireLifecycleTelemetryService service,
            CancellationToken ct) =>
        {
            var cid = ResolveStrictTireCompanyId(companyId, companyIdHeader, null, tenantContext);
            if (cid <= 0) return Results.BadRequest(new { error = "Empresa requerida." });
            var actor = tenantContext.CurrentUser ?? "SYSTEM";
            var res = await service.DeleteRoadsideRepairLegacyAsync(cid, id, actor, ct);
            return res.IsSuccess ? Results.Ok(new { message = res.Value }) : Results.BadRequest(new { error = res.Error });
        }).WithName("TireLifecycle_DeleteRoadsideRepairLegacy");
    }
}
