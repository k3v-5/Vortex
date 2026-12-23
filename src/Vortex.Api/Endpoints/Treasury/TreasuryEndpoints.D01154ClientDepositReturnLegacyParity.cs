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
    private static void MapSubLotD01154ClientDepositReturnLegacyParity(RouteGroupBuilder group)
    {
        group.MapGet("/deposit-returns", async (
            [FromQuery] int companyId,
            [FromQuery] DateTime? startDateUtc,
            [FromQuery] DateTime? endDateUtc,
            [FromQuery] string? clientName,
            [FromQuery] string? status,
            ITreasuryService service,
            CancellationToken ct) =>
        {
            var result = await service.ListClientDepositReturnsLegacyAsync(companyId, startDateUtc, endDateUtc, clientName, status, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(new { error = result.Error });
        }).RequireAuthorization().WithName("Treasury_ListClientDepositReturnsLegacy");

        group.MapPost("/deposit-returns", async (
            [FromBody] UpsertClientDepositReturnLegacyRequest request,
            IValidator<UpsertClientDepositReturnLegacyRequest> validator,
            ITreasuryService service,
            CancellationToken ct) =>
        {
            var val = await validator.ValidateAsync(request, ct);
            if (!val.IsValid)
                return Results.BadRequest(new { errors = val.Errors.Select(e => e.ErrorMessage) });

            var result = await service.UpsertClientDepositReturnLegacyAsync(request, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(new { error = result.Error });
        }).RequireAuthorization().WithName("Treasury_UpsertClientDepositReturnLegacy");

        group.MapPost("/deposit-returns/cancel", async (
            [FromBody] CancelClientDepositReturnsLegacyRequest request,
            IValidator<CancelClientDepositReturnsLegacyRequest> validator,
            ITreasuryService service,
            CancellationToken ct) =>
        {
            var val = await validator.ValidateAsync(request, ct);
            if (!val.IsValid)
                return Results.BadRequest(new { errors = val.Errors.Select(e => e.ErrorMessage) });

            var result = await service.CancelClientDepositReturnsLegacyAsync(request, ct);
            return result.IsSuccess ? Results.Ok(new { cancelledCount = result.Value }) : Results.BadRequest(new { error = result.Error });
        }).RequireAuthorization().WithName("Treasury_CancelClientDepositReturnsLegacy");

        group.MapPost("/deposit-returns/uncancel", async (
            [FromBody] UncancelClientDepositReturnsLegacyRequest request,
            ITreasuryService service,
            CancellationToken ct) =>
        {
            var result = await service.UncancelClientDepositReturnsLegacyAsync(request, ct);
            return result.IsSuccess ? Results.Ok(new { uncancelledCount = result.Value }) : Results.BadRequest(new { error = result.Error });
        }).RequireAuthorization().WithName("Treasury_UncancelClientDepositReturnsLegacy");
    }
}
