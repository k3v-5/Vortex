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
    private static void MapD01181PendingOrdersInvoicingLegacyParity(RouteGroupBuilder billingCfdiGroup)
    {
        billingCfdiGroup.MapGet("/pending-orders-invoicing", async (
            int? companyId,
            int? clientId,
            string? status,
            IBillingAndCfdiService service,
            ITenantContext ctx,
            CancellationToken ct) =>
        {
            int cid = companyId is > 0 ? companyId.Value : (ctx.CurrentCompanyId > 0 ? ctx.CurrentCompanyId : 1);
            var res = await service.QueryConsolidatedOrderInvoiceDraftsLegacyAsync(cid, clientId, status, ct);
            return res.IsSuccess ? Results.Ok(res.Value) : Results.BadRequest(new { error = res.Error, code = res.ErrorCode });
        }).WithName("BillingCfdi_D01181QueryConsolidatedOrderInvoiceDrafts").RequireAuthorization();

        billingCfdiGroup.MapPost("/pending-orders-invoicing", async (
            [FromBody] SaveConsolidatedOrderInvoiceDraftLegacyRequest request,
            IBillingAndCfdiService service,
            ITenantContext ctx,
            CancellationToken ct) =>
        {
            var req = request with
            {
                CompanyId = request.CompanyId > 0 ? request.CompanyId : (ctx.CurrentCompanyId > 0 ? ctx.CurrentCompanyId : 1),
                PerformedBy = string.IsNullOrWhiteSpace(request.PerformedBy) ? ctx.CurrentUser : request.PerformedBy
            };
            var res = await service.SaveConsolidatedOrderInvoiceDraftLegacyAsync(req, ct);
            return res.IsSuccess ? Results.Ok(res.Value) : Results.BadRequest(new { error = res.Error, code = res.ErrorCode });
        }).WithName("BillingCfdi_D01181SaveConsolidatedOrderInvoiceDraft").RequireAuthorization();

        billingCfdiGroup.MapPost("/pending-orders-invoicing/concepts", async (
            [FromBody] AddConsolidatedInvoiceConceptLegacyRequest request,
            IBillingAndCfdiService service,
            ITenantContext ctx,
            CancellationToken ct) =>
        {
            var req = request with
            {
                CompanyId = request.CompanyId > 0 ? request.CompanyId : (ctx.CurrentCompanyId > 0 ? ctx.CurrentCompanyId : 1),
                PerformedBy = string.IsNullOrWhiteSpace(request.PerformedBy) ? ctx.CurrentUser : request.PerformedBy
            };
            var res = await service.AddConsolidatedInvoiceConceptLegacyAsync(req, ct);
            return res.IsSuccess ? Results.Ok(res.Value)
                : res.ErrorCode == "NOT_FOUND" ? Results.NotFound(new { error = res.Error, code = res.ErrorCode })
                : Results.BadRequest(new { error = res.Error, code = res.ErrorCode });
        }).WithName("BillingCfdi_D01181AddConsolidatedInvoiceConcept").RequireAuthorization();

        billingCfdiGroup.MapPost("/pending-orders-invoicing/local-taxes", async (
            [FromBody] AddConsolidatedInvoiceLocalTaxLegacyRequest request,
            IBillingAndCfdiService service,
            ITenantContext ctx,
            CancellationToken ct) =>
        {
            var req = request with
            {
                CompanyId = request.CompanyId > 0 ? request.CompanyId : (ctx.CurrentCompanyId > 0 ? ctx.CurrentCompanyId : 1),
                PerformedBy = string.IsNullOrWhiteSpace(request.PerformedBy) ? ctx.CurrentUser : request.PerformedBy
            };
            var res = await service.AddConsolidatedInvoiceLocalTaxLegacyAsync(req, ct);
            return res.IsSuccess ? Results.Ok(res.Value)
                : res.ErrorCode == "NOT_FOUND" ? Results.NotFound(new { error = res.Error, code = res.ErrorCode })
                : Results.BadRequest(new { error = res.Error, code = res.ErrorCode });
        }).WithName("BillingCfdi_D01181AddConsolidatedInvoiceLocalTax").RequireAuthorization();

        billingCfdiGroup.MapDelete("/pending-orders-invoicing/{draftId:int}/lines/{lineId:int}", async (
            int draftId,
            int lineId,
            int? companyId,
            string? performedBy,
            IBillingAndCfdiService service,
            ITenantContext ctx,
            CancellationToken ct) =>
        {
            int cid = companyId is > 0 ? companyId.Value : (ctx.CurrentCompanyId > 0 ? ctx.CurrentCompanyId : 1);
            var res = await service.DeleteConsolidatedInvoiceLineLegacyAsync(cid, draftId, lineId, performedBy ?? ctx.CurrentUser, ct);
            return res.IsSuccess ? Results.Ok(res.Value)
                : res.ErrorCode == "NOT_FOUND" ? Results.NotFound(new { error = res.Error, code = res.ErrorCode })
                : Results.BadRequest(new { error = res.Error, code = res.ErrorCode });
        }).WithName("BillingCfdi_D01181DeleteConsolidatedInvoiceLine").RequireAuthorization();

        billingCfdiGroup.MapDelete("/pending-orders-invoicing/{draftId:int}/orders/{shippingOrderId:int}", async (
            int draftId,
            int shippingOrderId,
            int? companyId,
            string? performedBy,
            IBillingAndCfdiService service,
            ITenantContext ctx,
            CancellationToken ct) =>
        {
            int cid = companyId is > 0 ? companyId.Value : (ctx.CurrentCompanyId > 0 ? ctx.CurrentCompanyId : 1);
            var res = await service.RemoveOrderFromConsolidatedDraftLegacyAsync(cid, draftId, shippingOrderId, performedBy ?? ctx.CurrentUser, ct);
            return res.IsSuccess ? Results.Ok(res.Value)
                : res.ErrorCode == "NOT_FOUND" ? Results.NotFound(new { error = res.Error, code = res.ErrorCode })
                : Results.BadRequest(new { error = res.Error, code = res.ErrorCode });
        }).WithName("BillingCfdi_D01181RemoveOrderFromDraft").RequireAuthorization();

        billingCfdiGroup.MapPost("/pending-orders-invoicing/booking-ref", async (
            [FromBody] UpdateConsolidatedOrdersBookingRefLegacyRequest request,
            IBillingAndCfdiService service,
            ITenantContext ctx,
            CancellationToken ct) =>
        {
            var req = request with
            {
                CompanyId = request.CompanyId > 0 ? request.CompanyId : (ctx.CurrentCompanyId > 0 ? ctx.CurrentCompanyId : 1),
                PerformedBy = string.IsNullOrWhiteSpace(request.PerformedBy) ? ctx.CurrentUser : request.PerformedBy
            };
            var res = await service.UpdateConsolidatedOrdersBookingRefLegacyAsync(req, ct);
            return res.IsSuccess ? Results.Ok(res.Value) : Results.BadRequest(new { error = res.Error, code = res.ErrorCode });
        }).WithName("BillingCfdi_D01181UpdateBookingRef").RequireAuthorization();

        billingCfdiGroup.MapPost("/pending-orders-invoicing/generate", async (
            [FromBody] GenerateConsolidatedOrderInvoiceLegacyRequest request,
            IBillingAndCfdiService service,
            ITenantContext ctx,
            CancellationToken ct) =>
        {
            var req = request with
            {
                CompanyId = request.CompanyId > 0 ? request.CompanyId : (ctx.CurrentCompanyId > 0 ? ctx.CurrentCompanyId : 1),
                PerformedBy = string.IsNullOrWhiteSpace(request.PerformedBy) ? ctx.CurrentUser : request.PerformedBy
            };
            var res = await service.GenerateConsolidatedOrderInvoiceLegacyAsync(req, ct);
            return res.IsSuccess ? Results.Ok(res.Value) : Results.BadRequest(new { error = res.Error, code = res.ErrorCode });
        }).WithName("BillingCfdi_D01181GenerateConsolidatedOrderInvoice").RequireAuthorization();
    }
}
