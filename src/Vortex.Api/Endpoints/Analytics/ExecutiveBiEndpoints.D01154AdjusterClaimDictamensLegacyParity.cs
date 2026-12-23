using System.Linq;
using System.Threading;
using FluentValidation;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Routing;
using Vortex.Application.Dtos;
using Vortex.Application.Interfaces;

namespace Vortex.Api.Endpoints.Analytics;

public static partial class ExecutiveBiEndpoints
{
    private static void MapD01154AdjusterClaimDictamensLegacyParity(RouteGroupBuilder group)
    {
        group.MapGet("/adjuster-claim-dictamens", async (
            [FromQuery] int companyId,
            [FromQuery] string? claimFolio,
            [FromQuery] string? adjusterName,
            [FromQuery] string? status,
            IExecutiveBiService service,
            CancellationToken ct) =>
        {
            var result = await service.ListInsuranceAdjusterDictamensLegacyAsync(companyId, claimFolio, adjusterName, status, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(new { error = result.Error });
        }).RequireAuthorization().WithName("ExecutiveBi_ListInsuranceAdjusterDictamensLegacy");

        group.MapPost("/adjuster-claim-dictamens", async (
            [FromBody] UpsertInsuranceAdjusterDictamenLegacyRequest request,
            IValidator<UpsertInsuranceAdjusterDictamenLegacyRequest> validator,
            IExecutiveBiService service,
            CancellationToken ct) =>
        {
            var val = await validator.ValidateAsync(request, ct);
            if (!val.IsValid)
                return Results.BadRequest(new { errors = val.Errors.Select(e => e.ErrorMessage) });

            var result = await service.UpsertInsuranceAdjusterDictamenLegacyAsync(request, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(new { error = result.Error });
        }).RequireAuthorization().WithName("ExecutiveBi_UpsertInsuranceAdjusterDictamenLegacy");
    }
}
