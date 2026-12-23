using System.Threading;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Routing;
using Vortex.Application.Features.AccountsPayable.DTOs;
using Vortex.Application.Features.AccountsPayable.Services;
using Vortex.Application.Tenancy;

namespace Vortex.Api.Endpoints.Procurement;

public static partial class AccountsPayableEndpoints
{
    public static IEndpointRouteBuilder MapAccountsPayableEndpoints(this IEndpointRouteBuilder app)
    {
        var accountsPayableGroup = app.MapGroup("/api/v1/accounts-payable").WithTags("AccountsPayable");

        accountsPayableGroup.MapGet("/invoices", async (
            int? companyId,
            string? status,
            ITenantContext tenantContext, IAccountsPayableService service,
            CancellationToken ct) =>
        {
            var cid = ResolveCompanyId(companyId, tenantContext);
            var result = await service.GetVendorInvoicesAsync(cid, status, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(result);
        }).WithName("GetVendorInvoices");

        accountsPayableGroup.MapGet("/invoices/{id:int}", async (
            int id,
            int? companyId,
            ITenantContext tenantContext, IAccountsPayableService service,
            CancellationToken ct) =>
        {
            var cid = ResolveCompanyId(companyId, tenantContext);
            var result = await service.GetVendorInvoiceByIdAsync(cid, id, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.NotFound(result);
        }).WithName("GetVendorInvoiceById");

        accountsPayableGroup.MapPost("/invoices", async (
            CreateVendorInvoiceRequest request,
            int? companyId,
            ITenantContext tenantContext, IAccountsPayableService service,
            CancellationToken ct) =>
        {
            var cid = ResolveCompanyId(companyId, tenantContext);
            var result = await service.CreateVendorInvoiceAsync(cid, request, ct);
            return result.IsSuccess ? Results.Created($"/api/v1/accounts-payable/invoices/{result.Value.Id}", result.Value) : Results.BadRequest(result);
        }).WithName("CreateVendorInvoice");

        accountsPayableGroup.MapPost("/invoices/{id:int}/status", async (
            int id,
            UpdateVendorInvoiceStatusRequest request,
            int? companyId,
            ITenantContext tenantContext, IAccountsPayableService service,
            CancellationToken ct) =>
        {
            var cid = ResolveCompanyId(companyId, tenantContext);
            var result = await service.UpdateVendorInvoiceStatusAsync(cid, id, request, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(result);
        }).WithName("UpdateVendorInvoiceStatus");

        accountsPayableGroup.MapGet("/contrarecibos", async (
            int? companyId,
            string? status,
            ITenantContext tenantContext, IAccountsPayableService service,
            CancellationToken ct) =>
        {
            var cid = ResolveCompanyId(companyId, tenantContext);
            var result = await service.GetContraRecibosAsync(cid, status, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(result);
        }).WithName("GetContraRecibos");

        accountsPayableGroup.MapGet("/contrarecibos/{id:int}", async (
            int id,
            int? companyId,
            ITenantContext tenantContext, IAccountsPayableService service,
            CancellationToken ct) =>
        {
            var cid = ResolveCompanyId(companyId, tenantContext);
            var result = await service.GetContraReciboByIdAsync(cid, id, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.NotFound(result);
        }).WithName("GetContraReciboById");

        accountsPayableGroup.MapPost("/contrarecibos", async (
            CreateVendorContraReciboRequest request,
            int? companyId,
            ITenantContext tenantContext, IAccountsPayableService service,
            CancellationToken ct) =>
        {
            var cid = ResolveCompanyId(companyId, tenantContext);
            var result = await service.CreateContraReciboAsync(cid, request, ct);
            return result.IsSuccess ? Results.Created($"/api/v1/accounts-payable/contrarecibos/{result.Value.Id}", result.Value) : Results.BadRequest(result);
        }).WithName("CreateContraRecibo");

        accountsPayableGroup.MapPost("/contrarecibos/{id:int}/authorize", async (
            int id,
            AuthorizeContraReciboRequest request,
            int? companyId,
            ITenantContext tenantContext, IAccountsPayableService service,
            CancellationToken ct) =>
        {
            var cid = ResolveCompanyId(companyId, tenantContext);
            var result = await service.AuthorizeContraReciboAsync(cid, id, request, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(result);
        }).WithName("AuthorizeContraRecibo");

        accountsPayableGroup.MapGet("/schedules", async (
            int? companyId,
            ITenantContext tenantContext, IAccountsPayableService service,
            CancellationToken ct) =>
        {
            var cid = ResolveCompanyId(companyId, tenantContext);
            var result = await service.GetPaymentSchedulesAsync(cid, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(result);
        }).WithName("GetPaymentSchedules");

        accountsPayableGroup.MapPost("/schedules", async (
            CreateVendorPaymentScheduleRequest request,
            int? companyId,
            ITenantContext tenantContext, IAccountsPayableService service,
            CancellationToken ct) =>
        {
            var cid = ResolveCompanyId(companyId, tenantContext);
            var result = await service.CreatePaymentScheduleAsync(cid, request, ct);
            return result.IsSuccess ? Results.Created($"/api/v1/accounts-payable/schedules/{result.Value.Id}", result.Value) : Results.BadRequest(result);
        }).WithName("CreatePaymentSchedule");

        accountsPayableGroup.MapGet("/dashboard-summary", async (
            int? companyId,
            ITenantContext tenantContext, IAccountsPayableService service,
            CancellationToken ct) =>
        {
            var cid = ResolveCompanyId(companyId, tenantContext);
            var result = await service.GetDashboardSummaryAsync(cid, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(result);
        }).WithName("GetAccountsPayableDashboardSummary");

        MapD01186PaymentSchedulingLegacyParity(accountsPayableGroup);
        MapD01187PaymentForecastLegacyParity(accountsPayableGroup);

        return app;
    }

    private static int ResolveCompanyId(int? companyId, ITenantContext ctx) =>
        companyId.HasValue && companyId.Value > 0 ? companyId.Value : (ctx.CurrentCompanyId > 0 ? ctx.CurrentCompanyId : 1);
}
