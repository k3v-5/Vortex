using System.Threading;
using FluentValidation;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Routing;
using Vortex.Api.Extensions;
using Vortex.Application.Dtos;
using Vortex.Application.Services;
using Vortex.Application.Tenancy;

namespace Vortex.Api.Endpoints.Workshop;

public static partial class TrailerAirBrakesEndpoints
{
    private static void MapValvesLegacyParityEndpoints(RouteGroupBuilder group)
    {
        group.MapGet("/valves/legacy/{id:long}", async (
            long id,
            [FromQuery] long? companyId,
            [FromHeader(Name = "X-Company-Id")] int? headerCompanyId,
            ITenantContext tenantContext,
            ITrailerAirBrakeAndSuspensionService service,
            CancellationToken ct) =>
        {
            var cid = companyId is > 0
                ? companyId.Value
                : EndpointTenantResolver.ResolveStrictCompanyId(null, headerCompanyId, null, tenantContext);
            if (cid <= 0) return Results.BadRequest(new { error = "Empresa requerida." });

            var res = await service.GetPneumaticValveByIdLegacyAsync(cid, id, ct);
            return res.IsSuccess ? Results.Ok(res.Value) : EndpointTenantResolver.MapFailure(res, notFoundOnMissing: false);
        }).WithName("TrailerMtto_D01115_GetValveByIdLegacy");

        group.MapPost("/valves/legacy", async (
            [FromBody] SavePneumaticValveLegacyRequest request,
            [FromQuery] long? companyId,
            [FromHeader(Name = "X-Company-Id")] int? headerCompanyId,
            ITenantContext tenantContext,
            IValidator<SavePneumaticValveLegacyRequest> validator,
            ITrailerAirBrakeAndSuspensionService service,
            CancellationToken ct) =>
        {
            var cid = companyId is > 0
                ? companyId.Value
                : (request.CompanyId > 0
                    ? request.CompanyId
                    : EndpointTenantResolver.ResolveStrictCompanyId(null, headerCompanyId, null, tenantContext));
            if (cid <= 0) return Results.BadRequest(new { error = "Empresa requerida." });

            var clean = request with
            {
                CompanyId = cid,
                ActorUser = EndpointTenantResolver.ResolveActor(request.ActorUser, tenantContext)
            };

            var validationError = await EndpointTenantResolver.ValidateRequestAsync(validator, clean, ct);
            if (validationError is not null) return validationError;

            var res = await service.SavePneumaticValveLegacyAsync(clean, ct);
            return res.IsSuccess ? Results.Ok(res.Value) : EndpointTenantResolver.MapFailure(res);
        }).WithName("TrailerMtto_D01115_SaveValveLegacy");

        group.MapDelete("/valves/legacy/{id:long}", async (
            long id,
            [FromQuery] long? companyId,
            [FromQuery] string? user,
            [FromHeader(Name = "X-Company-Id")] int? headerCompanyId,
            ITenantContext tenantContext,
            ITrailerAirBrakeAndSuspensionService service,
            CancellationToken ct) =>
        {
            var cid = companyId is > 0
                ? companyId.Value
                : EndpointTenantResolver.ResolveStrictCompanyId(null, headerCompanyId, null, tenantContext);
            if (cid <= 0) return Results.BadRequest(new { error = "Empresa requerida." });

            var actor = EndpointTenantResolver.ResolveActor(user, tenantContext);
            var res = await service.DeletePneumaticValveLegacyAsync(cid, id, actor, ct);
            return res.IsSuccess ? Results.Ok(new { message = res.Value }) : EndpointTenantResolver.MapFailure(res, notFoundOnMissing: false);
        }).WithName("TrailerMtto_D01115_DeleteValveLegacy");
    }
}
