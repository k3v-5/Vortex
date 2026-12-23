using System.Threading;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Routing;
using Vortex.Application.Dtos;
using Vortex.Application.Interfaces;
using Vortex.Application.Tenancy;

namespace Vortex.Api.Endpoints.Procurement;

public static partial class VendorPortalEndpoints
{
    private static void MapAccountsLegacyParity(RouteGroupBuilder group)
    {
        group.MapGet("/legacy/accounts", async (
            [FromQuery] string? search,
            [FromQuery] int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? companyIdHeader,
            ITenantContext tenantContext, IVendorPortalService service, CancellationToken ct) =>
        {
            var cid = ResolveStrictVendorPortalCompanyId(companyId, companyIdHeader, null, tenantContext);
            if (cid <= 0) return Results.BadRequest(new { error = "Empresa requerida." });
            var res = await service.ListLegacyAccountsAsync(cid, search, ct);
            return res.IsSuccess ? Results.Ok(res.Value) : Results.BadRequest(new { error = res.Error });
        }).WithName("VendorPortal_ListAccountsLegacy");

        group.MapGet("/legacy/accounts/{id:int}", async (
            int id,
            [FromQuery] int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? companyIdHeader,
            ITenantContext tenantContext, IVendorPortalService service, CancellationToken ct) =>
        {
            var cid = ResolveStrictVendorPortalCompanyId(companyId, companyIdHeader, null, tenantContext);
            if (cid <= 0) return Results.BadRequest(new { error = "Empresa requerida." });
            var res = await service.GetLegacyAccountByIdAsync(cid, id, ct);
            return res.IsSuccess ? Results.Ok(res.Value) : Results.NotFound(new { error = res.Error });
        }).WithName("VendorPortal_GetAccountLegacyById");

        group.MapPost("/legacy/accounts", async (
            [FromBody] SaveVendorPortalLegacyAccountRequest request,
            [FromQuery] int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? companyIdHeader,
            ITenantContext tenantContext, IVendorPortalService service, CancellationToken ct) =>
        {
            var cid = ResolveStrictVendorPortalCompanyId(companyId, companyIdHeader, request.CompanyId, tenantContext);
            if (cid <= 0) return Results.BadRequest(new { error = "Empresa requerida." });
            var actor = !string.IsNullOrWhiteSpace(request.User) ? request.User : (tenantContext.CurrentUser ?? "SYSTEM");
            var res = await service.SaveLegacyAccountAsync(cid, request, actor, ct);
            return res.IsSuccess ? Results.Ok(res.Value) : Results.BadRequest(new { error = res.Error });
        }).WithName("VendorPortal_SaveAccountLegacy");

        group.MapDelete("/legacy/accounts/{id:int}", async (
            int id,
            [FromQuery] int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? companyIdHeader,
            ITenantContext tenantContext, IVendorPortalService service, CancellationToken ct) =>
        {
            var cid = ResolveStrictVendorPortalCompanyId(companyId, companyIdHeader, null, tenantContext);
            if (cid <= 0) return Results.BadRequest(new { error = "Empresa requerida." });
            var actor = tenantContext.CurrentUser ?? "SYSTEM";
            var res = await service.DeleteLegacyAccountAsync(cid, id, actor, ct);
            return res.IsSuccess ? Results.Ok(new { message = res.Value }) : Results.BadRequest(new { error = res.Error });
        }).WithName("VendorPortal_DeleteAccountLegacy");
    }

    private static int ResolveStrictVendorPortalCompanyId(
        int? queryCompanyId, int? headerCompanyId, int? bodyCompanyId, ITenantContext ctx)
    {
        if (queryCompanyId.HasValue && queryCompanyId.Value > 0) return queryCompanyId.Value;
        if (headerCompanyId.HasValue && headerCompanyId.Value > 0) return headerCompanyId.Value;
        if (bodyCompanyId.HasValue && bodyCompanyId.Value > 0) return bodyCompanyId.Value;
        return ctx.CurrentCompanyId > 0 ? ctx.CurrentCompanyId : 0;
    }
}
