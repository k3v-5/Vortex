using System.Threading;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Routing;
using Vortex.Application.Dtos;
using Vortex.Application.Features.GeneralLedger;
using Vortex.Application.Interfaces;
using Vortex.Domain.Entities;

namespace Vortex.Api.Endpoints.Accounting;

public static partial class GeneralLedgerEndpoints
{
    public static IEndpointRouteBuilder MapGeneralLedgerEndpoints(this IEndpointRouteBuilder app)
    {
        var generalLedgerGroup = app.MapGroup("/api/v1/general-ledger").WithTags("General Ledger & Accounting");

        generalLedgerGroup.MapGet("/entries", async (int companyId, int? fiscalYear, int? fiscalMonth, JournalEntryType? entryType, IGeneralLedgerService service, CancellationToken ct) =>
        {
            var result = await service.GetJournalEntriesAsync(companyId, fiscalYear, fiscalMonth, entryType, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(result.Error);
        }).WithName("GeneralLedger_GetEntries");

        generalLedgerGroup.MapGet("/entries/{id:int}", async (int id, IGeneralLedgerService service, CancellationToken ct) =>
        {
            var result = await service.GetJournalEntryByIdAsync(id, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.NotFound(result.Error);
        }).WithName("GeneralLedger_GetEntryById");

        generalLedgerGroup.MapPost("/entries", async (CreateJournalEntryCommand cmd, IGeneralLedgerService service, CancellationToken ct) =>
        {
            var result = await service.CreateJournalEntryAsync(cmd, ct);
            return result.IsSuccess ? Results.Created($"/api/v1/general-ledger/entries/{result.Value.Summary.Id}", result.Value) : Results.BadRequest(result.Error);
        }).WithName("GeneralLedger_CreateEntry");

        generalLedgerGroup.MapPost("/entries/{id:int}/apply", async (int id, ApplyJournalEntryCommand cmd, IGeneralLedgerService service, CancellationToken ct) =>
        {
            if (id != cmd.JournalEntryId) cmd = cmd with { JournalEntryId = id };
            var result = await service.ApplyJournalEntryAsync(cmd, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(result.Error);
        }).WithName("GeneralLedger_ApplyEntry");

        generalLedgerGroup.MapPost("/entries/{id:int}/cancel", async (int id, CancelJournalEntryCommand cmd, IGeneralLedgerService service, CancellationToken ct) =>
        {
            if (id != cmd.JournalEntryId) cmd = cmd with { JournalEntryId = id };
            var result = await service.CancelJournalEntryAsync(cmd, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(result.Error);
        }).WithName("GeneralLedger_CancelEntry");

        generalLedgerGroup.MapGet("/accounts", async (int companyId, IGeneralLedgerService service, CancellationToken ct) =>
        {
            var result = await service.GetAccountingAccountsAsync(companyId, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(result.Error);
        }).WithName("GeneralLedger_GetAccounts");

        generalLedgerGroup.MapPost("/accounts", async (CreateAccountingAccountCommand cmd, IGeneralLedgerService service, CancellationToken ct) =>
        {
            var result = await service.CreateAccountingAccountAsync(cmd, ct);
            return result.IsSuccess ? Results.Created($"/api/v1/general-ledger/accounts/{result.Value.Id}", result.Value) : Results.BadRequest(result.Error);
        }).WithName("GeneralLedger_CreateAccount");

        generalLedgerGroup.MapGet("/periods", async (int companyId, int? fiscalYear, IGeneralLedgerService service, CancellationToken ct) =>
        {
            var result = await service.GetAccountingPeriodsAsync(companyId, fiscalYear, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(result.Error);
        }).WithName("GeneralLedger_GetPeriods");

        generalLedgerGroup.MapPost("/periods/locks", async (UpdatePeriodStatusAndLocksCommand cmd, IGeneralLedgerService service, CancellationToken ct) =>
        {
            var result = await service.UpdatePeriodStatusAndLocksAsync(cmd, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(result.Error);
        }).WithName("GeneralLedger_UpdatePeriodLocks");

        generalLedgerGroup.MapGet("/trial-balance", async (int companyId, int fiscalYear, int fiscalMonth, IGeneralLedgerService service, CancellationToken ct) =>
        {
            var result = await service.GetTrialBalanceAsync(companyId, fiscalYear, fiscalMonth, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(result.Error);
        }).WithName("GeneralLedger_GetTrialBalance");

        generalLedgerGroup.MapGet("/diot", async (int companyId, int fiscalYear, int fiscalMonth, IGeneralLedgerService service, CancellationToken ct) =>
        {
            var result = await service.GetDiotRecordsAsync(companyId, fiscalYear, fiscalMonth, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(result.Error);
        }).WithName("GeneralLedger_GetDiotRecords");

        generalLedgerGroup.MapPost("/diot/layout", async (GenerateDiotLayoutCommand cmd, IGeneralLedgerService service, CancellationToken ct) =>
        {
            var result = await service.GenerateDiotLayoutAsync(cmd, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(result.Error);
        }).WithName("GeneralLedger_GenerateDiotLayout");

        generalLedgerGroup.MapGet("/stats", async (int companyId, IGeneralLedgerService service, CancellationToken ct) =>
        {
            var result = await service.GetGeneralLedgerStatsAsync(companyId, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(result.Error);
        }).WithName("GeneralLedger_GetStats");

        MapLegacyPolizasParity(generalLedgerGroup);
        MapD0189PeriodsLegacyParity(generalLedgerGroup);
        MapD01121AccountingPeriodsAdminLegacyParity(generalLedgerGroup);
        MapD01200DiotSatReportLegacyParity(generalLedgerGroup);
        MapD01204PoliciesAndDailyLedgerLegacyParity(generalLedgerGroup);
        MapWave02DiotPreliminaryLegacyParity(generalLedgerGroup);
        MapWave04AccountMovementsEndpoints(generalLedgerGroup);
        MapWave07AccountingPickEndpoints(generalLedgerGroup);
        MapWave08GeneralLedgerPickEndpoints(generalLedgerGroup);
        MapWave09GeneralLedgerPickEndpoints(generalLedgerGroup);
        MapWave10GeneralLedgerPickEndpoints(generalLedgerGroup);
        MapWave15GeneralLedgerOtherEndpoints(generalLedgerGroup);
        MapWave17GeneralLedgerOtherEndpoints(generalLedgerGroup);

        return app;
    }
}
