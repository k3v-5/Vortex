using System;
using System.Threading;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Routing;
using Vortex.Application.Features.Payroll.DTOs;
using Vortex.Application.Features.Payroll.Services;
using Vortex.Application.Tenancy;
using Vortex.Common.Results;

namespace Vortex.Api.Endpoints.Payroll;

public static partial class PayrollEndpoints
{
    public static IEndpointRouteBuilder MapPayrollEndpoints(this IEndpointRouteBuilder app)
    {
        var payrollGroup = app.MapGroup("/api/v1/payroll").WithTags("Payroll & Human Capital");

        payrollGroup.MapGet("/employees", async (
            string? status,
            string? jobTitle,
            bool? onlyDrivers,
            string? search,
            int? page,
            int? pageSize,
            IEmployeeService service,
            CancellationToken ct) =>
        {
            var result = await service.GetEmployeesAsync(status, jobTitle, onlyDrivers, search, page ?? 1, pageSize ?? 50, ct);
            return Results.Ok(result);
        }).WithName("GetEmployees");

        payrollGroup.MapGet("/employees/{id:int}", async (
            int id,
            IEmployeeService service,
            CancellationToken ct) =>
        {
            var employee = await service.GetEmployeeByIdAsync(id, ct);
            return employee != null ? Results.Ok(employee) : Results.NotFound(new { message = $"Trabajador con ID {id} no encontrado." });
        }).WithName("GetEmployeeById");

        payrollGroup.MapPost("/employees", async (
            CreateEmployeeRequest request,
            IEmployeeService service,
            ITenantContext tenantContext,
            CancellationToken ct) =>
        {
            var resolved = request with { CompanyId = request.CompanyId > 0 ? request.CompanyId : tenantContext.CurrentCompanyId };
            var result = await service.CreateEmployeeAsync(resolved, ct);
            return result.IsSuccess ? Results.Created($"/api/v1/payroll/employees/{result.Value!.Id}", result.Value) : Results.BadRequest(result);
        }).WithName("CreateEmployee");

        payrollGroup.MapPut("/employees/{id:int}", async (
            int id,
            UpdateEmployeeRequest request,
            IEmployeeService service,
            CancellationToken ct) =>
        {
            var result = await service.UpdateEmployeeAsync(id, request, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(result);
        }).WithName("UpdateEmployee");

        payrollGroup.MapPost("/employees/{id:int}/incidents", async (
            int id,
            AddEmployeeIncidentRequest request,
            IEmployeeService service,
            CancellationToken ct) =>
        {
            var result = await service.CreateIncidentAsync(id, request, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(result);
        }).WithName("AddEmployeeIncident");

        payrollGroup.MapGet("/licenses-expiring", async (
            int? thresholdDays,
            IEmployeeService service,
            CancellationToken ct) =>
        {
            var alerts = await service.GetLicensesExpiringSoonAsync(thresholdDays ?? 60, ct);
            return Results.Ok(alerts);
        }).WithName("GetLicensesExpiringSoon");

        payrollGroup.MapPost("/calculate", async (
            CalculatePayrollRequest request,
            IEmployeeService service,
            CancellationToken ct) =>
        {
            var result = await service.CalculateDriverPayrollAsync(request, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(result);
        }).WithName("CalculateDriverPayroll");

        payrollGroup.MapGet("/drivers/{id:int}/eligibility", async (
            int id,
            DateTime? dispatchDate,
            IEmployeeService service,
            CancellationToken ct) =>
        {
            var eligibility = await service.ValidateDriverEligibilityAsync(id, dispatchDate, ct);
            return Results.Ok(eligibility);
        }).WithName("ValidateDriverEligibility");

        MapEmployerContributionAccountingParity(payrollGroup);
        MapD01109WeekTypesLegacyParity(payrollGroup);
        MapD01110EmployeeTypesLegacyParity(payrollGroup);
        MapD01120AccumulatedPayrollLegacyParity(payrollGroup);
        MapD01121ListaRayaLegacyParity(payrollGroup);
        MapD01122SettledAndAnnualAdjLegacyParity(payrollGroup);
        MapD01127PersonnelRequisitionAuthorizationLegacyParity(payrollGroup);
        MapD01129PensionAndAguinaldoEndpoints(payrollGroup);
        MapD01130PrePayrollLegacyParity(payrollGroup);
        MapD01131ProfitSharingLegacyParity(payrollGroup);
        MapSubLotD01134OperatorImssDeductionLegacyParity(payrollGroup);
        MapSubLotD01135OperatorTaxAdjustmentLegacyParity(payrollGroup);
        MapSubLotD01138CostCenterAccountsLegacyParity(payrollGroup);
        MapSubLotD01145PayrollConfigLegacyParity(payrollGroup);
        MapSubLotD01159FiniquitoStampingReportLegacyParity(payrollGroup);
        MapSubLotD01160KpiUserAssignmentsLegacyParity(payrollGroup);
        MapD01162HomeOfficeAuthorizationLegacyParity(payrollGroup);
        MapD01163OvertimeAuthorizationLegacyParity(payrollGroup);
        MapD01167BiometricCheckLogLegacyParity(payrollGroup);
        MapD01173SalaryCalcAndCostCenterLegacyParity(payrollGroup);
        MapD01174SeveranceRayaAndConceptsLegacyParity(payrollGroup);
        MapD01174RegularRayaAndProvisionsLegacyParity(payrollGroup);
        MapD01175ProvisionsTimbradoLegacyParity(payrollGroup);
        MapD01175DeptTotalsAndVariabilityLegacyParity(payrollGroup);
        MapWave01PayrollReportsLegacyParity(payrollGroup);
        MapWave02PayrollReportsLegacyParity(payrollGroup);
        MapWave03WorkersAndSeveranceLegacyParity(payrollGroup);
        MapWave04UniformsCostEndpoints(payrollGroup);
        MapWave07PayrollPickEndpoints(payrollGroup);
        MapWave09PayrollPickEndpoints(payrollGroup);
        MapWave10PayrollPickEndpoints(payrollGroup);
        MapWave11PayrollPickEndpoints(payrollGroup);
        MapWave12PayrollPickEndpoints(payrollGroup);
        MapWave13PayrollPickEndpoints(payrollGroup);
        MapWave14PayrollPickEndpoints(payrollGroup);
        MapWave15PayrollOtherEndpoints(payrollGroup);
        MapWave16PayrollOtherEndpoints(payrollGroup);
        MapWave18PayrollOtherEndpoints(payrollGroup);
        MapWave19PayrollOtherEndpoints(payrollGroup);
        MapWave20PayrollOtherEndpoints(payrollGroup);
        MapWave21PayrollOtherEndpoints(payrollGroup);
        MapWave22PayrollOtherEndpoints(payrollGroup);
        MapWave23PayrollOtherEndpoints(payrollGroup);
        MapWave24PayrollOtherEndpoints(payrollGroup);
        MapWave26PayrollOtherEndpoints(payrollGroup);

        return app;
    }
}
