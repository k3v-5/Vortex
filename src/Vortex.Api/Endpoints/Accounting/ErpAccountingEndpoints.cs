using System.Linq;
using System.Threading;
using FluentValidation;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Routing;
using Vortex.Application.Features.Accounting.Dtos;
using Vortex.Application.Features.Accounting.Services;
using Vortex.Application.Tenancy;

namespace Vortex.Api.Endpoints.Accounting;

public static class ErpAccountingEndpoints
{
    public static IEndpointRouteBuilder MapErpAccountingEndpoints(this IEndpointRouteBuilder app)
    {
        var erpAccountingGroup = app.MapGroup("/api/v1/erp-accounting")
            .WithTags("Integración Contable SAP/ERP, Pólizas y Finanzas");

        erpAccountingGroup.MapGet("/kpis", async (
            [FromQuery] int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? companyIdHeader,
            ITenantContext tenantContext, IErpAccountingService service) =>
        {
            var cid = ResolveCompanyId(companyId, companyIdHeader, tenantContext);
            var kpis = await service.GetKpisAsync(cid);
            return Results.Ok(kpis);
        }).WithName("ErpAccounting_GetKpis");

        erpAccountingGroup.MapGet("/sap-concepts", async (
            [FromQuery] int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? companyIdHeader,
            ITenantContext tenantContext, IErpAccountingService service) =>
        {
            var cid = ResolveCompanyId(companyId, companyIdHeader, tenantContext);
            var list = await service.GetSapConceptsAsync(cid);
            return Results.Ok(list);
        }).WithName("ErpAccounting_GetSapConcepts");

        erpAccountingGroup.MapPost("/sap-concepts", async (
            [FromBody] CreateSapAccountConceptRequest request,
            [FromQuery] int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? companyIdHeader,
            IValidator<CreateSapAccountConceptRequest> validator,
            ITenantContext tenantContext, IErpAccountingService service,
            CancellationToken ct) =>
        {
            var cid = ResolveCompanyId(companyId, companyIdHeader, tenantContext);
            var validation = await validator.ValidateAsync(request, ct);
            if (!validation.IsValid)
                return Results.BadRequest(new { errors = validation.Errors.Select(e => e.ErrorMessage) });

            var result = await service.CreateSapConceptAsync(request, cid);
            return Results.Created($"/api/v1/erp-accounting/sap-concepts/{result.Id}", result);
        }).WithName("ErpAccounting_CreateSapConcept");

        erpAccountingGroup.MapGet("/accounting-periods", async (
            [FromQuery] int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? companyIdHeader,
            ITenantContext tenantContext, IErpAccountingService service) =>
        {
            var cid = ResolveCompanyId(companyId, companyIdHeader, tenantContext);
            var list = await service.GetAccountingPeriodsAsync(cid);
            return Results.Ok(list);
        }).WithName("ErpAccounting_GetAccountingPeriods");

        erpAccountingGroup.MapPost("/accounting-periods", async (
            [FromBody] CreateAccountingPeriodRequest request,
            [FromQuery] int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? companyIdHeader,
            IValidator<CreateAccountingPeriodRequest> validator,
            ITenantContext tenantContext, IErpAccountingService service,
            CancellationToken ct) =>
        {
            var cid = ResolveCompanyId(companyId, companyIdHeader, tenantContext);
            var validation = await validator.ValidateAsync(request, ct);
            if (!validation.IsValid)
                return Results.BadRequest(new { errors = validation.Errors.Select(e => e.ErrorMessage) });

            var result = await service.CreateAccountingPeriodAsync(request, cid);
            return Results.Created($"/api/v1/erp-accounting/accounting-periods/{result.Id}", result);
        }).WithName("ErpAccounting_CreateAccountingPeriod");

        erpAccountingGroup.MapPost("/accounting-periods/close", async (
            [FromBody] CloseAccountingPeriodRequest request,
            [FromQuery] int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? companyIdHeader,
            IValidator<CloseAccountingPeriodRequest> validator,
            ITenantContext tenantContext, IErpAccountingService service,
            CancellationToken ct) =>
        {
            var cid = ResolveCompanyId(companyId, companyIdHeader, tenantContext);
            var validation = await validator.ValidateAsync(request, ct);
            if (!validation.IsValid)
                return Results.BadRequest(new { errors = validation.Errors.Select(e => e.ErrorMessage) });

            var result = await service.CloseAccountingPeriodAsync(request, cid);
            return Results.Ok(result);
        }).WithName("ErpAccounting_CloseAccountingPeriod");

        erpAccountingGroup.MapGet("/in-process-vouchers", async (
            [FromQuery] int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? companyIdHeader,
            ITenantContext tenantContext, IErpAccountingService service) =>
        {
            var cid = ResolveCompanyId(companyId, companyIdHeader, tenantContext);
            var list = await service.GetInProcessVouchersAsync(cid);
            return Results.Ok(list);
        }).WithName("ErpAccounting_GetInProcessVouchers");

        erpAccountingGroup.MapPost("/in-process-vouchers", async (
            [FromBody] CreateInProcessVoucherRequest request,
            [FromQuery] int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? companyIdHeader,
            IValidator<CreateInProcessVoucherRequest> validator,
            ITenantContext tenantContext, IErpAccountingService service,
            CancellationToken ct) =>
        {
            var cid = ResolveCompanyId(companyId, companyIdHeader, tenantContext);
            var validation = await validator.ValidateAsync(request, ct);
            if (!validation.IsValid)
                return Results.BadRequest(new { errors = validation.Errors.Select(e => e.ErrorMessage) });

            var result = await service.CreateInProcessVoucherAsync(request, cid);
            return Results.Created($"/api/v1/erp-accounting/in-process-vouchers/{result.Id}", result);
        }).WithName("ErpAccounting_CreateInProcessVoucher");

        erpAccountingGroup.MapPost("/in-process-vouchers/post", async (
            [FromBody] PostAccountingVoucherRequest request,
            [FromQuery] int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? companyIdHeader,
            IValidator<PostAccountingVoucherRequest> validator,
            ITenantContext tenantContext, IErpAccountingService service,
            CancellationToken ct) =>
        {
            var cid = ResolveCompanyId(companyId, companyIdHeader, tenantContext);
            var validation = await validator.ValidateAsync(request, ct);
            if (!validation.IsValid)
                return Results.BadRequest(new { errors = validation.Errors.Select(e => e.ErrorMessage) });

            var result = await service.PostAccountingVoucherAsync(request, cid);
            return Results.Ok(result);
        }).WithName("ErpAccounting_PostVoucher");

        erpAccountingGroup.MapGet("/corporate-budgets", async (
            [FromQuery] int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? companyIdHeader,
            ITenantContext tenantContext, IErpAccountingService service) =>
        {
            var cid = ResolveCompanyId(companyId, companyIdHeader, tenantContext);
            var list = await service.GetCorporateBudgetsAsync(cid);
            return Results.Ok(list);
        }).WithName("ErpAccounting_GetCorporateBudgets");

        erpAccountingGroup.MapPost("/corporate-budgets", async (
            [FromBody] CreateCorporateBudgetRequest request,
            [FromQuery] int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? companyIdHeader,
            IValidator<CreateCorporateBudgetRequest> validator,
            ITenantContext tenantContext, IErpAccountingService service,
            CancellationToken ct) =>
        {
            var cid = ResolveCompanyId(companyId, companyIdHeader, tenantContext);
            var validation = await validator.ValidateAsync(request, ct);
            if (!validation.IsValid)
                return Results.BadRequest(new { errors = validation.Errors.Select(e => e.ErrorMessage) });

            var result = await service.CreateCorporateBudgetAsync(request, cid);
            return Results.Created($"/api/v1/erp-accounting/corporate-budgets/{result.Id}", result);
        }).WithName("ErpAccounting_CreateCorporateBudget");

        erpAccountingGroup.MapGet("/inter-account-transfers", async (
            [FromQuery] int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? companyIdHeader,
            ITenantContext tenantContext, IErpAccountingService service) =>
        {
            var cid = ResolveCompanyId(companyId, companyIdHeader, tenantContext);
            var list = await service.GetInterAccountTransfersAsync(cid);
            return Results.Ok(list);
        }).WithName("ErpAccounting_GetInterAccountTransfers");

        erpAccountingGroup.MapPost("/inter-account-transfers", async (
            [FromBody] ExecuteInterAccountTransferRequest request,
            [FromQuery] int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? companyIdHeader,
            IValidator<ExecuteInterAccountTransferRequest> validator,
            ITenantContext tenantContext, IErpAccountingService service,
            CancellationToken ct) =>
        {
            var cid = ResolveCompanyId(companyId, companyIdHeader, tenantContext);
            var validation = await validator.ValidateAsync(request, ct);
            if (!validation.IsValid)
                return Results.BadRequest(new { errors = validation.Errors.Select(e => e.ErrorMessage) });

            var result = await service.ExecuteInterAccountTransferAsync(request, cid);
            return Results.Created($"/api/v1/erp-accounting/inter-account-transfers/{result.Id}", result);
        }).WithName("ErpAccounting_ExecuteInterAccountTransfer");

        erpAccountingGroup.MapGet("/financial-cutoffs", async (
            [FromQuery] int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? companyIdHeader,
            ITenantContext tenantContext, IErpAccountingService service) =>
        {
            var cid = ResolveCompanyId(companyId, companyIdHeader, tenantContext);
            var list = await service.GetFinancialCutoffsAsync(cid);
            return Results.Ok(list);
        }).WithName("ErpAccounting_GetFinancialCutoffs");

        erpAccountingGroup.MapPost("/financial-cutoffs", async (
            [FromBody] CreateFinancialBillingCutoffRequest request,
            [FromQuery] int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? companyIdHeader,
            IValidator<CreateFinancialBillingCutoffRequest> validator,
            ITenantContext tenantContext, IErpAccountingService service,
            CancellationToken ct) =>
        {
            var cid = ResolveCompanyId(companyId, companyIdHeader, tenantContext);
            var validation = await validator.ValidateAsync(request, ct);
            if (!validation.IsValid)
                return Results.BadRequest(new { errors = validation.Errors.Select(e => e.ErrorMessage) });

            var result = await service.CreateFinancialCutoffAsync(request, cid);
            return Results.Created($"/api/v1/erp-accounting/financial-cutoffs/{result.Id}", result);
        }).WithName("ErpAccounting_CreateFinancialCutoff");

        erpAccountingGroup.MapGet("/logistics-aging-balances", async (
            [FromQuery] int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? companyIdHeader,
            ITenantContext tenantContext, IErpAccountingService service) =>
        {
            var cid = ResolveCompanyId(companyId, companyIdHeader, tenantContext);
            var list = await service.GetLogisticsAgingBalancesAsync(cid);
            return Results.Ok(list);
        }).WithName("ErpAccounting_GetLogisticsAgingBalances");

        erpAccountingGroup.MapPost("/logistics-aging-balances", async (
            [FromBody] RegisterLogisticsAgingBalanceRequest request,
            [FromQuery] int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? companyIdHeader,
            IValidator<RegisterLogisticsAgingBalanceRequest> validator,
            ITenantContext tenantContext, IErpAccountingService service,
            CancellationToken ct) =>
        {
            var cid = ResolveCompanyId(companyId, companyIdHeader, tenantContext);
            var validation = await validator.ValidateAsync(request, ct);
            if (!validation.IsValid)
                return Results.BadRequest(new { errors = validation.Errors.Select(e => e.ErrorMessage) });

            var result = await service.RegisterLogisticsAgingBalanceAsync(request, cid);
            return Results.Created($"/api/v1/erp-accounting/logistics-aging-balances/{result.Id}", result);
        }).WithName("ErpAccounting_RegisterLogisticsAgingBalance");

        erpAccountingGroup.MapGet("/expense-cards", async (
            [FromQuery] int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? companyIdHeader,
            ITenantContext tenantContext, IErpAccountingService service) =>
        {
            var cid = ResolveCompanyId(companyId, companyIdHeader, tenantContext);
            var list = await service.GetCorporateExpenseCardsAsync(cid);
            return Results.Ok(list);
        }).WithName("ErpAccounting_GetExpenseCards");

        erpAccountingGroup.MapPost("/expense-cards", async (
            [FromBody] CreateCorporateExpenseCardRequest request,
            [FromQuery] int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? companyIdHeader,
            IValidator<CreateCorporateExpenseCardRequest> validator,
            ITenantContext tenantContext, IErpAccountingService service,
            CancellationToken ct) =>
        {
            var cid = ResolveCompanyId(companyId, companyIdHeader, tenantContext);
            var validation = await validator.ValidateAsync(request, ct);
            if (!validation.IsValid)
                return Results.BadRequest(new { errors = validation.Errors.Select(e => e.ErrorMessage) });

            var result = await service.CreateCorporateExpenseCardAsync(request, cid);
            return Results.Created($"/api/v1/erp-accounting/expense-cards/{result.Id}", result);
        }).WithName("ErpAccounting_CreateExpenseCard");

        erpAccountingGroup.MapGet("/expense-cards/{cardId:int}/assignments", async (
            int cardId,
            [FromQuery] int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? companyIdHeader,
            ITenantContext tenantContext, IErpAccountingService service) =>
        {
            var cid = ResolveCompanyId(companyId, companyIdHeader, tenantContext);
            var list = await service.GetCardAssignmentsAsync(cardId, cid);
            return Results.Ok(list);
        }).WithName("ErpAccounting_GetCardAssignments");

        erpAccountingGroup.MapPost("/expense-cards/assignments", async (
            [FromBody] AssignExpenseCardRequest request,
            [FromQuery] int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? companyIdHeader,
            IValidator<AssignExpenseCardRequest> validator,
            ITenantContext tenantContext, IErpAccountingService service,
            CancellationToken ct) =>
        {
            var cid = ResolveCompanyId(companyId, companyIdHeader, tenantContext);
            var validation = await validator.ValidateAsync(request, ct);
            if (!validation.IsValid)
                return Results.BadRequest(new { errors = validation.Errors.Select(e => e.ErrorMessage) });

            var result = await service.AssignExpenseCardAsync(request, cid);
            return Results.Created($"/api/v1/erp-accounting/expense-cards/assignments/{result.Id}", result);
        }).WithName("ErpAccounting_AssignExpenseCard");

        erpAccountingGroup.MapPost("/sap-concepts/legacy", async (
            [FromBody] SaveLegacySapConceptRequest request,
            [FromQuery] int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? companyIdHeader,
            ITenantContext tenantContext, IErpAccountingService service) =>
        {
            var cid = ResolveCompanyId(companyId, companyIdHeader, tenantContext);
            var adjusted = request with { User = tenantContext.CurrentUser ?? request.User };
            var result = await service.SaveLegacySapConceptAsync(adjusted, cid);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(new { error = result.Error });
        }).WithName("ErpAccounting_SaveLegacySapConcept");

        erpAccountingGroup.MapDelete("/sap-concepts/{id:int}", async (
            int id,
            [FromQuery] int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? companyIdHeader,
            ITenantContext tenantContext, IErpAccountingService service) =>
        {
            var cid = ResolveCompanyId(companyId, companyIdHeader, tenantContext);
            var result = await service.DeleteLegacySapConceptAsync(id, cid, tenantContext.CurrentUser ?? "SYSTEM");
            return result.IsSuccess ? Results.Ok(new { message = result.Value }) : Results.BadRequest(new { error = result.Error });
        }).WithName("ErpAccounting_DeleteLegacySapConcept");

        return app;
    }

    private static int ResolveCompanyId(int? companyId, int? companyIdHeader, ITenantContext ctx) =>
        companyId ?? companyIdHeader ?? (ctx.CurrentCompanyId > 0 ? ctx.CurrentCompanyId : 1);
}
