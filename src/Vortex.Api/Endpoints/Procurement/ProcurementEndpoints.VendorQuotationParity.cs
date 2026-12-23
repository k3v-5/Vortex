using System.Threading;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Routing;
using Vortex.Application.Features.Procurement;
using Vortex.Application.Tenancy;

namespace Vortex.Api.Endpoints.Procurement;

public static partial class ProcurementEndpoints
{
    private static void MapVendorQuotationParityEndpoints(RouteGroupBuilder procurementGroup)
    {
        procurementGroup.MapGet("/vendor-quotations-legacy", async (
            [FromQuery] int? requisitionId,
            [FromQuery] int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? companyIdHeader,
            ITenantContext tenantContext, IProcurementService service, CancellationToken ct) =>
        {
            var cid = ResolveStrictProcurementCompanyId(companyId, companyIdHeader, null, tenantContext);
            if (cid <= 0) return Results.BadRequest(new { error = "Empresa requerida." });
            var res = await service.ListVendorQuotationsLegacyAsync(cid, requisitionId, ct);
            return res.IsSuccess ? Results.Ok(res.Value) : Results.BadRequest(new { error = res.Error });
        }).WithName("Procurement_ListVendorQuotationsLegacy");

        procurementGroup.MapGet("/vendor-quotations-legacy/{id:int}", async (
            int id,
            [FromQuery] int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? companyIdHeader,
            ITenantContext tenantContext, IProcurementService service, CancellationToken ct) =>
        {
            var cid = ResolveStrictProcurementCompanyId(companyId, companyIdHeader, null, tenantContext);
            if (cid <= 0) return Results.BadRequest(new { error = "Empresa requerida." });
            var res = await service.GetVendorQuotationByIdLegacyAsync(cid, id, ct);
            return res.IsSuccess ? Results.Ok(res.Value) : Results.BadRequest(new { error = res.Error });
        }).WithName("Procurement_GetVendorQuotationByIdLegacy");

        procurementGroup.MapPost("/vendor-quotations-legacy", async (
            [FromQuery] int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? companyIdHeader,
            [FromBody] SaveVendorQuotationLegacyRequest request,
            ITenantContext tenantContext, IProcurementService service, CancellationToken ct) =>
        {
            var cid = ResolveStrictProcurementCompanyId(companyId, companyIdHeader, request.CompanyId, tenantContext);
            if (cid <= 0) return Results.BadRequest(new { error = "Empresa requerida." });
            var actor = tenantContext.CurrentUser ?? request.User ?? "SYSTEM";
            var res = await service.SaveVendorQuotationLegacyAsync(cid, request, actor, ct);
            return res.IsSuccess ? Results.Ok(res.Value) : Results.BadRequest(new { error = res.Error });
        }).WithName("Procurement_SaveVendorQuotationLegacy");

        procurementGroup.MapPost("/vendor-quotations-legacy/{id:int}/authorize", async (
            int id,
            [FromQuery] int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? companyIdHeader,
            ITenantContext tenantContext, IProcurementService service, CancellationToken ct) =>
        {
            var cid = ResolveStrictProcurementCompanyId(companyId, companyIdHeader, null, tenantContext);
            if (cid <= 0) return Results.BadRequest(new { error = "Empresa requerida." });
            var actor = tenantContext.CurrentUser ?? "SYSTEM";
            var res = await service.AuthorizeVendorQuotationLegacyAsync(cid, id, actor, ct);
            return res.IsSuccess ? Results.Ok(res.Value) : Results.BadRequest(new { error = res.Error });
        }).WithName("Procurement_AuthorizeVendorQuotationLegacy");

        procurementGroup.MapDelete("/vendor-quotations-legacy/{id:int}", async (
            int id,
            [FromQuery] int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? companyIdHeader,
            ITenantContext tenantContext, IProcurementService service, CancellationToken ct) =>
        {
            var cid = ResolveStrictProcurementCompanyId(companyId, companyIdHeader, null, tenantContext);
            if (cid <= 0) return Results.BadRequest(new { error = "Empresa requerida." });
            var actor = tenantContext.CurrentUser ?? "SYSTEM";
            var res = await service.DeleteVendorQuotationLegacyAsync(cid, id, actor, ct);
            return res.IsSuccess ? Results.Ok(new { message = res.Value }) : Results.BadRequest(new { error = res.Error });
        }).WithName("Procurement_DeleteVendorQuotationLegacy");
    }

    private static int ResolveStrictProcurementCompanyId(
        int? queryCompanyId, int? headerCompanyId, int? bodyCompanyId, ITenantContext ctx)
    {
        if (queryCompanyId.HasValue && queryCompanyId.Value > 0) return queryCompanyId.Value;
        if (headerCompanyId.HasValue && headerCompanyId.Value > 0) return headerCompanyId.Value;
        if (bodyCompanyId.HasValue && bodyCompanyId.Value > 0) return bodyCompanyId.Value;
        return ctx.CurrentCompanyId > 0 ? ctx.CurrentCompanyId : 0;
    }
}
