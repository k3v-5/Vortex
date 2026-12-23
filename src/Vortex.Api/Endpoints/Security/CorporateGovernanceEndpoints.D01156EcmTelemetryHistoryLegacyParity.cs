using System;
using System.Linq;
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
    private static void MapD01156EcmTelemetryHistoryLegacyParity(RouteGroupBuilder group)
    {
        group.MapGet("/ecm-telemetry-history", async (
            [FromQuery] int companyId,
            [FromQuery] string unitCode,
            [FromQuery] DateTime startDateUtc,
            [FromQuery] DateTime endDateUtc,
            [FromQuery] string? historyVersion,
            [FromQuery] bool? ignitionOn,
            [FromQuery] decimal? minSpeedKmh,
            [FromQuery] bool? onlyStopped,
            [FromQuery] int? maxRows,
            ICorporateGovernanceService service,
            CancellationToken ct) =>
        {
            var result = await service.QueryEcmPositionHistoryLegacyAsync(
                companyId, unitCode, startDateUtc, endDateUtc, historyVersion ?? "V2",
                ignitionOn, minSpeedKmh, onlyStopped ?? false, maxRows, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(new { error = result.Error });
        }).RequireAuthorization().WithName("Governance_QueryEcmPositionHistoryLegacy");

        group.MapPost("/ecm-telemetry-history", async (
            [FromBody] RecordEcmHistoryPositionLegacyRequest request,
            IValidator<RecordEcmHistoryPositionLegacyRequest> validator,
            ICorporateGovernanceService service,
            CancellationToken ct) =>
        {
            var val = await validator.ValidateAsync(request, ct);
            if (!val.IsValid)
                return Results.BadRequest(new { errors = val.Errors.Select(e => e.ErrorMessage) });

            var result = await service.RecordEcmHistoryPositionLegacyAsync(request, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(new { error = result.Error });
        }).RequireAuthorization().WithName("Governance_RecordEcmHistoryPositionLegacy");
    }
}
