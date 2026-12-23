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
    internal static void MapHeavyVehicleModelsLegacyParity(RouteGroupBuilder group)
    {
        group.MapGet("/legacy/heavy-vehicle-models", async (
            [FromHeader(Name = "X-Company-Id")] int? companyIdHeader,
            [FromQuery] int? companyId,
            IFleetEquipmentTaxonomyService service,
            ITenantContext tenantContext,
            CancellationToken ct) =>
        {
            var cid = companyId ?? companyIdHeader ?? tenantContext.CurrentCompanyId;
            if (cid <= 0) return Results.BadRequest(new { error = "Empresa requerida." });

            var result = await service.ListHeavyVehicleModelsLegacyAsync(cid, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(new { error = result.Error });
        }).WithName("FleetTaxonomy_ListHeavyVehicleModelsLegacy");

        group.MapGet("/legacy/heavy-vehicle-models/{id:int}", async (
            int id,
            [FromHeader(Name = "X-Company-Id")] int? companyIdHeader,
            [FromQuery] int? companyId,
            IFleetEquipmentTaxonomyService service,
            ITenantContext tenantContext,
            CancellationToken ct) =>
        {
            var cid = companyId ?? companyIdHeader ?? tenantContext.CurrentCompanyId;
            if (cid <= 0) return Results.BadRequest(new { error = "Empresa requerida." });

            var result = await service.GetHeavyVehicleModelLegacyByIdAsync(cid, id, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.NotFound(new { error = result.Error });
        }).WithName("FleetTaxonomy_GetHeavyVehicleModelLegacyById");

        group.MapPost("/legacy/heavy-vehicle-models", async (
            [FromBody] SaveHeavyVehicleModelLegacyRequest request,
            [FromHeader(Name = "X-Company-Id")] int? companyIdHeader,
            [FromQuery] int? companyId,
            IFleetEquipmentTaxonomyService service,
            ITenantContext tenantContext,
            CancellationToken ct) =>
        {
            var cid = companyId ?? companyIdHeader ?? tenantContext.CurrentCompanyId;
            if (cid <= 0) return Results.BadRequest(new { error = "Empresa requerida." });

            var user = request.User ?? tenantContext.CurrentUser;
            var result = await service.SaveHeavyVehicleModelLegacyAsync(cid, request, user, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(new { error = result.Error });
        }).WithName("FleetTaxonomy_SaveHeavyVehicleModelLegacy");

        group.MapDelete("/legacy/heavy-vehicle-models/{id:int}", async (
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
            var result = await service.DeleteHeavyVehicleModelLegacyAsync(cid, id, actor, ct);
            return result.IsSuccess ? Results.Ok(new { message = result.Value }) : Results.BadRequest(new { error = result.Error });
        }).WithName("FleetTaxonomy_DeleteHeavyVehicleModelLegacy");

        group.MapGet("/legacy/heavy-vehicle-models/{modelId:int}/tariffs", async (
            int modelId,
            [FromHeader(Name = "X-Company-Id")] int? companyIdHeader,
            [FromQuery] int? companyId,
            IFleetEquipmentTaxonomyService service,
            ITenantContext tenantContext,
            CancellationToken ct) =>
        {
            var cid = companyId ?? companyIdHeader ?? tenantContext.CurrentCompanyId;
            if (cid <= 0) return Results.BadRequest(new { error = "Empresa requerida." });

            var result = await service.ListOccupationTariffsLegacyAsync(cid, modelId, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(new { error = result.Error });
        }).WithName("FleetTaxonomy_ListOccupationTariffsLegacy");

        group.MapPost("/legacy/heavy-vehicle-models/tariffs", async (
            [FromBody] SaveOccupationTariffLegacyRequest request,
            [FromHeader(Name = "X-Company-Id")] int? companyIdHeader,
            [FromQuery] int? companyId,
            IFleetEquipmentTaxonomyService service,
            ITenantContext tenantContext,
            CancellationToken ct) =>
        {
            var cid = companyId ?? companyIdHeader ?? tenantContext.CurrentCompanyId;
            if (cid <= 0) return Results.BadRequest(new { error = "Empresa requerida." });

            var user = request.User ?? tenantContext.CurrentUser;
            var result = await service.SaveOccupationTariffLegacyAsync(cid, request, user, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(new { error = result.Error });
        }).WithName("FleetTaxonomy_SaveOccupationTariffLegacy");

        group.MapDelete("/legacy/heavy-vehicle-models/tariffs/{id:int}", async (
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
            var result = await service.DeleteOccupationTariffLegacyAsync(cid, id, actor, ct);
            return result.IsSuccess ? Results.Ok(new { message = result.Value }) : Results.BadRequest(new { error = result.Error });
        }).WithName("FleetTaxonomy_DeleteOccupationTariffLegacy");
    }
}
