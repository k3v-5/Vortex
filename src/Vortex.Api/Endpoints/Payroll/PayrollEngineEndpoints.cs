using System.Threading;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Routing;
using Vortex.Application.Tenancy;
using PayrollEngine = Vortex.Application.Features.Payroll;

namespace Vortex.Api.Endpoints.Payroll;

public static class PayrollEngineEndpoints
{
    public static IEndpointRouteBuilder MapPayrollEngineEndpoints(this IEndpointRouteBuilder app)
    {
        var payrollEngineGroup = app.MapGroup("/api/v1/payroll-engine").WithTags("PayrollEngine");

        payrollEngineGroup.MapGet("/periods", async (int? companyId, int? fiscalYear, PayrollEngine.IPayrollService service, ITenantContext tenant, CancellationToken ct) =>
        {
            int effectiveCompanyId = companyId ?? (tenant.CurrentCompanyId != 0 ? tenant.CurrentCompanyId : 1);
            var result = await service.GetPeriodsAsync(effectiveCompanyId, fiscalYear, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(result.Error);
        }).WithName("PayrollEngine_GetPeriods");

        payrollEngineGroup.MapPost("/periods", async (PayrollEngine.CreatePayrollEnginePeriodRequest request, int? companyId, PayrollEngine.IPayrollService service, ITenantContext tenant, CancellationToken ct) =>
        {
            int effectiveCompanyId = companyId ?? (tenant.CurrentCompanyId != 0 ? tenant.CurrentCompanyId : 1);
            var result = await service.CreatePeriodAsync(request, effectiveCompanyId, ct);
            return result.IsSuccess ? Results.Created($"/api/v1/payroll-engine/periods/{result.Value.Id}", result.Value) : Results.BadRequest(result.Error);
        }).WithName("PayrollEngine_CreatePeriod");

        payrollEngineGroup.MapGet("/periods/{id:int}", async (int id, int? companyId, PayrollEngine.IPayrollService service, ITenantContext tenant, CancellationToken ct) =>
        {
            int effectiveCompanyId = companyId ?? (tenant.CurrentCompanyId != 0 ? tenant.CurrentCompanyId : 1);
            var result = await service.GetPeriodByIdAsync(id, effectiveCompanyId, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.NotFound(result.Error);
        }).WithName("PayrollEngine_GetPeriodById");

        payrollEngineGroup.MapPost("/periods/{id:int}/authorize", async (int id, PayrollEngine.AuthorizePayrollEnginePeriodRequest request, int? companyId, PayrollEngine.IPayrollService service, ITenantContext tenant, CancellationToken ct) =>
        {
            int effectiveCompanyId = companyId ?? (tenant.CurrentCompanyId != 0 ? tenant.CurrentCompanyId : 1);
            var result = await service.AuthorizePeriodAsync(id, request, effectiveCompanyId, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(result.Error);
        }).WithName("PayrollEngine_AuthorizePeriod");

        payrollEngineGroup.MapPost("/periods/{id:int}/stamp-all", async (int id, int? companyId, PayrollEngine.IPayrollService service, ITenantContext tenant, CancellationToken ct) =>
        {
            int effectiveCompanyId = companyId ?? (tenant.CurrentCompanyId != 0 ? tenant.CurrentCompanyId : 1);
            var result = await service.StampAllReceiptsInPeriodAsync(id, effectiveCompanyId, ct);
            return result.IsSuccess ? Results.Ok(new { stampedReceiptsCount = result.Value }) : Results.BadRequest(result.Error);
        }).WithName("PayrollEngine_StampAllReceipts");

        payrollEngineGroup.MapGet("/periods/{id:int}/receipts", async (int id, int? companyId, PayrollEngine.IPayrollService service, ITenantContext tenant, CancellationToken ct) =>
        {
            int effectiveCompanyId = companyId ?? (tenant.CurrentCompanyId != 0 ? tenant.CurrentCompanyId : 1);
            var result = await service.GetReceiptsByPeriodAsync(id, effectiveCompanyId, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(result.Error);
        }).WithName("PayrollEngine_GetReceiptsByPeriod");

        payrollEngineGroup.MapPost("/receipts/calculate", async (PayrollEngine.CalculatePayrollEngineReceiptRequest request, int? companyId, PayrollEngine.IPayrollService service, ITenantContext tenant, CancellationToken ct) =>
        {
            int effectiveCompanyId = companyId ?? (tenant.CurrentCompanyId != 0 ? tenant.CurrentCompanyId : 1);
            var result = await service.CalculateAndSaveReceiptAsync(request, effectiveCompanyId, ct);
            return result.IsSuccess ? Results.Created($"/api/v1/payroll-engine/receipts/{result.Value.Id}", result.Value) : Results.BadRequest(result.Error);
        }).WithName("PayrollEngine_CalculateReceipt");

        payrollEngineGroup.MapGet("/receipts/{id:int}", async (int id, int? companyId, PayrollEngine.IPayrollService service, ITenantContext tenant, CancellationToken ct) =>
        {
            int effectiveCompanyId = companyId ?? (tenant.CurrentCompanyId != 0 ? tenant.CurrentCompanyId : 1);
            var result = await service.GetReceiptByIdAsync(id, effectiveCompanyId, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.NotFound(result.Error);
        }).WithName("PayrollEngine_GetReceiptById");

        payrollEngineGroup.MapPost("/receipts/{id:int}/stamp", async (int id, int? companyId, PayrollEngine.IPayrollService service, ITenantContext tenant, CancellationToken ct) =>
        {
            int effectiveCompanyId = companyId ?? (tenant.CurrentCompanyId != 0 ? tenant.CurrentCompanyId : 1);
            var result = await service.StampReceiptAsync(id, effectiveCompanyId, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(result.Error);
        }).WithName("PayrollEngine_StampReceipt");

        payrollEngineGroup.MapGet("/perceptions", async (int? companyId, PayrollEngine.IPayrollService service, ITenantContext tenant, CancellationToken ct) =>
        {
            int effectiveCompanyId = companyId ?? (tenant.CurrentCompanyId != 0 ? tenant.CurrentCompanyId : 1);
            var result = await service.GetPerceptionsAsync(effectiveCompanyId, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(result.Error);
        }).WithName("PayrollEngine_GetPerceptions");

        payrollEngineGroup.MapPost("/perceptions", async (PayrollEngine.CreatePayrollEnginePerceptionRequest request, int? companyId, PayrollEngine.IPayrollService service, ITenantContext tenant, CancellationToken ct) =>
        {
            int effectiveCompanyId = companyId ?? (tenant.CurrentCompanyId != 0 ? tenant.CurrentCompanyId : 1);
            var result = await service.CreatePerceptionAsync(request, effectiveCompanyId, ct);
            return result.IsSuccess ? Results.Created($"/api/v1/payroll-engine/perceptions/{result.Value.Id}", result.Value) : Results.BadRequest(result.Error);
        }).WithName("PayrollEngine_CreatePerception");

        payrollEngineGroup.MapGet("/deductions", async (int? companyId, PayrollEngine.IPayrollService service, ITenantContext tenant, CancellationToken ct) =>
        {
            int effectiveCompanyId = companyId ?? (tenant.CurrentCompanyId != 0 ? tenant.CurrentCompanyId : 1);
            var result = await service.GetDeductionsAsync(effectiveCompanyId, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(result.Error);
        }).WithName("PayrollEngine_GetDeductions");

        payrollEngineGroup.MapPost("/deductions", async (PayrollEngine.CreatePayrollEngineDeductionRequest request, int? companyId, PayrollEngine.IPayrollService service, ITenantContext tenant, CancellationToken ct) =>
        {
            int effectiveCompanyId = companyId ?? (tenant.CurrentCompanyId != 0 ? tenant.CurrentCompanyId : 1);
            var result = await service.CreateDeductionAsync(request, effectiveCompanyId, ct);
            return result.IsSuccess ? Results.Created($"/api/v1/payroll-engine/deductions/{result.Value.Id}", result.Value) : Results.BadRequest(result.Error);
        }).WithName("PayrollEngine_CreateDeduction");

        payrollEngineGroup.MapPost("/simulate-gross-net", async (PayrollEngine.PayrollEngineGrossNetSimulationRequest request, int? companyId, PayrollEngine.IPayrollService service, ITenantContext tenant, CancellationToken ct) =>
        {
            int effectiveCompanyId = companyId ?? (tenant.CurrentCompanyId != 0 ? tenant.CurrentCompanyId : 1);
            var result = await service.CalculateGrossNetAsync(request, effectiveCompanyId, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(result.Error);
        }).WithName("PayrollEngine_SimulateGrossNet");

        payrollEngineGroup.MapGet("/dashboard-summary", async (int? companyId, PayrollEngine.IPayrollService service, ITenantContext tenant, CancellationToken ct) =>
        {
            int effectiveCompanyId = companyId ?? (tenant.CurrentCompanyId != 0 ? tenant.CurrentCompanyId : 1);
            var result = await service.GetDashboardSummaryAsync(effectiveCompanyId, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(result.Error);
        }).WithName("PayrollEngine_GetDashboardSummary");

        return app;
    }
}
