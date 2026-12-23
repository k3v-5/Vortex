using System.Threading;
using FluentValidation;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Routing;
using Vortex.Api.Extensions;
using Vortex.Application.Dtos;
using Vortex.Application.Features.FleetTeams.Services;
using Vortex.Application.Tenancy;

namespace Vortex.Api.Endpoints.Fleet;

public static partial class FleetTeamsEndpoints
{
    private static void MapAbcTeamLegacyParity(RouteGroupBuilder group)
    {
        group.MapGet("/legacy/abc-team/options", async (
            [FromQuery] int? companyId, [FromHeader(Name = "X-Company-Id")] int? headerCompanyId,
            ITenantContext tenantContext, IFleetTeamAndCrewService service, CancellationToken ct) =>
        {
            var cid = EndpointTenantResolver.ResolveStrictCompanyId(companyId, headerCompanyId, null, tenantContext);
            if (cid <= 0) return Results.BadRequest(new { error = "El identificador de empresa es obligatorio." });
            var res = await service.GetAbcTeamConfigOptionsLegacyAsync(cid, ct);
            return res.IsSuccess ? Results.Ok(res.Value) : EndpointTenantResolver.MapFailure(res);
        }).WithName("FleetTeams_GetAbcTeamOptionsLegacy");

        group.MapGet("/legacy/abc-team", async (
            [FromQuery] int? companyId, [FromHeader(Name = "X-Company-Id")] int? headerCompanyId,
            [FromQuery] bool? onlyActive, ITenantContext tenantContext, IFleetTeamAndCrewService service, CancellationToken ct) =>
        {
            var cid = EndpointTenantResolver.ResolveStrictCompanyId(companyId, headerCompanyId, null, tenantContext);
            if (cid <= 0) return Results.BadRequest(new { error = "El identificador de empresa es obligatorio." });
            var res = await service.GetAbcTeamsLegacyAsync(cid, onlyActive, ct);
            return res.IsSuccess ? Results.Ok(res.Value) : EndpointTenantResolver.MapFailure(res);
        }).WithName("FleetTeams_GetAbcTeamsLegacy");

        group.MapGet("/legacy/abc-team/{id:int}", async (
            int id, [FromQuery] int? companyId, [FromHeader(Name = "X-Company-Id")] int? headerCompanyId,
            ITenantContext tenantContext, IFleetTeamAndCrewService service, CancellationToken ct) =>
        {
            var cid = EndpointTenantResolver.ResolveStrictCompanyId(companyId, headerCompanyId, null, tenantContext);
            if (cid <= 0) return Results.BadRequest(new { error = "El identificador de empresa es obligatorio." });
            var res = await service.GetAbcTeamByIdLegacyAsync(cid, id, ct);
            return res.IsSuccess ? Results.Ok(res.Value) : EndpointTenantResolver.MapFailure(res);
        }).WithName("FleetTeams_GetAbcTeamByIdLegacy");

        group.MapPost("/legacy/abc-team", async (
            [FromQuery] int? companyId, [FromHeader(Name = "X-Company-Id")] int? headerCompanyId,
            [FromBody] SaveAbcTeamLegacyRequest req, IValidator<SaveAbcTeamLegacyRequest> validator,
            ITenantContext tenantContext, IFleetTeamAndCrewService service, CancellationToken ct) =>
        {
            var cid = EndpointTenantResolver.ResolveStrictCompanyId(companyId, headerCompanyId, req.CompanyId, tenantContext);
            if (cid <= 0) return Results.BadRequest(new { error = "El identificador de empresa es obligatorio." });
            var clean = req with { CompanyId = cid, User = EndpointTenantResolver.ResolveActor(req.User, tenantContext) };
            var validationError = await EndpointTenantResolver.ValidateRequestAsync(validator, clean, ct);
            if (validationError is not null) return validationError;
            var res = await service.SaveAbcTeamLegacyAsync(clean, ct);
            return res.IsSuccess ? Results.Ok(res.Value) : EndpointTenantResolver.MapFailure(res, false);
        }).WithName("FleetTeams_SaveAbcTeamLegacy");

        group.MapDelete("/legacy/abc-team/{id:int}", async (
            int id, [FromQuery] int? companyId, [FromHeader(Name = "X-Company-Id")] int? headerCompanyId,
            ITenantContext tenantContext, IFleetTeamAndCrewService service, CancellationToken ct) =>
        {
            var cid = EndpointTenantResolver.ResolveStrictCompanyId(companyId, headerCompanyId, null, tenantContext);
            if (cid <= 0) return Results.BadRequest(new { error = "El identificador de empresa es obligatorio." });
            var res = await service.DeleteAbcTeamLegacyAsync(cid, id, EndpointTenantResolver.ResolveActor(null, tenantContext), ct);
            return res.IsSuccess ? Results.Ok(new { message = res.Value }) : EndpointTenantResolver.MapFailure(res);
        }).WithName("FleetTeams_DeleteAbcTeamLegacy");
    }
}
