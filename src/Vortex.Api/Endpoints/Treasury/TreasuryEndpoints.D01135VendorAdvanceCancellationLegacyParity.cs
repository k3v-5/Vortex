// —————————————————————————————————————————————————————————————————————————————
// <copyright file="TreasuryEndpoints.D01135VendorAdvanceCancellationLegacyParity.cs" company="Vortex">
// Copyright (c) Vortex. All rights reserved.
// </copyright>
// —————————————————————————————————————————————————————————————————————————————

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
    private static void MapSubLotD01135VendorAdvanceCancellationLegacyParity(RouteGroupBuilder group)
    {
        // L695: brwCancelacionAnticiposProveedor.aspx
        group.MapGet("/vendor-advances/cancellations", async (
            [AsParameters] VendorAdvanceCancellationFilterRequest request,
            IValidator<VendorAdvanceCancellationFilterRequest> validator,
            ITreasuryService service,
            CancellationToken ct) =>
        {
            var val = await validator.ValidateAsync(request, ct);
            if (!val.IsValid)
                return Results.ValidationProblem(val.ToDictionary());

            var result = await service.GetVendorAdvanceCancellationsAsync(request, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(new { error = result.Error });
        })
        .WithName("Treasury_GetVendorAdvanceCancellations")
        .RequireAuthorization();

        group.MapPost("/vendor-advances/cancellations/cancel", async (
            [FromBody] CancelVendorAdvanceRequest request,
            IValidator<CancelVendorAdvanceRequest> validator,
            ITreasuryService service,
            CancellationToken ct) =>
        {
            var val = await validator.ValidateAsync(request, ct);
            if (!val.IsValid)
                return Results.ValidationProblem(val.ToDictionary());

            var result = await service.CancelVendorAdvanceAsync(request, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(new { error = result.Error });
        })
        .WithName("Treasury_CancelVendorAdvance")
        .RequireAuthorization();

        group.MapPost("/vendor-advances/cancellations/uncancel", async (
            [FromBody] UncancelVendorAdvanceRequest request,
            IValidator<UncancelVendorAdvanceRequest> validator,
            ITreasuryService service,
            CancellationToken ct) =>
        {
            var val = await validator.ValidateAsync(request, ct);
            if (!val.IsValid)
                return Results.ValidationProblem(val.ToDictionary());

            var result = await service.UncancelVendorAdvanceAsync(request, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(new { error = result.Error });
        })
        .WithName("Treasury_UncancelVendorAdvance")
        .RequireAuthorization();

        // L696: brwCancelacionAnticiposProveedor_v2.aspx
        group.MapGet("/vendor-advances/balance-adjustments", async (
            [AsParameters] VendorAdvanceBalanceAdjustmentFilterRequest request,
            IValidator<VendorAdvanceBalanceAdjustmentFilterRequest> validator,
            ITreasuryService service,
            CancellationToken ct) =>
        {
            var val = await validator.ValidateAsync(request, ct);
            if (!val.IsValid)
                return Results.ValidationProblem(val.ToDictionary());

            var result = await service.GetVendorAdvanceBalanceAdjustmentsAsync(request, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(new { error = result.Error });
        })
        .WithName("Treasury_GetVendorAdvanceBalanceAdjustments")
        .RequireAuthorization();

        group.MapPost("/vendor-advances/balance-adjustments/adjust", async (
            [FromBody] AdjustVendorAdvanceBalanceRequest request,
            IValidator<AdjustVendorAdvanceBalanceRequest> validator,
            ITreasuryService service,
            CancellationToken ct) =>
        {
            var val = await validator.ValidateAsync(request, ct);
            if (!val.IsValid)
                return Results.ValidationProblem(val.ToDictionary());

            var result = await service.AdjustVendorAdvanceBalanceAsync(request, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(new { error = result.Error });
        })
        .WithName("Treasury_AdjustVendorAdvanceBalance")
        .RequireAuthorization();
    }
}
