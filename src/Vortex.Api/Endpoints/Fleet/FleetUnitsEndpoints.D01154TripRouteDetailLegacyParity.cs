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
    private static void MapD01154TripRouteDetailLegacyParity(RouteGroupBuilder group)
    {
        group.MapGet("/trip-route-detail", async (
            [FromQuery] int companyId,
            [FromQuery] int bitacoraId,
            IFleetMasterService service,
            CancellationToken ct) =>
        {
            var result = await service.QueryTripRouteDetailLegacyAsync(companyId, bitacoraId, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(new { error = result.Error });
        }).RequireAuthorization().WithName("Fleet_QueryTripRouteDetailLegacy");

        group.MapPost("/trip-route-detail", async (
            [FromBody] UpsertTripRouteDetailLegacyRequest request,
            IValidator<UpsertTripRouteDetailLegacyRequest> validator,
            IFleetMasterService service,
            CancellationToken ct) =>
        {
            var val = await validator.ValidateAsync(request, ct);
            if (!val.IsValid)
                return Results.BadRequest(new { errors = val.Errors.Select(e => e.ErrorMessage) });

            var result = await service.UpsertTripRouteDetailLegacyAsync(request, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(new { error = result.Error });
        }).RequireAuthorization().WithName("Fleet_UpsertTripRouteDetailLegacy");
    }
}
