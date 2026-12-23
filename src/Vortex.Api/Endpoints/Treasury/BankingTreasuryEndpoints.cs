using System;
using System.Threading;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Routing;
using Vortex.Application.Dtos;
using Vortex.Application.Interfaces;

namespace Vortex.Api.Endpoints.Treasury;

public static class BankingTreasuryEndpoints
{
    public static IEndpointRouteBuilder MapBankingTreasuryEndpoints(this IEndpointRouteBuilder app)
    {
        var bankingTreasuryGroup = app.MapGroup("/api/v1/banking-treasury").WithTags("Banking, Treasury & Statement Reconciliation");

        bankingTreasuryGroup.MapGet("/dashboard-summary", async (IBankingTreasuryService service, CancellationToken ct) =>
        {
            var result = await service.GetDashboardSummaryAsync(ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(result.Error);
        }).WithName("BankingTreasury_GetDashboardSummary");

        bankingTreasuryGroup.MapGet("/accounts", async (int? companyId, IBankingTreasuryService service, CancellationToken ct) =>
        {
            var result = await service.GetCompanyBankAccountsAsync(companyId, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(result.Error);
        }).WithName("BankingTreasury_GetCompanyBankAccounts");

        bankingTreasuryGroup.MapGet("/movements", async (int? accountId, string? status, DateTime? fromDate, DateTime? toDate, IBankingTreasuryService service, CancellationToken ct) =>
        {
            var result = await service.GetBankMovementsAsync(accountId, status, fromDate, toDate, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(result.Error);
        }).WithName("BankingTreasury_GetBankMovements");

        bankingTreasuryGroup.MapGet("/transfers", async (int? sourceAccountId, int? destAccountId, string? status, IBankingTreasuryService service, CancellationToken ct) =>
        {
            var result = await service.GetInternalTransfersAsync(sourceAccountId, destAccountId, status, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(result.Error);
        }).WithName("BankingTreasury_GetInternalTransfers");

        bankingTreasuryGroup.MapPost("/transfers", async (CreateBankInternalTransferRequest request, IBankingTreasuryService service, CancellationToken ct) =>
        {
            var result = await service.CreateInternalTransferAsync(request, ct);
            return result.IsSuccess ? Results.Created($"/api/v1/banking-treasury/transfers/{result.Value.Id}", result.Value) : Results.BadRequest(result.Error);
        }).WithName("BankingTreasury_CreateInternalTransfer");

        bankingTreasuryGroup.MapPost("/statement-batches", async (ImportBankStatementRequest request, IBankingTreasuryService service, CancellationToken ct) =>
        {
            var result = await service.ImportBankStatementAsync(request, ct);
            return result.IsSuccess ? Results.Created($"/api/v1/banking-treasury/statement-batches/{result.Value.Id}", result.Value) : Results.BadRequest(result.Error);
        }).WithName("BankingTreasury_ImportBankStatement");

        bankingTreasuryGroup.MapPost("/auto-reconcile", async (AutoReconcileStatementRequest request, IBankingTreasuryService service, CancellationToken ct) =>
        {
            var result = await service.AutoReconcileStatementAsync(request, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(result.Error);
        }).WithName("BankingTreasury_AutoReconcileStatement");

        bankingTreasuryGroup.MapGet("/beneficiary-accounts", async (string? beneficiaryType, IBankingTreasuryService service, CancellationToken ct) =>
        {
            var result = await service.GetBeneficiaryAccountsAsync(beneficiaryType, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(result.Error);
        }).WithName("BankingTreasury_GetBeneficiaryAccounts");

        bankingTreasuryGroup.MapPost("/beneficiary-accounts", async (RegisterBankBeneficiaryAccountRequest request, IBankingTreasuryService service, CancellationToken ct) =>
        {
            var result = await service.CreateBeneficiaryAccountAsync(request, ct);
            return result.IsSuccess ? Results.Created($"/api/v1/banking-treasury/beneficiary-accounts/{result.Value.Id}", result.Value) : Results.BadRequest(result.Error);
        }).WithName("BankingTreasury_RegisterBeneficiaryAccount");

        bankingTreasuryGroup.MapPost("/disbursement-layouts", async (GenerateDisbursementLayoutRequest request, IBankingTreasuryService service, CancellationToken ct) =>
        {
            var result = await service.GenerateDisbursementLayoutAsync(request, ct);
            return result.IsSuccess ? Results.Created($"/api/v1/banking-treasury/disbursement-layouts/{result.Value.Id}", result.Value) : Results.BadRequest(result.Error);
        }).WithName("BankingTreasury_GenerateDisbursementLayout");

        bankingTreasuryGroup.MapPost("/close-conciliation", async (CloseBankConciliationRequest request, IBankingTreasuryService service, CancellationToken ct) =>
        {
            var result = await service.CloseConciliationAsync(request, ct);
            return result.IsSuccess ? Results.Created($"/api/v1/banking-treasury/conciliation-audit-records/{result.Value.Id}", result.Value) : Results.BadRequest(result.Error);
        }).WithName("BankingTreasury_CloseConciliation");

        bankingTreasuryGroup.MapGet("/conciliation-audit-records", async (int? accountId, string? periodCode, IBankingTreasuryService service, CancellationToken ct) =>
        {
            var result = await service.GetConciliationAuditRecordsAsync(accountId, periodCode, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(result.Error);
        }).WithName("BankingTreasury_GetConciliationAuditRecords");

        return app;
    }
}
