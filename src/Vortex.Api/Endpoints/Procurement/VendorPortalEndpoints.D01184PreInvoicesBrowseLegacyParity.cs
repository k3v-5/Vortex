using System;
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
    private static void MapD01184PreInvoicesBrowseLegacyParity(RouteGroupBuilder vendorPortalGroup)
    {
        vendorPortalGroup.MapGet("/pre-invoices/legacy-browse", async (
            int? companyId,
            int? vendorId,
            string? vendorName,
            string? folio,
            string? uuid,
            string? serie,
            string? status,
            DateTime? startDateUtc,
            DateTime? endDateUtc,
            IVendorPortalService service,
            ITenantContext ctx,
            CancellationToken ct) =>
        {
            int cid = ResolveCompanyId(companyId, ctx);
            var res = await service.QueryVendorPortalPreInvoicesBrowseLegacyAsync(
                cid, vendorId, vendorName, folio, uuid, serie, status, startDateUtc, endDateUtc, ct);
            return res.IsSuccess ? Results.Ok(res.Value) : Results.BadRequest(new { error = res.Error, code = res.ErrorCode });
        }).WithName("VendorPortal_D01184BrowsePreInvoices").RequireAuthorization();

        vendorPortalGroup.MapPost("/pre-invoices/legacy-browse/review", async (
            [FromBody] ReviewVendorPreInvoiceLegacyRequest request,
            IVendorPortalService service,
            ITenantContext ctx,
            CancellationToken ct) =>
        {
            var req = request with
            {
                CompanyId = request.CompanyId > 0 ? request.CompanyId : ResolveCompanyId(null, ctx),
                PerformedBy = string.IsNullOrWhiteSpace(request.PerformedBy) ? ctx.CurrentUser : request.PerformedBy
            };
            var res = await service.ReviewVendorPreInvoiceLegacyAsync(req, ct);
            return res.IsSuccess ? Results.Ok(res.Value)
                : res.ErrorCode == "NOT_FOUND" ? Results.NotFound(new { error = res.Error, code = res.ErrorCode })
                : Results.BadRequest(new { error = res.Error, code = res.ErrorCode });
        }).WithName("VendorPortal_D01184ReviewPreInvoice").RequireAuthorization();
    }
}
