using System.Threading;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Routing;
using Vortex.Application.Features.SavingsAndLoans.DTOs;
using Vortex.Application.Features.SavingsAndLoans.Services;
using Vortex.Application.Tenancy;

namespace Vortex.Api.Endpoints.Payroll;

public static partial class SavingsAndLoansEndpoints
{
    public static IEndpointRouteBuilder MapSavingsAndLoansEndpoints(this IEndpointRouteBuilder app)
    {
        var savingsGroup = app.MapGroup("/api/v1/savings-and-loans").WithTags("Savings, Loans & Worker Welfare");

        savingsGroup.MapGet("/summary", async (
            [FromQuery] int? companyId,
            ITenantContext tenantContext, ISavingsAndLoansService service,
            CancellationToken ct) =>
        {
            var result = await service.GetSummaryAsync(ResolveCompanyId(companyId, tenantContext), ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(new { error = result.Error });
        }).WithName("SavingsAndLoans_GetSummary");

        savingsGroup.MapGet("/periods", async (
            [FromQuery] int? companyId,
            ITenantContext tenantContext, ISavingsAndLoansService service,
            CancellationToken ct) =>
        {
            var result = await service.GetPeriodsAsync(ResolveCompanyId(companyId, tenantContext), ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(new { error = result.Error });
        }).WithName("SavingsAndLoans_GetPeriods");

        savingsGroup.MapGet("/periods/default", async (
            [FromQuery] int? companyId,
            ITenantContext tenantContext, ISavingsAndLoansService service,
            CancellationToken ct) =>
        {
            var result = await service.GetDefaultPeriodAsync(ResolveCompanyId(companyId, tenantContext), ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.NotFound(new { error = result.Error });
        }).WithName("SavingsAndLoans_GetDefaultPeriod");

        savingsGroup.MapPost("/periods", async (
            [FromBody] CreateOrUpdateSavingsPeriodRequest request,
            [FromQuery] int? companyId,
            ITenantContext tenantContext, ISavingsAndLoansService service,
            CancellationToken ct) =>
        {
            var result = await service.CreateOrUpdatePeriodAsync(request, ResolveCompanyId(companyId, tenantContext), ResolveUser(tenantContext), ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(new { error = result.Error });
        }).WithName("SavingsAndLoans_CreateOrUpdatePeriod");

        savingsGroup.MapGet("/worker-accounts", async (
            [FromQuery] int? companyId,
            [FromQuery] int? periodId,
            [FromQuery] string? status,
            ITenantContext tenantContext, ISavingsAndLoansService service,
            CancellationToken ct) =>
        {
            var resolvedCompanyId = ResolveCompanyId(companyId, tenantContext);
            var result = string.IsNullOrWhiteSpace(status)
                ? await service.GetWorkerAccountsAsync(resolvedCompanyId, periodId, ct)
                : await service.GetWorkerAccountsByStatusAsync(resolvedCompanyId, periodId, status, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(new { error = result.Error });
        }).WithName("SavingsAndLoans_GetWorkerAccounts");

        savingsGroup.MapPost("/worker-accounts/enroll", async (
            [FromBody] EnrollWorkerSavingsRequest request,
            [FromQuery] int? companyId,
            ITenantContext tenantContext, ISavingsAndLoansService service,
            CancellationToken ct) =>
        {
            var result = await service.EnrollWorkerAsync(request, ResolveCompanyId(companyId, tenantContext), ResolveUser(tenantContext), ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(new { error = result.Error });
        }).WithName("SavingsAndLoans_EnrollWorker");

        savingsGroup.MapPost("/worker-accounts/{accountId:int}/authorize", async (
            int accountId,
            [FromQuery] int? companyId,
            ITenantContext tenantContext, ISavingsAndLoansService service,
            CancellationToken ct) =>
        {
            var result = await service.AuthorizeWorkerAccountAsync(accountId, ResolveCompanyId(companyId, tenantContext), ResolveUser(tenantContext), ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(new { error = result.Error });
        }).WithName("SavingsAndLoans_AuthorizeWorkerAccount");

        savingsGroup.MapDelete("/worker-accounts/{accountId:int}", async (
            int accountId,
            [FromQuery] int? companyId,
            ITenantContext tenantContext, ISavingsAndLoansService service,
            CancellationToken ct) =>
        {
            var result = await service.DismissWorkerFromSavingsAsync(accountId, ResolveCompanyId(companyId, tenantContext), ResolveUser(tenantContext), ct);
            return result.IsSuccess ? Results.Ok(new { message = result.Value }) : Results.BadRequest(new { error = result.Error });
        }).WithName("SavingsAndLoans_DismissWorkerAccount");

        savingsGroup.MapGet("/worker-accounts/{accountId:int}/beneficiaries", async (
            int accountId,
            [FromQuery] int? companyId,
            ITenantContext tenantContext, ISavingsAndLoansService service,
            CancellationToken ct) =>
        {
            var result = await service.GetBeneficiariesAsync(ResolveCompanyId(companyId, tenantContext), accountId, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(new { error = result.Error });
        }).WithName("SavingsAndLoans_GetBeneficiaries");

        savingsGroup.MapPost("/worker-accounts/{accountId:int}/beneficiaries", async (
            int accountId,
            [FromBody] SaveSavingsBeneficiaryRequest request,
            [FromQuery] int? companyId,
            ITenantContext tenantContext, ISavingsAndLoansService service,
            CancellationToken ct) =>
        {
            var adjustedRequest = request with { SavingsAccountId = accountId };
            var result = await service.SaveBeneficiaryAsync(adjustedRequest, ResolveCompanyId(companyId, tenantContext), ResolveUser(tenantContext), ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(new { error = result.Error });
        }).WithName("SavingsAndLoans_SaveBeneficiary");

        savingsGroup.MapDelete("/worker-accounts/{accountId:int}/beneficiaries/{beneficiaryId:int}", async (
            int accountId,
            int beneficiaryId,
            [FromQuery] int? companyId,
            ITenantContext tenantContext, ISavingsAndLoansService service,
            CancellationToken ct) =>
        {
            var result = await service.DeleteBeneficiaryAsync(beneficiaryId, accountId, ResolveCompanyId(companyId, tenantContext), ResolveUser(tenantContext), ct);
            return result.IsSuccess ? Results.Ok(new { success = true }) : Results.BadRequest(new { error = result.Error });
        }).WithName("SavingsAndLoans_DeleteBeneficiary");

        savingsGroup.MapGet("/contributions", async (
            [FromQuery] int? companyId,
            [FromQuery] int? accountId,
            ITenantContext tenantContext, ISavingsAndLoansService service,
            CancellationToken ct) =>
        {
            var result = await service.GetContributionsAsync(ResolveCompanyId(companyId, tenantContext), accountId, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(new { error = result.Error });
        }).WithName("SavingsAndLoans_GetContributions");

        savingsGroup.MapPost("/contributions", async (
            [FromBody] RegisterSavingsContributionRequest request,
            [FromQuery] int? companyId,
            ITenantContext tenantContext, ISavingsAndLoansService service,
            CancellationToken ct) =>
        {
            var result = await service.CreateContributionAsync(request, ResolveCompanyId(companyId, tenantContext), ResolveUser(tenantContext), ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(new { error = result.Error });
        }).WithName("SavingsAndLoans_RegisterContribution");

        savingsGroup.MapDelete("/contributions/{id:int}", async (
            int id,
            [FromQuery] int? companyId,
            ITenantContext tenantContext, ISavingsAndLoansService service,
            CancellationToken ct) =>
        {
            var result = await service.DeleteContributionAsync(id, ResolveCompanyId(companyId, tenantContext), ResolveUser(tenantContext), ct);
            return result.IsSuccess ? Results.Ok(new { success = true }) : Results.BadRequest(new { error = result.Error });
        }).WithName("SavingsAndLoans_DeleteContribution");

        savingsGroup.MapGet("/loans", async (
            [FromQuery] int? companyId,
            [FromQuery] string? status,
            ITenantContext tenantContext, ISavingsAndLoansService service,
            CancellationToken ct) =>
        {
            var result = await service.GetLoansAsync(ResolveCompanyId(companyId, tenantContext), status, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(new { error = result.Error });
        }).WithName("SavingsAndLoans_GetLoans");

        savingsGroup.MapPost("/loans/apply", async (
            [FromBody] ApplySavingsLoanRequest request,
            [FromQuery] int? companyId,
            ITenantContext tenantContext, ISavingsAndLoansService service,
            CancellationToken ct) =>
        {
            var result = await service.ApplyForLoanAsync(request, ResolveCompanyId(companyId, tenantContext), ResolveUser(tenantContext), ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(new { error = result.Error });
        }).WithName("SavingsAndLoans_ApplyForLoan");

        savingsGroup.MapPost("/loans/authorize", async (
            [FromBody] AuthorizeSavingsLoanRequest request,
            [FromQuery] int? companyId,
            ITenantContext tenantContext, ISavingsAndLoansService service,
            CancellationToken ct) =>
        {
            var result = await service.AuthorizeLoanAsync(request, ResolveCompanyId(companyId, tenantContext), ResolveUser(tenantContext), ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(new { error = result.Error });
        }).WithName("SavingsAndLoans_AuthorizeLoan");

        savingsGroup.MapGet("/loans/{loanId:int}/payments", async (
            int loanId,
            [FromQuery] int? companyId,
            ITenantContext tenantContext, ISavingsAndLoansService service,
            CancellationToken ct) =>
        {
            var result = await service.GetLoanPaymentsAsync(ResolveCompanyId(companyId, tenantContext), loanId, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(new { error = result.Error });
        }).WithName("SavingsAndLoans_GetLoanPayments");

        savingsGroup.MapPost("/loans/payments", async (
            [FromBody] RegisterLoanPaymentRequest request,
            [FromQuery] int? companyId,
            ITenantContext tenantContext, ISavingsAndLoansService service,
            CancellationToken ct) =>
        {
            var result = await service.CreateLoanPaymentAsync(request, ResolveCompanyId(companyId, tenantContext), ResolveUser(tenantContext), ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(new { error = result.Error });
        }).WithName("SavingsAndLoans_RegisterLoanPayment");

        savingsGroup.MapGet("/economic-supports", async (
            [FromQuery] int? companyId,
            [FromQuery] string? supportType,
            ITenantContext tenantContext, ISavingsAndLoansService service,
            CancellationToken ct) =>
        {
            var result = await service.GetEconomicSupportsAsync(ResolveCompanyId(companyId, tenantContext), supportType, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(new { error = result.Error });
        }).WithName("SavingsAndLoans_GetEconomicSupports");

        savingsGroup.MapPost("/economic-supports", async (
            [FromBody] CreateEconomicSupportRequest request,
            [FromQuery] int? companyId,
            ITenantContext tenantContext, ISavingsAndLoansService service,
            CancellationToken ct) =>
        {
            var result = await service.CreateEconomicSupportAsync(request, ResolveCompanyId(companyId, tenantContext), ResolveUser(tenantContext), ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(new { error = result.Error });
        }).WithName("SavingsAndLoans_CreateEconomicSupport");

        savingsGroup.MapGet("/supplier-agreements", async (
            [FromQuery] int? companyId,
            [FromQuery] string? category,
            ITenantContext tenantContext, ISavingsAndLoansService service,
            CancellationToken ct) =>
        {
            var result = await service.GetSupplierAgreementsAsync(ResolveCompanyId(companyId, tenantContext), category, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(new { error = result.Error });
        }).WithName("SavingsAndLoans_GetSupplierAgreements");

        savingsGroup.MapPost("/supplier-agreements", async (
            [FromBody] CreateOrUpdateSupplierAgreementRequest request,
            [FromQuery] int? companyId,
            ITenantContext tenantContext, ISavingsAndLoansService service,
            CancellationToken ct) =>
        {
            var result = await service.CreateOrUpdateSupplierAgreementAsync(request, ResolveCompanyId(companyId, tenantContext), ResolveUser(tenantContext), ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(new { error = result.Error });
        }).WithName("SavingsAndLoans_CreateOrUpdateSupplierAgreement");

        savingsGroup.MapGet("/supplier-agreements/{agreementId:int}/rates", async (
            int agreementId,
            [FromQuery] int? companyId,
            ITenantContext tenantContext, ISavingsAndLoansService service,
            CancellationToken ct) =>
        {
            var result = await service.GetVehicleRatesAsync(ResolveCompanyId(companyId, tenantContext), agreementId, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(new { error = result.Error });
        }).WithName("SavingsAndLoans_GetVehicleRates");

        savingsGroup.MapPost("/supplier-agreements/rates", async (
            [FromBody] CreateOrUpdateVehicleRateRequest request,
            [FromQuery] int? companyId,
            ITenantContext tenantContext, ISavingsAndLoansService service,
            CancellationToken ct) =>
        {
            var result = await service.UpdateVehicleRateAsync(request, ResolveCompanyId(companyId, tenantContext), ResolveUser(tenantContext), ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(new { error = result.Error });
        }).WithName("SavingsAndLoans_SaveVehicleRate");

        MapOperatorAgreementsParityEndpoints(savingsGroup);
        MapD01189BatchOperatorAgreementsLegacyParity(savingsGroup);
        MapD0186LegacyParityEndpoints(savingsGroup);
        MapD0189LegacyParityEndpoints(savingsGroup);
        SavingsAndLoansEndpointsD0191PrestamosLegacyParity.MapD0191PrestamosLegacyParity(savingsGroup);
        MapD01108LoanAgreementTypesLegacyParity(savingsGroup);
        MapD01192EconomicSupportsReportLegacyParity(savingsGroup);
        MapD01198AgreementsReportsLegacyParity(savingsGroup);

        return app;
    }

    private static int ResolveCompanyId(int? companyId, ITenantContext ctx) =>
        companyId.HasValue && companyId.Value > 0 ? companyId.Value : (ctx.CurrentCompanyId > 0 ? ctx.CurrentCompanyId : 1);

    private static string ResolveUser(ITenantContext ctx) =>
        !string.IsNullOrWhiteSpace(ctx.CurrentUser) ? ctx.CurrentUser : "system";
}
