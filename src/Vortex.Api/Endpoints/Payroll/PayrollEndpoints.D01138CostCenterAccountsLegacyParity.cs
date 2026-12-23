using System.Threading;
using FluentValidation;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Routing;
using Vortex.Application.Dtos;
using Vortex.Application.Features.Payroll;

namespace Vortex.Api.Endpoints.Payroll;

public static partial class PayrollEndpoints
{
    private static void MapSubLotD01138CostCenterAccountsLegacyParity(RouteGroupBuilder group)
    {
        // L712: brwCentroCostosDeduccionGlobal.aspx
        group.MapGet("/cost-center-accounts/deductions", async (
            [FromQuery] int companyId,
            [FromQuery] int? payrollTypeId,
            [FromQuery] string? payrollCode,
            [FromQuery] string? conceptName,
            IPayrollService service,
            CancellationToken ct) =>
        {
            var result = await service.GetPayrollCostCenterDeductionAccountsAsync(companyId, payrollTypeId, payrollCode, conceptName, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(new { error = result.Error });
        })
        .WithName("Payroll_GetCostCenterDeductionAccounts")
        .RequireAuthorization();

        group.MapPost("/cost-center-accounts/deductions", async (
            [FromBody] SavePayrollCostCenterDeductionAccountLegacyRequest request,
            IValidator<SavePayrollCostCenterDeductionAccountLegacyRequest> validator,
            IPayrollService service,
            CancellationToken ct) =>
        {
            var val = await validator.ValidateAsync(request, ct);
            if (!val.IsValid)
                return Results.ValidationProblem(val.ToDictionary());

            var result = await service.SavePayrollCostCenterDeductionAccountAsync(request, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(new { error = result.Error });
        })
        .WithName("Payroll_SaveCostCenterDeductionAccount")
        .RequireAuthorization();

        // L713: brwCentroCostosObligacionesPatronales.aspx
        group.MapGet("/cost-center-accounts/employer-obligations", async (
            [FromQuery] int companyId,
            [FromQuery] int? payrollTypeId,
            [FromQuery] string? payrollCode,
            [FromQuery] string? conceptName,
            IPayrollService service,
            CancellationToken ct) =>
        {
            var result = await service.GetPayrollCostCenterEmployerObligationAccountsAsync(companyId, payrollTypeId, payrollCode, conceptName, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(new { error = result.Error });
        })
        .WithName("Payroll_GetCostCenterEmployerObligationAccounts")
        .RequireAuthorization();

        group.MapPost("/cost-center-accounts/employer-obligations", async (
            [FromBody] SavePayrollCostCenterEmployerObligationAccountLegacyRequest request,
            IValidator<SavePayrollCostCenterEmployerObligationAccountLegacyRequest> validator,
            IPayrollService service,
            CancellationToken ct) =>
        {
            var val = await validator.ValidateAsync(request, ct);
            if (!val.IsValid)
                return Results.ValidationProblem(val.ToDictionary());

            var result = await service.SavePayrollCostCenterEmployerObligationAccountAsync(request, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(new { error = result.Error });
        })
        .WithName("Payroll_SaveCostCenterEmployerObligationAccount")
        .RequireAuthorization();

        // L714: brwCentroCostosPercepcionGlobal.aspx
        group.MapGet("/cost-center-accounts/perceptions", async (
            [FromQuery] int companyId,
            [FromQuery] int? payrollTypeId,
            [FromQuery] string? payrollCode,
            [FromQuery] string? conceptName,
            IPayrollService service,
            CancellationToken ct) =>
        {
            var result = await service.GetPayrollCostCenterPerceptionAccountsAsync(companyId, payrollTypeId, payrollCode, conceptName, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(new { error = result.Error });
        })
        .WithName("Payroll_GetCostCenterPerceptionAccounts")
        .RequireAuthorization();

        group.MapPost("/cost-center-accounts/perceptions", async (
            [FromBody] SavePayrollCostCenterPerceptionAccountLegacyRequest request,
            IValidator<SavePayrollCostCenterPerceptionAccountLegacyRequest> validator,
            IPayrollService service,
            CancellationToken ct) =>
        {
            var val = await validator.ValidateAsync(request, ct);
            if (!val.IsValid)
                return Results.ValidationProblem(val.ToDictionary());

            var result = await service.SavePayrollCostCenterPerceptionAccountAsync(request, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(new { error = result.Error });
        })
        .WithName("Payroll_SaveCostCenterPerceptionAccount")
        .RequireAuthorization();

        // L715: brwCentroCostosProvisionesNomina.aspx
        group.MapGet("/cost-center-accounts/provisions", async (
            [FromQuery] int companyId,
            [FromQuery] int? payrollTypeId,
            [FromQuery] string? payrollCode,
            [FromQuery] string? conceptName,
            IPayrollService service,
            CancellationToken ct) =>
        {
            var result = await service.GetPayrollCostCenterProvisionAccountsAsync(companyId, payrollTypeId, payrollCode, conceptName, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(new { error = result.Error });
        })
        .WithName("Payroll_GetCostCenterProvisionAccounts")
        .RequireAuthorization();

        group.MapPost("/cost-center-accounts/provisions", async (
            [FromBody] SavePayrollCostCenterProvisionAccountLegacyRequest request,
            IValidator<SavePayrollCostCenterProvisionAccountLegacyRequest> validator,
            IPayrollService service,
            CancellationToken ct) =>
        {
            var val = await validator.ValidateAsync(request, ct);
            if (!val.IsValid)
                return Results.ValidationProblem(val.ToDictionary());

            var result = await service.SavePayrollCostCenterProvisionAccountAsync(request, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(new { error = result.Error });
        })
        .WithName("Payroll_SaveCostCenterProvisionAccount")
        .RequireAuthorization();
    }
}
