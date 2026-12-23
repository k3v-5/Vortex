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
    private static void MapSubLotD01136FuelDieselLegacyParity(RouteGroupBuilder group)
    {
        // L700: brwcargasdiesel.aspx
        group.MapGet("/fuel/dispatches", async (
            [FromQuery] int companyId,
            [FromQuery] string? unitCode,
            [FromQuery] string? status,
            ITreasuryService service,
            CancellationToken ct) =>
        {
            var result = await service.GetFuelDieselDispatchesAsync(companyId, unitCode, status, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(new { error = result.Error });
        })
        .WithName("Treasury_GetFuelDieselDispatches")
        .RequireAuthorization();

        group.MapPost("/fuel/dispatches", async (
            [FromBody] SaveFuelDieselDispatchLegacyRequest request,
            IValidator<SaveFuelDieselDispatchLegacyRequest> validator,
            ITreasuryService service,
            CancellationToken ct) =>
        {
            var val = await validator.ValidateAsync(request, ct);
            if (!val.IsValid)
                return Results.ValidationProblem(val.ToDictionary());

            var result = await service.SaveFuelDieselDispatchAsync(request, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(new { error = result.Error });
        })
        .WithName("Treasury_SaveFuelDieselDispatch")
        .RequireAuthorization();

        group.MapPost("/fuel/dispatches/cancel", async (
            [FromBody] CancelFuelDieselDispatchLegacyRequest request,
            IValidator<CancelFuelDieselDispatchLegacyRequest> validator,
            ITreasuryService service,
            CancellationToken ct) =>
        {
            var val = await validator.ValidateAsync(request, ct);
            if (!val.IsValid)
                return Results.ValidationProblem(val.ToDictionary());

            var result = await service.CancelFuelDieselDispatchAsync(request, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(new { error = result.Error });
        })
        .WithName("Treasury_CancelFuelDieselDispatch")
        .RequireAuthorization();

        // L701: brwCargasDieselALiquidar.aspx
        group.MapGet("/fuel/settlement-pending", async (
            [FromQuery] int companyId,
            [FromQuery] string? unitCode,
            [FromQuery] string? settlementStatus,
            ITreasuryService service,
            CancellationToken ct) =>
        {
            var result = await service.GetFuelDieselSettlementPendingListAsync(companyId, unitCode, settlementStatus, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(new { error = result.Error });
        })
        .WithName("Treasury_GetFuelDieselSettlementPendingList")
        .RequireAuthorization();

        group.MapPost("/fuel/settlement-pending/batch", async (
            [FromBody] ExecuteFuelDieselSettlementBatchLegacyRequest request,
            IValidator<ExecuteFuelDieselSettlementBatchLegacyRequest> validator,
            ITreasuryService service,
            CancellationToken ct) =>
        {
            var val = await validator.ValidateAsync(request, ct);
            if (!val.IsValid)
                return Results.ValidationProblem(val.ToDictionary());

            var result = await service.ExecuteFuelDieselSettlementBatchAsync(request, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(new { error = result.Error });
        })
        .WithName("Treasury_ExecuteFuelDieselSettlementBatch")
        .RequireAuthorization();

        // L702: brwCargasDieselMaster.aspx
        group.MapGet("/fuel/master-records", async (
            [FromQuery] int companyId,
            [FromQuery] string? unitCode,
            [FromQuery] string? syncStatus,
            ITreasuryService service,
            CancellationToken ct) =>
        {
            var result = await service.GetFuelDieselMasterListAsync(companyId, unitCode, syncStatus, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(new { error = result.Error });
        })
        .WithName("Treasury_GetFuelDieselMasterList")
        .RequireAuthorization();

        group.MapPost("/fuel/master-records", async (
            [FromBody] SaveFuelDieselMasterLegacyRequest request,
            IValidator<SaveFuelDieselMasterLegacyRequest> validator,
            ITreasuryService service,
            CancellationToken ct) =>
        {
            var val = await validator.ValidateAsync(request, ct);
            if (!val.IsValid)
                return Results.ValidationProblem(val.ToDictionary());

            var result = await service.SaveFuelDieselMasterAsync(request, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(new { error = result.Error });
        })
        .WithName("Treasury_SaveFuelDieselMaster")
        .RequireAuthorization();

        group.MapPost("/fuel/master-records/delete", async (
            [FromBody] DeleteFuelDieselMasterLegacyRequest request,
            IValidator<DeleteFuelDieselMasterLegacyRequest> validator,
            ITreasuryService service,
            CancellationToken ct) =>
        {
            var val = await validator.ValidateAsync(request, ct);
            if (!val.IsValid)
                return Results.ValidationProblem(val.ToDictionary());

            var result = await service.DeleteFuelDieselMasterAsync(request, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(new { error = result.Error });
        })
        .WithName("Treasury_DeleteFuelDieselMaster")
        .RequireAuthorization();
    }
}
