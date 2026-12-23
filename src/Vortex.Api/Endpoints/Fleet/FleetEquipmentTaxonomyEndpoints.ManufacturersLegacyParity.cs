using System.Threading;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Routing;
using Vortex.Application.Dtos;
using Vortex.Application.Features.FleetEquipmentTaxonomy.Services;
using Vortex.Application.Tenancy;

namespace Vortex.Api.Endpoints.Fleet;

public static partial class FleetEquipmentTaxonomyEndpoints
{
    private static void MapManufacturersLegacyParity(RouteGroupBuilder fleetTaxonomyGroup)
    {
        fleetTaxonomyGroup.MapGet("/manufacturers/legacy", async (
            [FromQuery] int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? companyIdHeader,
            [FromQuery] string? search,
            ITenantContext tenantContext,
            IFleetEquipmentTaxonomyService service,
            CancellationToken ct) =>
        {
            var cid = ResolveCompanyId(companyId, companyIdHeader, tenantContext);
            var result = await service.GetManufacturersLegacyAsync(cid, search, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(new { error = result.Error });
        }).WithName("FleetTaxonomy_GetManufacturersLegacy");

        fleetTaxonomyGroup.MapPost("/manufacturers/legacy", async (
            [FromQuery] int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? companyIdHeader,
            [FromBody] SaveManufacturerLegacyRequest request,
            ITenantContext tenantContext,
            IFleetEquipmentTaxonomyService service,
            CancellationToken ct) =>
        {
            var cid = companyId ?? companyIdHeader ?? (request.CompanyId > 0 ? request.CompanyId : ResolveCompanyId(null, null, tenantContext));
            var result = await service.SaveManufacturerLegacyAsync(request with { CompanyId = cid }, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(new { error = result.Error });
        }).WithName("FleetTaxonomy_SaveManufacturerLegacy");

        fleetTaxonomyGroup.MapDelete("/manufacturers/legacy/{id:int}", async (
            int id,
            [FromQuery] int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? companyIdHeader,
            [FromQuery] string? user,
            ITenantContext tenantContext,
            IFleetEquipmentTaxonomyService service,
            CancellationToken ct) =>
        {
            var cid = ResolveCompanyId(companyId, companyIdHeader, tenantContext);
            var result = await service.DeleteManufacturerLegacyAsync(cid, id, user ?? tenantContext.CurrentUser, ct);
            return result.IsSuccess ? Results.Ok(new { message = result.Value }) : Results.BadRequest(new { error = result.Error });
        }).WithName("FleetTaxonomy_DeleteManufacturerLegacy");
    }
}
