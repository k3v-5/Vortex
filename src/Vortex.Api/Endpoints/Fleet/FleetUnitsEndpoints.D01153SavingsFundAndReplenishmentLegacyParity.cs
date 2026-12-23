using System.Linq;
using System.Threading;
using FluentValidation;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Routing;
using Vortex.Application.Dtos;
using Vortex.Application.Features.FleetMaster.Services;

namespace Vortex.Api.Endpoints.Fleet;

public static partial class FleetUnitsEndpoints
{
    private static void MapD01153SavingsFundAndReplenishmentLegacyParity(RouteGroupBuilder group)
    {
        group.MapGet("/savings-fund-schedule", async (
            [FromQuery] int companyId,
            [FromQuery] string? employeeNumber,
            IFleetMasterService service,
            CancellationToken ct) =>
        {
            var result = await service.ListSavingsFundSchedulesLegacyAsync(companyId, employeeNumber, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(new { error = result.Error });
        }).RequireAuthorization().WithName("Fleet_ListSavingsFundSchedulesLegacy");

        group.MapPost("/savings-fund-schedule/preview", async (
            [FromBody] CalculateSavingsFundAmortizationLegacyRequest request,
            IValidator<CalculateSavingsFundAmortizationLegacyRequest> validator,
            IFleetMasterService service,
            CancellationToken ct) =>
        {
            var val = await validator.ValidateAsync(request, ct);
            if (!val.IsValid)
                return Results.BadRequest(new { errors = val.Errors.Select(e => e.ErrorMessage) });

            var result = await service.PreviewSavingsFundScheduleLegacyAsync(request, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(new { error = result.Error });
        }).RequireAuthorization().WithName("Fleet_PreviewSavingsFundScheduleLegacy");

        group.MapPost("/savings-fund-schedule", async (
            [FromBody] CalculateSavingsFundAmortizationLegacyRequest request,
            IValidator<CalculateSavingsFundAmortizationLegacyRequest> validator,
            IFleetMasterService service,
            CancellationToken ct) =>
        {
            var val = await validator.ValidateAsync(request, ct);
            if (!val.IsValid)
                return Results.BadRequest(new { errors = val.Errors.Select(e => e.ErrorMessage) });

            var result = await service.CreateSavingsFundScheduleLegacyAsync(request, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(new { error = result.Error });
        }).RequireAuthorization().WithName("Fleet_CreateSavingsFundScheduleLegacy");

        group.MapGet("/petty-cash-replenishments", async (
            [FromQuery] int companyId,
            [FromQuery] string replenishmentFolio,
            [FromQuery] bool excludeEliminated,
            IFleetMasterService service,
            CancellationToken ct) =>
        {
            var result = await service.QueryPettyCashReplenishmentDetailLegacyAsync(companyId, replenishmentFolio, excludeEliminated, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(new { error = result.Error });
        }).RequireAuthorization().WithName("Fleet_QueryPettyCashReplenishmentDetailLegacy");

        group.MapPost("/petty-cash-replenishments", async (
            [FromBody] UpsertPettyCashReplenishmentMovementLegacyRequest request,
            IValidator<UpsertPettyCashReplenishmentMovementLegacyRequest> validator,
            IFleetMasterService service,
            CancellationToken ct) =>
        {
            var val = await validator.ValidateAsync(request, ct);
            if (!val.IsValid)
                return Results.BadRequest(new { errors = val.Errors.Select(e => e.ErrorMessage) });

            var result = await service.UpsertPettyCashReplenishmentMovementLegacyAsync(request, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(new { error = result.Error });
        }).RequireAuthorization().WithName("Fleet_UpsertPettyCashReplenishmentMovementLegacy");
    }
}
