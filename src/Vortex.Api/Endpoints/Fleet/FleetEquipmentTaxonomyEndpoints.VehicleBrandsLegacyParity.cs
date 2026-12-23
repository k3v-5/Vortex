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
    private static void MapVehicleBrandsLegacyParity(RouteGroupBuilder fleetTaxonomyGroup)
    {
        fleetTaxonomyGroup.MapGet("/legacy/vehicle-brands", async (
            [FromQuery] int? companyId,
            ITenantContext tenantContext,
            IFleetEquipmentTaxonomyService service,
            CancellationToken ct) =>
        {
            int effectiveCid = companyId ?? tenantContext.CurrentCompanyId;
            if (effectiveCid <= 0)
                return Results.BadRequest(new { error = "Empresa requerida." });

            var result = await service.ListVehicleBrandsLegacyAsync(effectiveCid, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(new { error = result.Error });
        }).WithName("FleetTaxonomy_ListVehicleBrandsLegacy");

        fleetTaxonomyGroup.MapGet("/legacy/vehicle-brands/{id:int}", async (
            int id,
            [FromQuery] int? companyId,
            ITenantContext tenantContext,
            IFleetEquipmentTaxonomyService service,
            CancellationToken ct) =>
        {
            int effectiveCid = companyId ?? tenantContext.CurrentCompanyId;
            if (effectiveCid <= 0)
                return Results.BadRequest(new { error = "Empresa requerida." });

            var result = await service.GetVehicleBrandLegacyByIdAsync(effectiveCid, id, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.NotFound(new { error = result.Error });
        }).WithName("FleetTaxonomy_GetVehicleBrandLegacyById");

        fleetTaxonomyGroup.MapPost("/legacy/vehicle-brands", async (
            [FromBody] SaveVehicleBrandLegacyRequest request,
            [FromQuery] int? companyId,
            ITenantContext tenantContext,
            IFleetEquipmentTaxonomyService service,
            CancellationToken ct) =>
        {
            int effectiveCid = companyId ?? tenantContext.CurrentCompanyId;
            if (effectiveCid <= 0)
                return Results.BadRequest(new { error = "Empresa requerida." });

            string user = tenantContext.CurrentUser ?? "SYSTEM";
            var result = await service.SaveVehicleBrandLegacyAsync(effectiveCid, request, user, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(new { error = result.Error });
        }).WithName("FleetTaxonomy_SaveVehicleBrandLegacy");

        fleetTaxonomyGroup.MapDelete("/legacy/vehicle-brands/{id:int}", async (
            int id,
            [FromQuery] int? companyId,
            ITenantContext tenantContext,
            IFleetEquipmentTaxonomyService service,
            CancellationToken ct) =>
        {
            int effectiveCid = companyId ?? tenantContext.CurrentCompanyId;
            if (effectiveCid <= 0)
                return Results.BadRequest(new { error = "Empresa requerida." });

            string user = tenantContext.CurrentUser ?? "SYSTEM";
            var result = await service.DeleteVehicleBrandLegacyAsync(effectiveCid, id, user, ct);
            return result.IsSuccess ? Results.Ok(new { message = result.Value }) : Results.BadRequest(new { error = result.Error });
        }).WithName("FleetTaxonomy_DeleteVehicleBrandLegacy");
    }
}
