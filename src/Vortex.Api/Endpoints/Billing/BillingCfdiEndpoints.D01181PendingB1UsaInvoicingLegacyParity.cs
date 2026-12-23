using System;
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
    private static void MapD01181PendingB1UsaInvoicingLegacyParity(RouteGroupBuilder billingCfdiGroup)
    {
        billingCfdiGroup.MapGet("/pending-b1-orders", async (
            int? companyId,
            int? clientId,
            DateTime? startDateUtc,
            DateTime? endDateUtc,
            string? status,
            string? clientType,
            string? orderKind,
            IBillingAndCfdiService service,
            ITenantContext ctx,
            CancellationToken ct) =>
        {
            int cid = companyId is > 0 ? companyId.Value : (ctx.CurrentCompanyId > 0 ? ctx.CurrentCompanyId : 1);
            var res = await service.QueryPendingBillingB1OrdersLegacyAsync(
                cid, clientId, startDateUtc, endDateUtc, status, clientType, orderKind, ct);
            return res.IsSuccess ? Results.Ok(res.Value) : Results.BadRequest(new { error = res.Error, code = res.ErrorCode });
        }).WithName("BillingCfdi_D01181QueryPendingB1Orders").RequireAuthorization();

        billingCfdiGroup.MapPost("/pending-b1-orders", async (
            [FromBody] SavePendingBillingB1OrderLegacyRequest request,
            IBillingAndCfdiService service,
            ITenantContext ctx,
            CancellationToken ct) =>
        {
            var req = request with
            {
                CompanyId = request.CompanyId > 0 ? request.CompanyId : (ctx.CurrentCompanyId > 0 ? ctx.CurrentCompanyId : 1),
                PerformedBy = string.IsNullOrWhiteSpace(request.PerformedBy) ? ctx.CurrentUser : request.PerformedBy
            };
            var res = await service.SavePendingBillingB1OrderLegacyAsync(req, ct);
            return res.IsSuccess ? Results.Ok(res.Value) : Results.BadRequest(new { error = res.Error, code = res.ErrorCode });
        }).WithName("BillingCfdi_D01181SavePendingB1Order").RequireAuthorization();

        billingCfdiGroup.MapPost("/pending-b1-orders/generate-usa-invoices", async (
            [FromBody] GenerateUsaInvoicesB1LegacyRequest request,
            IBillingAndCfdiService service,
            ITenantContext ctx,
            CancellationToken ct) =>
        {
            var req = request with
            {
                CompanyId = request.CompanyId > 0 ? request.CompanyId : (ctx.CurrentCompanyId > 0 ? ctx.CurrentCompanyId : 1),
                PerformedBy = string.IsNullOrWhiteSpace(request.PerformedBy) ? ctx.CurrentUser : request.PerformedBy
            };
            var res = await service.GenerateUsaInvoicesB1LegacyAsync(req, ct);
            return res.IsSuccess ? Results.Ok(res.Value)
                : res.ErrorCode == "NOT_FOUND" ? Results.NotFound(new { error = res.Error, code = res.ErrorCode })
                : Results.BadRequest(new { error = res.Error, code = res.ErrorCode });
        }).WithName("BillingCfdi_D01181GenerateUsaInvoicesB1").RequireAuthorization();
    }
}
