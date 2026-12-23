namespace Vortex.Api.Endpoints.Fleet;

using Microsoft.AspNetCore.Mvc;
using Vortex.Application.Features.FleetTeams.DTOs;
using Vortex.Application.Features.FleetTeams.Services;
using Vortex.Application.Tenancy;

public static partial class FleetTeamsEndpoints
{
    public static IEndpointRouteBuilder MapFleetTeamsEndpoints(this IEndpointRouteBuilder app)
    {
        var fleetTeamsGroup = app.MapGroup("/api/v1/fleet-teams").WithTags("Fleet Teams & Crew Management");

        fleetTeamsGroup.MapGet("/summary", async (
            [FromQuery] int? companyId,
            IFleetTeamAndCrewService service,
            CancellationToken ct) =>
        {
            var result = await service.GetSummaryAsync(companyId, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(new { error = result.Error });
        }).WithName("FleetTeams_GetSummary");

        fleetTeamsGroup.MapGet("/teams", async (
            [FromQuery] int? companyId,
            [FromQuery] string? status,
            IFleetTeamAndCrewService service,
            CancellationToken ct) =>
        {
            var result = await service.GetTeamsAsync(companyId, status, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(new { error = result.Error });
        }).WithName("FleetTeams_GetTeams");

        fleetTeamsGroup.MapGet("/teams/{id:int}", async (
            int id,
            IFleetTeamAndCrewService service,
            CancellationToken ct) =>
        {
            var result = await service.GetTeamByIdAsync(id, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.NotFound(new { error = result.Error });
        }).WithName("FleetTeams_GetTeamById");

        fleetTeamsGroup.MapPost("/teams", async (
            [FromBody] CreateOrUpdateFleetTeamCrewRequest request,
            [FromQuery] int? companyId,
            IFleetTeamAndCrewService service,
            CancellationToken ct) =>
        {
            var result = await service.CreateOrUpdateTeamAsync(request, companyId, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(new { error = result.Error });
        }).WithName("FleetTeams_CreateOrUpdateTeam");

        fleetTeamsGroup.MapPost("/teams/{id:int}/deactivate", async (
            int id,
            [FromQuery] string? reason,
            IFleetTeamAndCrewService service,
            CancellationToken ct) =>
        {
            var result = await service.DeactivateTeamAsync(id, reason, ct);
            return result.IsSuccess ? Results.Ok(new { success = true }) : Results.BadRequest(new { error = result.Error });
        }).WithName("FleetTeams_DeactivateTeam");

        fleetTeamsGroup.MapGet("/statuses", async (
            [FromQuery] int? companyId,
            IFleetTeamAndCrewService service,
            CancellationToken ct) =>
        {
            var result = await service.GetOperationalStatusesAsync(companyId, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(new { error = result.Error });
        }).WithName("FleetTeams_GetStatuses");

        fleetTeamsGroup.MapGet("/statuses/{id:int}", async (
            int id,
            [FromQuery] int? companyId,
            IFleetTeamAndCrewService service,
            CancellationToken ct) =>
        {
            var result = await service.GetOperationalStatusByIdAsync(id, companyId, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.NotFound(new { error = result.Error });
        }).WithName("FleetTeams_GetStatusById");

        fleetTeamsGroup.MapPost("/statuses", async (
            [FromBody] CreateOrUpdateUnitStatusRequest request,
            [FromQuery] int? companyId,
            IFleetTeamAndCrewService service,
            CancellationToken ct) =>
        {
            var result = await service.CreateOrUpdateStatusAsync(request, companyId, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(new { error = result.Error });
        }).WithName("FleetTeams_CreateOrUpdateStatus");

        fleetTeamsGroup.MapDelete("/statuses/{id:int}", async (
            int id,
            [FromQuery] int? companyId,
            ITenantContext tenantContext,
            IFleetTeamAndCrewService service,
            CancellationToken ct) =>
        {
            var user = tenantContext.CurrentUser ?? "SYSTEM";
            var result = await service.DeleteOperationalStatusAsync(id, companyId, user, ct);
            return result.IsSuccess ? Results.Ok(new { message = "Estatus unidad eliminado correctamente" }) : Results.BadRequest(new { error = result.Error });
        }).WithName("FleetTeams_DeleteStatus");

        fleetTeamsGroup.MapGet("/statuses/transitions", async (
            [FromQuery] int? unitId,
            [FromQuery] int? companyId,
            IFleetTeamAndCrewService service,
            CancellationToken ct) =>
        {
            var result = await service.GetStatusTransitionsAsync(unitId, companyId, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(new { error = result.Error });
        }).WithName("FleetTeams_GetStatusTransitions");

        fleetTeamsGroup.MapPost("/statuses/transitions", async (
            [FromBody] RecordUnitStatusTransitionRequest request,
            [FromQuery] int? companyId,
            IFleetTeamAndCrewService service,
            CancellationToken ct) =>
        {
            var result = await service.CreateStatusTransitionAsync(request, companyId, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(new { error = result.Error });
        }).WithName("FleetTeams_RecordStatusTransition");

        fleetTeamsGroup.MapGet("/groups", async (
            [FromQuery] int? companyId,
            IFleetTeamAndCrewService service,
            CancellationToken ct) =>
        {
            var result = await service.GetUnitGroupsAsync(companyId, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(new { error = result.Error });
        }).WithName("FleetTeams_GetGroups");

        fleetTeamsGroup.MapPost("/groups", async (
            [FromBody] CreateOrUpdateUnitGroupRequest request,
            [FromQuery] int? companyId,
            IFleetTeamAndCrewService service,
            CancellationToken ct) =>
        {
            var result = await service.CreateOrUpdateUnitGroupAsync(request, companyId, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(new { error = result.Error });
        }).WithName("FleetTeams_CreateOrUpdateGroup");

        fleetTeamsGroup.MapGet("/categories", async (
            [FromQuery] int? companyId,
            IFleetTeamAndCrewService service,
            CancellationToken ct) =>
        {
            var result = await service.GetUnitCategoriesAsync(companyId, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(new { error = result.Error });
        }).WithName("FleetTeams_GetCategories");

        fleetTeamsGroup.MapPost("/categories", async (
            [FromBody] CreateOrUpdateUnitCategoryRequest request,
            [FromQuery] int? companyId,
            IFleetTeamAndCrewService service,
            CancellationToken ct) =>
        {
            var result = await service.CreateOrUpdateUnitCategoryAsync(request, companyId, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(new { error = result.Error });
        }).WithName("FleetTeams_CreateOrUpdateCategory");

        fleetTeamsGroup.MapGet("/foreign-units", async (
            [FromQuery] int? companyId,
            IFleetTeamAndCrewService service,
            CancellationToken ct) =>
        {
            var result = await service.GetForeignUnitsAsync(companyId, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(new { error = result.Error });
        }).WithName("FleetTeams_GetForeignUnits");

        fleetTeamsGroup.MapPost("/foreign-units", async (
            [FromBody] CreateOrUpdateForeignUnitRequest request,
            [FromQuery] int? companyId,
            IFleetTeamAndCrewService service,
            CancellationToken ct) =>
        {
            var result = await service.CreateOrUpdateForeignUnitAsync(request, companyId, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(new { error = result.Error });
        }).WithName("FleetTeams_CreateOrUpdateForeignUnit");

        fleetTeamsGroup.MapGet("/shifts", async (
            [FromQuery] int? teamId,
            [FromQuery] int? companyId,
            IFleetTeamAndCrewService service,
            CancellationToken ct) =>
        {
            var result = await service.GetShiftLogsAsync(teamId, companyId, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(new { error = result.Error });
        }).WithName("FleetTeams_GetShifts");

        fleetTeamsGroup.MapPost("/shifts", async (
            [FromBody] RegisterShiftLogRequest request,
            [FromQuery] int? companyId,
            IFleetTeamAndCrewService service,
            CancellationToken ct) =>
        {
            var result = await service.CreateShiftLogAsync(request, companyId, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(new { error = result.Error });
        }).WithName("FleetTeams_RegisterShift");

        fleetTeamsGroup.MapPost("/reassign", async (
            [FromBody] ModifyAssignedUnitOrOperatorRequest request,
            [FromQuery] int? companyId,
            IFleetTeamAndCrewService service,
            CancellationToken ct) =>
        {
            var result = await service.ModifyAssignedUnitOrOperatorAsync(request, companyId, ct);
            return result.IsSuccess ? Results.Ok(new { success = true }) : Results.BadRequest(new { error = result.Error });
        }).WithName("FleetTeams_Reassign");

        fleetTeamsGroup.MapPost("/categories/legacy", async (
            [FromQuery] int? id,
            [FromQuery] string? categoryCode,
            [FromQuery] string description,
            [FromQuery] bool? appliesToFleet,
            [FromQuery] int? companyId,
            IFleetTeamAndCrewService service,
            CancellationToken ct) =>
        {
            var result = await service.SaveLegacyUnitCategoryAsync(categoryCode, description, appliesToFleet ?? true, id, companyId, null, ct);
            return result.IsSuccess ? Results.Ok(new { category = result.Value.Category, message = result.Value.Message }) : Results.BadRequest(new { error = result.Error });
        }).WithName("FleetTeams_SaveLegacyCategory");

        fleetTeamsGroup.MapDelete("/categories/{id:int}", async (
            int id,
            [FromQuery] int? companyId,
            IFleetTeamAndCrewService service,
            CancellationToken ct) =>
        {
            var result = await service.DeleteLegacyUnitCategoryAsync(id, companyId, null, ct);
            return result.IsSuccess ? Results.Ok(new { message = result.Value }) : Results.BadRequest(new { error = result.Error });
        }).WithName("FleetTeams_DeleteLegacyCategory");

        MapUnitStatusesLegacyParity(fleetTeamsGroup);
        MapGruposUnidadesLegacyParity(fleetTeamsGroup);
        MapAbcTeamLegacyParity(fleetTeamsGroup);
        MapD01111ForeignUnitsParity(fleetTeamsGroup);
        MapD01125UnitGroupAssignmentsLegacyParity(fleetTeamsGroup);

        return app;
    }
}
