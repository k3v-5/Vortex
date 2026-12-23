using System.Threading;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Routing;
using Vortex.Application.Features.SubcontractorCarriers;
using Vortex.Application.Tenancy;

namespace Vortex.Api.Endpoints.Operations;

public static partial class SubcontractorCarriersEndpoints
{
    private static void MapOwnerBankAccountsParity(RouteGroupBuilder group)
    {
        group.MapGet("/legacy/owner-bank-accounts/catalogs", async (
            [FromQuery] int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? companyIdHeader,
            ITenantContext tenantContext, ISubcontractorCarrierService service, CancellationToken ct) =>
        {
            var cid = ResolveStrictCompanyId(companyId, companyIdHeader, null, tenantContext);
            if (cid <= 0) return Results.BadRequest(new { error = "Empresa requerida." });
            var res = await service.GetOwnerBankCatalogsLegacyAsync(cid, ct);
            return res.IsSuccess ? Results.Ok(res.Value) : Results.BadRequest(new { error = res.Error });
        }).WithName("SubcontractorCarriers_GetOwnerBankCatalogsLegacy");

        group.MapGet("/legacy/owner-bank-accounts", async (
            [FromQuery] int? ownerCarrierId,
            [FromQuery] int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? companyIdHeader,
            ITenantContext tenantContext, ISubcontractorCarrierService service, CancellationToken ct) =>
        {
            var cid = ResolveStrictCompanyId(companyId, companyIdHeader, null, tenantContext);
            if (cid <= 0) return Results.BadRequest(new { error = "Empresa requerida." });
            var res = await service.ListOwnerBankAccountsLegacyAsync(cid, ownerCarrierId, ct);
            return res.IsSuccess ? Results.Ok(res.Value) : Results.BadRequest(new { error = res.Error });
        }).WithName("SubcontractorCarriers_ListOwnerBankAccountsLegacy");

        group.MapGet("/legacy/owner-bank-accounts/{id:int}", async (
            int id,
            [FromQuery] int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? companyIdHeader,
            ITenantContext tenantContext, ISubcontractorCarrierService service, CancellationToken ct) =>
        {
            var cid = ResolveStrictCompanyId(companyId, companyIdHeader, null, tenantContext);
            if (cid <= 0) return Results.BadRequest(new { error = "Empresa requerida." });
            var res = await service.GetOwnerBankAccountLegacyByIdAsync(cid, id, ct);
            return res.IsSuccess ? Results.Ok(res.Value) : Results.NotFound(new { error = res.Error });
        }).WithName("SubcontractorCarriers_GetOwnerBankAccountLegacyById");

        group.MapPost("/legacy/owner-bank-accounts", async (
            [FromBody] SaveOwnerBankAccountLegacyRequest request,
            [FromQuery] int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? companyIdHeader,
            ITenantContext tenantContext, ISubcontractorCarrierService service, CancellationToken ct) =>
        {
            var cid = ResolveStrictCompanyId(companyId, companyIdHeader, request.CompanyId, tenantContext);
            if (cid <= 0) return Results.BadRequest(new { error = "Empresa requerida." });
            var actor = !string.IsNullOrWhiteSpace(request.User) ? request.User : (tenantContext.CurrentUser ?? "SYSTEM");
            var res = await service.SaveOwnerBankAccountLegacyAsync(cid, request, actor, ct);
            return res.IsSuccess ? Results.Ok(res.Value) : Results.BadRequest(new { error = res.Error });
        }).WithName("SubcontractorCarriers_SaveOwnerBankAccountLegacy");

        group.MapDelete("/legacy/owner-bank-accounts/{id:int}", async (
            int id,
            [FromQuery] int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? companyIdHeader,
            ITenantContext tenantContext, ISubcontractorCarrierService service, CancellationToken ct) =>
        {
            var cid = ResolveStrictCompanyId(companyId, companyIdHeader, null, tenantContext);
            if (cid <= 0) return Results.BadRequest(new { error = "Empresa requerida." });
            var actor = tenantContext.CurrentUser ?? "SYSTEM";
            var res = await service.DeleteOwnerBankAccountLegacyAsync(cid, id, actor, ct);
            return res.IsSuccess ? Results.Ok(new { message = res.Value }) : Results.BadRequest(new { error = res.Error });
        }).WithName("SubcontractorCarriers_DeleteOwnerBankAccountLegacy");
    }

    private static int ResolveStrictCompanyId(
        int? queryCompanyId, int? headerCompanyId, int? bodyCompanyId, ITenantContext ctx)
    {
        if (queryCompanyId.HasValue && queryCompanyId.Value > 0) return queryCompanyId.Value;
        if (headerCompanyId.HasValue && headerCompanyId.Value > 0) return headerCompanyId.Value;
        if (bodyCompanyId.HasValue && bodyCompanyId.Value > 0) return bodyCompanyId.Value;
        return ctx.CurrentCompanyId > 0 ? ctx.CurrentCompanyId : 0;
    }
}
