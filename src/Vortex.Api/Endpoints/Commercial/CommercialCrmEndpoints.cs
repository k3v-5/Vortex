using System.Threading;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Routing;
using Vortex.Application.Features.CommercialCrm.Dtos;
using Vortex.Application.Features.CommercialCrm.Services;
using Vortex.Application.Tenancy;

namespace Vortex.Api.Endpoints.Commercial;

public static partial class CommercialCrmEndpoints
{
    public static IEndpointRouteBuilder MapCommercialCrmEndpoints(this IEndpointRouteBuilder app)
    {
        var crmGroup = app.MapGroup("/api/v1/commercial-crm")
            .WithTags("Commercial CRM & Freight Pricing");

        crmGroup.MapGet("/dashboard-kpis", async (
            int? companyId,
            ICommercialCrmService service,
            ITenantContext tenantContext,
            CancellationToken ct) =>
        {
            int effectiveCompanyId = ResolveCompanyId(companyId, tenantContext);
            var result = await service.GetDashboardKpisAsync(effectiveCompanyId, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(result.Error);
        }).WithName("CommercialCrm_GetDashboardKpis");

        crmGroup.MapGet("/accounts", async (
            int? companyId,
            int? page,
            int? pageSize,
            string? searchTerm,
            string? status,
            ICommercialCrmService service,
            ITenantContext tenantContext,
            CancellationToken ct) =>
        {
            int effectiveCompanyId = ResolveCompanyId(companyId, tenantContext);
            var result = await service.GetCompanyAccountsPagedAsync(effectiveCompanyId, page ?? 1, pageSize ?? 25, searchTerm, status, ct);
            return Results.Ok(result);
        }).WithName("CommercialCrm_GetAccounts");

        crmGroup.MapGet("/accounts/{id:int}", async (
            int id,
            int? companyId,
            ICommercialCrmService service,
            ITenantContext tenantContext,
            CancellationToken ct) =>
        {
            int effectiveCompanyId = ResolveCompanyId(companyId, tenantContext);
            var result = await service.GetCompanyAccountByIdAsync(effectiveCompanyId, id, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.NotFound(result.Error);
        }).WithName("CommercialCrm_GetAccountById");

        crmGroup.MapPost("/accounts", async (
            int? companyId,
            CreateCrmCompanyAccountRequest request,
            ICommercialCrmService service,
            ITenantContext tenantContext,
            CancellationToken ct) =>
        {
            int effectiveCompanyId = ResolveCompanyId(companyId, tenantContext);
            var result = await service.CreateCompanyAccountAsync(effectiveCompanyId, request, tenantContext.CurrentUser, ct);
            return result.IsSuccess ? Results.Created($"/api/v1/commercial-crm/accounts/{result.Value.Id}", result.Value) : Results.BadRequest(result.Error);
        }).WithName("CommercialCrm_CreateAccount");

        crmGroup.MapPut("/accounts", async (
            int? companyId,
            UpdateCrmCompanyAccountRequest request,
            ICommercialCrmService service,
            ITenantContext tenantContext,
            CancellationToken ct) =>
        {
            int effectiveCompanyId = ResolveCompanyId(companyId, tenantContext);
            var result = await service.UpdateCompanyAccountAsync(effectiveCompanyId, request, tenantContext.CurrentUser, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(result.Error);
        }).WithName("CommercialCrm_UpdateAccount");

        crmGroup.MapGet("/accounts/{accountId:int}/contacts", async (
            int accountId,
            int? companyId,
            ICommercialCrmService service,
            ITenantContext tenantContext,
            CancellationToken ct) =>
        {
            int effectiveCompanyId = ResolveCompanyId(companyId, tenantContext);
            var result = await service.GetContactsByAccountIdAsync(effectiveCompanyId, accountId, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(result.Error);
        }).WithName("CommercialCrm_GetContactsByAccountId");

        crmGroup.MapPost("/contacts", async (
            int? companyId,
            RegisterCrmContactRequest request,
            ICommercialCrmService service,
            ITenantContext tenantContext,
            CancellationToken ct) =>
        {
            int effectiveCompanyId = ResolveCompanyId(companyId, tenantContext);
            var result = await service.CreateContactAsync(effectiveCompanyId, request, tenantContext.CurrentUser, ct);
            return result.IsSuccess ? Results.Created($"/api/v1/commercial-crm/contacts/{result.Value.Id}", result.Value) : Results.BadRequest(result.Error);
        }).WithName("CommercialCrm_RegisterContact");

        crmGroup.MapGet("/executives", async (
            int? companyId,
            ICommercialCrmService service,
            ITenantContext tenantContext,
            CancellationToken ct) =>
        {
            int effectiveCompanyId = ResolveCompanyId(companyId, tenantContext);
            var result = await service.GetExecutivesAsync(effectiveCompanyId, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(result.Error);
        }).WithName("CommercialCrm_GetExecutives");

        crmGroup.MapPost("/executives", async (
            int? companyId,
            RegisterCrmExecutiveRequest request,
            ICommercialCrmService service,
            ITenantContext tenantContext,
            CancellationToken ct) =>
        {
            int effectiveCompanyId = ResolveCompanyId(companyId, tenantContext);
            var result = await service.CreateExecutiveAsync(effectiveCompanyId, request, tenantContext.CurrentUser, ct);
            return result.IsSuccess ? Results.Created($"/api/v1/commercial-crm/executives/{result.Value.Id}", result.Value) : Results.BadRequest(result.Error);
        }).WithName("CommercialCrm_RegisterExecutive");

        crmGroup.MapPost("/pricing/simulate", async (
            int? companyId,
            SimulateFreightPricingRequest request,
            ICommercialCrmService service,
            ITenantContext tenantContext,
            CancellationToken ct) =>
        {
            int effectiveCompanyId = ResolveCompanyId(companyId, tenantContext);
            var result = await service.CalculateFreightPricingAsync(effectiveCompanyId, request, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(result.Error);
        }).WithName("CommercialCrm_SimulatePricing");

        crmGroup.MapGet("/quotations", async (
            int? companyId,
            int? page,
            int? pageSize,
            string? status,
            string? searchTerm,
            ICommercialCrmService service,
            ITenantContext tenantContext,
            CancellationToken ct) =>
        {
            int effectiveCompanyId = ResolveCompanyId(companyId, tenantContext);
            var result = await service.GetQuotationsPagedAsync(effectiveCompanyId, page ?? 1, pageSize ?? 25, status, searchTerm, ct);
            return Results.Ok(result);
        }).WithName("CommercialCrm_GetQuotations");

        crmGroup.MapGet("/quotations/{id:int}", async (
            int id,
            int? companyId,
            ICommercialCrmService service,
            ITenantContext tenantContext,
            CancellationToken ct) =>
        {
            int effectiveCompanyId = ResolveCompanyId(companyId, tenantContext);
            var result = await service.GetQuotationByIdAsync(effectiveCompanyId, id, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.NotFound(result.Error);
        }).WithName("CommercialCrm_GetQuotationById");

        crmGroup.MapPost("/quotations", async (
            int? companyId,
            CreateFreightQuotationRequest request,
            ICommercialCrmService service,
            ITenantContext tenantContext,
            CancellationToken ct) =>
        {
            int effectiveCompanyId = ResolveCompanyId(companyId, tenantContext);
            var result = await service.CreateQuotationAsync(effectiveCompanyId, request, tenantContext.CurrentUser, ct);
            return result.IsSuccess ? Results.Created($"/api/v1/commercial-crm/quotations/{result.Value.Id}", result.Value) : Results.BadRequest(result.Error);
        }).WithName("CommercialCrm_CreateQuotation");

        crmGroup.MapPost("/quotations/authorize", async (
            int? companyId,
            AuthorizeQuotationRequest request,
            ICommercialCrmService service,
            ITenantContext tenantContext,
            CancellationToken ct) =>
        {
            int effectiveCompanyId = ResolveCompanyId(companyId, tenantContext);
            var result = await service.AuthorizeQuotationAsync(effectiveCompanyId, request, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(result.Error);
        }).WithName("CommercialCrm_AuthorizeQuotation");

        crmGroup.MapGet("/sales-agreements", async (
            int? companyId,
            int? page,
            int? pageSize,
            string? status,
            ICommercialCrmService service,
            ITenantContext tenantContext,
            CancellationToken ct) =>
        {
            int effectiveCompanyId = ResolveCompanyId(companyId, tenantContext);
            var result = await service.GetSalesAgreementsPagedAsync(effectiveCompanyId, page ?? 1, pageSize ?? 25, status, ct);
            return Results.Ok(result);
        }).WithName("CommercialCrm_GetSalesAgreements");

        crmGroup.MapGet("/sales-agreements/{id:int}", async (
            int id,
            int? companyId,
            ICommercialCrmService service,
            ITenantContext tenantContext,
            CancellationToken ct) =>
        {
            int effectiveCompanyId = ResolveCompanyId(companyId, tenantContext);
            var result = await service.GetSalesAgreementByIdAsync(effectiveCompanyId, id, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.NotFound(result.Error);
        }).WithName("CommercialCrm_GetSalesAgreementById");

        crmGroup.MapPost("/sales-agreements", async (
            int? companyId,
            CreateSalesAgreementRequest request,
            ICommercialCrmService service,
            ITenantContext tenantContext,
            CancellationToken ct) =>
        {
            int effectiveCompanyId = ResolveCompanyId(companyId, tenantContext);
            var result = await service.CreateSalesAgreementAsync(effectiveCompanyId, request, tenantContext.CurrentUser, ct);
            return result.IsSuccess ? Results.Created($"/api/v1/commercial-crm/sales-agreements/{result.Value.Id}", result.Value) : Results.BadRequest(result.Error);
        }).WithName("CommercialCrm_CreateSalesAgreement");

        crmGroup.MapPost("/sales-agreements/authorize", async (
            int? companyId,
            AuthorizeSalesAgreementRequest request,
            ICommercialCrmService service,
            ITenantContext tenantContext,
            CancellationToken ct) =>
        {
            int effectiveCompanyId = ResolveCompanyId(companyId, tenantContext);
            var result = await service.AuthorizeSalesAgreementAsync(effectiveCompanyId, request, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(result.Error);
        }).WithName("CommercialCrm_AuthorizeSalesAgreement");

        crmGroup.MapGet("/activities", async (
            int? companyId,
            int? executiveId,
            ICommercialCrmService service,
            ITenantContext tenantContext,
            CancellationToken ct) =>
        {
            int effectiveCompanyId = ResolveCompanyId(companyId, tenantContext);
            var result = await service.GetScheduledActivitiesAsync(effectiveCompanyId, executiveId, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(result.Error);
        }).WithName("CommercialCrm_GetActivities");

        crmGroup.MapPost("/activities", async (
            int? companyId,
            ScheduleCrmActivityRequest request,
            ICommercialCrmService service,
            ITenantContext tenantContext,
            CancellationToken ct) =>
        {
            int effectiveCompanyId = ResolveCompanyId(companyId, tenantContext);
            var result = await service.ScheduleActivityAsync(effectiveCompanyId, request, tenantContext.CurrentUser, ct);
            return result.IsSuccess ? Results.Created($"/api/v1/commercial-crm/activities/{result.Value.Id}", result.Value) : Results.BadRequest(result.Error);
        }).WithName("CommercialCrm_ScheduleActivity");

        crmGroup.MapPost("/activities/complete", async (
            int? companyId,
            CompleteCrmActivityRequest request,
            ICommercialCrmService service,
            ITenantContext tenantContext,
            CancellationToken ct) =>
        {
            int effectiveCompanyId = ResolveCompanyId(companyId, tenantContext);
            var result = await service.CompleteActivityAsync(effectiveCompanyId, request, tenantContext.CurrentUser, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(result.Error);
        }).WithName("CommercialCrm_CompleteActivity");

        MapWave02CrmFollowupLegacyParity(crmGroup);
        MapWave04CrmCatalogsEndpoints(crmGroup);

        return app;
    }

    private static int ResolveCompanyId(int? companyId, ITenantContext ctx) =>
        companyId.HasValue && companyId.Value > 0 ? companyId.Value : (ctx.CurrentCompanyId > 0 ? ctx.CurrentCompanyId : 1);
}
