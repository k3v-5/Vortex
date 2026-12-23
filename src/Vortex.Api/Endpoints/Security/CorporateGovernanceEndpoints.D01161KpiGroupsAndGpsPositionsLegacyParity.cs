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
    private static void MapD01161KpiGroupsAndGpsPositionsLegacyParity(RouteGroupBuilder group)
    {
        group.MapGet("/kpi-chart-groups", async (
            [FromQuery] int companyId,
            [FromQuery] int userId,
            [FromQuery] int? groupId,
            ICorporateGovernanceService service,
            CancellationToken ct) =>
        {
            var result = await service.ListKpiChartGroupsForUserLegacyAsync(companyId, userId, groupId, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(new { error = result.Error });
        }).RequireAuthorization().WithName("Governance_ListKpiChartGroupsForUserLegacy");

        group.MapPost("/kpi-chart-groups", async (
            [FromBody] SaveKpiChartGroupPermissionLegacyRequest request,
            IValidator<SaveKpiChartGroupPermissionLegacyRequest> validator,
            ICorporateGovernanceService service,
            CancellationToken ct) =>
        {
            var val = await validator.ValidateAsync(request, ct);
            if (!val.IsValid)
                return Results.BadRequest(new { error = string.Join("; ", val.Errors.Select(e => e.ErrorMessage)) });

            var result = await service.SaveKpiChartGroupPermissionLegacyAsync(request, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(new { error = result.Error });
        }).RequireAuthorization().WithName("Governance_SaveKpiChartGroupPermissionLegacy");

        group.MapGet("/gps-positions-history", async (
            [FromQuery] int companyId,
            [FromQuery] int unitId,
            [FromQuery] int? bitacoraId,
            [FromQuery] int? timeWindowHours,
            ICorporateGovernanceService service,
            CancellationToken ct) =>
        {
            var result = await service.QueryGpsUnitPositionHistoryLegacyAsync(companyId, unitId, bitacoraId, timeWindowHours, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(new { error = result.Error });
        }).RequireAuthorization().WithName("Governance_QueryGpsUnitPositionHistoryLegacy");

        group.MapPost("/gps-positions-history", async (
            [FromBody] RecordGpsUnitPositionLegacyRequest request,
            IValidator<RecordGpsUnitPositionLegacyRequest> validator,
            ICorporateGovernanceService service,
            CancellationToken ct) =>
        {
            var val = await validator.ValidateAsync(request, ct);
            if (!val.IsValid)
                return Results.BadRequest(new { error = string.Join("; ", val.Errors.Select(e => e.ErrorMessage)) });

            var result = await service.RecordGpsUnitPositionLegacyAsync(request, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(new { error = result.Error });
        }).RequireAuthorization().WithName("Governance_RecordGpsUnitPositionLegacy");
    }
}
