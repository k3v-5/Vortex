using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Routing;
using Vortex.Application.Dtos;
using Vortex.Application.Interfaces;
using Vortex.Application.Tenancy;

namespace Vortex.Api.Endpoints.Payroll;

public static partial class SpecializedOperationsPayrollEndpoints
{
    public static IEndpointRouteBuilder MapSpecializedOperationsPayrollEndpoints(this IEndpointRouteBuilder app)
    {
        var specializedOpsPayrollGroup = app.MapGroup("/api/v1/specialized-operations-payroll")
            .WithTags("SpecializedOperationsPayroll");

        specializedOpsPayrollGroup.MapGet("/dashboard-summary", async (int? companyId, ITenantContext tenantContext, ISpecializedOperationsPayrollService service) =>
        {
            var summary = await service.GetDashboardSummaryAsync(ResolveCompanyId(companyId, tenantContext));
            return Results.Ok(summary);
        }).WithName("SpecializedOps_GetDashboardSummary");

        specializedOpsPayrollGroup.MapGet("/escuelita/periods", async (int? companyId, int? fiscalYear, ITenantContext tenantContext, ISpecializedOperationsPayrollService service) =>
        {
            var periods = await service.GetOperatorSchoolPeriodsAsync(ResolveCompanyId(companyId, tenantContext), fiscalYear);
            return Results.Ok(periods);
        }).WithName("SpecializedOps_GetEscuelitaPeriods");

        specializedOpsPayrollGroup.MapPost("/escuelita/periods", async (int? companyId, CreateOperatorSchoolPeriodRequest request, ITenantContext tenantContext, ISpecializedOperationsPayrollService service) =>
        {
            var period = await service.CreateOperatorSchoolPeriodAsync(ResolveCompanyId(companyId, tenantContext), request);
            return Results.Created($"/api/v1/specialized-operations-payroll/escuelita/periods/{period.Id}", period);
        }).WithName("SpecializedOps_CreateEscuelitaPeriod");

        specializedOpsPayrollGroup.MapGet("/escuelita/tariffs", async (int? companyId, int? fiscalYear, ITenantContext tenantContext, ISpecializedOperationsPayrollService service) =>
        {
            var tariffs = await service.GetOperatorSchoolTariffsAsync(ResolveCompanyId(companyId, tenantContext), fiscalYear);
            return Results.Ok(tariffs);
        }).WithName("SpecializedOps_GetEscuelitaTariffs");

        specializedOpsPayrollGroup.MapPost("/escuelita/tariffs", async (int? companyId, UpsertOperatorSchoolTariffRequest request, ITenantContext tenantContext, ISpecializedOperationsPayrollService service) =>
        {
            var tariff = await service.UpsertOperatorSchoolTariffAsync(ResolveCompanyId(companyId, tenantContext), request);
            return Results.Ok(tariff);
        }).WithName("SpecializedOps_UpsertEscuelitaTariff");

        specializedOpsPayrollGroup.MapGet("/escuelita/periods/{periodId:int}/receipts", async (int periodId, int? companyId, ITenantContext tenantContext, ISpecializedOperationsPayrollService service) =>
        {
            var receipts = await service.GetOperatorSchoolReceiptsAsync(ResolveCompanyId(companyId, tenantContext), periodId);
            return Results.Ok(receipts);
        }).WithName("SpecializedOps_GetEscuelitaReceipts");

        specializedOpsPayrollGroup.MapPost("/escuelita/calculate-cadet", async (int? companyId, CalculateCadetPayrollRequest request, ITenantContext tenantContext, ISpecializedOperationsPayrollService service) =>
        {
            var receipt = await service.CalculateCadetPayrollAsync(ResolveCompanyId(companyId, tenantContext), request);
            return Results.Ok(receipt);
        }).WithName("SpecializedOps_CalculateCadetPayroll");

        specializedOpsPayrollGroup.MapPost("/escuelita/authorize-period", async (int? companyId, AuthorizeBatchRequest request, ITenantContext tenantContext, ISpecializedOperationsPayrollService service) =>
        {
            var period = await service.AuthorizeOperatorSchoolPeriodAsync(ResolveCompanyId(companyId, tenantContext), request);
            return Results.Ok(period);
        }).WithName("SpecializedOps_AuthorizeEscuelitaPeriod");

        specializedOpsPayrollGroup.MapGet("/amarradores/periods", async (int? companyId, int? fiscalYear, ITenantContext tenantContext, ISpecializedOperationsPayrollService service) =>
        {
            var periods = await service.GetCargoLashingPeriodsAsync(ResolveCompanyId(companyId, tenantContext), fiscalYear);
            return Results.Ok(periods);
        }).WithName("SpecializedOps_GetAmarradoresPeriods");

        specializedOpsPayrollGroup.MapPost("/amarradores/periods", async (CreateCargoLashingPeriodRequest request, int? companyId, ITenantContext tenantContext, ISpecializedOperationsPayrollService service) =>
        {
            var period = await service.CreateCargoLashingPeriodAsync(ResolveCompanyId(companyId, tenantContext), request);
            return Results.Created($"/api/v1/specialized-operations-payroll/amarradores/periods/{period.Id}", period);
        }).WithName("SpecializedOps_CreateAmarradoresPeriod");

        specializedOpsPayrollGroup.MapGet("/amarradores/tariffs", async (int? companyId, int? fiscalYear, ITenantContext tenantContext, ISpecializedOperationsPayrollService service) =>
        {
            var tariffs = await service.GetCargoLashingTariffsAsync(ResolveCompanyId(companyId, tenantContext), fiscalYear);
            return Results.Ok(tariffs);
        }).WithName("SpecializedOps_GetAmarradoresTariffs");

        specializedOpsPayrollGroup.MapPost("/amarradores/tariffs", async (int? companyId, UpsertCargoLashingTariffRequest request, ITenantContext tenantContext, ISpecializedOperationsPayrollService service) =>
        {
            var tariff = await service.UpsertCargoLashingTariffAsync(ResolveCompanyId(companyId, tenantContext), request);
            return Results.Ok(tariff);
        }).WithName("SpecializedOps_UpsertAmarradoresTariff");

        specializedOpsPayrollGroup.MapGet("/amarradores/periods/{periodId:int}/receipts", async (int periodId, int? companyId, ITenantContext tenantContext, ISpecializedOperationsPayrollService service) =>
        {
            var receipts = await service.GetCargoLashingReceiptsAsync(ResolveCompanyId(companyId, tenantContext), periodId);
            return Results.Ok(receipts);
        }).WithName("SpecializedOps_GetAmarradoresReceipts");

        specializedOpsPayrollGroup.MapPost("/amarradores/calculate-lashing", async (int? companyId, CalculateCargoLashingPayrollRequest request, ITenantContext tenantContext, ISpecializedOperationsPayrollService service) =>
        {
            var receipt = await service.CalculateCargoLashingPayrollAsync(ResolveCompanyId(companyId, tenantContext), request);
            return Results.Ok(receipt);
        }).WithName("SpecializedOps_CalculateLashingPayroll");

        specializedOpsPayrollGroup.MapPost("/amarradores/authorize-period", async (int? companyId, AuthorizeBatchRequest request, ITenantContext tenantContext, ISpecializedOperationsPayrollService service) =>
        {
            var period = await service.AuthorizeCargoLashingPeriodAsync(ResolveCompanyId(companyId, tenantContext), request);
            return Results.Ok(period);
        }).WithName("SpecializedOps_AuthorizeAmarradoresPeriod");

        specializedOpsPayrollGroup.MapGet("/bonuses", async (int? companyId, ITenantContext tenantContext, ISpecializedOperationsPayrollService service) =>
        {
            var bonuses = await service.GetProductivityBonusRulesAsync(ResolveCompanyId(companyId, tenantContext));
            return Results.Ok(bonuses);
        }).WithName("SpecializedOps_GetBonuses");

        specializedOpsPayrollGroup.MapPost("/bonuses", async (int? companyId, UpsertProductivityBonusRequest request, ITenantContext tenantContext, ISpecializedOperationsPayrollService service) =>
        {
            var bonus = await service.UpsertProductivityBonusRuleAsync(ResolveCompanyId(companyId, tenantContext), request);
            return Results.Ok(bonus);
        }).WithName("SpecializedOps_UpsertBonus");

        specializedOpsPayrollGroup.MapGet("/benefits", async (int? companyId, ITenantContext tenantContext, ISpecializedOperationsPayrollService service) =>
        {
            var benefits = await service.GetCorporateBenefitPackagesAsync(ResolveCompanyId(companyId, tenantContext));
            return Results.Ok(benefits);
        }).WithName("SpecializedOps_GetBenefits");

        specializedOpsPayrollGroup.MapPost("/benefits", async (int? companyId, UpsertBenefitPackageRequest request, ITenantContext tenantContext, ISpecializedOperationsPayrollService service) =>
        {
            var benefit = await service.UpsertCorporateBenefitPackageAsync(ResolveCompanyId(companyId, tenantContext), request);
            return Results.Ok(benefit);
        }).WithName("SpecializedOps_UpsertBenefit");

        specializedOpsPayrollGroup.MapGet("/fleet-deductions", async (int? companyId, ITenantContext tenantContext, ISpecializedOperationsPayrollService service) =>
        {
            var deductions = await service.GetFleetGroupDeductionsAsync(ResolveCompanyId(companyId, tenantContext));
            return Results.Ok(deductions);
        }).WithName("SpecializedOps_GetFleetDeductions");

        specializedOpsPayrollGroup.MapPost("/fleet-deductions", async (int? companyId, UpsertFleetGroupDeductionRequest request, ITenantContext tenantContext, ISpecializedOperationsPayrollService service) =>
        {
            var deduction = await service.UpsertFleetGroupDeductionAsync(ResolveCompanyId(companyId, tenantContext), request);
            return Results.Ok(deduction);
        }).WithName("SpecializedOps_UpsertFleetDeduction");

        specializedOpsPayrollGroup.MapGet("/extraordinary-receipts", async (int? companyId, string? status, ITenantContext tenantContext, ISpecializedOperationsPayrollService service) =>
        {
            var receipts = await service.GetExtraordinaryReceiptsAsync(ResolveCompanyId(companyId, tenantContext), status);
            return Results.Ok(receipts);
        }).WithName("SpecializedOps_GetExtraordinaryReceipts");

        specializedOpsPayrollGroup.MapPost("/extraordinary-receipts", async (int? companyId, CreateExtraordinaryReceiptRequest request, ITenantContext tenantContext, ISpecializedOperationsPayrollService service) =>
        {
            var receipt = await service.CreateExtraordinaryReceiptAsync(ResolveCompanyId(companyId, tenantContext), request);
            return Results.Created($"/api/v1/specialized-operations-payroll/extraordinary-receipts/{receipt.Id}", receipt);
        }).WithName("SpecializedOps_CreateExtraordinaryReceipt");

        specializedOpsPayrollGroup.MapPost("/extraordinary-receipts/{id:int}/authorize", async (int id, int? companyId, string? soxSecurityToken, ITenantContext tenantContext, ISpecializedOperationsPayrollService service) =>
        {
            var receipt = await service.AuthorizeExtraordinaryReceiptAsync(ResolveCompanyId(companyId, tenantContext), id, soxSecurityToken);
            return Results.Ok(receipt);
        }).WithName("SpecializedOps_AuthorizeExtraordinaryReceipt");

        specializedOpsPayrollGroup.MapGet("/union-supports", async (int? companyId, ITenantContext tenantContext, ISpecializedOperationsPayrollService service) =>
        {
            var supports = await service.GetUnionSupportsAsync(ResolveCompanyId(companyId, tenantContext));
            return Results.Ok(supports);
        }).WithName("SpecializedOps_GetUnionSupports");

        specializedOpsPayrollGroup.MapPost("/union-supports", async (int? companyId, CreateUnionSupportRequest request, ITenantContext tenantContext, ISpecializedOperationsPayrollService service) =>
        {
            var support = await service.CreateUnionSupportAsync(ResolveCompanyId(companyId, tenantContext), request);
            return Results.Created($"/api/v1/specialized-operations-payroll/union-supports/{support.Id}", support);
        }).WithName("SpecializedOps_CreateUnionSupport");

        specializedOpsPayrollGroup.MapPost("/union-supports/{id:int}/toggle-suspend", async (int id, bool suspend, int? companyId, ITenantContext tenantContext, ISpecializedOperationsPayrollService service) =>
        {
            var success = await service.ToggleSuspendUnionSupportAsync(ResolveCompanyId(companyId, tenantContext), id, suspend);
            return success ? Results.Ok(new { success = true, suspended = suspend }) : Results.NotFound();
        }).WithName("SpecializedOps_ToggleSuspendUnionSupport");

        SpecializedOperationsPayrollEndpointsD0189LegacyPeriodsParity.MapD0189LegacyPeriodsParity(specializedOpsPayrollGroup);
        specializedOpsPayrollGroup.MapAgregaApoyoLegacyParity();
        MapD01191CargoLashingReportsLegacyParity(specializedOpsPayrollGroup);

        return app;
    }

    private static int ResolveCompanyId(int? companyId, ITenantContext ctx) =>
        companyId.HasValue && companyId.Value > 0 ? companyId.Value : (ctx.CurrentCompanyId > 0 ? ctx.CurrentCompanyId : 1);
}
