using System.Threading;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Routing;
using Vortex.Application.Dtos;
using Vortex.Application.Interfaces;
using Vortex.Application.Tenancy;

namespace Vortex.Api.Endpoints.Operations;

public static partial class TrailerInterchangeEndpoints
{
    private static void MapInterchangeDamagesLegacyParity(RouteGroupBuilder group)
    {
        group.MapGet("/legacy/interchange-damages/catalogs", (ITrailerInterchangeService service) =>
        {
            var res = service.GetInterchangeDamageCatalogOptionsLegacy();
            return res.IsSuccess ? Results.Ok(res.Value) : Results.BadRequest(new { error = res.Error });
        }).WithName("TrailerInterchange_GetLegacyDamageCatalogOptions");

        group.MapGet("/legacy/interchange-damages", async (
            [FromQuery] string? search,
            [FromQuery] int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? companyIdHeader,
            ITenantContext tenantContext, ITrailerInterchangeService service, CancellationToken ct) =>
        {
            var cid = ResolveStrictInterchangeCompanyId(companyId, companyIdHeader, null, tenantContext);
            if (cid <= 0) return Results.BadRequest(new { error = "Empresa requerida." });
            var res = await service.ListInterchangeDamageCatalogLegacyAsync(cid, search, ct);
            return res.IsSuccess ? Results.Ok(res.Value) : Results.BadRequest(new { error = res.Error });
        }).WithName("TrailerInterchange_ListLegacyDamagesCatalog");

        group.MapGet("/legacy/interchange-damages/{id:int}", async (
            int id,
            [FromQuery] int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? companyIdHeader,
            ITenantContext tenantContext, ITrailerInterchangeService service, CancellationToken ct) =>
        {
            var cid = ResolveStrictInterchangeCompanyId(companyId, companyIdHeader, null, tenantContext);
            if (cid <= 0) return Results.BadRequest(new { error = "Empresa requerida." });
            var res = await service.GetInterchangeDamageCatalogLegacyByIdAsync(cid, id, ct);
            return res.IsSuccess ? Results.Ok(res.Value) : Results.NotFound(new { error = res.Error });
        }).WithName("TrailerInterchange_GetLegacyDamageCatalogById");

        group.MapPost("/legacy/interchange-damages", async (
            [FromBody] SaveTrailerInterchangeDamageCatalogRequest request,
            [FromQuery] int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? companyIdHeader,
            ITenantContext tenantContext, ITrailerInterchangeService service, CancellationToken ct) =>
        {
            var cid = ResolveStrictInterchangeCompanyId(companyId, companyIdHeader, request.CompanyId, tenantContext);
            if (cid <= 0) return Results.BadRequest(new { error = "Empresa requerida." });
            var actor = !string.IsNullOrWhiteSpace(request.User) ? request.User : (tenantContext.CurrentUser ?? "SYSTEM");
            var res = await service.SaveInterchangeDamageCatalogLegacyAsync(cid, request, actor, ct);
            return res.IsSuccess ? Results.Ok(res.Value) : Results.BadRequest(new { error = res.Error });
        }).WithName("TrailerInterchange_SaveLegacyDamageCatalog");

        group.MapDelete("/legacy/interchange-damages/{id:int}", async (
            int id,
            [FromQuery] int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? companyIdHeader,
            ITenantContext tenantContext, ITrailerInterchangeService service, CancellationToken ct) =>
        {
            var cid = ResolveStrictInterchangeCompanyId(companyId, companyIdHeader, null, tenantContext);
            if (cid <= 0) return Results.BadRequest(new { error = "Empresa requerida." });
            var actor = tenantContext.CurrentUser ?? "SYSTEM";
            var res = await service.DeleteInterchangeDamageCatalogLegacyAsync(cid, id, actor, ct);
            return res.IsSuccess ? Results.Ok(new { message = res.Value }) : Results.BadRequest(new { error = res.Error });
        }).WithName("TrailerInterchange_DeleteLegacyDamageCatalog");
    }

    private static int ResolveStrictInterchangeCompanyId(
        int? queryCompanyId, int? headerCompanyId, int? bodyCompanyId, ITenantContext ctx)
    {
        if (queryCompanyId.HasValue && queryCompanyId.Value > 0) return queryCompanyId.Value;
        if (headerCompanyId.HasValue && headerCompanyId.Value > 0) return headerCompanyId.Value;
        if (bodyCompanyId.HasValue && bodyCompanyId.Value > 0) return bodyCompanyId.Value;
        return ctx.CurrentCompanyId > 0 ? ctx.CurrentCompanyId : 0;
    }
}
