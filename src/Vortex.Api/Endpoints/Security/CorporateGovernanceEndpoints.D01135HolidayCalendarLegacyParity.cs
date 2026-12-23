// —————————————————————————————————————————————————————————————————————————————
// <copyright file="CorporateGovernanceEndpoints.D01135HolidayCalendarLegacyParity.cs" company="Vortex">
// Copyright (c) Vortex. All rights reserved.
// </copyright>
// —————————————————————————————————————————————————————————————————————————————

using System.Threading;
using FluentValidation;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Routing;
using Vortex.Application.Dtos;
using Vortex.Application.Features.Governance.Services;

namespace Vortex.Api.Endpoints.Security;

public static partial class CorporateGovernanceEndpoints
{
    private static void MapD01135HolidayCalendarLegacyParity(RouteGroupBuilder group)
    {
        // L692: brwCalendarioDiasFestivos.aspx
        group.MapGet("/holiday-calendar", async (
            [AsParameters] HolidayCalendarFilterRequest request,
            IValidator<HolidayCalendarFilterRequest> validator,
            ICorporateGovernanceService service,
            CancellationToken ct) =>
        {
            var val = await validator.ValidateAsync(request, ct);
            if (!val.IsValid)
                return Results.ValidationProblem(val.ToDictionary());

            var result = await service.GetStatutoryHolidayCalendarAsync(request, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(new { error = result.Error });
        })
        .WithName("CorporateGovernance_GetStatutoryHolidayCalendar")
        .RequireAuthorization();

        group.MapPost("/holiday-calendar/days", async (
            [FromBody] SaveHolidayCalendarDayRequest request,
            IValidator<SaveHolidayCalendarDayRequest> validator,
            ICorporateGovernanceService service,
            CancellationToken ct) =>
        {
            var val = await validator.ValidateAsync(request, ct);
            if (!val.IsValid)
                return Results.ValidationProblem(val.ToDictionary());

            var result = await service.SaveStatutoryHolidayCalendarDayAsync(request, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(new { error = result.Error });
        })
        .WithName("CorporateGovernance_SaveStatutoryHolidayCalendarDay")
        .RequireAuthorization();
    }
}
