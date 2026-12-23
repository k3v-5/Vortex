using System.Threading;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Routing;
using Vortex.Application.Dtos;
using Vortex.Application.Interfaces;

namespace Vortex.Api.Endpoints.Payroll;

public static partial class EmployeeSavingsEndpoints
{
    public static IEndpointRouteBuilder MapEmployeeSavingsEndpoints(this IEndpointRouteBuilder app)
    {
        var employeeSavingsGroup = app.MapGroup("/api/v1/employee-savings")
            .WithTags("Caja y Fondo de Ahorro de Trabajadores y Operadores");

        employeeSavingsGroup.MapGet("/summary", async (
            int? companyId,
            IEmployeeSavingsService service,
            CancellationToken ct) =>
        {
            var summary = await service.GetDashboardSummaryAsync(companyId, ct);
            return Results.Ok(summary);
        }).WithName("Savings_GetDashboardSummary");

        employeeSavingsGroup.MapGet("/cycles", async (
            int? companyId,
            string? status,
            IEmployeeSavingsService service,
            CancellationToken ct) =>
        {
            var cycles = await service.GetSavingsCyclesAsync(companyId, status, ct);
            return Results.Ok(cycles);
        }).WithName("Savings_GetCycles");

        employeeSavingsGroup.MapGet("/cycles/{id:int}", async (
            int id,
            int? companyId,
            IEmployeeSavingsService service,
            CancellationToken ct) =>
        {
            var cycle = await service.GetSavingsCycleByIdAsync(id, companyId, ct);
            return cycle != null ? Results.Ok(cycle) : Results.NotFound(new { message = $"Ciclo #{id} no encontrado." });
        }).WithName("Savings_GetCycleById");

        employeeSavingsGroup.MapPost("/cycles", async (
            CreateSavingsFundCycleDto dto,
            int? companyId,
            IEmployeeSavingsService service,
            CancellationToken ct) =>
        {
            var result = await service.CreateSavingsCycleAsync(dto, companyId, ct);
            return Results.Created($"/api/v1/employee-savings/cycles/{result.Id}", result);
        }).WithName("Savings_CreateCycle");

        employeeSavingsGroup.MapPut("/cycles/{id:int}", async (
            int id,
            UpdateSavingsFundCycleDto dto,
            int? companyId,
            IEmployeeSavingsService service,
            CancellationToken ct) =>
        {
            var result = await service.UpdateSavingsCycleAsync(id, dto, companyId, ct);
            return Results.Ok(result);
        }).WithName("Savings_UpdateCycle");

        employeeSavingsGroup.MapGet("/accounts", async (
            int? companyId,
            int? cycleId,
            string? status,
            IEmployeeSavingsService service,
            CancellationToken ct) =>
        {
            var accounts = await service.GetSavingsAccountsAsync(companyId, cycleId, status, ct);
            return Results.Ok(accounts);
        }).WithName("Savings_GetAccounts");

        employeeSavingsGroup.MapGet("/accounts/{id:int}", async (
            int id,
            int? companyId,
            IEmployeeSavingsService service,
            CancellationToken ct) =>
        {
            var account = await service.GetSavingsAccountByIdAsync(id, companyId, ct);
            return account != null ? Results.Ok(account) : Results.NotFound(new { message = $"Cuenta #{id} no encontrada." });
        }).WithName("Savings_GetAccountById");

        employeeSavingsGroup.MapPost("/accounts", async (
            EnrollEmployeeSavingsAccountDto dto,
            int? companyId,
            IEmployeeSavingsService service,
            CancellationToken ct) =>
        {
            var result = await service.EnrollSavingsAccountAsync(dto, companyId, ct);
            return Results.Created($"/api/v1/employee-savings/accounts/{result.Id}", result);
        }).WithName("Savings_EnrollAccount");

        employeeSavingsGroup.MapPut("/accounts/{id:int}", async (
            int id,
            UpdateEmployeeSavingsAccountDto dto,
            int? companyId,
            IEmployeeSavingsService service,
            CancellationToken ct) =>
        {
            var result = await service.UpdateSavingsAccountAsync(id, dto, companyId, ct);
            return Results.Ok(result);
        }).WithName("Savings_UpdateAccount");

        employeeSavingsGroup.MapGet("/accounts/{accountId:int}/beneficiaries", async (
            int accountId,
            int? companyId,
            IEmployeeSavingsService service,
            CancellationToken ct) =>
        {
            var beneficiaries = await service.GetBeneficiariesAsync(accountId, companyId, ct);
            return Results.Ok(beneficiaries);
        }).WithName("Savings_GetBeneficiaries");

        employeeSavingsGroup.MapPost("/beneficiaries", async (
            CreateSavingsBeneficiaryDto dto,
            int? companyId,
            IEmployeeSavingsService service,
            CancellationToken ct) =>
        {
            var result = await service.CreateBeneficiaryAsync(dto, companyId, ct);
            return Results.Created($"/api/v1/employee-savings/beneficiaries/{result.Id}", result);
        }).WithName("Savings_CreateBeneficiary");

        employeeSavingsGroup.MapDelete("/beneficiaries/{id:int}", async (
            int id,
            int? companyId,
            IEmployeeSavingsService service,
            CancellationToken ct) =>
        {
            var deleted = await service.RemoveBeneficiaryAsync(id, companyId, ct);
            return deleted ? Results.Ok(new { message = "Beneficiario removido exitosamente." }) : Results.NotFound();
        }).WithName("Savings_RemoveBeneficiary");

        employeeSavingsGroup.MapGet("/contributions", async (
            int? companyId,
            int? savingsAccountId,
            string? contributionType,
            IEmployeeSavingsService service,
            CancellationToken ct) =>
        {
            var contributions = await service.GetContributionsAsync(companyId, savingsAccountId, contributionType, ct);
            return Results.Ok(contributions);
        }).WithName("Savings_GetContributions");

        employeeSavingsGroup.MapPost("/contributions", async (
            CreateSavingsContributionDto dto,
            int? companyId,
            IEmployeeSavingsService service,
            CancellationToken ct) =>
        {
            var result = await service.CreateContributionAsync(dto, companyId, ct);
            return Results.Created($"/api/v1/employee-savings/contributions/{result.Id}", result);
        }).WithName("Savings_CreateContribution");

        employeeSavingsGroup.MapGet("/loans", async (
            int? companyId,
            int? savingsAccountId,
            string? status,
            IEmployeeSavingsService service,
            CancellationToken ct) =>
        {
            var loans = await service.GetLoansAsync(companyId, savingsAccountId, status, ct);
            return Results.Ok(loans);
        }).WithName("Savings_GetLoans");

        employeeSavingsGroup.MapGet("/loans/{id:int}", async (
            int id,
            int? companyId,
            IEmployeeSavingsService service,
            CancellationToken ct) =>
        {
            var loan = await service.GetLoanByIdAsync(id, companyId, ct);
            return loan != null ? Results.Ok(loan) : Results.NotFound(new { message = $"Préstamo #{id} no encontrado." });
        }).WithName("Savings_GetLoanById");

        employeeSavingsGroup.MapPost("/loans", async (
            RequestSavingsLoanDto dto,
            int? companyId,
            IEmployeeSavingsService service,
            CancellationToken ct) =>
        {
            var result = await service.RequestLoanAsync(dto, companyId, ct);
            return Results.Created($"/api/v1/employee-savings/loans/{result.Id}", result);
        }).WithName("Savings_RequestLoan");

        employeeSavingsGroup.MapPost("/loans/{id:int}/authorize", async (
            int id,
            AuthorizeSavingsLoanDto dto,
            int? companyId,
            IEmployeeSavingsService service,
            CancellationToken ct) =>
        {
            var result = await service.AuthorizeLoanAsync(id, dto, companyId, ct);
            return Results.Ok(result);
        }).WithName("Savings_AuthorizeLoan");

        employeeSavingsGroup.MapPost("/loans/{id:int}/disburse", async (
            int id,
            DisburseSavingsLoanDto dto,
            int? companyId,
            IEmployeeSavingsService service,
            CancellationToken ct) =>
        {
            var result = await service.DisburseLoanAsync(id, dto, companyId, ct);
            return Results.Ok(result);
        }).WithName("Savings_DisburseLoan");

        employeeSavingsGroup.MapGet("/loans/{loanId:int}/payments", async (
            int loanId,
            int? companyId,
            IEmployeeSavingsService service,
            CancellationToken ct) =>
        {
            var payments = await service.GetLoanPaymentsAsync(loanId, companyId, ct);
            return Results.Ok(payments);
        }).WithName("Savings_GetLoanPayments");

        employeeSavingsGroup.MapPost("/loans/payments", async (
            RecordSavingsLoanPaymentDto dto,
            int? companyId,
            IEmployeeSavingsService service,
            CancellationToken ct) =>
        {
            var result = await service.RecordLoanPaymentAsync(dto, companyId, ct);
            return Results.Created($"/api/v1/employee-savings/loans/payments/{result.Id}", result);
        }).WithName("Savings_RecordLoanPayment");

        MapD01184ExtraordinaryLoansLegacyParity(employeeSavingsGroup);
        MapD01193SavingsReportsLegacyParity(employeeSavingsGroup);
        MapWave02SavingsLoansReportLegacyParity(employeeSavingsGroup);
        MapWave04SavingsLoanRequestsEndpoints(employeeSavingsGroup);
        MapWave07SavingsPickEndpoints(employeeSavingsGroup);
        MapWave08SavingsPickEndpoints(employeeSavingsGroup);
        MapWave13SavingsPickEndpoints(employeeSavingsGroup);
        MapWave14SavingsPickEndpoints(employeeSavingsGroup);
        MapWave16SavingsOtherEndpoints(employeeSavingsGroup);
        MapWave18SavingsOtherEndpoints(employeeSavingsGroup);
        MapWave21SavingsOtherEndpoints(employeeSavingsGroup);
        MapWave22SavingsOtherEndpoints(employeeSavingsGroup);

        return app;
    }
}
