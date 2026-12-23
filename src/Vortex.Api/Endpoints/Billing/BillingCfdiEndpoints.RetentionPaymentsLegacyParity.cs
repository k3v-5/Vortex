using System.Threading;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Routing;
using Vortex.Application.Dtos;
using Vortex.Application.Interfaces;
using Vortex.Application.Tenancy;

namespace Vortex.Api.Endpoints.Billing;

public static partial class BillingCfdiEndpoints
{
    private static void MapRetentionsLegacyParity(RouteGroupBuilder group)
    {
        group.MapGet("/retentions/legacy/catalogs", async (
            [FromQuery] int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? companyIdHeader,
            ITenantContext tenantContext, IBillingAndCfdiService service, CancellationToken ct) =>
        {
            var cid = ResolveStrictRetentionCompanyId(companyId, companyIdHeader, tenantContext);
            if (cid <= 0) return Results.BadRequest(new { error = "Empresa requerida." });
            var res = await service.GetRetentionLegacyCatalogsAsync(cid, ct);
            return res.IsSuccess ? Results.Ok(res.Value) : Results.BadRequest(new { error = res.Error });
        }).WithName("BillingCfdi_GetRetentionLegacyCatalogs");

        group.MapGet("/retentions/legacy/{id:long}", async (
            long id,
            [FromQuery] int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? companyIdHeader,
            ITenantContext tenantContext, IBillingAndCfdiService service, CancellationToken ct) =>
        {
            var cid = ResolveStrictRetentionCompanyId(companyId, companyIdHeader, tenantContext);
            if (cid <= 0) return Results.BadRequest(new { error = "Empresa requerida." });
            var res = await service.GetRetentionLegacyByIdAsync(cid, id, ct);
            return res.IsSuccess ? Results.Ok(res.Value) : Results.BadRequest(new { error = res.Error });
        }).WithName("BillingCfdi_GetRetentionLegacyById");

        group.MapPost("/retentions/legacy", async (
            [FromBody] SaveRetentionHeaderLegacyRequest request,
            [FromQuery] int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? companyIdHeader,
            ITenantContext tenantContext, IBillingAndCfdiService service, CancellationToken ct) =>
        {
            var cid = ResolveStrictRetentionCompanyId(companyId, companyIdHeader, tenantContext);
            if (cid <= 0) return Results.BadRequest(new { error = "Empresa requerida." });
            var actor = string.IsNullOrWhiteSpace(tenantContext.CurrentUser) ? "SYSTEM" : tenantContext.CurrentUser;
            var res = await service.SaveRetentionHeaderLegacyAsync(cid, request, actor, ct);
            return res.IsSuccess ? Results.Ok(res.Value) : Results.BadRequest(new { error = res.Error });
        }).WithName("BillingCfdi_SaveRetentionHeaderLegacy");

        group.MapPost("/retentions/legacy/details", async (
            [FromBody] AddRetentionDetailLineRequest request,
            [FromQuery] int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? companyIdHeader,
            ITenantContext tenantContext, IBillingAndCfdiService service, CancellationToken ct) =>
        {
            var cid = ResolveStrictRetentionCompanyId(companyId, companyIdHeader, tenantContext);
            if (cid <= 0) return Results.BadRequest(new { error = "Empresa requerida." });
            var actor = string.IsNullOrWhiteSpace(tenantContext.CurrentUser) ? "SYSTEM" : tenantContext.CurrentUser;
            var res = await service.SaveRetentionDetailLineLegacyAsync(cid, request, actor, ct);
            return res.IsSuccess ? Results.Ok(res.Value) : Results.BadRequest(new { error = res.Error });
        }).WithName("BillingCfdi_SaveRetentionDetailLegacy");

        group.MapDelete("/retentions/legacy/details/{detailId:int}", async (
            int detailId,
            [FromQuery] int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? companyIdHeader,
            ITenantContext tenantContext, IBillingAndCfdiService service, CancellationToken ct) =>
        {
            var cid = ResolveStrictRetentionCompanyId(companyId, companyIdHeader, tenantContext);
            if (cid <= 0) return Results.BadRequest(new { error = "Empresa requerida." });
            var actor = string.IsNullOrWhiteSpace(tenantContext.CurrentUser) ? "SYSTEM" : tenantContext.CurrentUser;
            var res = await service.DeleteRetentionDetailLineLegacyAsync(cid, detailId, actor, ct);
            return res.IsSuccess ? Results.Ok(new { message = res.Value }) : Results.BadRequest(new { error = res.Error });
        }).WithName("BillingCfdi_DeleteRetentionDetailLegacy");

        group.MapPost("/retentions/legacy/dividends", async (
            [FromBody] SaveRetentionDividendComplementRequest request,
            [FromQuery] int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? companyIdHeader,
            ITenantContext tenantContext, IBillingAndCfdiService service, CancellationToken ct) =>
        {
            var cid = ResolveStrictRetentionCompanyId(companyId, companyIdHeader, tenantContext);
            if (cid <= 0) return Results.BadRequest(new { error = "Empresa requerida." });
            var actor = string.IsNullOrWhiteSpace(tenantContext.CurrentUser) ? "SYSTEM" : tenantContext.CurrentUser;
            var res = await service.SaveRetentionDividendComplementLegacyAsync(cid, request, actor, ct);
            return res.IsSuccess ? Results.Ok(res.Value) : Results.BadRequest(new { error = res.Error });
        }).WithName("BillingCfdi_SaveRetentionDividendLegacy");

        group.MapPost("/retentions/legacy/{retentionId:long}/stamp-or-pdf", async (
            long retentionId,
            [FromQuery] bool rebuildPdfOnly,
            [FromQuery] int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? companyIdHeader,
            ITenantContext tenantContext, IBillingAndCfdiService service, CancellationToken ct) =>
        {
            var cid = ResolveStrictRetentionCompanyId(companyId, companyIdHeader, tenantContext);
            if (cid <= 0) return Results.BadRequest(new { error = "Empresa requerida." });
            var actor = string.IsNullOrWhiteSpace(tenantContext.CurrentUser) ? "SYSTEM" : tenantContext.CurrentUser;
            var res = await service.StampOrRebuildRetentionPdfLegacyAsync(cid, retentionId, rebuildPdfOnly, actor, ct);
            return res.IsSuccess ? Results.Ok(res.Value) : Results.BadRequest(new { error = res.Error });
        }).WithName("BillingCfdi_StampOrRebuildRetentionPdfLegacy");

        group.MapDelete("/retentions/legacy/{retentionId:long}", async (
            long retentionId,
            [FromQuery] bool cancelDividendOnly,
            [FromQuery] int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? companyIdHeader,
            ITenantContext tenantContext, IBillingAndCfdiService service, CancellationToken ct) =>
        {
            var cid = ResolveStrictRetentionCompanyId(companyId, companyIdHeader, tenantContext);
            if (cid <= 0) return Results.BadRequest(new { error = "Empresa requerida." });
            var actor = string.IsNullOrWhiteSpace(tenantContext.CurrentUser) ? "SYSTEM" : tenantContext.CurrentUser;
            var res = await service.DeleteRetentionLegacyAsync(cid, retentionId, cancelDividendOnly, actor, ct);
            return res.IsSuccess ? Results.Ok(new { message = res.Value }) : Results.BadRequest(new { error = res.Error });
        }).WithName("BillingCfdi_DeleteRetentionLegacy");
    }

    private static int ResolveStrictRetentionCompanyId(int? companyId, int? headerId, ITenantContext tenant)
        => companyId ?? headerId ?? (tenant.CurrentCompanyId > 0 ? tenant.CurrentCompanyId : 0);
}
