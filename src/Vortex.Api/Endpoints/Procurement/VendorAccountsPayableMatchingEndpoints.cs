using System;
using System.Threading;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Routing;
using Vortex.Application.Features.VendorAccountsPayableMatching.Dtos;
using Vortex.Application.Features.VendorAccountsPayableMatching.Services;
using Vortex.Application.Tenancy;

namespace Vortex.Api.Endpoints.Procurement;

public static partial class VendorAccountsPayableMatchingEndpoints
{
    public static IEndpointRouteBuilder MapVendorAccountsPayableMatchingEndpoints(this IEndpointRouteBuilder app)
    {
        var vendorPayableMatchingGroup = app.MapGroup("/api/v1/accounts-payable/invoices")
            .WithTags("Vendor Accounts Payable Matching & Settlements");

        vendorPayableMatchingGroup.MapGet("/", async (
            [FromQuery] int? page,
            [FromQuery] int? pageSize,
            [FromQuery] string? status,
            [FromQuery] string? vendorSearch,
            [FromQuery] DateTime? fromDate,
            [FromQuery] DateTime? toDate,
            [FromHeader(Name = "X-Company-Id")] int? companyId,
            ITenantContext tenantContext, IVendorAccountsPayableMatchingService service,
            CancellationToken ct) =>
        {
            var cid = ResolveCompanyId(companyId, tenantContext);
            var result = await service.GetInvoicesAsync(cid, page ?? 1, pageSize ?? 20, status, vendorSearch, fromDate, toDate, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(result.Error);
        }).WithName("VendorPayable_GetInvoices");

        vendorPayableMatchingGroup.MapGet("/{id:int}", async (
            int id,
            [FromHeader(Name = "X-Company-Id")] int? companyId,
            ITenantContext tenantContext, IVendorAccountsPayableMatchingService service,
            CancellationToken ct) =>
        {
            var cid = ResolveCompanyId(companyId, tenantContext);
            var result = await service.GetInvoiceByIdAsync(id, cid, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.NotFound(result.Error);
        }).WithName("VendorPayable_GetInvoiceById");

        vendorPayableMatchingGroup.MapPost("/", async (
            [FromBody] CreateVendorPayableInvoiceRequest request,
            [FromHeader(Name = "X-Company-Id")] int? companyId,
            [FromHeader(Name = "X-User-Name")] string? username,
            ITenantContext tenantContext, IVendorAccountsPayableMatchingService service,
            CancellationToken ct) =>
        {
            var cid = ResolveCompanyId(companyId, tenantContext);
            var user = username ?? tenantContext.CurrentUser;
            var result = await service.CreateInvoiceAsync(cid, request, user, ct);
            return result.IsSuccess ? Results.Created($"/api/v1/accounts-payable/invoices/{result.Value!.Id}", result.Value) : Results.BadRequest(result.Error);
        }).WithName("VendorPayable_CreateInvoice");

        vendorPayableMatchingGroup.MapPost("/validate", async (
            [FromBody] ValidateVendorInvoiceRequest request,
            [FromHeader(Name = "X-Company-Id")] int? companyId,
            [FromHeader(Name = "X-User-Name")] string? username,
            ITenantContext tenantContext, IVendorAccountsPayableMatchingService service,
            CancellationToken ct) =>
        {
            var cid = ResolveCompanyId(companyId, tenantContext);
            var user = username ?? "AUDITOR_CXP";
            var result = await service.ValidateInvoiceAsync(cid, request, user, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(result.Error);
        }).WithName("VendorPayable_ValidateInvoice");

        vendorPayableMatchingGroup.MapPost("/link-trip", async (
            [FromBody] LinkTripToInvoiceRequest request,
            [FromHeader(Name = "X-Company-Id")] int? companyId,
            [FromHeader(Name = "X-User-Name")] string? username,
            ITenantContext tenantContext, IVendorAccountsPayableMatchingService service,
            CancellationToken ct) =>
        {
            var cid = ResolveCompanyId(companyId, tenantContext);
            var user = username ?? "DISPATCH_USER";
            var result = await service.LinkTripAsync(cid, request, user, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(result.Error);
        }).WithName("VendorPayable_LinkTrip");

        vendorPayableMatchingGroup.MapPost("/match-po", async (
            [FromBody] MatchPurchaseOrderRequest request,
            [FromHeader(Name = "X-Company-Id")] int? companyId,
            [FromHeader(Name = "X-User-Name")] string? username,
            ITenantContext tenantContext, IVendorAccountsPayableMatchingService service,
            CancellationToken ct) =>
        {
            var cid = ResolveCompanyId(companyId, tenantContext);
            var user = username ?? "BUYER_USER";
            var result = await service.MatchPurchaseOrderAsync(cid, request, user, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(result.Error);
        }).WithName("VendorPayable_MatchPurchaseOrder");

        vendorPayableMatchingGroup.MapPost("/apply-payment", async (
            [FromBody] ApplyPaymentToInvoiceRequest request,
            [FromHeader(Name = "X-Company-Id")] int? companyId,
            [FromHeader(Name = "X-User-Name")] string? username,
            ITenantContext tenantContext, IVendorAccountsPayableMatchingService service,
            CancellationToken ct) =>
        {
            var cid = ResolveCompanyId(companyId, tenantContext);
            var user = username ?? "TREASURY_USER";
            var result = await service.ApplyPaymentAsync(cid, request, user, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(result.Error);
        }).WithName("VendorPayable_ApplyPayment");

        vendorPayableMatchingGroup.MapPost("/customer-netting", async (
            [FromBody] CreateCustomerNettingRequest request,
            [FromHeader(Name = "X-Company-Id")] int? companyId,
            [FromHeader(Name = "X-User-Name")] string? username,
            ITenantContext tenantContext, IVendorAccountsPayableMatchingService service,
            CancellationToken ct) =>
        {
            var cid = ResolveCompanyId(companyId, tenantContext);
            var user = username ?? "COLLECTIONS_USER";
            var result = await service.CreateCustomerNettingAsync(cid, request, user, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(result.Error);
        }).WithName("VendorPayable_CreateCustomerNetting");

        vendorPayableMatchingGroup.MapPost("/split", async (
            [FromBody] SplitInvoiceRequest request,
            [FromHeader(Name = "X-Company-Id")] int? companyId,
            [FromHeader(Name = "X-User-Name")] string? username,
            ITenantContext tenantContext, IVendorAccountsPayableMatchingService service,
            CancellationToken ct) =>
        {
            var cid = ResolveCompanyId(companyId, tenantContext);
            var user = username ?? "FINANCE_USER";
            var result = await service.SplitInvoiceAsync(cid, request, user, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(result.Error);
        }).WithName("VendorPayable_SplitInvoice");

        vendorPayableMatchingGroup.MapGet("/aging-summary", async (
            [FromHeader(Name = "X-Company-Id")] int? companyId,
            ITenantContext tenantContext, IVendorAccountsPayableMatchingService service,
            CancellationToken ct) =>
        {
            var cid = ResolveCompanyId(companyId, tenantContext);
            var result = await service.GetAgingSummaryAsync(cid, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(result.Error);
        }).WithName("VendorPayable_GetAgingSummary");

        vendorPayableMatchingGroup.MapGet("/expense-concepts", async (
            [FromHeader(Name = "X-Company-Id")] int? companyId,
            ITenantContext tenantContext, IVendorAccountsPayableMatchingService service,
            CancellationToken ct) =>
        {
            var cid = ResolveCompanyId(companyId, tenantContext);
            var result = await service.GetExpenseConceptsAsync(cid, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(result.Error);
        }).WithName("VendorPayable_GetExpenseConcepts");

        vendorPayableMatchingGroup.MapGet("/expense-concepts/legacy/{id:int}", async (
            int id,
            [FromHeader(Name = "X-Company-Id")] int? companyId,
            ITenantContext tenantContext, IVendorAccountsPayableMatchingService service,
            CancellationToken ct) =>
        {
            var cid = companyId is > 0 ? companyId.Value : tenantContext.CurrentCompanyId;
            var result = await service.GetExpenseConceptByIdLegacyAsync(id, cid, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.NotFound(new { error = result.Error });
        }).WithName("VendorPayable_GetExpenseConceptLegacyById");

        vendorPayableMatchingGroup.MapPost("/expense-concepts/legacy-save", async (
            [FromBody] SaveVendorPayableExpenseConceptLegacyRequest request,
            [FromHeader(Name = "X-Company-Id")] int? companyId,
            ITenantContext tenantContext, IVendorAccountsPayableMatchingService service,
            CancellationToken ct) =>
        {
            var cid = companyId is > 0 ? companyId.Value : tenantContext.CurrentCompanyId;
            var result = await service.SaveExpenseConceptLegacyAsync(cid, request, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(new { error = result.Error });
        }).WithName("VendorPayable_SaveExpenseConceptLegacy");

        vendorPayableMatchingGroup.MapDelete("/expense-concepts/legacy/{id:int}", async (
            int id,
            [FromQuery] string? user,
            [FromHeader(Name = "X-Company-Id")] int? companyId,
            ITenantContext tenantContext, IVendorAccountsPayableMatchingService service,
            CancellationToken ct) =>
        {
            var cid = companyId is > 0 ? companyId.Value : tenantContext.CurrentCompanyId;
            var result = await service.DeleteExpenseConceptLegacyAsync(id, cid, user ?? tenantContext.CurrentUser, ct);
            return result.IsSuccess ? Results.Ok(new { message = result.Value }) : Results.BadRequest(new { error = result.Error });
        }).WithName("VendorPayable_DeleteExpenseConceptLegacy");

        vendorPayableMatchingGroup.MapPost("/seed", async (
            [FromHeader(Name = "X-Company-Id")] int? companyId,
            ITenantContext tenantContext, IVendorAccountsPayableMatchingService service,
            CancellationToken ct) =>
        {
            var cid = ResolveCompanyId(companyId, tenantContext);
            var result = await service.SeedInitialDataAsync(cid, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(result.Error);
        }).WithName("VendorPayable_SeedInitialData");

        MapPurchaseInvoiceLegacyParity(vendorPayableMatchingGroup);
        MapPurchaseInvoiceV2LegacyParity(vendorPayableMatchingGroup);
        MapD01190PoReceiptAndCarrierTripsLegacyParity(vendorPayableMatchingGroup);
        MapD01191TripAuthorizationsLegacyParity(vendorPayableMatchingGroup);
        MapD01194CxpCancellationLegacyParity(vendorPayableMatchingGroup);
        MapD01198CxpApplicationReportLegacyParity(vendorPayableMatchingGroup);
        MapD01202CxpInvoicesReportLegacyParity(vendorPayableMatchingGroup);
        MapD01203VendorComplianceReportLegacyParity(vendorPayableMatchingGroup);
        MapWave01ApConfirmationReportLegacyParity(vendorPayableMatchingGroup);
        MapWave04VendorInvoiceValidationEndpoints(vendorPayableMatchingGroup);
        MapWave07ApPickEndpoints(vendorPayableMatchingGroup);

        MapWave10ApMatchingPickEndpoints(vendorPayableMatchingGroup);
        MapWave11ApMatchingPickEndpoints(vendorPayableMatchingGroup);
        MapWave12ApMatchingPickEndpoints(vendorPayableMatchingGroup);
        MapWave14ApMatchingPickEndpoints(vendorPayableMatchingGroup);
        MapWave16ApMatchingOtherEndpoints(vendorPayableMatchingGroup);

        return app;
    }

    private static int ResolveCompanyId(int? companyId, ITenantContext ctx) =>
        companyId.HasValue && companyId.Value > 0 ? companyId.Value : (ctx.CurrentCompanyId > 0 ? ctx.CurrentCompanyId : 1);
}
