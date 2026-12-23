using System;
using System.Linq;
using System.Threading;
using FluentValidation;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Routing;
using Vortex.Application.Dtos;
using Vortex.Application.Features.Treasury.Services;

namespace Vortex.Api.Endpoints.Treasury;

public static partial class TreasuryEndpoints
{
    private static void MapSubLotD01153AuxiliaryAndVoucherOriginLegacyParity(RouteGroupBuilder group)
    {
        group.MapGet("/auxiliary-ledger-detail", async (
            [FromQuery] int companyId,
            [FromQuery] string? startAccount,
            [FromQuery] string? endAccount,
            [FromQuery] DateTime? startDateUtc,
            [FromQuery] DateTime? endDateUtc,
            [FromQuery] string? beneficiary,
            [FromQuery] string? reference,
            [FromQuery] string? concept,
            [FromQuery] string? policyNumber,
            [FromQuery] string? policyType,
            [FromQuery] string? policyStatus,
            [FromQuery] string? originSystem,
            [FromQuery] string? sortBy,
            [FromQuery] bool sortDescending,
            ITreasuryService service,
            CancellationToken ct) =>
        {
            var result = await service.QueryAuxiliaryLedgerDetailLegacyAsync(
                companyId, startAccount, endAccount, startDateUtc, endDateUtc, beneficiary,
                reference, concept, policyNumber, policyType, policyStatus, originSystem,
                sortBy, sortDescending, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(new { error = result.Error });
        }).RequireAuthorization().WithName("Treasury_QueryAuxiliaryLedgerDetailLegacy");

        group.MapPost("/auxiliary-ledger-detail", async (
            [FromBody] UpsertAuxiliaryAccountingLedgerEntryLegacyRequest request,
            IValidator<UpsertAuxiliaryAccountingLedgerEntryLegacyRequest> validator,
            ITreasuryService service,
            CancellationToken ct) =>
        {
            var val = await validator.ValidateAsync(request, ct);
            if (!val.IsValid)
                return Results.BadRequest(new { errors = val.Errors.Select(e => e.ErrorMessage) });

            var result = await service.UpsertAuxiliaryLedgerEntryLegacyAsync(request, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(new { error = result.Error });
        }).RequireAuthorization().WithName("Treasury_UpsertAuxiliaryLedgerEntryLegacy");

        group.MapGet("/auxiliary-ledger-detail/lookup-account", async (
            [FromQuery] int companyId,
            [FromQuery] string criteria,
            ITreasuryService service,
            CancellationToken ct) =>
        {
            var result = await service.SearchAuxiliaryAccountsLegacyAsync(companyId, criteria, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(new { error = result.Error });
        }).RequireAuthorization().WithName("Treasury_SearchAuxiliaryAccountsLegacy");

        group.MapGet("/voucher-origin-detail", async (
            [FromQuery] int companyId,
            [FromQuery] string originSystem,
            [FromQuery] int? referenceId,
            [FromQuery] int? depositId,
            ITreasuryService service,
            CancellationToken ct) =>
        {
            var result = await service.QueryVoucherOriginDetailLegacyAsync(companyId, originSystem, referenceId, depositId, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(new { error = result.Error });
        }).RequireAuthorization().WithName("Treasury_QueryVoucherOriginDetailLegacy");

        group.MapPost("/voucher-origin-detail", async (
            [FromBody] UpsertVoucherOriginDrilldownLegacyRequest request,
            IValidator<UpsertVoucherOriginDrilldownLegacyRequest> validator,
            ITreasuryService service,
            CancellationToken ct) =>
        {
            var val = await validator.ValidateAsync(request, ct);
            if (!val.IsValid)
                return Results.BadRequest(new { errors = val.Errors.Select(e => e.ErrorMessage) });

            var result = await service.UpsertVoucherOriginDetailLegacyAsync(request, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(new { error = result.Error });
        }).RequireAuthorization().WithName("Treasury_UpsertVoucherOriginDetailLegacy");
    }
}
