using System.Threading;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Routing;
using Vortex.Application.Dtos;
using Vortex.Application.Interfaces;
using Vortex.Application.Tenancy;
using Vortex.Common.Results;

namespace Vortex.Api.Endpoints.Billing;

public static partial class BillingCfdiEndpoints
{
    private static void MapD01113UsoCfdiLegacyParity(RouteGroupBuilder group)
    {
        group.MapGet("/legacy/uso-cfdi", async (
            [FromQuery] int? companyId,
            [FromQuery] string? search,
            [FromQuery] string? status,
            [FromHeader(Name = "X-Company-Id")] int? companyIdHeader,
            ITenantContext tenantContext,
            ISatCfdiUseLegacyService service,
            CancellationToken ct) =>
        {
            var cid = ResolveStrictCompanyId(0, companyId, companyIdHeader, tenantContext);
            if (cid <= 0) return Results.BadRequest(new { error = "Empresa requerida." });
            return MapLegacyResult(await service.ListAsync(cid, search, status, ct));
        }).WithName("BillingCfdi_D01113_ListUsoCfdi");

        group.MapGet("/legacy/uso-cfdi/{id:int}", async (
            int id,
            [FromQuery] int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? companyIdHeader,
            ITenantContext tenantContext,
            ISatCfdiUseLegacyService service,
            CancellationToken ct) =>
        {
            var cid = ResolveStrictCompanyId(0, companyId, companyIdHeader, tenantContext);
            if (cid <= 0) return Results.BadRequest(new { error = "Empresa requerida." });
            return MapLegacyResult(await service.GetByIdAsync(cid, id, ct));
        }).WithName("BillingCfdi_D01113_GetUsoCfdiById");

        group.MapPost("/legacy/uso-cfdi", async (
            [FromBody] SaveSatCfdiUseLegacyRequest request,
            [FromQuery] int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? companyIdHeader,
            ITenantContext tenantContext,
            ISatCfdiUseLegacyService service,
            CancellationToken ct) =>
        {
            var cid = ResolveStrictCompanyId(request.CompanyId, companyId, companyIdHeader, tenantContext);
            if (cid <= 0) return Results.BadRequest(new { error = "Empresa requerida." });
            var actor = !string.IsNullOrWhiteSpace(request.ActorUser) ? request.ActorUser : (!string.IsNullOrWhiteSpace(tenantContext.CurrentUser) ? tenantContext.CurrentUser : "SYSTEM");
            return MapLegacyResult(await service.SaveAsync(request with { CompanyId = cid, ActorUser = actor }, ct));
        }).WithName("BillingCfdi_D01113_SaveUsoCfdi");

        group.MapDelete("/legacy/uso-cfdi/{id:int}", async (
            int id,
            [FromQuery] int? companyId,
            [FromQuery] string? actorUser,
            [FromHeader(Name = "X-Company-Id")] int? companyIdHeader,
            ITenantContext tenantContext,
            ISatCfdiUseLegacyService service,
            CancellationToken ct) =>
        {
            var cid = ResolveStrictCompanyId(0, companyId, companyIdHeader, tenantContext);
            if (cid <= 0) return Results.BadRequest(new { error = "Empresa requerida." });
            var actor = !string.IsNullOrWhiteSpace(actorUser) ? actorUser : (!string.IsNullOrWhiteSpace(tenantContext.CurrentUser) ? tenantContext.CurrentUser : "SYSTEM");
            return MapLegacyResult(await service.DeleteAsync(cid, id, actor, ct));
        }).WithName("BillingCfdi_D01113_DeleteUsoCfdi");
    }

    private static int ResolveStrictCompanyId(int bodyCid, int? queryCid, int? headerCid, ITenantContext ctx) =>
        bodyCid > 0 ? bodyCid : (queryCid is > 0 ? queryCid.Value : (headerCid is > 0 ? headerCid.Value : (ctx.CurrentCompanyId > 0 ? ctx.CurrentCompanyId : 0)));

    private static IResult MapLegacyResult<T>(Result<T> result)
    {
        if (result.IsSuccess) return Results.Ok(result.Value);
        return result.ErrorCode switch
        {
            "NOT_FOUND" => Results.NotFound(new { error = result.Error, errorCode = result.ErrorCode }),
            "CONFLICT" => Results.Conflict(new { error = result.Error, errorCode = result.ErrorCode }),
            _ => Results.BadRequest(new { error = result.Error, errorCode = result.ErrorCode })
        };
    }
}
