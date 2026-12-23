using System.Threading;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Routing;
using Vortex.Application.Dtos;
using Vortex.Application.Tenancy;
using YardMgmt = Vortex.Application.Features.YardManagement;

namespace Vortex.Api.Endpoints.Operations;

public static class YardManagementSystemEndpointsD0188LegacyParity
{
    public static void MapPatiosLegacyParity(RouteGroupBuilder yardMgmtGroup)
    {
        yardMgmtGroup.MapGet("/legacy/patios", async (
            [FromQuery] int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? companyIdHeader,
            ITenantContext tenantContext,
            YardMgmt.IYardManagementService service,
            CancellationToken ct) =>
        {
            var cid = ResolveStrictTenantId(companyId, companyIdHeader, null, tenantContext);
            if (cid <= 0) return Results.BadRequest(new { error = "Empresa requerida." });

            var result = await service.ListPatiosLegacyAsync(cid, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(new { error = result.Error });
        }).WithName("YardSystem_ListPatiosLegacy");

        yardMgmtGroup.MapGet("/legacy/patios/{id:int}", async (
            int id,
            [FromQuery] int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? companyIdHeader,
            ITenantContext tenantContext,
            YardMgmt.IYardManagementService service,
            CancellationToken ct) =>
        {
            var cid = ResolveStrictTenantId(companyId, companyIdHeader, null, tenantContext);
            if (cid <= 0) return Results.BadRequest(new { error = "Empresa requerida." });

            var result = await service.GetPatioByIdLegacyAsync(cid, id, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.NotFound(new { error = result.Error });
        }).WithName("YardSystem_GetPatioByIdLegacy");

        yardMgmtGroup.MapPost("/legacy/patios", async (
            [FromQuery] int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? companyIdHeader,
            [FromBody] SaveYardPatioLegacyRequest request,
            ITenantContext tenantContext,
            YardMgmt.IYardManagementService service,
            CancellationToken ct) =>
        {
            var cid = ResolveStrictTenantId(companyId, companyIdHeader, request.CompanyId, tenantContext);
            if (cid <= 0) return Results.BadRequest(new { error = "Empresa requerida." });

            var result = await service.SavePatioLegacyAsync(request with { CompanyId = cid }, ct);
            return result.IsSuccess
                ? Results.Ok(new { message = result.Value.Message, data = result.Value.Data })
                : Results.BadRequest(new { error = result.Error });
        }).WithName("YardSystem_SavePatioLegacy");

        yardMgmtGroup.MapDelete("/legacy/patios/{id:int}", async (
            int id,
            [FromQuery] int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? companyIdHeader,
            [FromQuery] string? user,
            ITenantContext tenantContext,
            YardMgmt.IYardManagementService service,
            CancellationToken ct) =>
        {
            var cid = ResolveStrictTenantId(companyId, companyIdHeader, null, tenantContext);
            if (cid <= 0) return Results.BadRequest(new { error = "Empresa requerida." });

            var actor = !string.IsNullOrWhiteSpace(user) ? user : (tenantContext.CurrentUser ?? "SYSTEM");
            var result = await service.DeletePatioLegacyAsync(cid, id, actor, ct);
            return result.IsSuccess
                ? Results.Ok(new { message = result.Value })
                : Results.BadRequest(new { error = result.Error });
        }).WithName("YardSystem_DeletePatioLegacy");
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
