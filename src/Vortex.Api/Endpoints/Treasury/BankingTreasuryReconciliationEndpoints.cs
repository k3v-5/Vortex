using System.Threading;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Routing;
using Vortex.Application.Dtos;
using Vortex.Application.Interfaces;
using Vortex.Application.Tenancy;

namespace Vortex.Api.Endpoints.Treasury;

public static class BankingTreasuryReconciliationEndpoints
{
    public static IEndpointRouteBuilder MapBankingTreasuryReconciliationEndpoints(this IEndpointRouteBuilder app)
    {
        var bankingAndReconciliationGroup = app.MapGroup("/api/v1/banking-treasury-and-bank-reconciliation")
            .WithTags("Banking Treasury and Bank Reconciliation");

        bankingAndReconciliationGroup.MapGet("/kpi-summary", async (int? companyId, ITenantContext tenantContext, IBankingAndReconciliationService service, CancellationToken ct) =>
        {
            var res = await service.GetKpiSummaryAsync(ResolveCompanyId(companyId, tenantContext), ct);
            return res.IsSuccess ? Results.Ok(res.Value) : Results.BadRequest(new { error = res.Error });
        }).WithName("Banking_GetKpiSummary");

        bankingAndReconciliationGroup.MapGet("/institutions", async (int? companyId, ITenantContext tenantContext, IBankingAndReconciliationService service, CancellationToken ct) =>
        {
            var res = await service.GetBankingInstitutionsAsync(ResolveCompanyId(companyId, tenantContext), ct);
            return res.IsSuccess ? Results.Ok(res.Value) : Results.BadRequest(new { error = res.Error });
        }).WithName("Banking_GetInstitutions");

        bankingAndReconciliationGroup.MapGet("/institutions/{id:int}", async (int id, int? companyId, ITenantContext tenantContext, IBankingAndReconciliationService service, CancellationToken ct) =>
        {
            var res = await service.GetBankingInstitutionByIdAsync(ResolveCompanyId(companyId, tenantContext), id, ct);
            return res.IsSuccess ? Results.Ok(res.Value) : Results.NotFound(new { error = res.Error });
        }).WithName("Banking_GetInstitutionById");

        bankingAndReconciliationGroup.MapPost("/institutions", async (int? companyId, UpsertBankingInstitutionDto dto, ITenantContext tenantContext, IBankingAndReconciliationService service, CancellationToken ct) =>
        {
            var res = await service.UpdateBankingInstitutionAsync(ResolveCompanyId(companyId, tenantContext), dto, null, ct);
            return res.IsSuccess ? Results.Created($"/api/v1/banking-treasury-and-bank-reconciliation/institutions/{res.Value!.Id}", res.Value) : Results.BadRequest(new { error = res.Error });
        }).WithName("Banking_CreateInstitution");

        bankingAndReconciliationGroup.MapPut("/institutions/{id:int}", async (int id, int? companyId, UpsertBankingInstitutionDto dto, ITenantContext tenantContext, IBankingAndReconciliationService service, CancellationToken ct) =>
        {
            var res = await service.UpdateBankingInstitutionAsync(ResolveCompanyId(companyId, tenantContext), dto, id, ct);
            return res.IsSuccess ? Results.Ok(res.Value) : Results.BadRequest(new { error = res.Error });
        }).WithName("Banking_UpdateInstitution");

        bankingAndReconciliationGroup.MapDelete("/institutions/{id:int}", async (int id, int? companyId, string? user, ITenantContext tenantContext, IBankingAndReconciliationService service, CancellationToken ct) =>
        {
            var res = await service.DeleteBankingInstitutionAsync(ResolveCompanyId(companyId, tenantContext), id, user ?? "SYSTEM", ct);
            return res.IsSuccess ? Results.Ok(new { success = true }) : Results.BadRequest(new { error = res.Error });
        }).WithName("Banking_DeleteInstitution");

        bankingAndReconciliationGroup.MapGet("/company-accounts", async (int? companyId, ITenantContext tenantContext, IBankingAndReconciliationService service, CancellationToken ct) =>
        {
            var res = await service.GetCompanyBankAccountsAsync(ResolveCompanyId(companyId, tenantContext), ct);
            return res.IsSuccess ? Results.Ok(res.Value) : Results.BadRequest(new { error = res.Error });
        }).WithName("Banking_GetCompanyAccounts");

        bankingAndReconciliationGroup.MapPost("/company-accounts", async (int? companyId, UpsertCorporateBankAccountDto dto, ITenantContext tenantContext, IBankingAndReconciliationService service, CancellationToken ct) =>
        {
            var res = await service.UpdateCompanyBankAccountAsync(ResolveCompanyId(companyId, tenantContext), dto, null, ct);
            return res.IsSuccess ? Results.Created($"/api/v1/banking-treasury-and-bank-reconciliation/company-accounts/{res.Value!.Id}", res.Value) : Results.BadRequest(new { error = res.Error });
        }).WithName("Banking_CreateCompanyAccount");

        bankingAndReconciliationGroup.MapPut("/company-accounts/{id:int}", async (int id, int? companyId, UpsertCorporateBankAccountDto dto, ITenantContext tenantContext, IBankingAndReconciliationService service, CancellationToken ct) =>
        {
            var res = await service.UpdateCompanyBankAccountAsync(ResolveCompanyId(companyId, tenantContext), dto, id, ct);
            return res.IsSuccess ? Results.Ok(res.Value) : Results.BadRequest(new { error = res.Error });
        }).WithName("Banking_UpdateCompanyAccount");

        bankingAndReconciliationGroup.MapGet("/beneficiary-accounts", async (int? companyId, string? beneficiaryType, ITenantContext tenantContext, IBankingAndReconciliationService service, CancellationToken ct) =>
        {
            var res = await service.GetBeneficiaryBankAccountsAsync(ResolveCompanyId(companyId, tenantContext), beneficiaryType, ct);
            return res.IsSuccess ? Results.Ok(res.Value) : Results.BadRequest(new { error = res.Error });
        }).WithName("Banking_GetBeneficiaryAccounts");

        bankingAndReconciliationGroup.MapPost("/beneficiary-accounts", async (int? companyId, UpsertBeneficiaryBankAccountDto dto, ITenantContext tenantContext, IBankingAndReconciliationService service, CancellationToken ct) =>
        {
            var res = await service.UpdateBeneficiaryBankAccountAsync(ResolveCompanyId(companyId, tenantContext), dto, null, ct);
            return res.IsSuccess ? Results.Created($"/api/v1/banking-treasury-and-bank-reconciliation/beneficiary-accounts/{res.Value!.Id}", res.Value) : Results.BadRequest(new { error = res.Error });
        }).WithName("Banking_CreateBeneficiaryAccount");

        bankingAndReconciliationGroup.MapGet("/treasury-movements", async (int? companyId, int? bankAccountId, int? year, int? month, ITenantContext tenantContext, IBankingAndReconciliationService service, CancellationToken ct) =>
        {
            var res = await service.GetTreasuryMovementsAsync(ResolveCompanyId(companyId, tenantContext), bankAccountId, year, month, ct);
            return res.IsSuccess ? Results.Ok(res.Value) : Results.BadRequest(new { error = res.Error });
        }).WithName("Banking_GetTreasuryMovements");

        bankingAndReconciliationGroup.MapPost("/treasury-movements", async (int? companyId, RegisterTreasuryMovementDto dto, string? user, ITenantContext tenantContext, IBankingAndReconciliationService service, CancellationToken ct) =>
        {
            var res = await service.CreateTreasuryMovementAsync(ResolveCompanyId(companyId, tenantContext), dto, user ?? "OPERADOR_TESORERIA", ct);
            return res.IsSuccess ? Results.Created($"/api/v1/banking-treasury-and-bank-reconciliation/treasury-movements/{res.Value!.Id}", res.Value) : Results.BadRequest(new { error = res.Error });
        }).WithName("Banking_RegisterTreasuryMovement");

        bankingAndReconciliationGroup.MapGet("/transfers", async (int? companyId, ITenantContext tenantContext, IBankingAndReconciliationService service, CancellationToken ct) =>
        {
            var res = await service.GetInterbankTransfersAsync(ResolveCompanyId(companyId, tenantContext), ct);
            return res.IsSuccess ? Results.Ok(res.Value) : Results.BadRequest(new { error = res.Error });
        }).WithName("Banking_GetInterbankTransfers");

        bankingAndReconciliationGroup.MapPost("/transfers", async (int? companyId, ExecuteInterbankTransferDto dto, string? user, ITenantContext tenantContext, IBankingAndReconciliationService service, CancellationToken ct) =>
        {
            var res = await service.ProcessInterbankTransferAsync(ResolveCompanyId(companyId, tenantContext), dto, user ?? "OPERADOR_TESORERIA", ct);
            return res.IsSuccess ? Results.Created($"/api/v1/banking-treasury-and-bank-reconciliation/transfers/{res.Value!.Id}", res.Value) : Results.BadRequest(new { error = res.Error });
        }).WithName("Banking_ExecuteInterbankTransfer");

        bankingAndReconciliationGroup.MapGet("/reconciliation-periods", async (int? companyId, int? bankAccountId, int? year, ITenantContext tenantContext, IBankingAndReconciliationService service, CancellationToken ct) =>
        {
            var res = await service.GetReconciliationPeriodsAsync(ResolveCompanyId(companyId, tenantContext), bankAccountId, year, ct);
            return res.IsSuccess ? Results.Ok(res.Value) : Results.BadRequest(new { error = res.Error });
        }).WithName("Banking_GetReconciliationPeriods");

        bankingAndReconciliationGroup.MapPost("/reconciliation-periods/open", async (int? companyId, OpenBankReconciliationPeriodDto dto, string? user, ITenantContext tenantContext, IBankingAndReconciliationService service, CancellationToken ct) =>
        {
            var res = await service.OpenReconciliationPeriodAsync(ResolveCompanyId(companyId, tenantContext), dto, user ?? "AUDITOR_CONTABLE", ct);
            return res.IsSuccess ? Results.Created($"/api/v1/banking-treasury-and-bank-reconciliation/reconciliation-periods/{res.Value!.Id}", res.Value) : Results.BadRequest(new { error = res.Error });
        }).WithName("Banking_OpenReconciliationPeriod");

        bankingAndReconciliationGroup.MapPost("/reconciliation-periods/close", async (int? companyId, CloseBankReconciliationPeriodDto dto, string? user, ITenantContext tenantContext, IBankingAndReconciliationService service, CancellationToken ct) =>
        {
            var res = await service.CloseReconciliationPeriodAsync(ResolveCompanyId(companyId, tenantContext), dto, user ?? "SUPERVISOR_SOX", ct);
            return res.IsSuccess ? Results.Ok(res.Value) : Results.BadRequest(new { error = res.Error });
        }).WithName("Banking_CloseReconciliationPeriod");

        bankingAndReconciliationGroup.MapPost("/reconciliation-periods/{id:int}/reopen", async (int id, int? companyId, string? user, ITenantContext tenantContext, IBankingAndReconciliationService service, CancellationToken ct) =>
        {
            var res = await service.ReopenReconciliationPeriodAsync(ResolveCompanyId(companyId, tenantContext), id, user ?? "DIRECTOR_FINANZAS", ct);
            return res.IsSuccess ? Results.Ok(res.Value) : Results.BadRequest(new { error = res.Error });
        }).WithName("Banking_ReopenReconciliationPeriod");

        bankingAndReconciliationGroup.MapGet("/reconciliation-periods/{id:int}/statements", async (int id, int? companyId, ITenantContext tenantContext, IBankingAndReconciliationService service, CancellationToken ct) =>
        {
            var res = await service.GetStatementItemsAsync(ResolveCompanyId(companyId, tenantContext), id, ct);
            return res.IsSuccess ? Results.Ok(res.Value) : Results.BadRequest(new { error = res.Error });
        }).WithName("Banking_GetStatementItems");

        bankingAndReconciliationGroup.MapPost("/reconciliation-periods/import-statement", async (int? companyId, ImportBankStatementRequestDto request, string? user, ITenantContext tenantContext, IBankingAndReconciliationService service, CancellationToken ct) =>
        {
            var res = await service.ImportBankStatementAsync(ResolveCompanyId(companyId, tenantContext), request, user ?? "OPERADOR_TESORERIA", ct);
            return res.IsSuccess ? Results.Ok(new { importedCount = res.Value }) : Results.BadRequest(new { error = res.Error });
        }).WithName("Banking_ImportBankStatement");

        bankingAndReconciliationGroup.MapPost("/reconciliation-periods/{id:int}/auto-reconcile", async (int id, int? companyId, string? user, ITenantContext tenantContext, IBankingAndReconciliationService service, CancellationToken ct) =>
        {
            var res = await service.ProcessAutoReconciliationAsync(ResolveCompanyId(companyId, tenantContext), id, user ?? "MOTOR_CONCILIACION", ct);
            return res.IsSuccess ? Results.Ok(res.Value) : Results.BadRequest(new { error = res.Error });
        }).WithName("Banking_ExecuteAutoReconciliation");

        bankingAndReconciliationGroup.MapPost("/reconciliation-periods/manual-match", async (int? companyId, ManualReconcileMatchDto matchDto, string? user, ITenantContext tenantContext, IBankingAndReconciliationService service, CancellationToken ct) =>
        {
            var res = await service.ManualMatchAsync(ResolveCompanyId(companyId, tenantContext), matchDto, user ?? "AUDITOR_CONTABLE", ct);
            return res.IsSuccess ? Results.Ok(new { matched = res.Value }) : Results.BadRequest(new { error = res.Error });
        }).WithName("Banking_ManualMatch");

        return app;
    }

    private static int ResolveCompanyId(int? companyId, ITenantContext ctx) =>
        companyId.HasValue && companyId.Value > 0 ? companyId.Value : (ctx.CurrentCompanyId > 0 ? ctx.CurrentCompanyId : 1);
}
