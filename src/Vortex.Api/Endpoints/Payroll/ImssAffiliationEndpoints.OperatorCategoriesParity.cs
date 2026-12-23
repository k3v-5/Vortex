using System.Linq;
using System.Threading;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Routing;
using Vortex.Application.Features.ImssAffiliation.DTOs;
using Vortex.Application.Features.ImssAffiliation.Services;
using Vortex.Application.Features.ImssAffiliation.Validators;

namespace Vortex.Api.Endpoints.Payroll;

public static partial class ImssAffiliationEndpoints
{
    private static void MapOperatorCategoriesParityEndpoints(RouteGroupBuilder group)
    {
        group.MapGet("/operator-categories/{id:int}", async (
            int id,
            IImssAffiliationService service,
            CancellationToken ct) =>
        {
            var result = await service.GetOperatorClassificationByIdAsync(id, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.NotFound(new { error = result.Error });
        }).WithName("ImssAffiliation_GetOperatorCategoryById");

        group.MapPost("/operator-categories", async (
            [FromBody] SaveLegacyOperatorClassificationRequest request,
            IImssAffiliationService service,
            CancellationToken ct) =>
        {
            var validator = new SaveLegacyOperatorClassificationRequestValidator();
            var validation = await validator.ValidateAsync(request, ct);
            if (!validation.IsValid)
                return Results.BadRequest(new { errors = validation.Errors.Select(e => e.ErrorMessage) });

            var result = await service.SaveLegacyOperatorClassificationAsync(request, ct);
            return result.IsSuccess
                ? Results.Ok(result.Value)
                : Results.BadRequest(new { error = result.Error });
        }).WithName("ImssAffiliation_SaveOperatorCategory");

        group.MapDelete("/operator-categories/{id:int}", async (
            int id,
            [FromQuery] string? user,
            IImssAffiliationService service,
            CancellationToken ct) =>
        {
            var result = await service.DeleteLegacyOperatorClassificationAsync(id, user, ct);
            return result.IsSuccess
                ? Results.Ok(new { message = result.Value })
                : Results.BadRequest(new { error = result.Error });
        }).WithName("ImssAffiliation_DeleteOperatorCategory");
    }
}
