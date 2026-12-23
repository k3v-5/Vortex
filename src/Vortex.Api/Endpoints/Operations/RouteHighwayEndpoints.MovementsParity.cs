using System.Linq;
using System.Threading;
using FluentValidation;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Routing;
using Vortex.Application.Features.RouteHighway.Dtos;
using Vortex.Application.Features.RouteHighway.Services;
using Vortex.Application.Tenancy;

namespace Vortex.Api.Endpoints.Operations;

public static partial class RouteHighwayEndpoints
{
    private static void MapMovementClassificationsLegacyParity(RouteGroupBuilder routeHighwayGroup)
    {
        routeHighwayGroup.MapGet("/movement-classifications/{id:int}", async (
            int id,
            IRouteHighwayService service,
            CancellationToken ct) =>
        {
            var result = await service.GetLegacyMovementClassificationByIdAsync(id, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.NotFound(new { error = result.Error });
        }).WithName("RouteHighway_GetLegacyMovementClassificationById");

        routeHighwayGroup.MapPost("/movement-classifications/legacy-save", async (
            [FromBody] SaveLegacySegmentMovementClassificationRequest request,
            IValidator<SaveLegacySegmentMovementClassificationRequest> validator,
            ITenantContext tenantContext,
            IRouteHighwayService service,
            CancellationToken ct) =>
        {
            var validation = await validator.ValidateAsync(request, ct);
            if (!validation.IsValid)
                return Results.BadRequest(new { errors = validation.Errors.Select(e => e.ErrorMessage) });

            var user = tenantContext.CurrentUser ?? request.User ?? "SYSTEM";
            var result = await service.SaveLegacyMovementClassificationAsync(request, user, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(new { error = result.Error });
        }).WithName("RouteHighway_SaveLegacyMovementClassification");

        routeHighwayGroup.MapDelete("/movement-classifications/{id:int}/legacy-delete", async (
            int id,
            ITenantContext tenantContext,
            IRouteHighwayService service,
            CancellationToken ct) =>
        {
            var result = await service.DeleteLegacyMovementClassificationAsync(
                id,
                tenantContext.CurrentUser ?? "SYSTEM",
                ct);
            return result.IsSuccess ? Results.Ok(new { message = result.Value }) : Results.BadRequest(new { error = result.Error });
        }).WithName("RouteHighway_DeleteLegacyMovementClassification");
    }
}
