using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Routing;
using Vortex.Application.Dtos;
using Vortex.Application.Interfaces;
using Vortex.Application.Tenancy;

namespace Vortex.Api.Endpoints.Payroll;

public static partial class SpecializedPayrollEndpoints
{
    public static IEndpointRouteBuilder MapSpecializedPayrollEndpoints(this IEndpointRouteBuilder app)
    {
        var specializedPayrollGroup = app.MapGroup("/api/v1/specialized-payroll")
            .WithTags("SpecializedPayroll");

        specializedPayrollGroup.MapGet("/dashboard-summary", async (int? companyId, ITenantContext tenantContext, ISpecializedPayrollService service) =>
        {
            var res = await service.GetDashboardKpiSummaryAsync(ResolveCompanyId(companyId, tenantContext));
            return res.IsSuccess ? Results.Ok(res.Value) : Results.BadRequest(new { error = res.Error });
        }).WithName("SpecializedPayroll_GetDashboardSummary");

        specializedPayrollGroup.MapGet("/year-end-bonus", async (int? companyId, int? fiscalYear, ITenantContext tenantContext, ISpecializedPayrollService service) =>
        {
            var res = await service.GetYearEndBonusRecordsAsync(ResolveCompanyId(companyId, tenantContext), fiscalYear ?? 2026);
            return res.IsSuccess ? Results.Ok(res.Value) : Results.BadRequest(new { error = res.Error });
        }).WithName("SpecializedPayroll_GetYearEndBonusRecords");

        specializedPayrollGroup.MapPost("/year-end-bonus/calculate", async (int? companyId, CalculateYearEndBonusRequest request, string? user, ITenantContext tenantContext, ISpecializedPayrollService service) =>
        {
            var res = await service.CalculateYearEndBonusBatchAsync(ResolveCompanyId(companyId, tenantContext), request, ResolveUser(user, tenantContext));
            return res.IsSuccess ? Results.Ok(res.Value) : Results.BadRequest(new { error = res.Error });
        }).WithName("SpecializedPayroll_CalculateYearEndBonusBatch");

        specializedPayrollGroup.MapPost("/year-end-bonus/adjust", async (int? companyId, AdjustYearEndBonusRecordRequest request, string? user, ITenantContext tenantContext, ISpecializedPayrollService service) =>
        {
            var res = await service.AdjustYearEndBonusRecordAsync(ResolveCompanyId(companyId, tenantContext), request, ResolveUser(user, tenantContext));
            return res.IsSuccess ? Results.Ok(res.Value) : Results.BadRequest(new { error = res.Error });
        }).WithName("SpecializedPayroll_AdjustYearEndBonusRecord");

        specializedPayrollGroup.MapPost("/year-end-bonus/disburse", async (int? companyId, DisburseYearEndBonusBatchRequest request, string? user, ITenantContext tenantContext, ISpecializedPayrollService service) =>
        {
            var res = await service.DisburseYearEndBonusBatchAsync(ResolveCompanyId(companyId, tenantContext), request, user ?? "TREASURY_OFFICER");
            return res.IsSuccess ? Results.Ok(new { disbursedCount = res.Value }) : Results.BadRequest(new { error = res.Error });
        }).WithName("SpecializedPayroll_DisburseYearEndBonusBatch");

        specializedPayrollGroup.MapGet("/ptu", async (int? companyId, int? fiscalYear, ITenantContext tenantContext, ISpecializedPayrollService service) =>
        {
            var res = await service.GetPtuRecordsAsync(ResolveCompanyId(companyId, tenantContext), fiscalYear ?? 2025);
            return res.IsSuccess ? Results.Ok(res.Value) : Results.BadRequest(new { error = res.Error });
        }).WithName("SpecializedPayroll_GetPtuRecords");

        specializedPayrollGroup.MapPost("/ptu/calculate", async (int? companyId, CalculatePtuBatchRequest request, string? user, ITenantContext tenantContext, ISpecializedPayrollService service) =>
        {
            var res = await service.CalculatePtuBatchAsync(ResolveCompanyId(companyId, tenantContext), request, ResolveUser(user, tenantContext));
            return res.IsSuccess ? Results.Ok(res.Value) : Results.BadRequest(new { error = res.Error });
        }).WithName("SpecializedPayroll_CalculatePtuBatch");

        specializedPayrollGroup.MapPost("/ptu/adjust", async (int? companyId, AdjustPtuRecordRequest request, string? user, ITenantContext tenantContext, ISpecializedPayrollService service) =>
        {
            var res = await service.AdjustPtuRecordAsync(ResolveCompanyId(companyId, tenantContext), request, ResolveUser(user, tenantContext));
            return res.IsSuccess ? Results.Ok(res.Value) : Results.BadRequest(new { error = res.Error });
        }).WithName("SpecializedPayroll_AdjustPtuRecord");

        specializedPayrollGroup.MapPost("/ptu/disburse", async (int? companyId, DisbursePtuBatchRequest request, string? user, ITenantContext tenantContext, ISpecializedPayrollService service) =>
        {
            var res = await service.DisbursePtuBatchAsync(ResolveCompanyId(companyId, tenantContext), request, user ?? "TREASURY_OFFICER");
            return res.IsSuccess ? Results.Ok(new { disbursedCount = res.Value }) : Results.BadRequest(new { error = res.Error });
        }).WithName("SpecializedPayroll_DisbursePtuBatch");

        specializedPayrollGroup.MapGet("/alimony", async (int? companyId, ITenantContext tenantContext, ISpecializedPayrollService service) =>
        {
            var res = await service.GetCourtOrderedAlimoniesAsync(ResolveCompanyId(companyId, tenantContext));
            return res.IsSuccess ? Results.Ok(res.Value) : Results.BadRequest(new { error = res.Error });
        }).WithName("SpecializedPayroll_GetCourtOrderedAlimonies");

        specializedPayrollGroup.MapPost("/alimony", async (int? companyId, RegisterCourtOrderedAlimonyRequest request, string? user, ITenantContext tenantContext, ISpecializedPayrollService service) =>
        {
            var res = await service.CreateCourtOrderedAlimonyAsync(ResolveCompanyId(companyId, tenantContext), request, user ?? "LEGAL_PAYROLL_SPECIALIST");
            return res.IsSuccess ? Results.Ok(res.Value) : Results.BadRequest(new { error = res.Error });
        }).WithName("SpecializedPayroll_RegisterCourtOrderedAlimony");

        specializedPayrollGroup.MapPost("/alimony/status", async (int? companyId, UpdateCourtOrderedAlimonyStatusRequest request, string? user, ITenantContext tenantContext, ISpecializedPayrollService service) =>
        {
            var res = await service.UpdateCourtOrderedAlimonyStatusAsync(ResolveCompanyId(companyId, tenantContext), request, user ?? "LEGAL_PAYROLL_SPECIALIST");
            return res.IsSuccess ? Results.Ok(res.Value) : Results.BadRequest(new { error = res.Error });
        }).WithName("SpecializedPayroll_UpdateCourtOrderedAlimonyStatus");

        specializedPayrollGroup.MapGet("/fonacot/credits", async (int? companyId, ITenantContext tenantContext, ISpecializedPayrollService service) =>
        {
            var res = await service.GetFonacotCreditsAsync(ResolveCompanyId(companyId, tenantContext));
            return res.IsSuccess ? Results.Ok(res.Value) : Results.BadRequest(new { error = res.Error });
        }).WithName("SpecializedPayroll_GetFonacotCredits");

        specializedPayrollGroup.MapPost("/fonacot/credits", async (int? companyId, RegisterFonacotCreditRequest request, string? user, ITenantContext tenantContext, ISpecializedPayrollService service) =>
        {
            var res = await service.CreateFonacotCreditAsync(ResolveCompanyId(companyId, tenantContext), request, ResolveUser(user, tenantContext));
            return res.IsSuccess ? Results.Ok(res.Value) : Results.BadRequest(new { error = res.Error });
        }).WithName("SpecializedPayroll_RegisterFonacotCredit");

        specializedPayrollGroup.MapGet("/fonacot/layouts", async (int? companyId, ITenantContext tenantContext, ISpecializedPayrollService service) =>
        {
            var res = await service.GetFonacotLayoutImportsAsync(ResolveCompanyId(companyId, tenantContext));
            return res.IsSuccess ? Results.Ok(res.Value) : Results.BadRequest(new { error = res.Error });
        }).WithName("SpecializedPayroll_GetFonacotLayoutImports");

        specializedPayrollGroup.MapPost("/fonacot/layouts/import", async (int? companyId, ImportFonacotLayoutBatchRequest request, string? user, ITenantContext tenantContext, ISpecializedPayrollService service) =>
        {
            var res = await service.ImportFonacotLayoutBatchAsync(ResolveCompanyId(companyId, tenantContext), request, ResolveUser(user, tenantContext));
            return res.IsSuccess ? Results.Ok(res.Value) : Results.BadRequest(new { error = res.Error });
        }).WithName("SpecializedPayroll_ImportFonacotLayoutBatch");

        specializedPayrollGroup.MapGet("/provisions", async (int? companyId, ITenantContext tenantContext, ISpecializedPayrollService service) =>
        {
            var res = await service.GetPayrollProvisionRulesAsync(ResolveCompanyId(companyId, tenantContext));
            return res.IsSuccess ? Results.Ok(res.Value) : Results.BadRequest(new { error = res.Error });
        }).WithName("SpecializedPayroll_GetPayrollProvisionRules");

        specializedPayrollGroup.MapPost("/provisions", async (int? companyId, CreatePayrollProvisionRuleRequest request, string? user, ITenantContext tenantContext, ISpecializedPayrollService service) =>
        {
            var res = await service.CreatePayrollProvisionRuleAsync(ResolveCompanyId(companyId, tenantContext), request, user ?? "ACCOUNTING_ADMIN");
            return res.IsSuccess ? Results.Ok(res.Value) : Results.BadRequest(new { error = res.Error });
        }).WithName("SpecializedPayroll_CreatePayrollProvisionRule");

        specializedPayrollGroup.MapGet("/state-taxes", async (int? companyId, ITenantContext tenantContext, ISpecializedPayrollService service) =>
        {
            var res = await service.GetStateTaxRatesAsync(ResolveCompanyId(companyId, tenantContext));
            return res.IsSuccess ? Results.Ok(res.Value) : Results.BadRequest(new { error = res.Error });
        }).WithName("SpecializedPayroll_GetStateTaxRates");

        specializedPayrollGroup.MapPost("/state-taxes", async (int? companyId, UpsertStatePayrollTaxRateRequest request, string? user, ITenantContext tenantContext, ISpecializedPayrollService service) =>
        {
            var res = await service.UpdateStateTaxRateAsync(ResolveCompanyId(companyId, tenantContext), request, user ?? "TAX_SPECIALIST");
            return res.IsSuccess ? Results.Ok(res.Value) : Results.BadRequest(new { error = res.Error });
        }).WithName("SpecializedPayroll_UpsertStateTaxRate");

        MapAlimonyTreasuryLegacyParity(specializedPayrollGroup);

        return app;
    }

    private static int ResolveCompanyId(int? companyId, ITenantContext ctx) =>
        companyId.HasValue && companyId.Value > 0 ? companyId.Value : (ctx.CurrentCompanyId > 0 ? ctx.CurrentCompanyId : 1);

    private static string ResolveUser(string? user, ITenantContext ctx) =>
        !string.IsNullOrWhiteSpace(user) ? user : (!string.IsNullOrWhiteSpace(ctx.CurrentUser) ? ctx.CurrentUser : "system");
}
