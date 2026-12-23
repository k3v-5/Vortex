using System.Threading;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Routing;
using Vortex.Application.Dtos;
using Vortex.Application.Services;

namespace Vortex.Api.Endpoints.Payroll;

public static partial class SavingsCafeteriaEndpoints
{
    public static IEndpointRouteBuilder MapSavingsCafeteriaEndpoints(this IEndpointRouteBuilder app)
    {
        var savingsCafeteriaGroup = app.MapGroup("/api/v1/savings-and-cafeteria").WithTags("Savings and Cafeteria");

        savingsCafeteriaGroup.MapGet("/contributions", async (int? companyId, string? status, IEmployeeSavingsAndCafeteriaService service, CancellationToken ct) =>
        {
            var result = await service.GetContributionsAsync(companyId, status, ct);
            return Results.Ok(result);
        }).WithName("SavingsCafeteria_GetContributions");

        savingsCafeteriaGroup.MapPost("/contributions", async (int? companyId, CreateSavingsContributionRequest request, IEmployeeSavingsAndCafeteriaService service, CancellationToken ct) =>
        {
            var result = await service.CreateContributionAsync(request, companyId, ct);
            return Results.Created($"/api/v1/savings-and-cafeteria/contributions/{result.Id}", result);
        }).WithName("SavingsCafeteria_CreateContribution");

        savingsCafeteriaGroup.MapPost("/contributions/{id:int}/authorize", async (int id, int? companyId, AuthorizeSavingsContributionRequest request, IEmployeeSavingsAndCafeteriaService service, CancellationToken ct) =>
        {
            var req = request with { ContributionId = id };
            var result = await service.AuthorizeContributionAsync(req, companyId, ct);
            return Results.Ok(result);
        }).WithName("SavingsCafeteria_AuthorizeContribution");

        savingsCafeteriaGroup.MapPost("/contributions/batch-authorize", async (int? companyId, BatchAuthorizeContributionsRequest request, IEmployeeSavingsAndCafeteriaService service, CancellationToken ct) =>
        {
            var count = await service.BatchAuthorizeContributionsAsync(request, companyId, ct);
            return Results.Ok(new { authorizedCount = count });
        }).WithName("SavingsCafeteria_BatchAuthorizeContributions");

        savingsCafeteriaGroup.MapGet("/cycles", async (int? companyId, string? status, IEmployeeSavingsAndCafeteriaService service, CancellationToken ct) =>
        {
            var result = await service.GetSavingsCyclesAsync(companyId, status, ct);
            return Results.Ok(result);
        }).WithName("SavingsCafeteria_GetCycles");

        savingsCafeteriaGroup.MapGet("/cycles/{id:int}", async (int id, int? companyId, IEmployeeSavingsAndCafeteriaService service, CancellationToken ct) =>
        {
            var result = await service.GetSavingsCycleByIdAsync(id, companyId, ct);
            return result != null ? Results.Ok(result) : Results.NotFound();
        }).WithName("SavingsCafeteria_GetCycleById");

        savingsCafeteriaGroup.MapPost("/cycles", async (int? companyId, CreateSavingsPeriodCycleRequest request, IEmployeeSavingsAndCafeteriaService service, CancellationToken ct) =>
        {
            var result = await service.CreateSavingsCycleAsync(request, companyId, ct);
            return Results.Created($"/api/v1/savings-and-cafeteria/cycles/{result.Id}", result);
        }).WithName("SavingsCafeteria_CreateCycle");

        savingsCafeteriaGroup.MapPost("/cycles/enroll-all-employees", async (int? companyId, EnrollAllEmployeesToSavingsCycleRequest request, IEmployeeSavingsAndCafeteriaService service, CancellationToken ct) =>
        {
            var count = await service.EnrollAllEmployeesToCycleAsync(request, companyId, ct);
            return Results.Ok(new { enrolledCount = count });
        }).WithName("SavingsCafeteria_EnrollAllEmployees");

        savingsCafeteriaGroup.MapGet("/loans", async (int? companyId, string? status, IEmployeeSavingsAndCafeteriaService service, CancellationToken ct) =>
        {
            var result = await service.GetLoansAsync(companyId, status, ct);
            return Results.Ok(result);
        }).WithName("SavingsCafeteria_GetLoans");

        savingsCafeteriaGroup.MapGet("/loans/{id:int}", async (int id, int? companyId, IEmployeeSavingsAndCafeteriaService service, CancellationToken ct) =>
        {
            var result = await service.GetLoanByIdAsync(id, companyId, ct);
            return result != null ? Results.Ok(result) : Results.NotFound();
        }).WithName("SavingsCafeteria_GetLoanById");

        savingsCafeteriaGroup.MapPost("/loans/request", async (int? companyId, RequestSavingsLoanApplication request, IEmployeeSavingsAndCafeteriaService service, CancellationToken ct) =>
        {
            var result = await service.RequestLoanAsync(request, companyId, ct);
            return Results.Created($"/api/v1/savings-and-cafeteria/loans/{result.Id}", result);
        }).WithName("SavingsCafeteria_RequestLoan");

        savingsCafeteriaGroup.MapPost("/loans/{id:int}/tripartite-approve", async (int id, int? companyId, TripartiteApproveLoanRequest request, IEmployeeSavingsAndCafeteriaService service, CancellationToken ct) =>
        {
            var req = request with { LoanId = id };
            var result = await service.TripartiteApproveLoanAsync(req, companyId, ct);
            return Results.Ok(result);
        }).WithName("SavingsCafeteria_TripartiteApproveLoan");

        savingsCafeteriaGroup.MapPost("/loans/{id:int}/payments", async (int id, int? companyId, RecordLoanPaymentRequest request, IEmployeeSavingsAndCafeteriaService service, CancellationToken ct) =>
        {
            var req = request with { LoanId = id };
            var result = await service.RecordLoanPaymentAsync(req, companyId, ct);
            return Results.Ok(result);
        }).WithName("SavingsCafeteria_RecordLoanPayment");

        savingsCafeteriaGroup.MapGet("/financial-runs", async (int savingsPeriodId, int? companyId, IEmployeeSavingsAndCafeteriaService service, CancellationToken ct) =>
        {
            var result = await service.GetFinancialRunProjectionsAsync(savingsPeriodId, companyId, ct);
            return Results.Ok(result);
        }).WithName("SavingsCafeteria_GetFinancialRuns");

        savingsCafeteriaGroup.MapPost("/financial-runs/generate", async (int savingsAccountId, int? companyId, IEmployeeSavingsAndCafeteriaService service, CancellationToken ct) =>
        {
            var result = await service.GenerateFinancialRunProjectionAsync(savingsAccountId, companyId, ct);
            return Results.Ok(result);
        }).WithName("SavingsCafeteria_GenerateFinancialRun");

        savingsCafeteriaGroup.MapGet("/cafeteria/menu-items", async (int? companyId, bool? onlyAvailable, IEmployeeSavingsAndCafeteriaService service, CancellationToken ct) =>
        {
            var result = await service.GetCafeteriaMenuItemsAsync(companyId, onlyAvailable ?? false, ct);
            return Results.Ok(result);
        }).WithName("SavingsCafeteria_GetMenuItems");

        savingsCafeteriaGroup.MapGet("/cafeteria/menu-items/{id:int}", async (int id, int? companyId, IEmployeeSavingsAndCafeteriaService service, CancellationToken ct) =>
        {
            var result = await service.GetCafeteriaMenuItemByIdAsync(id, companyId, ct);
            return result != null ? Results.Ok(result) : Results.NotFound();
        }).WithName("SavingsCafeteria_GetMenuItemById");

        savingsCafeteriaGroup.MapPost("/cafeteria/menu-items", async (int? companyId, CreateCafeteriaMenuItemRequest request, IEmployeeSavingsAndCafeteriaService service, CancellationToken ct) =>
        {
            var result = await service.CreateCafeteriaMenuItemAsync(request, companyId, ct);
            return Results.Created($"/api/v1/savings-and-cafeteria/cafeteria/menu-items/{result.Id}", result);
        }).WithName("SavingsCafeteria_CreateMenuItem");

        savingsCafeteriaGroup.MapPut("/cafeteria/menu-items/{id:int}", async (int id, int? companyId, UpdateCafeteriaMenuItemRequest request, IEmployeeSavingsAndCafeteriaService service, CancellationToken ct) =>
        {
            var result = await service.UpdateCafeteriaMenuItemAsync(id, request, companyId, ct);
            return Results.Ok(result);
        }).WithName("SavingsCafeteria_UpdateMenuItem");

        savingsCafeteriaGroup.MapDelete("/cafeteria/menu-items/{id:int}", async (int id, int? companyId, IEmployeeSavingsAndCafeteriaService service, CancellationToken ct) =>
        {
            var result = await service.DeleteCafeteriaMenuItemAsync(id, companyId, ct);
            return result ? Results.NoContent() : Results.NotFound();
        }).WithName("SavingsCafeteria_DeleteMenuItem");

        savingsCafeteriaGroup.MapGet("/cafeteria/tickets", async (int? companyId, string? status, IEmployeeSavingsAndCafeteriaService service, CancellationToken ct) =>
        {
            var result = await service.GetMealTicketsAsync(companyId, status, ct);
            return Results.Ok(result);
        }).WithName("SavingsCafeteria_GetMealTickets");

        savingsCafeteriaGroup.MapPost("/cafeteria/tickets/issue", async (int? companyId, IssueMealTicketRequest request, IEmployeeSavingsAndCafeteriaService service, CancellationToken ct) =>
        {
            var result = await service.IssueMealTicketAsync(request, companyId, ct);
            return Results.Created($"/api/v1/savings-and-cafeteria/cafeteria/tickets/{result.Id}", result);
        }).WithName("SavingsCafeteria_IssueMealTicket");

        savingsCafeteriaGroup.MapPost("/cafeteria/tickets/confirm", async (int? companyId, ConfirmMealTicketConsumptionRequest request, IEmployeeSavingsAndCafeteriaService service, CancellationToken ct) =>
        {
            var result = await service.ConfirmMealTicketConsumptionAsync(request, companyId, ct);
            return Results.Ok(result);
        }).WithName("SavingsCafeteria_ConfirmMealTicket");

        savingsCafeteriaGroup.MapGet("/cafeteria/tickets/legacy/{id:int}", async (int id, int? companyId, IEmployeeSavingsAndCafeteriaService service, CancellationToken ct) =>
        {
            var result = await service.GetMealTicketByIdLegacyAsync(id, companyId, ct);
            return result != null ? Results.Ok(result) : Results.NotFound();
        }).WithName("SavingsCafeteria_GetMealTicketLegacyById");

        savingsCafeteriaGroup.MapPost("/cafeteria/tickets/legacy/issue", async (int? companyId, IssueCafeteriaMealTicketLegacyRequest request, IEmployeeSavingsAndCafeteriaService service, CancellationToken ct) =>
        {
            var result = await service.IssueMealTicketLegacyAsync(request, companyId, ct);
            return Results.Created($"/api/v1/savings-and-cafeteria/cafeteria/tickets/legacy/{result.Id}", result);
        }).WithName("SavingsCafeteria_IssueMealTicketLegacy");

        savingsCafeteriaGroup.MapDelete("/cafeteria/tickets/legacy/{id:int}", async (int id, string? user, int? companyId, IEmployeeSavingsAndCafeteriaService service, CancellationToken ct) =>
        {
            var message = await service.DeleteMealTicketLegacyAsync(id, user, companyId, ct);
            return message == "Se eliminó correctamente"
                ? Results.Ok(new { message })
                : Results.BadRequest(new { error = message });
        }).WithName("SavingsCafeteria_DeleteMealTicketLegacy");

        savingsCafeteriaGroup.MapGet("/operator-annual-deductions", async (int fiscalYear, int? companyId, IEmployeeSavingsAndCafeteriaService service, CancellationToken ct) =>
        {
            var result = await service.GetOperatorAnnualDeductionsAsync(fiscalYear, companyId, ct);
            return Results.Ok(result);
        }).WithName("SavingsCafeteria_GetOperatorAnnualDeductions");

        savingsCafeteriaGroup.MapPost("/operator-annual-deductions/calculate", async (int? companyId, CalculateOperatorAnnualDeductionRequest request, IEmployeeSavingsAndCafeteriaService service, CancellationToken ct) =>
        {
            var result = await service.CalculateOperatorAnnualDeductionAsync(request, companyId, ct);
            return Results.Ok(result);
        }).WithName("SavingsCafeteria_CalculateOperatorAnnualDeduction");

        MapDiningMenuLegacyParity(savingsCafeteriaGroup);

        return app;
    }
}
