using System.Threading;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Routing;
using Vortex.Application.Dtos;
using Vortex.Application.Features.Treasury.Services;

namespace Vortex.Api.Endpoints.Treasury;

public static partial class TreasuryEndpoints
{
    public static void MapSubLotD01132TreasuryLegacyParityEndpoints(RouteGroupBuilder group)
    {
        // 1. Balance General (L674)
        group.MapGet("/financial-statements/balance-sheet", async (
            int companyId,
            int fiscalYear,
            int? monthNumber,
            string? search,
            ITreasuryService service,
            CancellationToken ct) =>
        {
            var req = new GeneralBalanceSheetFilterRequest(companyId, fiscalYear, monthNumber, search);
            var result = await service.GetGeneralBalanceSheetReportAsync(req, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(result.Error);
        }).RequireAuthorization();

        // 2. Control Períodos Balance General (L675)
        group.MapGet("/financial-statements/balance-sheet/periods", async (
            int companyId,
            int? fiscalYear,
            string? status,
            ITreasuryService service,
            CancellationToken ct) =>
        {
            var req = new GeneralBalanceSheetPeriodFilterRequest(companyId, fiscalYear, status);
            var result = await service.GetGeneralBalanceSheetPeriodsAsync(req, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(result.Error);
        }).RequireAuthorization();

        group.MapPost("/financial-statements/balance-sheet/periods/close", async (
            CloseBalanceSheetPeriodRequest request,
            ITreasuryService service,
            CancellationToken ct) =>
        {
            var result = await service.CloseBalanceSheetPeriodAsync(request, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(result.Error);
        }).RequireAuthorization();

        // 3. Balanza SAT (L676)
        group.MapGet("/financial-statements/sat-trial-balance", async (
            int companyId,
            int fiscalYear,
            int monthNumber,
            string? satGroupingCode,
            string? accountType,
            ITreasuryService service,
            CancellationToken ct) =>
        {
            var req = new SatTrialBalanceFilterRequest(companyId, fiscalYear, monthNumber, satGroupingCode, accountType);
            var result = await service.GetSatTrialBalanceReportAsync(req, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(result.Error);
        }).RequireAuthorization();

        // 4. Catálogo Cuentas Bancarias (L677)
        group.MapGet("/bank-accounts/catalog", async (
            int companyId,
            int? bankId,
            string? status,
            string? search,
            ITreasuryService service,
            CancellationToken ct) =>
        {
            var req = new TreasuryBankAccountFilterRequest(companyId, bankId, status, search);
            var result = await service.GetTreasuryBankAccountsAsync(req, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(result.Error);
        }).RequireAuthorization();

        group.MapPost("/bank-accounts/catalog", async (
            CreateTreasuryBankAccountRequest request,
            ITreasuryService service,
            CancellationToken ct) =>
        {
            var result = await service.CreateTreasuryBankAccountAsync(request, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(result.Error);
        }).RequireAuthorization();

        group.MapPut("/bank-accounts/catalog/{id:int}", async (
            int id,
            UpdateTreasuryBankAccountRequest request,
            ITreasuryService service,
            CancellationToken ct) =>
        {
            var result = await service.UpdateTreasuryBankAccountAsync(id, request, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(result.Error);
        }).RequireAuthorization();

        // 5. Estados de Cuenta (L678)
        group.MapGet("/bank-statements/items", async (
            int companyId,
            string? bankAccountNumber,
            System.DateTime? startDate,
            System.DateTime? endDate,
            string? reference,
            ITreasuryService service,
            CancellationToken ct) =>
        {
            var req = new TreasuryBankStatementFilterRequest(companyId, bankAccountNumber, startDate, endDate, reference);
            var result = await service.GetTreasuryBankStatementsAsync(req, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(result.Error);
        }).RequireAuthorization();

        group.MapPost("/bank-statements/import", async (
            TreasuryImportBankStatementBatchRequest request,
            ITreasuryService service,
            CancellationToken ct) =>
        {
            var result = await service.ImportBankStatementAsync(request, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(result.Error);
        }).RequireAuthorization();

        // 6. Movimientos de Cuentas (L679)
        group.MapGet("/bank-transactions", async (
            int companyId,
            string? ownBankAccount,
            System.DateTime? startDate,
            System.DateTime? endDate,
            string? status,
            string? search,
            ITreasuryService service,
            CancellationToken ct) =>
        {
            var req = new TreasuryBankTransactionFilterRequest(companyId, ownBankAccount, startDate, endDate, status, search);
            var result = await service.GetTreasuryBankTransactionsAsync(req, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(result.Error);
        }).RequireAuthorization();

        group.MapPost("/bank-transactions", async (
            CreateTreasuryBankTransactionRequest request,
            ITreasuryService service,
            CancellationToken ct) =>
        {
            var result = await service.CreateTreasuryBankTransactionAsync(request, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(result.Error);
        }).RequireAuthorization();

        group.MapPost("/bank-transactions/conciliate", async (
            ConciliateBankTransactionRequest request,
            ITreasuryService service,
            CancellationToken ct) =>
        {
            var result = await service.ConciliateBankTransactionAsync(request, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(result.Error);
        }).RequireAuthorization();
    }
}
