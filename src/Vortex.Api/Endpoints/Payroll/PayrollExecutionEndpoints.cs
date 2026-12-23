using System.Threading;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Routing;
using Vortex.Application.Features.PayrollExecution.DTOs;
using Vortex.Application.Features.PayrollExecution.Services;
using Vortex.Application.Tenancy;

namespace Vortex.Api.Endpoints.Payroll;

public static class PayrollExecutionEndpoints
{
    public static IEndpointRouteBuilder MapPayrollExecutionEndpoints(this IEndpointRouteBuilder app)
    {
        var payrollExecutionGroup = app.MapGroup("/api/v1/payroll-execution")
            .WithTags("Payroll Execution");

        payrollExecutionGroup.MapGet("/periods", async (
            int? companyId, ITenantContext tenantContext,
            int? year,
            IPayrollExecutionService service,
            CancellationToken ct) =>
        {
            var cid = ResolveCompanyId(companyId, tenantContext);
            var result = await service.GetPeriodsAsync(cid, year, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(result);
        }).WithName("GetPayrollPeriods");

        payrollExecutionGroup.MapPost("/periods", async (
            CreatePayrollPeriodRequest request,
            ITenantContext tenantContext,
            IPayrollExecutionService service,
            CancellationToken ct) =>
        {
            var result = await service.CreatePeriodAsync(request, tenantContext.CurrentUser, ct);
            return result.IsSuccess ? Results.Created($"/api/v1/payroll-execution/periods/{result.Value}", result.Value) : Results.BadRequest(result);
        }).WithName("CreatePayrollPeriod");

        payrollExecutionGroup.MapPost("/periods/{id:int}/close", async (
            int id,
            ITenantContext tenantContext,
            IPayrollExecutionService service,
            CancellationToken ct) =>
        {
            var result = await service.ClosePeriodAsync(id, tenantContext.CurrentUser, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(result);
        }).WithName("ClosePayrollPeriod");

        payrollExecutionGroup.MapGet("/receipts", async (
            int? companyId, ITenantContext tenantContext,
            int? periodId,
            string? status,
            IPayrollExecutionService service,
            CancellationToken ct) =>
        {
            var cid = ResolveCompanyId(companyId, tenantContext);
            var result = await service.GetReceiptsAsync(cid, periodId, status, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(result);
        }).WithName("GetPayrollReceipts");

        payrollExecutionGroup.MapGet("/receipts/{id:int}", async (
            int id,
            IPayrollExecutionService service,
            CancellationToken ct) =>
        {
            var result = await service.GetReceiptByIdAsync(id, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.NotFound(result);
        }).WithName("GetPayrollReceiptById");

        payrollExecutionGroup.MapPost("/receipts/calculate", async (
            CalculatePayrollReceiptRequest request,
            ITenantContext tenantContext,
            IPayrollExecutionService service,
            CancellationToken ct) =>
        {
            var result = await service.CalculateReceiptAsync(request, tenantContext.CurrentUser, ct);
            return result.IsSuccess ? Results.Created($"/api/v1/payroll-execution/receipts/{result.Value}", result.Value) : Results.BadRequest(result);
        }).WithName("CalculatePayrollReceipt");

        payrollExecutionGroup.MapPost("/receipts/{id:int}/authorize", async (
            int id,
            AuthorizePayrollReceiptRequest request,
            IPayrollExecutionService service,
            CancellationToken ct) =>
        {
            if (id != request.Id)
                return Results.BadRequest("El ID de ruta no coincide con el cuerpo de la petición.");

            var result = await service.AuthorizeReceiptAsync(request, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(result);
        }).WithName("AuthorizePayrollReceipt");

        payrollExecutionGroup.MapPost("/receipts/{id:int}/stamp", async (
            int id,
            ITenantContext tenantContext,
            IPayrollExecutionService service,
            CancellationToken ct) =>
        {
            var result = await service.StampReceiptAsync(id, tenantContext.CurrentUser, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(result);
        }).WithName("StampPayrollReceipt");

        payrollExecutionGroup.MapGet("/loans", async (
            int? companyId, ITenantContext tenantContext,
            int? employeeId,
            string? status,
            IPayrollExecutionService service,
            CancellationToken ct) =>
        {
            var cid = ResolveCompanyId(companyId, tenantContext);
            var result = await service.GetLoansAsync(cid, employeeId, status, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(result);
        }).WithName("GetEmployeeLoans");

        payrollExecutionGroup.MapPost("/loans", async (
            CreateEmployeeLoanRequest request,
            ITenantContext tenantContext,
            IPayrollExecutionService service,
            CancellationToken ct) =>
        {
            var result = await service.CreateLoanAsync(request, tenantContext.CurrentUser, ct);
            return result.IsSuccess ? Results.Created($"/api/v1/payroll-execution/loans/{result.Value}", result.Value) : Results.BadRequest(result);
        }).WithName("CreateEmployeeLoan");

        payrollExecutionGroup.MapGet("/dashboard-summary", async (
            int? companyId, ITenantContext tenantContext,
            IPayrollExecutionService service,
            CancellationToken ct) =>
        {
            var cid = ResolveCompanyId(companyId, tenantContext);
            var result = await service.GetDashboardSummaryAsync(cid, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(result);
        }).WithName("GetPayrollExecutionDashboardSummary");

        return app;
    }

    private static int ResolveCompanyId(int? companyId, ITenantContext ctx) =>
        companyId.HasValue && companyId.Value > 0 ? companyId.Value : (ctx.CurrentCompanyId > 0 ? ctx.CurrentCompanyId : 1);
}
