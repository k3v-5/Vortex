using System.Threading;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Routing;
using Vortex.Application.Dtos;
using Vortex.Application.Interfaces;
using Vortex.Application.Tenancy;

namespace Vortex.Api.Endpoints.Procurement;

internal static class VendorPortalEndpointsD0191PreInvoiceLegacyParity
{
    internal static void MapD0191PreInvoiceLegacyParity(RouteGroupBuilder group)
    {
        group.MapPost("/legacy/pre-invoices/submit", async (
            [FromBody] SubmitPreInvoiceRequest request,
            [FromQuery] int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? companyIdHeader,
            ITenantContext tenantContext,
            IVendorPortalService service,
            CancellationToken ct) =>
        {
            int cid = ResolveStrictCompanyId(companyId ?? (request.CompanyId > 0 ? request.CompanyId : null), companyIdHeader, tenantContext);
            if (cid <= 0) return Results.BadRequest(new { error = "Empresa requerida." });
            var result = await service.SubmitPreInvoiceLegacyAsync(cid, request, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(new { error = result.Error });
        }).WithName("VendorPortal_SubmitPreInvoiceLegacy");

        group.MapPost("/legacy/pre-invoices/{submissionId:int}/authorize", async (
            int submissionId,
            [FromQuery] int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? companyIdHeader,
            ITenantContext tenantContext,
            IVendorPortalService service,
            CancellationToken ct) =>
        {
            int cid = ResolveStrictCompanyId(companyId, companyIdHeader, tenantContext);
            if (cid <= 0) return Results.BadRequest(new { error = "Empresa requerida." });
            var actor = string.IsNullOrWhiteSpace(tenantContext.CurrentUser) ? "SYSTEM" : tenantContext.CurrentUser;
            var result = await service.AuthorizePreInvoiceLegacyAsync(cid, submissionId, actor, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(new { error = result.Error });
        }).WithName("VendorPortal_AuthorizePreInvoiceLegacy");

        group.MapPost("/legacy/pre-invoices/observations", async (
            [FromBody] AddSubmissionObservationRequest request,
            [FromQuery] int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? companyIdHeader,
            ITenantContext tenantContext,
            IVendorPortalService service,
            CancellationToken ct) =>
        {
            int cid = ResolveStrictCompanyId(companyId, companyIdHeader, tenantContext);
            if (cid <= 0) return Results.BadRequest(new { error = "Empresa requerida." });
            var result = await service.CreateObservationLegacyAsync(cid, request, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(new { error = result.Error });
        }).WithName("VendorPortal_CreateObservationLegacy");
    }

    private static int ResolveStrictCompanyId(int? queryCid, int? headerCid, ITenantContext ctx)
    {
        if (queryCid.HasValue && queryCid.Value > 0) return queryCid.Value;
        if (headerCid.HasValue && headerCid.Value > 0) return headerCid.Value;
        return ctx.CurrentCompanyId;
    }
}
