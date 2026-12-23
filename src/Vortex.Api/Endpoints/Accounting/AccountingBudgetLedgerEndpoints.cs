using System.Threading;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Routing;
using Vortex.Application.Dtos;
using Vortex.Application.Interfaces;
using Vortex.Application.Tenancy;

namespace Vortex.Api.Endpoints.Accounting;

public static partial class AccountingBudgetLedgerEndpoints
{
    public static IEndpointRouteBuilder MapAccountingBudgetLedgerEndpoints(this IEndpointRouteBuilder app)
    {
        var accountingBudgetGroup = app.MapGroup("/api/v1/accounting-budget-and-xml-ledger")
            .WithTags("AccountingBudgetAndXmlLedger")
            .RequireCors();

        accountingBudgetGroup.MapGet("/summary", async (int? companyId, ITenantContext tenantContext, IAccountingBudgetAndXmlLedgerService service, CancellationToken ct) =>
        {
            var res = await service.GetSummaryAsync(ResolveCompanyId(companyId, tenantContext), ct);
            return res.IsSuccess ? Results.Ok(res.Value) : Results.BadRequest(new { error = res.Error });
        }).WithName("AccountingBudget_GetSummary");

        accountingBudgetGroup.MapGet("/annual-budgets", async (int? companyId, int? page, int? pageSize, int? fiscalYear, string? search, ITenantContext tenantContext, IAccountingBudgetAndXmlLedgerService service, CancellationToken ct) =>
        {
            var res = await service.GetAnnualBudgetsAsync(ResolveCompanyId(companyId, tenantContext), page ?? 1, pageSize ?? 50, fiscalYear, search, ct);
            return Results.Ok(res);
        }).WithName("AccountingBudget_GetAnnualBudgets");

        accountingBudgetGroup.MapPost("/annual-budgets", async (CreateAccountingAnnualBudgetDto dto, ITenantContext tenantContext, IAccountingBudgetAndXmlLedgerService service, CancellationToken ct) =>
        {
            var res = await service.CreateAnnualBudgetAsync(dto, ct);
            return res.IsSuccess ? Results.Created($"/api/v1/accounting-budget-and-xml-ledger/annual-budgets/{res.Value!.Id}", res.Value) : Results.BadRequest(new { error = res.Error });
        }).WithName("AccountingBudget_CreateAnnualBudget");

        accountingBudgetGroup.MapGet("/period-balances", async (int? companyId, int? page, int? pageSize, int? fiscalYear, int? fiscalMonth, ITenantContext tenantContext, IAccountingBudgetAndXmlLedgerService service, CancellationToken ct) =>
        {
            var res = await service.GetPeriodBalancesAsync(ResolveCompanyId(companyId, tenantContext), page ?? 1, pageSize ?? 50, fiscalYear, fiscalMonth, ct);
            return Results.Ok(res);
        }).WithName("AccountingBudget_GetPeriodBalances");

        accountingBudgetGroup.MapPost("/period-balances", async (CreateOrUpdatePeriodBalanceDto dto, ITenantContext tenantContext, IAccountingBudgetAndXmlLedgerService service, CancellationToken ct) =>
        {
            var res = await service.UpdatePeriodBalanceAsync(dto, ct);
            return res.IsSuccess ? Results.Created($"/api/v1/accounting-budget-and-xml-ledger/period-balances/{res.Value!.Id}", res.Value) : Results.BadRequest(new { error = res.Error });
        }).WithName("AccountingBudget_UpsertPeriodBalance");

        accountingBudgetGroup.MapGet("/parameters", async (int? companyId, int? page, int? pageSize, ITenantContext tenantContext, IAccountingBudgetAndXmlLedgerService service, CancellationToken ct) =>
        {
            var res = await service.GetAccountingParametersAsync(ResolveCompanyId(companyId, tenantContext), page ?? 1, pageSize ?? 50, ct);
            return Results.Ok(res);
        }).WithName("AccountingBudget_GetParameters");

        accountingBudgetGroup.MapPost("/parameters", async (UpsertCompanyAccountingParameterDto dto, ITenantContext tenantContext, IAccountingBudgetAndXmlLedgerService service, CancellationToken ct) =>
        {
            var res = await service.UpdateAccountingParameterAsync(dto, ct);
            return res.IsSuccess ? Results.Created($"/api/v1/accounting-budget-and-xml-ledger/parameters/{res.Value!.Id}", res.Value) : Results.BadRequest(new { error = res.Error });
        }).WithName("AccountingBudget_UpsertParameter");

        accountingBudgetGroup.MapGet("/contribution-mappings", async (int? companyId, int? page, int? pageSize, ITenantContext tenantContext, IAccountingBudgetAndXmlLedgerService service, CancellationToken ct) =>
        {
            var res = await service.GetContributionMappingsAsync(ResolveCompanyId(companyId, tenantContext), page ?? 1, pageSize ?? 50, ct);
            return Results.Ok(res);
        }).WithName("AccountingBudget_GetContributionMappings");

        accountingBudgetGroup.MapPost("/contribution-mappings", async (CreateEmployerContributionMappingDto dto, ITenantContext tenantContext, IAccountingBudgetAndXmlLedgerService service, CancellationToken ct) =>
        {
            var res = await service.CreateContributionMappingAsync(dto, ct);
            return res.IsSuccess ? Results.Created($"/api/v1/accounting-budget-and-xml-ledger/contribution-mappings/{res.Value!.Id}", res.Value) : Results.BadRequest(new { error = res.Error });
        }).WithName("AccountingBudget_CreateContributionMapping");

        accountingBudgetGroup.MapGet("/sat-xml-submissions", async (int? companyId, int? page, int? pageSize, string? documentType, ITenantContext tenantContext, IAccountingBudgetAndXmlLedgerService service, CancellationToken ct) =>
        {
            var res = await service.GetSatXmlSubmissionsAsync(ResolveCompanyId(companyId, tenantContext), page ?? 1, pageSize ?? 50, documentType, ct);
            return Results.Ok(res);
        }).WithName("AccountingBudget_GetSatXmlSubmissions");

        accountingBudgetGroup.MapPost("/sat-xml-submissions", async (GenerateSatElectronicXmlDto dto, ITenantContext tenantContext, IAccountingBudgetAndXmlLedgerService service, CancellationToken ct) =>
        {
            var res = await service.GenerateSatXmlSubmissionAsync(dto, ct);
            return res.IsSuccess ? Results.Created($"/api/v1/accounting-budget-and-xml-ledger/sat-xml-submissions/{res.Value!.Id}", res.Value) : Results.BadRequest(new { error = res.Error });
        }).WithName("AccountingBudget_GenerateSatXmlSubmission");

        accountingBudgetGroup.MapGet("/regeneration-batches", async (int? companyId, int? page, int? pageSize, string? operationType, ITenantContext tenantContext, IAccountingBudgetAndXmlLedgerService service, CancellationToken ct) =>
        {
            var res = await service.GetRegenerationBatchesAsync(ResolveCompanyId(companyId, tenantContext), page ?? 1, pageSize ?? 50, operationType, ct);
            return Results.Ok(res);
        }).WithName("AccountingBudget_GetRegenerationBatches");

        accountingBudgetGroup.MapPost("/regeneration-batches", async (ExecutePolicyRegenerationBatchDto dto, ITenantContext tenantContext, IAccountingBudgetAndXmlLedgerService service, CancellationToken ct) =>
        {
            var res = await service.ProcessPolicyRegenerationBatchAsync(dto, ct);
            return res.IsSuccess ? Results.Created($"/api/v1/accounting-budget-and-xml-ledger/regeneration-batches/{res.Value!.Id}", res.Value) : Results.BadRequest(new { error = res.Error });
        }).WithName("AccountingBudget_ExecutePolicyRegenerationBatch");

        MapD01189PolicyRegenerationLegacyParity(accountingBudgetGroup);

        return app;
    }

    private static int ResolveCompanyId(int? companyId, ITenantContext ctx) =>
        companyId.HasValue && companyId.Value > 0 ? companyId.Value : (ctx.CurrentCompanyId > 0 ? ctx.CurrentCompanyId : 1);
}
