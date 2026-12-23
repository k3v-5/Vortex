using System;
using System.Threading;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Routing;
using Vortex.Application.Features.Credit.DTOs;
using Vortex.Application.Features.Credit.Services;
using Vortex.Application.Tenancy;

namespace Vortex.Api.Endpoints.Credit;

public static partial class CustomerCreditEndpoints
{
    public static IEndpointRouteBuilder MapCustomerCreditEndpoints(this IEndpointRouteBuilder app)
    {
        var creditGroup = app.MapGroup("/api/v1/credit")
            .WithTags("Credit & Accounts Receivable");

        creditGroup.MapGet("/customers", async (
            int? companyId,
            string? search,
            bool? onlyBlocked,
            ITenantContext tenantContext, ICustomerCreditService service,
            CancellationToken ct) =>
        {
            var cid = ResolveCompanyId(companyId, tenantContext);
            var result = await service.GetCustomersAsync(cid, search, onlyBlocked, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(result);
        }).WithName("GetCreditCustomers");

        creditGroup.MapGet("/customers/{id:int}", async (
            int id,
            int? companyId,
            ITenantContext tenantContext, ICustomerCreditService service,
            CancellationToken ct) =>
        {
            var cid = ResolveCompanyId(companyId, tenantContext);
            var result = await service.GetCustomerByIdAsync(cid, id, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.NotFound(result);
        }).WithName("GetCreditCustomerById");

        creditGroup.MapPost("/customers", async (
            CreateCustomerRequest request,
            ITenantContext tenantContext, ICustomerCreditService service,
            CancellationToken ct) =>
        {
            var result = await service.CreateCustomerAsync(request, ct);
            return result.IsSuccess
                ? Results.Created($"/api/v1/credit/customers/{result.Value.Id}", result.Value)
                : Results.BadRequest(result);
        }).WithName("CreateCreditCustomer");

        creditGroup.MapPut("/customers/{id:int}/credit-profile", async (
            int id,
            UpdateCreditProfileRequest request,
            ITenantContext tenantContext, ICustomerCreditService service,
            CancellationToken ct) =>
        {
            var result = await service.UpdateCreditProfileAsync(id, request, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(result);
        }).WithName("UpdateCreditProfile");

        creditGroup.MapPost("/customers/{id:int}/toggle-block", async (
            int id,
            ToggleCreditBlockRequest request,
            ITenantContext tenantContext, ICustomerCreditService service,
            CancellationToken ct) =>
        {
            var result = await service.ToggleCreditBlockAsync(id, request, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(result);
        }).WithName("ToggleCreditBlock");

        creditGroup.MapGet("/aging", async (
            int? companyId,
            DateTime? asOfDate,
            ITenantContext tenantContext, ICustomerCreditService service,
            CancellationToken ct) =>
        {
            var cid = ResolveCompanyId(companyId, tenantContext);
            var result = await service.GetAgingReportAsync(cid, asOfDate, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(result);
        }).WithName("GetCustomerAgingReport");

        creditGroup.MapGet("/aging/kpis", async (
            int? companyId,
            ITenantContext tenantContext, ICustomerCreditService service,
            CancellationToken ct) =>
        {
            var cid = ResolveCompanyId(companyId, tenantContext);
            var result = await service.GetAgingKpisAsync(cid, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(result);
        }).WithName("GetAgingKpis");

        creditGroup.MapGet("/customers/{id:int}/pending-invoices", async (
            int id,
            int? companyId,
            ITenantContext tenantContext, ICustomerCreditService service,
            CancellationToken ct) =>
        {
            var cid = ResolveCompanyId(companyId, tenantContext);
            var result = await service.GetPendingInvoicesAsync(cid, id, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(result);
        }).WithName("GetPendingInvoices");

        creditGroup.MapPost("/payments/apply", async (
            ApplyCustomerPaymentRequest request,
            ITenantContext tenantContext, ICustomerCreditService service,
            CancellationToken ct) =>
        {
            var result = await service.ApplyPaymentAsync(request, ct);
            return result.IsSuccess
                ? Results.Created($"/api/v1/credit/payments/{result.Value.Id}", result.Value)
                : Results.BadRequest(result);
        }).WithName("ApplyCustomerPayment");

        creditGroup.MapGet("/payments", async (
            int? companyId,
            int? customerId,
            int? invoiceId,
            ITenantContext tenantContext, ICustomerCreditService service,
            CancellationToken ct) =>
        {
            var cid = ResolveCompanyId(companyId, tenantContext);
            var result = await service.GetPaymentApplicationsAsync(cid, customerId, invoiceId, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(result);
        }).WithName("GetPaymentApplications");

        creditGroup.MapPost("/validate-order", async (
            int companyId,
            int customerId,
            decimal orderAmount,
            ITenantContext tenantContext, ICustomerCreditService service,
            CancellationToken ct) =>
        {
            var result = await service.ValidateCreditForOrderAsync(companyId, customerId, orderAmount, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(result);
        }).WithName("ValidateCreditForOrder");

        MapControlParadaLegacyParity(creditGroup);

        return app;
    }

    private static int ResolveCompanyId(int? companyId, ITenantContext ctx) =>
        companyId.HasValue && companyId.Value > 0 ? companyId.Value : (ctx.CurrentCompanyId > 0 ? ctx.CurrentCompanyId : 1);
}
