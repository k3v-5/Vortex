using System.Security.Claims;
using System.Threading;
using FluentValidation;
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
    public static void MapD01125UnitGroupAssignmentsLegacyParity(RouteGroupBuilder fleetTeamsGroup)
    {
        fleetTeamsGroup.MapGet("/unit-groups/catalogs", async (
            [FromQuery] int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? headerCompanyId,
            ITenantContext tenantContext,
            IFleetTeamAndCrewService service,
            CancellationToken ct) =>
        {
            var cid = companyId ?? headerCompanyId ?? (tenantContext.CurrentCompanyId > 0 ? tenantContext.CurrentCompanyId : 1);
            var result = await service.GetFleetUnitGroupsAsync(cid, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(new { error = result.Error });
        }).WithName("FleetTeams_GetFleetUnitGroups").RequireAuthorization();

        fleetTeamsGroup.MapGet("/unit-groups/{groupId:int}/available-units", async (
            int groupId,
            [FromQuery] int? companyId,
            [FromQuery] string? filter,
            [FromHeader(Name = "X-Company-Id")] int? headerCompanyId,
            ITenantContext tenantContext,
            IFleetTeamAndCrewService service,
            CancellationToken ct) =>
        {
            var cid = companyId ?? headerCompanyId ?? (tenantContext.CurrentCompanyId > 0 ? tenantContext.CurrentCompanyId : 1);
            var result = await service.GetAvailableUnitsForGroupAsync(cid, groupId, filter, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(new { error = result.Error });
        }).WithName("FleetTeams_GetAvailableUnitsForGroup").RequireAuthorization();

        fleetTeamsGroup.MapGet("/unit-groups/{groupId:int}/assigned-units", async (
            int groupId,
            [FromQuery] int? companyId,
            [FromQuery] string? filter,
            [FromHeader(Name = "X-Company-Id")] int? headerCompanyId,
            ITenantContext tenantContext,
            IFleetTeamAndCrewService service,
            CancellationToken ct) =>
        {
            var cid = companyId ?? headerCompanyId ?? (tenantContext.CurrentCompanyId > 0 ? tenantContext.CurrentCompanyId : 1);
            var result = await service.GetAssignedUnitsForGroupAsync(cid, groupId, filter, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(new { error = result.Error });
        }).WithName("FleetTeams_GetAssignedUnitsForGroup").RequireAuthorization();

        fleetTeamsGroup.MapPost("/unit-groups/relations", async (
            [FromBody] AssignUnitToGroupRequest request,
            IValidator<AssignUnitToGroupRequest> validator,
            [FromHeader(Name = "X-Company-Id")] int? headerCompanyId,
            ITenantContext tenantContext,
            ClaimsPrincipal user,
            IFleetTeamAndCrewService service,
            CancellationToken ct) =>
        {
            var validation = await validator.ValidateAsync(request, ct);
            if (!validation.IsValid)
            {
                return Results.BadRequest(new { errors = validation.Errors });
            }

            var cid = request.CompanyId > 0 ? request.CompanyId : (headerCompanyId ?? (tenantContext.CurrentCompanyId > 0 ? tenantContext.CurrentCompanyId : 1));
            var username = user.Identity?.Name ?? tenantContext.CurrentUser;

            var result = await service.AssignUnitToGroupAsync(request with { CompanyId = cid }, username, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(new { error = result.Error });
        }).WithName("FleetTeams_AssignUnitToGroup").RequireAuthorization();

        fleetTeamsGroup.MapPost("/unit-groups/relations/batch", async (
            [FromBody] BatchAssignUnitsToGroupRequest request,
            IValidator<BatchAssignUnitsToGroupRequest> validator,
            [FromHeader(Name = "X-Company-Id")] int? headerCompanyId,
            ITenantContext tenantContext,
            ClaimsPrincipal user,
            IFleetTeamAndCrewService service,
            CancellationToken ct) =>
        {
            var validation = await validator.ValidateAsync(request, ct);
            if (!validation.IsValid)
            {
                return Results.BadRequest(new { errors = validation.Errors });
            }

            var cid = request.CompanyId > 0 ? request.CompanyId : (headerCompanyId ?? (tenantContext.CurrentCompanyId > 0 ? tenantContext.CurrentCompanyId : 1));
            var username = user.Identity?.Name ?? tenantContext.CurrentUser;

            var result = await service.BatchAssignUnitsToGroupAsync(request with { CompanyId = cid }, username, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(new { error = result.Error });
        }).WithName("FleetTeams_BatchAssignUnitsToGroup").RequireAuthorization();

        fleetTeamsGroup.MapDelete("/unit-groups/{groupId:int}/units/{unitId:int}", async (
            int groupId,
            int unitId,
            ClaimsPrincipal user,
            ITenantContext tenantContext,
            IFleetTeamAndCrewService service,
            CancellationToken ct) =>
        {
            var username = user.Identity?.Name ?? tenantContext.CurrentUser;
            var result = await service.RemoveUnitFromGroupAsync(groupId, unitId, username, ct);
            return result.IsSuccess ? Results.Ok(new { success = true }) : Results.BadRequest(new { error = result.Error });
        }).WithName("FleetTeams_RemoveUnitFromGroup").RequireAuthorization();

        fleetTeamsGroup.MapDelete("/unit-groups/{groupId:int}/units/all", async (
            int groupId,
            ClaimsPrincipal user,
            ITenantContext tenantContext,
            IFleetTeamAndCrewService service,
            CancellationToken ct) =>
        {
            var username = user.Identity?.Name ?? tenantContext.CurrentUser;
            var result = await service.RemoveAllUnitsFromGroupAsync(groupId, username, ct);
            return result.IsSuccess ? Results.Ok(new { removedCount = result.Value }) : Results.BadRequest(new { error = result.Error });
        }).WithName("FleetTeams_RemoveAllUnitsFromGroup").RequireAuthorization();
    }
}
