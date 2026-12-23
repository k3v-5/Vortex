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
    private static void MapReturnOrdersLegacyParity(RouteGroupBuilder group)
    {
        group.MapGet("/return-orders/legacy/types", async (
            [FromQuery] int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? companyIdHeader,
            ITenantContext tenantContext, ISpecializedDispatchService service, CancellationToken ct) =>
        {
            var cid = ResolveStrictDispatchCompanyId(companyId, companyIdHeader, tenantContext);
            if (cid <= 0) return Results.BadRequest(new { error = "Empresa requerida." });
            var res = await service.ListReturnTypesLegacyAsync(cid, ct);
            return res.IsSuccess ? Results.Ok(res.Value) : Results.BadRequest(new { error = res.Error });
        }).WithName("SpecializedDispatch_ListReturnTypesLegacy");

        group.MapGet("/return-orders/legacy/{id:int}", async (
            int id,
            [FromQuery] int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? companyIdHeader,
            ITenantContext tenantContext, ISpecializedDispatchService service, CancellationToken ct) =>
        {
            var cid = ResolveStrictDispatchCompanyId(companyId, companyIdHeader, tenantContext);
            if (cid <= 0) return Results.BadRequest(new { error = "Empresa requerida." });
            var res = await service.GetReturnOrderLegacyByIdAsync(cid, id, ct);
            return res.IsSuccess ? Results.Ok(res.Value) : Results.BadRequest(new { error = res.Error });
        }).WithName("SpecializedDispatch_GetReturnOrderLegacyById");

        group.MapPost("/return-orders/legacy", async (
            [FromBody] SaveReturnOrderLegacyRequest request,
            [FromQuery] int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? companyIdHeader,
            ITenantContext tenantContext, ISpecializedDispatchService service, CancellationToken ct) =>
        {
            var cid = ResolveStrictDispatchCompanyId(companyId, companyIdHeader, tenantContext);
            if (cid <= 0) return Results.BadRequest(new { error = "Empresa requerida." });
            var actor = string.IsNullOrWhiteSpace(tenantContext.CurrentUser) ? "SYSTEM" : tenantContext.CurrentUser;
            var res = await service.SaveReturnDestinationLegacyAsync(cid, request, actor, ct);
            return res.IsSuccess ? Results.Ok(res.Value) : Results.BadRequest(new { error = res.Error });
        }).WithName("SpecializedDispatch_SaveReturnDestinationLegacy");

        group.MapPost("/return-orders/legacy/generate", async (
            [FromBody] GenerateReturnOrderLegacyRequest request,
            [FromQuery] int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? companyIdHeader,
            ITenantContext tenantContext, ISpecializedDispatchService service, CancellationToken ct) =>
        {
            var cid = ResolveStrictDispatchCompanyId(companyId, companyIdHeader, tenantContext);
            if (cid <= 0) return Results.BadRequest(new { error = "Empresa requerida." });
            var actor = string.IsNullOrWhiteSpace(tenantContext.CurrentUser) ? "SYSTEM" : tenantContext.CurrentUser;
            var res = await service.GenerateReturnOrderLegacyAsync(cid, request, actor, ct);
            return res.IsSuccess ? Results.Ok(res.Value) : Results.BadRequest(new { error = res.Error });
        }).WithName("SpecializedDispatch_GenerateReturnOrderLegacy");
    }

    private static int ResolveStrictDispatchCompanyId(int? companyId, int? headerId, ITenantContext tenant)
        => companyId ?? headerId ?? (tenant.CurrentCompanyId > 0 ? tenant.CurrentCompanyId : 0);
}
