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
    internal static void MapVehicleModelsLegacyParity(RouteGroupBuilder group)
    {
        group.MapGet("/legacy/vehicle-models", async (
            [FromHeader(Name = "X-Company-Id")] int? companyIdHeader,
            [FromQuery] int? companyId,
            IFleetEquipmentTaxonomyService service,
            ITenantContext tenantContext,
            CancellationToken ct) =>
        {
            var cid = companyId ?? companyIdHeader ?? tenantContext.CurrentCompanyId;
            if (cid <= 0) return Results.BadRequest(new { error = "Empresa requerida." });

            var result = await service.ListVehicleModelsLegacyAsync(cid, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(new { error = result.Error });
        }).WithName("FleetTaxonomy_ListVehicleModelsLegacy");

        group.MapGet("/legacy/vehicle-models/{id:int}", async (
            int id,
            [FromHeader(Name = "X-Company-Id")] int? companyIdHeader,
            [FromQuery] int? companyId,
            IFleetEquipmentTaxonomyService service,
            ITenantContext tenantContext,
            CancellationToken ct) =>
        {
            var cid = companyId ?? companyIdHeader ?? tenantContext.CurrentCompanyId;
            if (cid <= 0) return Results.BadRequest(new { error = "Empresa requerida." });

            var result = await service.GetVehicleModelLegacyByIdAsync(cid, id, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.NotFound(new { error = result.Error });
        }).WithName("FleetTaxonomy_GetVehicleModelLegacyById");

        group.MapPost("/legacy/vehicle-models", async (
            [FromBody] SaveVehicleModelLegacyRequest request,
            [FromHeader(Name = "X-Company-Id")] int? companyIdHeader,
            [FromQuery] int? companyId,
            IFleetEquipmentTaxonomyService service,
            ITenantContext tenantContext,
            CancellationToken ct) =>
        {
            var cid = companyId ?? companyIdHeader ?? tenantContext.CurrentCompanyId;
            if (cid <= 0) return Results.BadRequest(new { error = "Empresa requerida." });

            var user = request.User ?? tenantContext.CurrentUser;
            var result = await service.SaveVehicleModelLegacyAsync(cid, request, user, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(new { error = result.Error });
        }).WithName("FleetTaxonomy_SaveVehicleModelLegacy");

        group.MapDelete("/legacy/vehicle-models/{id:int}", async (
            int id,
            [FromHeader(Name = "X-Company-Id")] int? companyIdHeader,
            [FromQuery] int? companyId,
            [FromQuery] string? user,
            IFleetEquipmentTaxonomyService service,
            ITenantContext tenantContext,
            CancellationToken ct) =>
        {
            var cid = companyId ?? companyIdHeader ?? tenantContext.CurrentCompanyId;
            if (cid <= 0) return Results.BadRequest(new { error = "Empresa requerida." });

            var actor = user ?? tenantContext.CurrentUser;
            var result = await service.DeleteVehicleModelLegacyAsync(cid, id, actor, ct);
            return result.IsSuccess ? Results.Ok(new { message = result.Value }) : Results.BadRequest(new { error = result.Error });
        }).WithName("FleetTaxonomy_DeleteVehicleModelLegacy");
    }
}
