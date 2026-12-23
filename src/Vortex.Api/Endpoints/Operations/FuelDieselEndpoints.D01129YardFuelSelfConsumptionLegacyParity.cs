using System.Threading;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Routing;
using Vortex.Application.Dtos;
using Vortex.Application.Features.FuelDiesel.Services;

namespace Vortex.Api.Endpoints.Operations;

public static partial class FuelDieselEndpoints
{
    private static void MapD01129YardFuelSelfConsumptionEndpoints(RouteGroupBuilder group)
    {
        // ==========================================
        // 4. Yard Fuel Self-Consumption (brwAutorizarCargaAutoConsumo.aspx / L659)
        // ==========================================
        group.MapGet("/self-consumption/authorizations/search", async (
            [AsParameters] YardFuelSelfConsumptionSearchRequest request,
            IFuelDieselService service,
            CancellationToken ct) =>
        {
            var result = await service.SearchYardFuelSelfConsumptionRecordsAsync(request, ct);
            return Results.Ok(result);
        })
        .WithName("FuelDiesel_SearchYardFuelSelfConsumptionAuthorizations")
        .RequireAuthorization();

        group.MapPost("/self-consumption/authorizations/authorize", async (
            [FromBody] AuthorizeYardFuelSelfConsumptionRequest request,
            IFuelDieselService service,
            CancellationToken ct) =>
        {
            var result = await service.AuthorizeYardFuelSelfConsumptionAsync(request, ct);
            return result.IsSuccess ? Results.Ok(new { success = true }) : Results.BadRequest(new { error = result.Error });
        })
        .WithName("FuelDiesel_AuthorizeYardFuelSelfConsumption")
        .RequireAuthorization();

        group.MapPost("/self-consumption/authorizations/batch-authorize", async (
            [FromBody] BatchAuthorizeYardFuelSelfConsumptionRequest request,
            IFuelDieselService service,
            CancellationToken ct) =>
        {
            var result = await service.BatchAuthorizeYardFuelSelfConsumptionAsync(request, ct);
            return result.IsSuccess ? Results.Ok(new { authorizedCount = result.Value }) : Results.BadRequest(new { error = result.Error });
        })
        .WithName("FuelDiesel_BatchAuthorizeYardFuelSelfConsumption")
        .RequireAuthorization();

        group.MapPost("/self-consumption/authorizations/deauthorize", async (
            [FromBody] DeauthorizeYardFuelSelfConsumptionRequest request,
            IFuelDieselService service,
            CancellationToken ct) =>
        {
            var result = await service.DeauthorizeYardFuelSelfConsumptionAsync(request, ct);
            return result.IsSuccess ? Results.Ok(new { success = true }) : Results.BadRequest(new { error = result.Error });
        })
        .WithName("FuelDiesel_DeauthorizeYardFuelSelfConsumption")
        .RequireAuthorization();

        group.MapPost("/self-consumption/authorizations/delete", async (
            [FromBody] DeleteYardFuelSelfConsumptionRequest request,
            IFuelDieselService service,
            CancellationToken ct) =>
        {
            var result = await service.DeleteYardFuelSelfConsumptionAsync(request, ct);
            return result.IsSuccess ? Results.Ok(new { success = true }) : Results.BadRequest(new { error = result.Error });
        })
        .WithName("FuelDiesel_DeleteYardFuelSelfConsumption")
        .RequireAuthorization();
    }
}
