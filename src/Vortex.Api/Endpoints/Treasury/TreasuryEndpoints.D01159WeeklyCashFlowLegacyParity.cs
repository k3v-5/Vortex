using System.Linq;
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
    private static void MapSubLotD01159WeeklyCashFlowLegacyParity(RouteGroupBuilder group)
    {
        group.MapGet("/weekly-cash-flow-forecast", async (
            [FromQuery] int companyId,
            [FromQuery] string? filtro,
            [FromQuery] string? flowType,
            [FromQuery] string? certaintyLevel,
            [FromQuery] string? status,
            [FromQuery] int? weekYear,
            [FromQuery] int? weekNumber,
            ITreasuryService service,
            CancellationToken ct) =>
        {
            var result = await service.QueryWeeklyCashFlowForecastLegacyAsync(
                companyId, filtro, flowType, certaintyLevel, status, weekYear, weekNumber, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(new { error = result.Error });
        }).RequireAuthorization().WithName("Treasury_QueryWeeklyCashFlowForecastLegacy");

        group.MapPost("/weekly-cash-flow-forecast", async (
            [FromBody] UpsertWeeklyCashFlowForecastLegacyRequest request,
            IValidator<UpsertWeeklyCashFlowForecastLegacyRequest> validator,
            ITreasuryService service,
            CancellationToken ct) =>
        {
            var val = await validator.ValidateAsync(request, ct);
            if (!val.IsValid)
                return Results.BadRequest(new { error = string.Join("; ", val.Errors.Select(e => e.ErrorMessage)) });

            var result = await service.UpsertWeeklyCashFlowForecastLegacyAsync(request, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(new { error = result.Error });
        }).RequireAuthorization().WithName("Treasury_UpsertWeeklyCashFlowForecastLegacy");
    }
}
