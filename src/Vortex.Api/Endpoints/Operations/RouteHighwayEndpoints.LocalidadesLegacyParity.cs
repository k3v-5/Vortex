using System.Threading;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Routing;
using Vortex.Application.Dtos;
using Vortex.Application.Features.RouteHighway.Services;
using Vortex.Application.Tenancy;

namespace Vortex.Api.Endpoints.Operations;

public static partial class RouteHighwayEndpoints
{
    private static void MapLocalidadesLegacyParity(RouteGroupBuilder routeHighwayGroup)
    {
        routeHighwayGroup.MapGet("/legacy/localities/validate-name", async (
            [FromQuery] int? companyId,
            [FromQuery] int localityId,
            [FromQuery] string name,
            ITenantContext tenantContext,
            IRouteHighwayService service,
            CancellationToken ct) =>
        {
            int effectiveCid = companyId ?? tenantContext.CurrentCompanyId;
            if (effectiveCid <= 0)
                return Results.BadRequest(new { error = "Empresa requerida." });

            var result = await service.ValidateLocalityNameLegacyAsync(effectiveCid, localityId, name, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(new { error = result.Error });
        }).WithName("RouteHighway_ValidateLocalityNameLegacy");

        routeHighwayGroup.MapGet("/legacy/localities", async (
            [FromQuery] int? companyId,
            [FromQuery] string? filter,
            ITenantContext tenantContext,
            IRouteHighwayService service,
            CancellationToken ct) =>
        {
            int effectiveCid = companyId ?? tenantContext.CurrentCompanyId;
            if (effectiveCid <= 0)
                return Results.BadRequest(new { error = "Empresa requerida." });

            var result = await service.ListLocalitiesLegacyAsync(effectiveCid, filter, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(new { error = result.Error });
        }).WithName("RouteHighway_ListLocalitiesLegacy");

        routeHighwayGroup.MapGet("/legacy/localities/{id:int}", async (
            int id,
            [FromQuery] int? companyId,
            ITenantContext tenantContext,
            IRouteHighwayService service,
            CancellationToken ct) =>
        {
            int effectiveCid = companyId ?? tenantContext.CurrentCompanyId;
            if (effectiveCid <= 0)
                return Results.BadRequest(new { error = "Empresa requerida." });

            var result = await service.GetLocalityLegacyByIdAsync(effectiveCid, id, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.NotFound(new { error = result.Error });
        }).WithName("RouteHighway_GetLocalityLegacyById");

        routeHighwayGroup.MapPost("/legacy/localities", async (
            [FromBody] SaveGeographicLocalityLegacyRequest request,
            [FromQuery] int? companyId,
            ITenantContext tenantContext,
            IRouteHighwayService service,
            CancellationToken ct) =>
        {
            int effectiveCid = companyId ?? tenantContext.CurrentCompanyId;
            if (effectiveCid <= 0)
                return Results.BadRequest(new { error = "Empresa requerida." });

            string user = tenantContext.CurrentUser ?? "SYSTEM";
            var result = await service.SaveLocalityLegacyAsync(effectiveCid, request, user, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(new { error = result.Error });
        }).WithName("RouteHighway_SaveLocalityLegacy");

        routeHighwayGroup.MapDelete("/legacy/localities/{id:int}", async (
            int id,
            [FromQuery] int? companyId,
            ITenantContext tenantContext,
            IRouteHighwayService service,
            CancellationToken ct) =>
        {
            int effectiveCid = companyId ?? tenantContext.CurrentCompanyId;
            if (effectiveCid <= 0)
                return Results.BadRequest(new { error = "Empresa requerida." });

            string user = tenantContext.CurrentUser ?? "SYSTEM";
            var result = await service.DeleteLocalityLegacyAsync(effectiveCid, id, user, ct);
            return result.IsSuccess ? Results.Ok(new { message = result.Value }) : Results.BadRequest(new { error = result.Error });
        }).WithName("RouteHighway_DeleteLocalityLegacy");

        routeHighwayGroup.MapGet("/legacy/localities/{localityId:int}/postal-codes", async (
            int localityId,
            [FromQuery] int? companyId,
            [FromQuery] string? municipality,
            [FromQuery] string? postalCode,
            ITenantContext tenantContext,
            IRouteHighwayService service,
            CancellationToken ct) =>
        {
            int effectiveCid = companyId ?? tenantContext.CurrentCompanyId;
            if (effectiveCid <= 0)
                return Results.BadRequest(new { error = "Empresa requerida." });

            var result = await service.ListLocalityPostalCodesLegacyAsync(effectiveCid, localityId, municipality, postalCode, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(new { error = result.Error });
        }).WithName("RouteHighway_ListLocalityPostalCodesLegacy");

        routeHighwayGroup.MapPost("/legacy/localities/postal-codes", async (
            [FromBody] SaveLocalityPostalCodeItemRequest request,
            [FromQuery] int? companyId,
            ITenantContext tenantContext,
            IRouteHighwayService service,
            CancellationToken ct) =>
        {
            int effectiveCid = companyId ?? tenantContext.CurrentCompanyId;
            if (effectiveCid <= 0)
                return Results.BadRequest(new { error = "Empresa requerida." });

            string user = tenantContext.CurrentUser ?? "SYSTEM";
            var result = await service.AddLocalityPostalCodeLegacyAsync(effectiveCid, request, user, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(new { error = result.Error });
        }).WithName("RouteHighway_AddLocalityPostalCodeLegacy");

        routeHighwayGroup.MapDelete("/legacy/localities/{localityId:int}/postal-codes", async (
            int localityId,
            [FromQuery] string postalCode,
            [FromQuery] int? id,
            [FromQuery] int? companyId,
            ITenantContext tenantContext,
            IRouteHighwayService service,
            CancellationToken ct) =>
        {
            int effectiveCid = companyId ?? tenantContext.CurrentCompanyId;
            if (effectiveCid <= 0)
                return Results.BadRequest(new { error = "Empresa requerida." });

            string user = tenantContext.CurrentUser ?? "SYSTEM";
            var result = await service.DeleteLocalityPostalCodeLegacyAsync(effectiveCid, localityId, postalCode, user, id, ct);
            return result.IsSuccess ? Results.Ok(new { message = result.Value }) : Results.BadRequest(new { error = result.Error });
        }).WithName("RouteHighway_DeleteLocalityPostalCodeLegacy");

        routeHighwayGroup.MapGet("/legacy/localidades-tramos-mapa", async (
            [FromQuery] int? companyId,
            [FromQuery] int idrc,
            [FromQuery] int ht,
            ITenantContext tenantContext,
            IRouteHighwayService service,
            CancellationToken ct) =>
        {
            int effectiveCid = companyId ?? tenantContext.CurrentCompanyId;
            if (effectiveCid <= 0)
                return Results.BadRequest(new { error = "Empresa requerida." });

            string user = tenantContext.CurrentUser ?? "SYSTEM";
            var result = await service.GetLocalityMapViewerInfoAsync(effectiveCid, idrc, ht, user, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(new { error = result.Error });
        }).WithName("RouteHighway_GetLocalityMapViewerInfo");
    }
}
