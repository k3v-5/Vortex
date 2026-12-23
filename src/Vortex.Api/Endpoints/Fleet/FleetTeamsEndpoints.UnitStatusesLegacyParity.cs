using System.Threading;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Routing;
using Vortex.Application.Dtos;
using Vortex.Application.Features.FleetTeams.Services;
using Vortex.Application.Tenancy;

namespace Vortex.Api.Endpoints.Fleet;

public static partial class FleetTeamsEndpoints
{
    public static void MapUnitStatusesLegacyParity(RouteGroupBuilder fleetTeamsGroup)
    {
        fleetTeamsGroup.MapPost("/statuses/legacy", async (
            [FromBody] LegacyUnitStatusSaveRequest request,
            [FromHeader(Name = "X-Company-Id")] int? companyIdHeader,
            ITenantContext tenantContext,
            IFleetTeamAndCrewService service,
            CancellationToken ct) =>
        {
            var cid = request.CompanyId > 0 ? request.CompanyId : (companyIdHeader ?? (tenantContext.CurrentCompanyId > 0 ? tenantContext.CurrentCompanyId : 1));
            var adjustedRequest = request with { CompanyId = cid };
            var result = await service.SaveLegacyUnitStatusAsync(adjustedRequest, ct);
            return result.IsSuccess
                ? Results.Ok(result.Value)
                : Results.BadRequest(new { error = result.Error });
        }).WithName("FleetTeams_SaveLegacyUnitStatus");

        fleetTeamsGroup.MapDelete("/statuses/legacy/{id:int}", async (
            int id,
            [FromQuery] int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? companyIdHeader,
            [FromQuery] string? user,
            ITenantContext tenantContext,
            IFleetTeamAndCrewService service,
            CancellationToken ct) =>
        {
            var cid = companyId ?? companyIdHeader ?? (tenantContext.CurrentCompanyId > 0 ? tenantContext.CurrentCompanyId : 1);
            var result = await service.DeleteLegacyUnitStatusAsync(id, cid, user, ct);
            return result.IsSuccess
                ? Results.Ok(new { success = true, message = result.Value })
                : Results.BadRequest(new { error = result.Error });
        }).WithName("FleetTeams_DeleteLegacyUnitStatus");

        fleetTeamsGroup.MapGet("/statuses/legacy/{id:int}", async (
            int id,
            [FromQuery] int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? companyIdHeader,
            ITenantContext tenantContext,
            IFleetTeamAndCrewService service,
            CancellationToken ct) =>
        {
            var cid = companyId ?? companyIdHeader ?? (tenantContext.CurrentCompanyId > 0 ? tenantContext.CurrentCompanyId : 1);
            var result = await service.GetLegacyUnitStatusByIdAsync(id, cid, ct);
            return result.IsSuccess
                ? Results.Ok(result.Value)
                : Results.BadRequest(new { error = result.Error });
        }).WithName("FleetTeams_GetLegacyUnitStatusById");
    }
}
