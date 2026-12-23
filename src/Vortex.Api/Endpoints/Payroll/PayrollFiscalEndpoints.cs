using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Routing;
using Vortex.Application.Dtos;
using Vortex.Application.Interfaces;
using Vortex.Application.Tenancy;

namespace Vortex.Api.Endpoints.Payroll;

public static partial class PayrollFiscalEndpoints
{
    public static IEndpointRouteBuilder MapPayrollFiscalEndpoints(this IEndpointRouteBuilder app)
    {
        var payrollFiscalGroup = app.MapGroup("/api/v1/payroll-fiscal")
            .WithTags("PayrollFiscalAndSocialSecurity");

        payrollFiscalGroup.MapGet("/dashboard-summary", async (int? companyId, ITenantContext tenantContext, IPayrollFiscalService service) =>
        {
            var summary = await service.GetDashboardSummaryAsync(ResolveCompanyId(companyId, tenantContext));
            return Results.Ok(summary);
        }).WithName("PayrollFiscal_GetDashboardSummary");

        payrollFiscalGroup.MapGet("/tax-brackets", async (int? companyId, int? fiscalYear, string? bracketType, string? periodicity, ITenantContext tenantContext, IPayrollFiscalService service) =>
        {
            var brackets = await service.GetTaxBracketsAsync(ResolveCompanyId(companyId, tenantContext), fiscalYear ?? 2026, bracketType, periodicity);
            return Results.Ok(brackets);
        }).WithName("PayrollFiscal_GetTaxBrackets");

        payrollFiscalGroup.MapPost("/tax-brackets", async (int? companyId, UpsertTaxBracketRequest request, string? user, ITenantContext tenantContext, IPayrollFiscalService service) =>
        {
            var res = await service.UpsertTaxBracketAsync(ResolveCompanyId(companyId, tenantContext), request, ResolveUser(user, tenantContext));
            return Results.Ok(res);
        }).WithName("PayrollFiscal_UpsertTaxBracket");

        payrollFiscalGroup.MapGet("/imss-rates", async (int? companyId, int? fiscalYear, ITenantContext tenantContext, IPayrollFiscalService service) =>
        {
            var rates = await service.GetSocialSecurityRatesAsync(ResolveCompanyId(companyId, tenantContext), fiscalYear ?? 2026);
            return Results.Ok(rates);
        }).WithName("PayrollFiscal_GetSocialSecurityRates");

        payrollFiscalGroup.MapPut("/imss-rates/{rateId:int}", async (int rateId, int? companyId, UpdateSocialSecurityRateRequest request, string? user, ITenantContext tenantContext, IPayrollFiscalService service) =>
        {
            var updated = await service.UpdateSocialSecurityRateAsync(ResolveCompanyId(companyId, tenantContext), rateId, request, user ?? "IMSS_ADMIN");
            return Results.Ok(updated);
        }).WithName("PayrollFiscal_UpdateSocialSecurityRate");

        payrollFiscalGroup.MapGet("/canacar-tariffs", async (int? companyId, int? fiscalYear, ITenantContext tenantContext, IPayrollFiscalService service) =>
        {
            var tariffs = await service.GetCanacarTariffsAsync(ResolveCompanyId(companyId, tenantContext), fiscalYear ?? 2026);
            return Results.Ok(tariffs);
        }).WithName("PayrollFiscal_GetCanacarTariffs");

        payrollFiscalGroup.MapGet("/statutory-references", async (int? companyId, int? fiscalYear, ITenantContext tenantContext, IPayrollFiscalService service) =>
        {
            var refs = await service.GetStatutoryReferencesAsync(ResolveCompanyId(companyId, tenantContext), fiscalYear ?? 2026);
            return Results.Ok(refs);
        }).WithName("PayrollFiscal_GetStatutoryReferences");

        payrollFiscalGroup.MapPost("/statutory-references", async (int? companyId, UpsertStatutoryReferenceRequest request, string? user, ITenantContext tenantContext, IPayrollFiscalService service) =>
        {
            var res = await service.UpsertStatutoryReferenceAsync(ResolveCompanyId(companyId, tenantContext), request, user ?? "LEGAL_COMPLIANCE");
            return Results.Ok(res);
        }).WithName("PayrollFiscal_UpsertStatutoryReference");

        payrollFiscalGroup.MapGet("/seniority-factors", async (int? companyId, int? fiscalYear, ITenantContext tenantContext, IPayrollFiscalService service) =>
        {
            var factors = await service.GetSeniorityFactorsAsync(ResolveCompanyId(companyId, tenantContext), fiscalYear ?? 2026);
            return Results.Ok(factors);
        }).WithName("PayrollFiscal_GetSeniorityFactors");

        payrollFiscalGroup.MapGet("/bimonthly-variability", async (int? companyId, int? fiscalYear, int? bimesterNumber, ITenantContext tenantContext, IPayrollFiscalService service) =>
        {
            var records = await service.GetBimonthlyVariabilityRecordsAsync(ResolveCompanyId(companyId, tenantContext), fiscalYear ?? 2026, bimesterNumber);
            return Results.Ok(records);
        }).WithName("PayrollFiscal_GetBimonthlyVariability");

        payrollFiscalGroup.MapPost("/bimonthly-variability/calculate", async (int? companyId, CalculateBimonthlyVariabilityRequest request, string? user, ITenantContext tenantContext, IPayrollFiscalService service) =>
        {
            var records = await service.CalculateBimonthlyVariabilityAsync(ResolveCompanyId(companyId, tenantContext), request, user ?? "PAYROLL_SUPERVISOR");
            return Results.Ok(records);
        }).WithName("PayrollFiscal_CalculateBimonthlyVariability");

        payrollFiscalGroup.MapPost("/bimonthly-variability/apply", async (int? companyId, ApplyBimonthlySbcRequest request, string? user, ITenantContext tenantContext, IPayrollFiscalService service) =>
        {
            var count = await service.ApplyBimonthlySbcAsync(ResolveCompanyId(companyId, tenantContext), request, user ?? "PAYROLL_OFFICER");
            return Results.Ok(new { appliedCount = count });
        }).WithName("PayrollFiscal_ApplyBimonthlySbc");

        payrollFiscalGroup.MapGet("/sua-movements", async (int? companyId, string? movementTypeCode, string? exportStatus, ITenantContext tenantContext, IPayrollFiscalService service) =>
        {
            var movements = await service.GetSuaMovementsAsync(ResolveCompanyId(companyId, tenantContext), movementTypeCode, exportStatus);
            return Results.Ok(movements);
        }).WithName("PayrollFiscal_GetSuaMovements");

        payrollFiscalGroup.MapPost("/sua-movements/generate-batch", async (int? companyId, GenerateSuaMovementBatchRequest request, string? user, ITenantContext tenantContext, IPayrollFiscalService service) =>
        {
            var batch = await service.GenerateSuaMovementBatchAsync(ResolveCompanyId(companyId, tenantContext), request, user ?? "IMSS_COORDINATOR");
            return Results.Ok(batch);
        }).WithName("PayrollFiscal_GenerateSuaBatch");

        payrollFiscalGroup.MapPost("/salary-calculator", async (SalaryCalculatorRequest request, ITenantContext tenantContext, IPayrollFiscalService service) =>
        {
            var breakdown = await service.CalculateSalaryTaxesAsync(request);
            return Results.Ok(breakdown);
        }).WithName("PayrollFiscal_CalculateSalaryTaxes");

        payrollFiscalGroup.MapPost("/seed-default-tables", async (int? companyId, int? fiscalYear, ITenantContext tenantContext, IPayrollFiscalService service) =>
        {
            var brackets = await service.SeedDefaultFiscalTablesAsync(ResolveCompanyId(companyId, tenantContext), fiscalYear ?? 2026);
            return Results.Ok(brackets);
        }).WithName("PayrollFiscal_SeedDefaultTables");

        MapSalaryCalculatorLegacyParity(payrollFiscalGroup);

        return app;
    }

    private static int ResolveCompanyId(int? companyId, ITenantContext ctx) =>
        companyId.HasValue && companyId.Value > 0 ? companyId.Value : (ctx.CurrentCompanyId > 0 ? ctx.CurrentCompanyId : 1);

    private static string ResolveUser(string? user, ITenantContext ctx) =>
        !string.IsNullOrWhiteSpace(user) ? user : (!string.IsNullOrWhiteSpace(ctx.CurrentUser) ? ctx.CurrentUser : "system");
}
