using System.Threading;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Routing;
using Vortex.Application.Dtos;
using Vortex.Application.Features.GeographicTerritory.Services;
using Vortex.Application.Tenancy;

namespace Vortex.Api.Endpoints.Operations;

public static partial class GeographicTerritoryEndpoints
{
    public static void MapStatesLegacyParity(RouteGroupBuilder geoTerritoryGroup)
    {
        geoTerritoryGroup.MapPost("/states/legacy", async (
            [FromBody] LegacyStateSaveRequest request,
            [FromHeader(Name = "X-Company-Id")] int? companyIdHeader,
            ITenantContext tenantContext,
            IGeographicTerritoryService service,
            CancellationToken ct) =>
        {
            var cid = request.CompanyId > 0 ? request.CompanyId : ResolveCompanyId(null, companyIdHeader, tenantContext);
            var adjustedRequest = request with { CompanyId = cid };
            var result = await service.SaveLegacyStateAsync(adjustedRequest, ct);
            return result.IsSuccess
                ? Results.Ok(result.Value)
                : Results.BadRequest(new { error = result.Error });
        }).WithName("GeoTerritory_SaveLegacyState");

        geoTerritoryGroup.MapDelete("/states/legacy/{id:int}", async (
            int id,
            [FromQuery] int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? companyIdHeader,
            [FromQuery] string? user,
            ITenantContext tenantContext,
            IGeographicTerritoryService service,
            CancellationToken ct) =>
        {
            var cid = ResolveCompanyId(companyId, companyIdHeader, tenantContext);
            var result = await service.DeleteLegacyStateAsync(id, cid, user ?? "LEGACY_USER", ct);
            return result.IsSuccess
                ? Results.Ok(new { success = true, message = $"El registro <b>{id}</b> fue Eliminado!." })
                : Results.BadRequest(new { error = result.Error });
        }).WithName("GeoTerritory_DeleteLegacyState");

        geoTerritoryGroup.MapGet("/states/legacy/{id:int}", async (
            int id,
            [FromQuery] int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? companyIdHeader,
            ITenantContext tenantContext,
            IGeographicTerritoryService service,
            CancellationToken ct) =>
        {
            var cid = ResolveCompanyId(companyId, companyIdHeader, tenantContext);
            var result = await service.GetLegacyStateByIdAsync(id, cid, ct);
            return result.IsSuccess
                ? Results.Ok(result.Value)
                : Results.BadRequest(new { error = result.Error });
        }).WithName("GeoTerritory_GetLegacyStateById");

        geoTerritoryGroup.MapGet("/municipalities/legacy/states", async (
            [FromQuery] int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? companyIdHeader,
            ITenantContext tenantContext,
            IGeographicTerritoryService service,
            CancellationToken ct) =>
        {
            var cid = companyId ?? companyIdHeader ?? tenantContext.CurrentCompanyId;
            if (cid <= 0) return Results.BadRequest(new { error = "Empresa requerida." });

            var result = await service.GetLegacyStateOptionsAsync(cid, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(new { error = result.Error });
        }).WithName("GeoTerritory_GetLegacyStateOptions");

        geoTerritoryGroup.MapGet("/municipalities/legacy/{id:int}", async (
            int id,
            [FromQuery] int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? companyIdHeader,
            ITenantContext tenantContext,
            IGeographicTerritoryService service,
            CancellationToken ct) =>
        {
            var cid = companyId ?? companyIdHeader ?? tenantContext.CurrentCompanyId;
            if (cid <= 0) return Results.BadRequest(new { error = "Empresa requerida." });

            var result = await service.GetLegacyMunicipalityByIdAsync(id, cid, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.NotFound(new { error = result.Error });
        }).WithName("GeoTerritory_GetLegacyMunicipalityById");

        geoTerritoryGroup.MapPost("/municipalities/legacy", async (
            [FromBody] SaveLegacyMunicipalityRequest request,
            [FromQuery] int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? companyIdHeader,
            ITenantContext tenantContext,
            IGeographicTerritoryService service,
            CancellationToken ct) =>
        {
            var cid = request.CompanyId > 0 ? request.CompanyId : (companyId ?? companyIdHeader ?? tenantContext.CurrentCompanyId);
            if (cid <= 0) return Results.BadRequest(new { error = "Empresa requerida." });

            var actor = string.IsNullOrWhiteSpace(request.User) ? (tenantContext.CurrentUser ?? "SYSTEM") : request.User;
            var result = await service.SaveLegacyMunicipalityAsync(request with { CompanyId = cid, User = actor }, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(new { error = result.Error });
        }).WithName("GeoTerritory_SaveLegacyMunicipality");

        geoTerritoryGroup.MapDelete("/municipalities/legacy/{id:int}", async (
            int id,
            [FromQuery] int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? companyIdHeader,
            [FromQuery] string? user,
            ITenantContext tenantContext,
            IGeographicTerritoryService service,
            CancellationToken ct) =>
        {
            var cid = companyId ?? companyIdHeader ?? tenantContext.CurrentCompanyId;
            if (cid <= 0) return Results.BadRequest(new { error = "Empresa requerida." });

            var actor = string.IsNullOrWhiteSpace(user) ? (tenantContext.CurrentUser ?? "SYSTEM") : user;
            var result = await service.DeleteLegacyMunicipalityAsync(id, cid, actor, ct);
            return result.IsSuccess ? Results.Ok(new { message = result.Value }) : Results.BadRequest(new { error = result.Error });
        }).WithName("GeoTerritory_DeleteLegacyMunicipality");
    }
}
