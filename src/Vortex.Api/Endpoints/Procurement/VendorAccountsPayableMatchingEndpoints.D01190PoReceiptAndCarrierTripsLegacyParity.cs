using System.Threading;
using FluentValidation;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Routing;
using Vortex.Api.Extensions;
using Vortex.Application.Dtos;
using Vortex.Application.Features.VendorAccountsPayableMatching.Services;
using Vortex.Application.Tenancy;

namespace Vortex.Api.Endpoints.Procurement;

public static partial class VendorAccountsPayableMatchingEndpoints
{
    private static void MapD01190PoReceiptAndCarrierTripsLegacyParity(RouteGroupBuilder group)
    {
        group.MapGet("/legacy/po-receipts/candidates", async (
            int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? headerCompanyId,
            long? supplierId,
            string? poFolio,
            ITenantContext tenantContext,
            IVendorAccountsPayableMatchingService service,
            CancellationToken ct) =>
        {
            var cid = EndpointTenantResolver.ResolveStrictCompanyId(companyId, headerCompanyId, null, tenantContext);
            var res = await service.QueryPendingInboundReceiptsForPoMatchLegacyAsync(cid, supplierId, poFolio, ct);
            return res.IsSuccess ? Results.Ok(res.Value) : EndpointTenantResolver.MapFailure(res);
        }).RequireAuthorization().WithName("VendorPayable_D01190PoReceiptCandidatesLegacy");

        group.MapGet("/legacy/po-receipts/{invoiceId:int}", async (
            int invoiceId,
            int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? headerCompanyId,
            ITenantContext tenantContext,
            IVendorAccountsPayableMatchingService service,
            CancellationToken ct) =>
        {
            var cid = EndpointTenantResolver.ResolveStrictCompanyId(companyId, headerCompanyId, null, tenantContext);
            var res = await service.ListInvoiceMatchedReceiptsLegacyAsync(cid, invoiceId, ct);
            return res.IsSuccess ? Results.Ok(res.Value) : EndpointTenantResolver.MapFailure(res);
        }).RequireAuthorization().WithName("VendorPayable_D01190ListMatchedReceiptsLegacy");

        group.MapPost("/legacy/po-receipts/match-batch", async (
            [FromBody] BatchMatchInboundReceiptsLegacyRequest request,
            int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? headerCompanyId,
            ITenantContext tenantContext,
            IValidator<BatchMatchInboundReceiptsLegacyRequest> validator,
            IVendorAccountsPayableMatchingService service,
            CancellationToken ct) =>
        {
            var cid = EndpointTenantResolver.ResolveStrictCompanyId(companyId, headerCompanyId, request.CompanyId, tenantContext);
            var req = request with { CompanyId = cid };
            var val = await validator.ValidateAsync(req, ct);
            if (!val.IsValid)
                return Results.ValidationProblem(val.ToDictionary());

            var actor = string.IsNullOrWhiteSpace(request.User) ? tenantContext.CurrentUser : request.User;
            var res = await service.BatchMatchInboundReceiptsToInvoiceLegacyAsync(cid, req, actor, ct);
            return res.IsSuccess ? Results.Ok(res.Value) : EndpointTenantResolver.MapFailure(res);
        }).RequireAuthorization().WithName("VendorPayable_D01190MatchPoReceiptsLegacy");

        group.MapDelete("/legacy/po-receipts/matches/{matchId:int}", async (
            int matchId,
            string? user,
            int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? headerCompanyId,
            ITenantContext tenantContext,
            IVendorAccountsPayableMatchingService service,
            CancellationToken ct) =>
        {
            var cid = EndpointTenantResolver.ResolveStrictCompanyId(companyId, headerCompanyId, null, tenantContext);
            var actor = string.IsNullOrWhiteSpace(user) ? tenantContext.CurrentUser : user;
            var res = await service.UnlinkInboundReceiptMatchLegacyAsync(cid, matchId, actor, ct);
            return res.IsSuccess ? Results.Ok(new { message = res.Value }) : EndpointTenantResolver.MapFailure(res);
        }).RequireAuthorization().WithName("VendorPayable_D01190UnlinkPoReceiptLegacy");

        group.MapGet("/legacy/carrier-trips", async (
            int carrierId,
            int? invoiceId,
            int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? headerCompanyId,
            ITenantContext tenantContext,
            IVendorAccountsPayableMatchingService service,
            CancellationToken ct) =>
        {
            var cid = EndpointTenantResolver.ResolveStrictCompanyId(companyId, headerCompanyId, null, tenantContext);
            var res = await service.QueryCarrierTripsForVendorInvoiceLegacyAsync(cid, carrierId, invoiceId, ct);
            return res.IsSuccess ? Results.Ok(res.Value) : EndpointTenantResolver.MapFailure(res);
        }).RequireAuthorization().WithName("VendorPayable_D01190QueryCarrierTripsLegacy");

        group.MapPost("/legacy/carrier-trips/link", async (
            [FromBody] BatchLinkCarrierTripsInvoiceLegacyRequest request,
            int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? headerCompanyId,
            ITenantContext tenantContext,
            IValidator<BatchLinkCarrierTripsInvoiceLegacyRequest> validator,
            IVendorAccountsPayableMatchingService service,
            CancellationToken ct) =>
        {
            var cid = EndpointTenantResolver.ResolveStrictCompanyId(companyId, headerCompanyId, request.CompanyId, tenantContext);
            var req = request with { CompanyId = cid };
            var val = await validator.ValidateAsync(req, ct);
            if (!val.IsValid)
                return Results.ValidationProblem(val.ToDictionary());

            var actor = string.IsNullOrWhiteSpace(request.User) ? tenantContext.CurrentUser : request.User;
            var res = await service.BatchLinkTripsToVendorInvoiceLegacyAsync(cid, req, actor, ct);
            return res.IsSuccess ? Results.Ok(res.Value) : EndpointTenantResolver.MapFailure(res);
        }).RequireAuthorization().WithName("VendorPayable_D01190LinkCarrierTripsLegacy");

        group.MapPost("/legacy/carrier-trips/unlink", async (
            [FromBody] BatchLinkCarrierTripsInvoiceLegacyRequest request,
            int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? headerCompanyId,
            ITenantContext tenantContext,
            IVendorAccountsPayableMatchingService service,
            CancellationToken ct) =>
        {
            var cid = EndpointTenantResolver.ResolveStrictCompanyId(companyId, headerCompanyId, request.CompanyId, tenantContext);
            var actor = string.IsNullOrWhiteSpace(request.User) ? tenantContext.CurrentUser : request.User;
            var res = await service.BatchUnlinkTripsFromVendorInvoiceLegacyAsync(cid, request with { CompanyId = cid }, actor, ct);
            return res.IsSuccess ? Results.Ok(res.Value) : EndpointTenantResolver.MapFailure(res);
        }).RequireAuthorization().WithName("VendorPayable_D01190UnlinkCarrierTripsLegacy");

        group.MapPost("/legacy/carrier-trips/submit-cxp", async (
            [FromBody] SubmitExternalVendorInvoiceLegacyRequest request,
            int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? headerCompanyId,
            ITenantContext tenantContext,
            IVendorAccountsPayableMatchingService service,
            CancellationToken ct) =>
        {
            var cid = EndpointTenantResolver.ResolveStrictCompanyId(companyId, headerCompanyId, request.CompanyId, tenantContext);
            var actor = string.IsNullOrWhiteSpace(request.User) ? tenantContext.CurrentUser : request.User;
            var res = await service.SubmitExternalVendorInvoiceForCxpOrAuthLegacyAsync(cid, request with { CompanyId = cid }, actor, ct);
            return res.IsSuccess ? Results.Ok(new { message = res.Value }) : EndpointTenantResolver.MapFailure(res);
        }).RequireAuthorization().WithName("VendorPayable_D01190SubmitCxpLegacy");

        group.MapPost("/legacy/carrier-trips/{assignmentId:int}/cancel", async (
            int assignmentId,
            string? user,
            int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? headerCompanyId,
            ITenantContext tenantContext,
            IVendorAccountsPayableMatchingService service,
            CancellationToken ct) =>
        {
            var cid = EndpointTenantResolver.ResolveStrictCompanyId(companyId, headerCompanyId, null, tenantContext);
            var actor = string.IsNullOrWhiteSpace(user) ? tenantContext.CurrentUser : user;
            var res = await service.CancelCarrierTripOrderLegacyAsync(cid, assignmentId, actor, ct);
            return res.IsSuccess ? Results.Ok(new { message = res.Value }) : EndpointTenantResolver.MapFailure(res);
        }).RequireAuthorization().WithName("VendorPayable_D01190CancelCarrierTripLegacy");
    }
}
