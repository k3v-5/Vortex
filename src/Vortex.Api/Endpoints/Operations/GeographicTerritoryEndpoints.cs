using System.Linq;
using System.Threading;
using FluentValidation;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Routing;
using Vortex.Application.Features.GeographicTerritory.DTOs;
using Vortex.Application.Features.GeographicTerritory.Services;
using Vortex.Application.Tenancy;

namespace Vortex.Api.Endpoints.Operations;

public static partial class GeographicTerritoryEndpoints
{
    public static IEndpointRouteBuilder MapGeographicTerritoryEndpoints(this IEndpointRouteBuilder app)
    {
        var geoTerritoryGroup = app.MapGroup("/api/v1/geographic-territory")
            .WithTags("Geographic Territory & Geocoding (Phase 180)");

        geoTerritoryGroup.MapGet("/kpis", async (
            [FromQuery] int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? companyIdHeader,
            ITenantContext tenantContext, IGeographicTerritoryService service,
            CancellationToken ct) =>
        {
            var cid = ResolveCompanyId(companyId, companyIdHeader, tenantContext);
            var result = await service.GetKpisAsync(cid, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(new { error = result.Error });
        }).WithName("GeoTerritory_GetKpis");

        geoTerritoryGroup.MapGet("/countries", async (
            [FromQuery] int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? companyIdHeader,
            [FromQuery] string? filter,
            ITenantContext tenantContext, IGeographicTerritoryService service,
            CancellationToken ct) =>
        {
            var cid = ResolveCompanyId(companyId, companyIdHeader, tenantContext);
            var result = await service.GetCountriesAsync(cid, filter, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(new { error = result.Error });
        }).WithName("GeoTerritory_GetCountries");

        geoTerritoryGroup.MapPost("/countries", async (
            [FromQuery] int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? companyIdHeader,
            [FromBody] CreateCountryRequest request,
            IValidator<CreateCountryRequest> validator,
            ITenantContext tenantContext, IGeographicTerritoryService service,
            CancellationToken ct) =>
        {
            var cid = ResolveCompanyId(companyId, companyIdHeader, tenantContext);
            var validation = await validator.ValidateAsync(request, ct);
            if (!validation.IsValid)
                return Results.BadRequest(new { errors = validation.Errors.Select(e => e.ErrorMessage) });

            var result = await service.CreateCountryAsync(cid, request, ct);
            return result.IsSuccess
                ? Results.Created($"/api/v1/geographic-territory/countries/{result.Value.Id}", result.Value)
                : Results.BadRequest(new { error = result.Error });
        }).WithName("GeoTerritory_CreateCountry");

        geoTerritoryGroup.MapGet("/states", async (
            [FromQuery] int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? companyIdHeader,
            [FromQuery] int? countryId,
            [FromQuery] string? filter,
            ITenantContext tenantContext, IGeographicTerritoryService service,
            CancellationToken ct) =>
        {
            var cid = ResolveCompanyId(companyId, companyIdHeader, tenantContext);
            var result = await service.GetStatesAsync(cid, countryId, filter, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(new { error = result.Error });
        }).WithName("GeoTerritory_GetStates");

        geoTerritoryGroup.MapPost("/states", async (
            [FromQuery] int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? companyIdHeader,
            [FromBody] CreateStateProvinceRequest request,
            IValidator<CreateStateProvinceRequest> validator,
            ITenantContext tenantContext, IGeographicTerritoryService service,
            CancellationToken ct) =>
        {
            var cid = ResolveCompanyId(companyId, companyIdHeader, tenantContext);
            var validation = await validator.ValidateAsync(request, ct);
            if (!validation.IsValid)
                return Results.BadRequest(new { errors = validation.Errors.Select(e => e.ErrorMessage) });

            var result = await service.CreateStateAsync(cid, request, ct);
            return result.IsSuccess
                ? Results.Created($"/api/v1/geographic-territory/states/{result.Value.Id}", result.Value)
                : Results.BadRequest(new { error = result.Error });
        }).WithName("GeoTerritory_CreateState");

        geoTerritoryGroup.MapGet("/municipalities", async (
            [FromQuery] int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? companyIdHeader,
            [FromQuery] int? stateId,
            [FromQuery] string? filter,
            ITenantContext tenantContext, IGeographicTerritoryService service,
            CancellationToken ct) =>
        {
            var cid = ResolveCompanyId(companyId, companyIdHeader, tenantContext);
            var result = await service.GetMunicipalitiesAsync(cid, stateId, filter, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(new { error = result.Error });
        }).WithName("GeoTerritory_GetMunicipalities");

        geoTerritoryGroup.MapPost("/municipalities", async (
            [FromQuery] int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? companyIdHeader,
            [FromBody] CreateMunicipalityRequest request,
            IValidator<CreateMunicipalityRequest> validator,
            ITenantContext tenantContext, IGeographicTerritoryService service,
            CancellationToken ct) =>
        {
            var cid = ResolveCompanyId(companyId, companyIdHeader, tenantContext);
            var validation = await validator.ValidateAsync(request, ct);
            if (!validation.IsValid)
                return Results.BadRequest(new { errors = validation.Errors.Select(e => e.ErrorMessage) });

            var result = await service.CreateMunicipalityAsync(cid, request, ct);
            return result.IsSuccess
                ? Results.Created($"/api/v1/geographic-territory/municipalities/{result.Value.Id}", result.Value)
                : Results.BadRequest(new { error = result.Error });
        }).WithName("GeoTerritory_CreateMunicipality");

        geoTerritoryGroup.MapGet("/settlements", async (
            [FromQuery] int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? companyIdHeader,
            [FromQuery] string? postalCode,
            [FromQuery] string? filter,
            ITenantContext tenantContext, IGeographicTerritoryService service,
            CancellationToken ct) =>
        {
            var cid = ResolveCompanyId(companyId, companyIdHeader, tenantContext);
            var result = await service.GetSettlementsAsync(cid, postalCode, filter, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(new { error = result.Error });
        }).WithName("GeoTerritory_GetSettlements");

        geoTerritoryGroup.MapPost("/settlements", async (
            [FromQuery] int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? companyIdHeader,
            [FromBody] CreatePostalCodeSettlementRequest request,
            IValidator<CreatePostalCodeSettlementRequest> validator,
            ITenantContext tenantContext, IGeographicTerritoryService service,
            CancellationToken ct) =>
        {
            var cid = ResolveCompanyId(companyId, companyIdHeader, tenantContext);
            var validation = await validator.ValidateAsync(request, ct);
            if (!validation.IsValid)
                return Results.BadRequest(new { errors = validation.Errors.Select(e => e.ErrorMessage) });

            var result = await service.CreateSettlementAsync(cid, request, ct);
            return result.IsSuccess
                ? Results.Created($"/api/v1/geographic-territory/settlements/{result.Value.Id}", result.Value)
                : Results.BadRequest(new { error = result.Error });
        }).WithName("GeoTerritory_CreateSettlement");

        geoTerritoryGroup.MapGet("/postal-codes/{postalCode}", async (
            [FromRoute] string postalCode,
            [FromQuery] int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? companyIdHeader,
            ITenantContext tenantContext, IGeographicTerritoryService service,
            CancellationToken ct) =>
        {
            var cid = ResolveCompanyId(companyId, companyIdHeader, tenantContext);
            var result = await service.LookupPostalCodeAsync(cid, postalCode, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.NotFound(new { error = result.Error });
        }).WithName("GeoTerritory_LookupPostalCode");

        geoTerritoryGroup.MapGet("/coordinates", async (
            [FromQuery] int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? companyIdHeader,
            [FromQuery] string? entityType,
            [FromQuery] string? filter,
            ITenantContext tenantContext, IGeographicTerritoryService service,
            CancellationToken ct) =>
        {
            var cid = ResolveCompanyId(companyId, companyIdHeader, tenantContext);
            var result = await service.GetCoordinatesAsync(cid, entityType, filter, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(new { error = result.Error });
        }).WithName("GeoTerritory_GetCoordinates");

        geoTerritoryGroup.MapPost("/coordinates", async (
            [FromQuery] int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? companyIdHeader,
            [FromBody] RegisterCoordinatesRequest request,
            IValidator<RegisterCoordinatesRequest> validator,
            ITenantContext tenantContext, IGeographicTerritoryService service,
            CancellationToken ct) =>
        {
            var cid = ResolveCompanyId(companyId, companyIdHeader, tenantContext);
            var validation = await validator.ValidateAsync(request, ct);
            if (!validation.IsValid)
                return Results.BadRequest(new { errors = validation.Errors.Select(e => e.ErrorMessage) });

            var result = await service.CreateCoordinatesAsync(cid, request, ct);
            return result.IsSuccess
                ? Results.Created($"/api/v1/geographic-territory/coordinates/{result.Value.Id}", result.Value)
                : Results.BadRequest(new { error = result.Error });
        }).WithName("GeoTerritory_RegisterCoordinates");

        geoTerritoryGroup.MapGet("/corridors", async (
            [FromQuery] int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? companyIdHeader,
            [FromQuery] string? filter,
            ITenantContext tenantContext, IGeographicTerritoryService service,
            CancellationToken ct) =>
        {
            var cid = ResolveCompanyId(companyId, companyIdHeader, tenantContext);
            var result = await service.GetCorridorsAsync(cid, filter, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(new { error = result.Error });
        }).WithName("GeoTerritory_GetCorridors");

        geoTerritoryGroup.MapPost("/corridors", async (
            [FromQuery] int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? companyIdHeader,
            [FromBody] CreateLogisticsCorridorRequest request,
            IValidator<CreateLogisticsCorridorRequest> validator,
            ITenantContext tenantContext, IGeographicTerritoryService service,
            CancellationToken ct) =>
        {
            var cid = ResolveCompanyId(companyId, companyIdHeader, tenantContext);
            var validation = await validator.ValidateAsync(request, ct);
            if (!validation.IsValid)
                return Results.BadRequest(new { errors = validation.Errors.Select(e => e.ErrorMessage) });

            var result = await service.CreateCorridorAsync(cid, request, ct);
            return result.IsSuccess
                ? Results.Created($"/api/v1/geographic-territory/corridors/{result.Value.Id}", result.Value)
                : Results.BadRequest(new { error = result.Error });
        }).WithName("GeoTerritory_CreateCorridor");

        geoTerritoryGroup.MapPost("/corridors/{id:int}/switch", async (
            [FromRoute] int id,
            [FromQuery] int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? companyIdHeader,
            [FromBody] SwitchCorridorRequest request,
            ITenantContext tenantContext, IGeographicTerritoryService service,
            CancellationToken ct) =>
        {
            var cid = ResolveCompanyId(companyId, companyIdHeader, tenantContext);
            var req = request with { CorridorId = id };
            var result = await service.SwitchCorridorAsync(cid, req, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(new { error = result.Error });
        }).WithName("GeoTerritory_SwitchCorridor");

        geoTerritoryGroup.MapGet("/soil-types", async (
            [FromQuery] int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? companyIdHeader,
            [FromQuery] string? filter,
            ITenantContext tenantContext, IGeographicTerritoryService service,
            CancellationToken ct) =>
        {
            var cid = ResolveCompanyId(companyId, companyIdHeader, tenantContext);
            var result = await service.GetSoilTypesAsync(cid, filter, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(new { error = result.Error });
        }).WithName("GeoTerritory_GetSoilTypes");

        geoTerritoryGroup.MapPost("/soil-types", async (
            [FromQuery] int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? companyIdHeader,
            [FromBody] CreateSoilTerrainTypeRequest request,
            IValidator<CreateSoilTerrainTypeRequest> validator,
            ITenantContext tenantContext, IGeographicTerritoryService service,
            CancellationToken ct) =>
        {
            var cid = ResolveCompanyId(companyId, companyIdHeader, tenantContext);
            var validation = await validator.ValidateAsync(request, ct);
            if (!validation.IsValid)
                return Results.BadRequest(new { errors = validation.Errors.Select(e => e.ErrorMessage) });

            var result = await service.CreateSoilTypeAsync(cid, request, ct);
            return result.IsSuccess
                ? Results.Created($"/api/v1/geographic-territory/soil-types/{result.Value.Id}", result.Value)
                : Results.BadRequest(new { error = result.Error });
        }).WithName("GeoTerritory_CreateSoilType");

        geoTerritoryGroup.MapGet("/addresses", async (
            [FromQuery] int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? companyIdHeader,
            [FromQuery] string? targetEntity,
            [FromQuery] string? filter,
            ITenantContext tenantContext, IGeographicTerritoryService service,
            CancellationToken ct) =>
        {
            var cid = ResolveCompanyId(companyId, companyIdHeader, tenantContext);
            var result = await service.GetAddressesAsync(cid, targetEntity, filter, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(new { error = result.Error });
        }).WithName("GeoTerritory_GetAddresses");

        geoTerritoryGroup.MapPost("/addresses", async (
            [FromQuery] int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? companyIdHeader,
            [FromBody] CreateGeographicAddressRequest request,
            IValidator<CreateGeographicAddressRequest> validator,
            ITenantContext tenantContext, IGeographicTerritoryService service,
            CancellationToken ct) =>
        {
            var cid = ResolveCompanyId(companyId, companyIdHeader, tenantContext);
            var validation = await validator.ValidateAsync(request, ct);
            if (!validation.IsValid)
                return Results.BadRequest(new { errors = validation.Errors.Select(e => e.ErrorMessage) });

            var result = await service.CreateAddressAsync(cid, request, ct);
            return result.IsSuccess
                ? Results.Created($"/api/v1/geographic-territory/addresses/{result.Value.Id}", result.Value)
                : Results.BadRequest(new { error = result.Error });
        }).WithName("GeoTerritory_CreateAddress");

        MapStatesLegacyParity(geoTerritoryGroup);
        MapCountriesLegacyParity(geoTerritoryGroup);
        MapD01109SoilTypesLegacyParity(geoTerritoryGroup);

        return app;
    }

    private static int ResolveCompanyId(int? companyId, int? companyIdHeader, ITenantContext ctx) =>
        companyId ?? companyIdHeader ?? (ctx.CurrentCompanyId > 0 ? ctx.CurrentCompanyId : 1);
}
