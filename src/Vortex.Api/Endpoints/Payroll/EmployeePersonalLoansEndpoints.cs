using System.Threading;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Routing;
using Vortex.Application.Dtos;
using Vortex.Application.Interfaces;

namespace Vortex.Api.Endpoints.Payroll;

public static class EmployeePersonalLoansEndpoints
{
    public static IEndpointRouteBuilder MapEmployeePersonalLoansEndpoints(this IEndpointRouteBuilder app)
    {
        var personalLoanGroup = app.MapGroup("/api/v1/employee-loans").WithTags("Employee Personal Loans & Advances");

        personalLoanGroup.MapGet("/agreement-types", async (int companyId, IEmployeePersonalLoanService service, CancellationToken ct) =>
        {
            var result = await service.GetLoanAgreementTypesAsync(companyId, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(result.Error);
        }).WithName("PersonalLoan_GetAgreementTypes");

        personalLoanGroup.MapPost("/agreement-types", async (CreateLoanAgreementTypeDto dto, IEmployeePersonalLoanService service, CancellationToken ct) =>
        {
            var result = await service.CreateLoanAgreementTypeAsync(dto, ct);
            return result.IsSuccess ? Results.Created($"/api/v1/employee-loans/agreement-types/{result.Value.Id}", result.Value) : Results.BadRequest(result.Error);
        }).WithName("PersonalLoan_CreateAgreementType");

        personalLoanGroup.MapPut("/agreement-types/{id:int}", async (int id, UpdateLoanAgreementTypeDto dto, IEmployeePersonalLoanService service, CancellationToken ct) =>
        {
            var result = await service.UpdateLoanAgreementTypeAsync(id, dto, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(result.Error);
        }).WithName("PersonalLoan_UpdateAgreementType");

        personalLoanGroup.MapGet("", async (int companyId, string? status, int? employeeId, IEmployeePersonalLoanService service, CancellationToken ct) =>
        {
            var result = await service.GetLoansAsync(companyId, status, employeeId, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(result.Error);
        }).WithName("PersonalLoan_GetLoans");

        personalLoanGroup.MapGet("/{id:int}", async (int id, IEmployeePersonalLoanService service, CancellationToken ct) =>
        {
            var result = await service.GetLoanByIdAsync(id, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.NotFound(result.Error);
        }).WithName("PersonalLoan_GetLoanById");

        personalLoanGroup.MapPost("/simulate", async (SimulateLoanScheduleDto dto, IEmployeePersonalLoanService service, CancellationToken ct) =>
        {
            var result = await service.CalculateLoanScheduleAsync(dto, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(result.Error);
        }).WithName("PersonalLoan_SimulateLoanSchedule");

        personalLoanGroup.MapPost("", async (CreatePersonalLoanRequestDto dto, IEmployeePersonalLoanService service, CancellationToken ct) =>
        {
            var result = await service.CreateLoanRequestAsync(dto, ct);
            return result.IsSuccess ? Results.Created($"/api/v1/employee-loans/{result.Value.Id}", result.Value) : Results.BadRequest(result.Error);
        }).WithName("PersonalLoan_CreateLoanRequest");

        personalLoanGroup.MapPost("/approve", async (ApprovePersonalLoanDto dto, IEmployeePersonalLoanService service, CancellationToken ct) =>
        {
            var result = await service.ApproveLoanAsync(dto, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(result.Error);
        }).WithName("PersonalLoan_ApproveLoan");

        personalLoanGroup.MapPost("/reject", async (RejectPersonalLoanDto dto, IEmployeePersonalLoanService service, CancellationToken ct) =>
        {
            var result = await service.RejectLoanAsync(dto, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(result.Error);
        }).WithName("PersonalLoan_RejectLoan");

        personalLoanGroup.MapGet("/{id:int}/installments", async (int id, IEmployeePersonalLoanService service, CancellationToken ct) =>
        {
            var result = await service.GetLoanInstallmentsAsync(id, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(result.Error);
        }).WithName("PersonalLoan_GetLoanInstallments");

        personalLoanGroup.MapPost("/installments/payment", async (RecordInstallmentPaymentDto dto, IEmployeePersonalLoanService service, CancellationToken ct) =>
        {
            var result = await service.CreateInstallmentPaymentAsync(dto, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(result.Error);
        }).WithName("PersonalLoan_RecordInstallmentPayment");

        personalLoanGroup.MapGet("/advances", async (int companyId, string? status, int? employeeId, IEmployeePersonalLoanService service, CancellationToken ct) =>
        {
            var result = await service.GetSalaryAdvancesAsync(companyId, status, employeeId, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(result.Error);
        }).WithName("PersonalLoan_GetSalaryAdvances");

        personalLoanGroup.MapPost("/advances", async (CreateSalaryAdvanceDto dto, IEmployeePersonalLoanService service, CancellationToken ct) =>
        {
            var result = await service.CreateSalaryAdvanceAsync(dto, ct);
            return result.IsSuccess ? Results.Created($"/api/v1/employee-loans/advances/{result.Value.Id}", result.Value) : Results.BadRequest(result.Error);
        }).WithName("PersonalLoan_CreateSalaryAdvance");

        personalLoanGroup.MapPost("/advances/approve", async (ApproveSalaryAdvanceDto dto, IEmployeePersonalLoanService service, CancellationToken ct) =>
        {
            var result = await service.ApproveSalaryAdvanceAsync(dto, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(result.Error);
        }).WithName("PersonalLoan_ApproveSalaryAdvance");

        personalLoanGroup.MapPost("/advances/reject", async (RejectSalaryAdvanceDto dto, IEmployeePersonalLoanService service, CancellationToken ct) =>
        {
            var result = await service.RejectSalaryAdvanceAsync(dto, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(result.Error);
        }).WithName("PersonalLoan_RejectSalaryAdvance");

        personalLoanGroup.MapGet("/settlements", async (int companyId, IEmployeePersonalLoanService service, CancellationToken ct) =>
        {
            var result = await service.GetSettlementsAsync(companyId, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(result.Error);
        }).WithName("PersonalLoan_GetSettlements");

        personalLoanGroup.MapPost("/settlements", async (ExecuteLoanSettlementDto dto, IEmployeePersonalLoanService service, CancellationToken ct) =>
        {
            var result = await service.ProcessSettlementAsync(dto, ct);
            return result.IsSuccess ? Results.Created($"/api/v1/employee-loans/settlements/{result.Value.Id}", result.Value) : Results.BadRequest(result.Error);
        }).WithName("PersonalLoan_ExecuteSettlement");

        personalLoanGroup.MapAltaPrestamoLegacyEndpoints();

        return app;
    }
}
