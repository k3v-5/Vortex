using System.Threading;
using FluentValidation;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Routing;
using Vortex.Api.Extensions;
using Vortex.Application.Dtos;
using Vortex.Application.Interfaces;
using Vortex.Application.Tenancy;

namespace Vortex.Api.Endpoints.Fleet;

public static partial class EcmTelematicsEndpoints
{
    private static void MapD01111ExternalGpsParity(RouteGroupBuilder ecmTelematicsGroup)
    {
        ecmTelematicsGroup.MapGet("/legacy/external-gps/{unitId:int}", async (
            int unitId,
            [FromQuery] int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? companyIdHeader,
            ITenantContext tenantContext,
            IFleetUnitOperationsLegacyService service,
            CancellationToken ct) =>
        {
            var cid = EndpointTenantResolver.ResolveStrictCompanyId(companyId, companyIdHeader, null, tenantContext);
            if (cid <= 0) return Results.BadRequest(new { error = "La empresa es requerida." });
            var res = await service.GetUnitExternalGpsLinkAsync(cid, unitId, ct);
            return res.IsSuccess ? Results.Ok(res.Value) : EndpointTenantResolver.MapFailure(res);
        }).WithName("EcmTelematics_D01111_GetExternalGpsLink");

        ecmTelematicsGroup.MapPost("/legacy/external-gps", async (
            [FromBody] SaveUnitExternalGpsLinkRequest request,
            [FromQuery] int? companyId,
            [FromQuery] string? user,
            [FromHeader(Name = "X-Company-Id")] int? companyIdHeader,
            IValidator<SaveUnitExternalGpsLinkRequest> validator,
            ITenantContext tenantContext,
            IFleetUnitOperationsLegacyService service,
            CancellationToken ct) =>
        {
            var cid = EndpointTenantResolver.ResolveStrictCompanyId(companyId, companyIdHeader, request.CompanyId, tenantContext);
            if (cid <= 0) return Results.BadRequest(new { error = "La empresa es requerida." });
            var actor = EndpointTenantResolver.ResolveActor(user ?? request.User, tenantContext);
            var normalized = request with { CompanyId = cid, User = actor };
            var validationError = await EndpointTenantResolver.ValidateRequestAsync(validator, normalized, ct);
            if (validationError is not null) return validationError;
            var res = await service.SaveUnitExternalGpsLinkAsync(normalized, actor, ct);
            return res.IsSuccess ? Results.Ok(res.Value) : EndpointTenantResolver.MapFailure(res);
        }).WithName("EcmTelematics_D01111_SaveExternalGpsLink");

        ecmTelematicsGroup.MapGet("/legacy/external-gps/satellites", async (
            [FromQuery] int? id,
            [FromQuery] string? alias,
            [FromQuery] string? name,
            [FromQuery] string? provider,
            [FromQuery] int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? companyIdHeader,
            ITenantContext tenantContext,
            IFleetUnitOperationsLegacyService service,
            CancellationToken ct) =>
        {
            var cid = EndpointTenantResolver.ResolveStrictCompanyId(companyId, companyIdHeader, null, tenantContext);
            if (cid <= 0) return Results.BadRequest(new { error = "La empresa es requerida." });
            var res = await service.PickExternalGpsSatellitesAsync(cid, id, alias, name, provider, ct);
            return res.IsSuccess ? Results.Ok(res.Value) : EndpointTenantResolver.MapFailure(res);
        }).WithName("EcmTelematics_D01111_PickExternalGpsSatellites");
    }
}
