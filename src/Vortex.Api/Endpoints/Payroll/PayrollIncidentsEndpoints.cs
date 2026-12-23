using System.Threading;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Routing;
using Vortex.Application.Dtos;
using Vortex.Application.Interfaces;
using Vortex.Application.Tenancy;

namespace Vortex.Api.Endpoints.Payroll;

public static partial class PayrollIncidentsEndpoints
{
    public static IEndpointRouteBuilder MapPayrollIncidentsEndpoints(this IEndpointRouteBuilder app)
    {
        var payrollIncidentsGroup = app.MapGroup("/api/v1/payroll-incidents")
            .WithTags("PayrollIncidentsAndAdjustments");

        payrollIncidentsGroup.MapGet("/kpi-summary", async (int? companyId, ITenantContext tenantContext, IPayrollIncidentsService service, CancellationToken ct) =>
        {
            var result = await service.GetKpiSummaryAsync(ResolveCompanyId(companyId, tenantContext), ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(result.Error);
        }).WithName("PayrollIncidents_GetKpiSummary");

        payrollIncidentsGroup.MapGet("/incident-types", async (int? companyId, ITenantContext tenantContext, IPayrollIncidentsService service, CancellationToken ct) =>
        {
            var result = await service.GetIncidentTypesAsync(ResolveCompanyId(companyId, tenantContext), ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(result.Error);
        }).WithName("PayrollIncidents_GetIncidentTypes");

        payrollIncidentsGroup.MapGet("/incident-types/{id:int}", async (int id, int? companyId, ITenantContext tenantContext, IPayrollIncidentsService service, CancellationToken ct) =>
        {
            var result = await service.GetIncidentTypeByIdAsync(id, ResolveCompanyId(companyId, tenantContext), ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.NotFound(result.Error);
        }).WithName("PayrollIncidents_GetIncidentTypeById");

        payrollIncidentsGroup.MapPost("/incident-types", async (int? companyId, CreatePayrollIncidentTypeRequest request, ITenantContext tenantContext, IPayrollIncidentsService service, CancellationToken ct) =>
        {
            var result = await service.CreateIncidentTypeAsync(ResolveCompanyId(companyId, tenantContext), request, "Admin", ct);
            return result.IsSuccess ? Results.Created($"/api/v1/payroll-incidents/incident-types/{result.Value.Id}", result.Value) : Results.BadRequest(result.Error);
        }).WithName("PayrollIncidents_CreateIncidentType");

        payrollIncidentsGroup.MapPut("/incident-types/{id:int}", async (int id, int? companyId, UpdatePayrollIncidentTypeRequest request, ITenantContext tenantContext, IPayrollIncidentsService service, CancellationToken ct) =>
        {
            var result = await service.UpdateIncidentTypeAsync(id, ResolveCompanyId(companyId, tenantContext), request, "Admin", ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(result.Error);
        }).WithName("PayrollIncidents_UpdateIncidentType");

        payrollIncidentsGroup.MapGet("/client-incident-types", async (int? companyId, ITenantContext tenantContext, IPayrollIncidentsService service, CancellationToken ct) =>
        {
            var result = await service.GetClientIncidentTypesAsync(ResolveCompanyId(companyId, tenantContext), ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(result.Error);
        }).WithName("PayrollIncidents_GetClientIncidentTypes");

        payrollIncidentsGroup.MapPost("/client-incident-types", async (int? companyId, CreateClientOperationalIncidentTypeRequest request, ITenantContext tenantContext, IPayrollIncidentsService service, CancellationToken ct) =>
        {
            var result = await service.CreateClientIncidentTypeAsync(ResolveCompanyId(companyId, tenantContext), request, "Admin", ct);
            return result.IsSuccess ? Results.Created($"/api/v1/payroll-incidents/client-incident-types/{result.Value.Id}", result.Value) : Results.BadRequest(result.Error);
        }).WithName("PayrollIncidents_CreateClientIncidentType");

        payrollIncidentsGroup.MapGet("/email-rules", async (int? companyId, ITenantContext tenantContext, IPayrollIncidentsService service, CancellationToken ct) =>
        {
            var result = await service.GetAuthorizationEmailRulesAsync(ResolveCompanyId(companyId, tenantContext), ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(result.Error);
        }).WithName("PayrollIncidents_GetEmailRules");

        payrollIncidentsGroup.MapPost("/email-rules", async (int? companyId, UpsertIncidentAuthorizationEmailRuleRequest request, ITenantContext tenantContext, IPayrollIncidentsService service, CancellationToken ct) =>
        {
            var result = await service.UpdateAuthorizationEmailRuleAsync(ResolveCompanyId(companyId, tenantContext), request, "Admin", ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(result.Error);
        }).WithName("PayrollIncidents_UpsertEmailRule");

        payrollIncidentsGroup.MapGet("/aguinaldo-impact", async (int? companyId, ITenantContext tenantContext, IPayrollIncidentsService service, CancellationToken ct) =>
        {
            var result = await service.GetAguinaldoImpactConfigsAsync(ResolveCompanyId(companyId, tenantContext), ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(result.Error);
        }).WithName("PayrollIncidents_GetAguinaldoImpact");

        payrollIncidentsGroup.MapPost("/aguinaldo-impact", async (int? companyId, UpsertAguinaldoIncidentImpactConfigRequest request, ITenantContext tenantContext, IPayrollIncidentsService service, CancellationToken ct) =>
        {
            var result = await service.UpdateAguinaldoImpactConfigAsync(ResolveCompanyId(companyId, tenantContext), request, "Admin", ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(result.Error);
        }).WithName("PayrollIncidents_UpsertAguinaldoImpact");

        payrollIncidentsGroup.MapGet("/scheduled-bonus-deductions", async (int? companyId, int? employeeId, string? status, ITenantContext tenantContext, IPayrollIncidentsService service, CancellationToken ct) =>
        {
            var result = await service.GetScheduledBonusDeductionsAsync(ResolveCompanyId(companyId, tenantContext), employeeId, status, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(result.Error);
        }).WithName("PayrollIncidents_GetScheduledBonusDeductions");

        payrollIncidentsGroup.MapGet("/scheduled-bonus-deductions/{id:int}", async (int id, int? companyId, ITenantContext tenantContext, IPayrollIncidentsService service, CancellationToken ct) =>
        {
            var result = await service.GetScheduledBonusDeductionByIdAsync(id, ResolveCompanyId(companyId, tenantContext), ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.NotFound(result.Error);
        }).WithName("PayrollIncidents_GetScheduledBonusDeductionById");

        payrollIncidentsGroup.MapPost("/scheduled-bonus-deductions", async (int? companyId, CreateIndividualScheduledBonusDeductionRequest request, ITenantContext tenantContext, IPayrollIncidentsService service, CancellationToken ct) =>
        {
            var result = await service.CreateScheduledBonusDeductionAsync(ResolveCompanyId(companyId, tenantContext), request, "Admin", ct);
            return result.IsSuccess ? Results.Created($"/api/v1/payroll-incidents/scheduled-bonus-deductions/{result.Value.Id}", result.Value) : Results.BadRequest(result.Error);
        }).WithName("PayrollIncidents_CreateScheduledBonusDeduction");

        payrollIncidentsGroup.MapGet("/scheduled-bonus-deductions/{id:int}/adjustments", async (int id, int? companyId, ITenantContext tenantContext, IPayrollIncidentsService service, CancellationToken ct) =>
        {
            var result = await service.GetAdjustmentsByScheduledIdAsync(id, ResolveCompanyId(companyId, tenantContext), ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(result.Error);
        }).WithName("PayrollIncidents_GetAdjustmentsByScheduledId");

        payrollIncidentsGroup.MapGet("/adjustments/{id:int}", async (int id, int? companyId, ITenantContext tenantContext, IPayrollIncidentsService service, CancellationToken ct) =>
        {
            var result = await service.GetAdjustmentByIdAsync(id, ResolveCompanyId(companyId, tenantContext), ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.NotFound(result.Error);
        }).WithName("PayrollIncidents_GetAdjustmentById");

        payrollIncidentsGroup.MapPost("/adjustments", async (int? companyId, ApplyIndividualAdjustmentRequest request, ITenantContext tenantContext, IPayrollIncidentsService service, CancellationToken ct) =>
        {
            var result = await service.ApplyIndividualAdjustmentAsync(ResolveCompanyId(companyId, tenantContext), request, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(result.Error);
        }).WithName("PayrollIncidents_ApplyAdjustment");

        payrollIncidentsGroup.MapDelete("/adjustments/{id:int}", async (int id, int? companyId, ITenantContext tenantContext, IPayrollIncidentsService service, CancellationToken ct) =>
        {
            var user = tenantContext.CurrentUser ?? "System";
            var result = await service.DeleteAdjustmentAsync(id, ResolveCompanyId(companyId, tenantContext), user, ct);
            return result.IsSuccess ? Results.Ok(new { message = "Se ha eliminado el registro." }) : Results.BadRequest(result.Error);
        }).WithName("PayrollIncidents_DeleteAdjustment");

        payrollIncidentsGroup.MapGet("/layout-batches", async (int? companyId, int? periodId, ITenantContext tenantContext, IPayrollIncidentsService service, CancellationToken ct) =>
        {
            var result = await service.GetLayoutBatchesAsync(ResolveCompanyId(companyId, tenantContext), periodId, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(result.Error);
        }).WithName("PayrollIncidents_GetLayoutBatches");

        payrollIncidentsGroup.MapGet("/layout-batches/{batchId:int}/items", async (int batchId, int? companyId, ITenantContext tenantContext, IPayrollIncidentsService service, CancellationToken ct) =>
        {
            var result = await service.GetLayoutBatchItemsAsync(batchId, ResolveCompanyId(companyId, tenantContext), ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(result.Error);
        }).WithName("PayrollIncidents_GetLayoutBatchItems");

        payrollIncidentsGroup.MapPost("/layout-batches", async (int? companyId, ProcessPayrollLayoutRequest request, ITenantContext tenantContext, IPayrollIncidentsService service, CancellationToken ct) =>
        {
            var result = await service.ProcessLayoutBatchAsync(ResolveCompanyId(companyId, tenantContext), request, "Admin", ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(result.Error);
        }).WithName("PayrollIncidents_ProcessLayoutBatch");

        payrollIncidentsGroup.MapGet("/treasury-disbursements", async (int? companyId, int? periodId, ITenantContext tenantContext, IPayrollIncidentsService service, CancellationToken ct) =>
        {
            var result = await service.GetNonFiscalDisbursementsAsync(ResolveCompanyId(companyId, tenantContext), periodId, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(result.Error);
        }).WithName("PayrollIncidents_GetTreasuryDisbursements");

        payrollIncidentsGroup.MapPost("/treasury-disbursements", async (int? companyId, CreateNonFiscalTreasuryDisbursementRequest request, ITenantContext tenantContext, IPayrollIncidentsService service, CancellationToken ct) =>
        {
            var result = await service.CreateNonFiscalDisbursementAsync(ResolveCompanyId(companyId, tenantContext), request, ct);
            return result.IsSuccess ? Results.Created($"/api/v1/payroll-incidents/treasury-disbursements/{result.Value.Id}", result.Value) : Results.BadRequest(result.Error);
        }).WithName("PayrollIncidents_CreateTreasuryDisbursement");

        payrollIncidentsGroup.MapGet("/accounts-payable", async (int? companyId, int? periodId, ITenantContext tenantContext, IPayrollIncidentsService service, CancellationToken ct) =>
        {
            var result = await service.GetNonFiscalAccountsPayableAsync(ResolveCompanyId(companyId, tenantContext), periodId, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(result.Error);
        }).WithName("PayrollIncidents_GetAccountsPayable");

        payrollIncidentsGroup.MapGet("/department-summaries", async (int? companyId, int? periodId, ITenantContext tenantContext, IPayrollIncidentsService service, CancellationToken ct) =>
        {
            var result = await service.GetDepartmentSummariesAsync(ResolveCompanyId(companyId, tenantContext), periodId, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(result.Error);
        }).WithName("PayrollIncidents_GetDepartmentSummaries");

        payrollIncidentsGroup.MapGet("/cost-center-summaries", async (int? companyId, int? periodId, ITenantContext tenantContext, IPayrollIncidentsService service, CancellationToken ct) =>
        {
            var result = await service.GetCostCenterSummariesAsync(ResolveCompanyId(companyId, tenantContext), periodId, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(result.Error);
        }).WithName("PayrollIncidents_GetCostCenterSummaries");

        MapEmailRulesParityEndpoints(payrollIncidentsGroup);
        MapIndividualBonusDeductionLegacyParity(payrollIncidentsGroup);
        MapConceptLayoutsLegacyParity(payrollIncidentsGroup);
        MapUsaAndAguinaldoPtuLegacyParity(payrollIncidentsGroup);
        MapD01107IncidentTypesLegacyParity(payrollIncidentsGroup);

        return app;
    }

    private static int ResolveCompanyId(int? companyId, ITenantContext ctx) =>
        companyId.HasValue && companyId.Value > 0 ? companyId.Value : (ctx.CurrentCompanyId > 0 ? ctx.CurrentCompanyId : 1);
}
