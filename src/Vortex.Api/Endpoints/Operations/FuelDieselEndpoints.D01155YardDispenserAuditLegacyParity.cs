using System;
using System.Linq;
using System.Threading;
using FluentValidation;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Routing;
using Vortex.Application.Dtos;
using Vortex.Application.Features.FuelDiesel.Services;

namespace Vortex.Api.Endpoints.Operations;

public static partial class FuelDieselEndpoints
{
    private static void MapD01155YardDispenserAuditLegacyParity(RouteGroupBuilder group)
    {
        group.MapGet("/yard-dispensers/audits", async (
            [FromQuery] int companyId,
            [FromQuery] string? tankCode,
            [FromQuery] string? dispenserHoseCode,
            [FromQuery] string? economicNumber,
            [FromQuery] string? efficiencyStatus,
            [FromQuery] DateTime? startDateUtc,
            [FromQuery] DateTime? endDateUtc,
            IFuelDieselService service,
            CancellationToken ct) =>
        {
            var result = await service.QueryYardFuelDispenserAuditsLegacyAsync(
                companyId, tankCode, dispenserHoseCode, economicNumber, efficiencyStatus, startDateUtc, endDateUtc, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(new { error = result.Error });
        }).RequireAuthorization().WithName("FuelDiesel_QueryYardDispenserAuditsLegacy");

        group.MapPost("/yard-dispensers/audits", async (
            [FromBody] RegisterYardFuelDispenserAuditLegacyRequest request,
            IValidator<RegisterYardFuelDispenserAuditLegacyRequest> validator,
            IFuelDieselService service,
            CancellationToken ct) =>
        {
            var val = await validator.ValidateAsync(request, ct);
            if (!val.IsValid)
                return Results.BadRequest(new { errors = val.Errors.Select(e => e.ErrorMessage) });

            var result = await service.RegisterYardFuelDispenserAuditLegacyAsync(request, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(new { error = result.Error });
        }).RequireAuthorization().WithName("FuelDiesel_RegisterYardDispenserAuditLegacy");
    }
}
