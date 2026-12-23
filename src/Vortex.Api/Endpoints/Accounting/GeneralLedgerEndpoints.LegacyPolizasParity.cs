using System.Threading;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Routing;
using Vortex.Application.Features.GeneralLedger;

namespace Vortex.Api.Endpoints.Accounting;

public static partial class GeneralLedgerEndpoints
{
    private static void MapLegacyPolizasParity(RouteGroupBuilder generalLedgerGroup)
    {
        generalLedgerGroup.MapGet("/accounts/lookup/{accountCode}", async (
            string accountCode,
            int companyId,
            IGeneralLedgerService service,
            CancellationToken ct) =>
        {
            var result = await service.GetAccountByCodeLegacyAsync(companyId, accountCode, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.NotFound(new { error = result.Error });
        }).WithName("GeneralLedger_LookupAccountLegacy");

        generalLedgerGroup.MapPost("/entries/legacy-header", async (
            SaveJournalEntryHeaderLegacyRequest request,
            IGeneralLedgerService service,
            CancellationToken ct) =>
        {
            var result = await service.SaveOrGenerateFolioLegacyAsync(request, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(new { error = result.Error });
        }).WithName("GeneralLedger_SaveLegacyHeader");

        generalLedgerGroup.MapPost("/entries/{id:int}/lines", async (
            int id,
            AddOrUpdateJournalEntryLineLegacyRequest request,
            IGeneralLedgerService service,
            CancellationToken ct) =>
        {
            var result = await service.AddOrUpdateJournalLineLegacyAsync(request with { JournalEntryId = id }, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(new { error = result.Error });
        }).WithName("GeneralLedger_SaveLegacyLine");

        generalLedgerGroup.MapPost("/entries/{id:int}/vouchers", async (
            int id,
            AttachJournalEntryVoucherLegacyRequest request,
            IGeneralLedgerService service,
            CancellationToken ct) =>
        {
            var result = await service.AttachVoucherToJournalEntryLegacyAsync(request with { JournalEntryId = id }, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(new { error = result.Error });
        }).WithName("GeneralLedger_AttachVoucherLegacy");

        generalLedgerGroup.MapPost("/entries/{id:int}/legacy-apply", async (
            int id,
            int companyId,
            string? user,
            IGeneralLedgerService service,
            CancellationToken ct) =>
        {
            var result = await service.ApplyJournalEntryLegacyAsync(companyId, id, user ?? "SYSTEM", ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(new { error = result.Error });
        }).WithName("GeneralLedger_ApplyLegacy");

        generalLedgerGroup.MapPost("/entries/{id:int}/legacy-cancel", async (
            int id,
            CancelJournalEntryLegacyRequest request,
            IGeneralLedgerService service,
            CancellationToken ct) =>
        {
            var result = await service.CancelJournalEntryLegacyAsync(request with { JournalEntryId = id }, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(new { error = result.Error });
        }).WithName("GeneralLedger_CancelLegacy");

        generalLedgerGroup.MapPost("/entries/{id:int}/contra-entry", async (
            int id,
            GenerateNegativeContraEntryLegacyRequest request,
            IGeneralLedgerService service,
            CancellationToken ct) =>
        {
            var result = await service.GenerateNegativeContraEntryLegacyAsync(request with { SourceJournalEntryId = id }, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(new { error = result.Error });
        }).WithName("GeneralLedger_GenerateContraEntryLegacy");

        generalLedgerGroup.MapPost("/entries/{id:int}/clone", async (
            int id,
            CloneJournalEntryLegacyRequest request,
            IGeneralLedgerService service,
            CancellationToken ct) =>
        {
            var result = await service.CloneJournalEntryLegacyAsync(request with { SourceJournalEntryId = id }, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(new { error = result.Error });
        }).WithName("GeneralLedger_CloneLegacy");

        generalLedgerGroup.MapPost("/templates/{id:int}/generate", async (
            int id,
            GenerateFromTemplateLegacyRequest request,
            IGeneralLedgerService service,
            CancellationToken ct) =>
        {
            var result = await service.GenerateFromTemplateLegacyAsync(request with { TemplateJournalEntryId = id }, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(new { error = result.Error });
        }).WithName("GeneralLedger_GenerateFromTemplateLegacy");

        generalLedgerGroup.MapPost("/entries/{id:int}/reopen", async (
            int id,
            ReopenJournalEntryLegacyRequest request,
            IGeneralLedgerService service,
            CancellationToken ct) =>
        {
            var result = await service.ReopenAppliedJournalEntryLegacyAsync(request with { JournalEntryId = id }, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(new { error = result.Error });
        }).WithName("GeneralLedger_ReopenLegacy");

        generalLedgerGroup.MapGet("/entries/{id:int}/navigate", async (
            int id,
            int companyId,
            string? direction,
            IGeneralLedgerService service,
            CancellationToken ct) =>
        {
            var result = await service.NavigateJournalEntryLegacyAsync(companyId, id, direction ?? "next", ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.NotFound(new { error = result.Error });
        }).WithName("GeneralLedger_NavigateLegacy");
    }
}
