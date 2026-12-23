using System.Linq;
using System.Threading;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Routing;
using Vortex.Application.Features.CommercialAgreements.Dtos;
using Vortex.Application.Features.CommercialAgreements.Services;
using Vortex.Application.Features.CommercialAgreements.Validators;

namespace Vortex.Api.Endpoints.Commercial;

public static partial class FreightCommercialAgreementsEndpoints
{
    private static void MapOrderClassificationsParityEndpoints(RouteGroupBuilder group)
    {
        group.MapGet("/order-classifications/{id:int}", async (
            int id,
            IFreightCommercialService service,
            CancellationToken ct) =>
        {
            var result = await service.GetOrderClassificationByIdAsync(id, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.NotFound(new { error = result.Error });
        }).WithName("FreightCommercial_GetOrderClassificationById");

        group.MapPost("/order-classifications", async (
            [FromBody] SaveOrderClassificationRequest request,
            IFreightCommercialService service,
            CancellationToken ct) =>
        {
            var validator = new SaveOrderClassificationRequestValidator();
            var validation = await validator.ValidateAsync(request, ct);
            if (!validation.IsValid)
                return Results.BadRequest(new { errors = validation.Errors.Select(e => e.ErrorMessage) });

            var result = await service.SaveOrderClassificationAsync(request, ct);
            return result.IsSuccess
                ? Results.Ok(result.Value)
                : Results.BadRequest(new { error = result.Error });
        }).WithName("FreightCommercial_SaveOrderClassification");

        group.MapDelete("/order-classifications/{id:int}", async (
            int id,
            [FromQuery] string? user,
            IFreightCommercialService service,
            CancellationToken ct) =>
        {
            var result = await service.DeleteOrderClassificationAsync(id, user, ct);
            return result.IsSuccess
                ? Results.Ok(new { message = result.Value })
                : Results.BadRequest(new { error = result.Error });
        }).WithName("FreightCommercial_DeleteOrderClassification");
    }
}
