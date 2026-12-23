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
    private static void MapD01137TollBoothExpenseAuthLegacyParity(RouteGroupBuilder group)
    {
        // L705: brwCasetasAutorizar.aspx
        group.MapGet("/toll-booth-expense-authorizations", async (
            [FromQuery] int companyId,
            [FromQuery] int? tripLogId,
            [FromQuery] string? authorizationStatus,
            IFleetMasterService service,
            CancellationToken ct) =>
        {
            var result = await service.GetTollBoothExpenseAuthorizationsAsync(companyId, tripLogId, authorizationStatus, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(new { error = result.Error });
        })
        .WithName("FleetUnits_GetTollBoothExpenseAuthorizations")
        .RequireAuthorization();

        group.MapPost("/toll-booth-expense-authorizations/ticket-folio", async (
            [FromBody] SaveTollBoothTicketFolioLegacyRequest request,
            IValidator<SaveTollBoothTicketFolioLegacyRequest> validator,
            IFleetMasterService service,
            CancellationToken ct) =>
        {
            var val = await validator.ValidateAsync(request, ct);
            if (!val.IsValid)
                return Results.ValidationProblem(val.ToDictionary());

            var result = await service.SaveTollBoothTicketFolioAsync(request, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(new { error = result.Error });
        })
        .WithName("FleetUnits_SaveTollBoothTicketFolio")
        .RequireAuthorization();

        group.MapPost("/toll-booth-expense-authorizations/request-auth", async (
            [FromBody] RequestTollBoothAuthorizationLegacyRequest request,
            IValidator<RequestTollBoothAuthorizationLegacyRequest> validator,
            IFleetMasterService service,
            CancellationToken ct) =>
        {
            var val = await validator.ValidateAsync(request, ct);
            if (!val.IsValid)
                return Results.ValidationProblem(val.ToDictionary());

            var result = await service.RequestTollBoothAuthorizationAsync(request, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(new { error = result.Error });
        })
        .WithName("FleetUnits_RequestTollBoothAuthorization")
        .RequireAuthorization();
    }
}
