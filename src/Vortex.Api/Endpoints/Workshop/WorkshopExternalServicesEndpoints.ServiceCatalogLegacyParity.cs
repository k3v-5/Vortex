using System.Threading;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Routing;
using Vortex.Application.Dtos;
using Vortex.Application.Interfaces;
using Vortex.Application.Tenancy;

namespace Vortex.Api.Endpoints.Workshop;

public static partial class WorkshopExternalServicesEndpoints
{
    private static void MapServiceCatalogLegacyParity(RouteGroupBuilder group)
    {
        group.MapGet("/legacy/service-types", async (
            [FromQuery] int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? companyIdHeader,
            [FromQuery] string? search,
            ITenantContext tenantContext,
            IWorkshopExternalServicesService service,
            CancellationToken ct) =>
        {
            var cid = ResolveStrictServiceCatalogCompanyId(companyId, companyIdHeader, tenantContext);
            if (cid <= 0) return Results.BadRequest(new { error = "Empresa requerida." });
            var res = await service.ListExternalServiceCatalogLegacyAsync(cid, search, ct);
            return res.IsSuccess ? Results.Ok(res.Value) : Results.BadRequest(new { error = res.Error });
        }).WithName("WorkshopExternal_ListServiceTypesLegacy");

        group.MapGet("/legacy/service-types/{id:int}", async (
            int id,
            [FromQuery] int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? companyIdHeader,
            ITenantContext tenantContext,
            IWorkshopExternalServicesService service,
            CancellationToken ct) =>
        {
            var cid = ResolveStrictServiceCatalogCompanyId(companyId, companyIdHeader, tenantContext);
            if (cid <= 0) return Results.BadRequest(new { error = "Empresa requerida." });
            var res = await service.GetExternalServiceCatalogLegacyByIdAsync(cid, id, ct);
            return res.IsSuccess ? Results.Ok(res.Value) : Results.NotFound(new { error = res.Error });
        }).WithName("WorkshopExternal_GetServiceTypeLegacyById");

        group.MapPost("/legacy/service-types", async (
            [FromBody] SaveExternalMaintenanceServiceCatalogRequest request,
            [FromQuery] int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? companyIdHeader,
            ITenantContext tenantContext,
            IWorkshopExternalServicesService service,
            CancellationToken ct) =>
        {
            var cid = request.CompanyId > 0 ? request.CompanyId : ResolveStrictServiceCatalogCompanyId(companyId, companyIdHeader, tenantContext);
            if (cid <= 0) return Results.BadRequest(new { error = "Empresa requerida." });
            var actor = !string.IsNullOrWhiteSpace(request.User) ? request.User : tenantContext.CurrentUser;
            var res = await service.SaveExternalServiceCatalogLegacyAsync(request with { CompanyId = cid, User = actor }, ct);
            return res.IsSuccess ? Results.Ok(res.Value) : Results.BadRequest(new { error = res.Error });
        }).WithName("WorkshopExternal_SaveServiceTypeLegacy");

        group.MapDelete("/legacy/service-types/{id:int}", async (
            int id,
            [FromQuery] int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? companyIdHeader,
            ITenantContext tenantContext,
            IWorkshopExternalServicesService service,
            CancellationToken ct) =>
        {
            var cid = ResolveStrictServiceCatalogCompanyId(companyId, companyIdHeader, tenantContext);
            if (cid <= 0) return Results.BadRequest(new { error = "Empresa requerida." });
            var actor = string.IsNullOrWhiteSpace(tenantContext.CurrentUser) ? "SYSTEM" : tenantContext.CurrentUser;
            var res = await service.DeleteExternalServiceCatalogLegacyAsync(cid, id, actor, ct);
            return res.IsSuccess ? Results.Ok(new { message = res.Value }) : Results.BadRequest(new { error = res.Error });
        }).WithName("WorkshopExternal_DeleteServiceTypeLegacy");
    }

    private static int ResolveStrictServiceCatalogCompanyId(
        int? queryCompanyId,
        int? headerCompanyId,
        ITenantContext ctx)
    {
        if (queryCompanyId is > 0) return queryCompanyId.Value;
        if (headerCompanyId is > 0) return headerCompanyId.Value;
        return ctx.CurrentCompanyId > 0 ? ctx.CurrentCompanyId : 0;
    }
}
