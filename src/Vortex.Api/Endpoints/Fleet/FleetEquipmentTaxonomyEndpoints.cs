using System;
using System.Linq;
using System.Threading;
using FluentValidation;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Routing;
using Vortex.Application.Features.FleetEquipmentTaxonomy.DTOs;
using Vortex.Application.Features.FleetEquipmentTaxonomy.Services;
using Vortex.Application.Tenancy;

namespace Vortex.Api.Endpoints.Fleet;

public static partial class FleetEquipmentTaxonomyEndpoints
{
    public static IEndpointRouteBuilder MapFleetEquipmentTaxonomyEndpoints(this IEndpointRouteBuilder app)
    {
        var fleetTaxonomyGroup = app.MapGroup("/api/v1/fleet-taxonomy")
            .WithTags("FleetEquipmentTaxonomy - Taxonomía Maestra de Flota, Equipos y Refacciones");

        fleetTaxonomyGroup.MapGet("/kpis", async (
            [FromQuery] int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? companyIdHeader,
            ITenantContext tenantContext, IFleetEquipmentTaxonomyService service,
            CancellationToken ct) =>
        {
            var cid = ResolveCompanyId(companyId, companyIdHeader, tenantContext);
            var kpis = await service.GetKpisAsync(cid, ct);
            return Results.Ok(kpis);
        }).WithName("FleetTaxonomy_GetKpis");

        fleetTaxonomyGroup.MapGet("/manufacturers", async (
            [FromQuery] int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? companyIdHeader,
            ITenantContext tenantContext, IFleetEquipmentTaxonomyService service,
            CancellationToken ct) =>
        {
            var cid = ResolveCompanyId(companyId, companyIdHeader, tenantContext);
            var list = await service.GetManufacturersAsync(cid, ct);
            return Results.Ok(list);
        }).WithName("FleetTaxonomy_GetManufacturers");

        fleetTaxonomyGroup.MapGet("/manufacturers/{id:int}", async (
            int id,
            [FromQuery] int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? companyIdHeader,
            ITenantContext tenantContext, IFleetEquipmentTaxonomyService service,
            CancellationToken ct) =>
        {
            var cid = ResolveCompanyId(companyId, companyIdHeader, tenantContext);
            var item = await service.GetManufacturerByIdAsync(id, cid, ct);
            return item is not null ? Results.Ok(item) : Results.NotFound(new { error = $"Fabricante {id} no encontrado." });
        }).WithName("FleetTaxonomy_GetManufacturerById");

        fleetTaxonomyGroup.MapPost("/manufacturers", async (
            [FromQuery] int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? companyIdHeader,
            [FromBody] CreateManufacturerRequest request,
            IValidator<CreateManufacturerRequest> validator,
            ITenantContext tenantContext, IFleetEquipmentTaxonomyService service,
            CancellationToken ct) =>
        {
            var cid = companyId ?? companyIdHeader ?? request.CompanyId;
            var req = request with { CompanyId = cid };
            var validation = await validator.ValidateAsync(req, ct);
            if (!validation.IsValid)
                return Results.BadRequest(new { errors = validation.Errors.Select(e => e.ErrorMessage) });

            var result = await service.CreateManufacturerAsync(req, ct);
            return Results.Created($"/api/v1/fleet-taxonomy/manufacturers/{result.Id}", result);
        }).WithName("FleetTaxonomy_CreateManufacturer");

        fleetTaxonomyGroup.MapGet("/brands", async (
            [FromQuery] int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? companyIdHeader,
            ITenantContext tenantContext, IFleetEquipmentTaxonomyService service,
            CancellationToken ct) =>
        {
            var cid = ResolveCompanyId(companyId, companyIdHeader, tenantContext);
            var list = await service.GetBrandsAsync(cid, ct);
            return Results.Ok(list);
        }).WithName("FleetTaxonomy_GetBrands");

        fleetTaxonomyGroup.MapGet("/brands/{id:int}", async (
            int id,
            [FromQuery] int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? companyIdHeader,
            ITenantContext tenantContext, IFleetEquipmentTaxonomyService service,
            CancellationToken ct) =>
        {
            var cid = ResolveCompanyId(companyId, companyIdHeader, tenantContext);
            var item = await service.GetBrandByIdAsync(id, cid, ct);
            return item is not null ? Results.Ok(item) : Results.NotFound(new { error = $"Marca {id} no encontrada." });
        }).WithName("FleetTaxonomy_GetBrandById");

        fleetTaxonomyGroup.MapPost("/brands", async (
            [FromQuery] int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? companyIdHeader,
            [FromBody] CreateBrandRequest request,
            IValidator<CreateBrandRequest> validator,
            ITenantContext tenantContext, IFleetEquipmentTaxonomyService service,
            CancellationToken ct) =>
        {
            var cid = companyId ?? companyIdHeader ?? request.CompanyId;
            var req = request with { CompanyId = cid };
            var validation = await validator.ValidateAsync(req, ct);
            if (!validation.IsValid)
                return Results.BadRequest(new { errors = validation.Errors.Select(e => e.ErrorMessage) });

            var result = await service.CreateBrandAsync(req, ct);
            return Results.Created($"/api/v1/fleet-taxonomy/brands/{result.Id}", result);
        }).WithName("FleetTaxonomy_CreateBrand");

        fleetTaxonomyGroup.MapGet("/models", async (
            [FromQuery] int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? companyIdHeader,
            ITenantContext tenantContext, IFleetEquipmentTaxonomyService service,
            CancellationToken ct) =>
        {
            var cid = ResolveCompanyId(companyId, companyIdHeader, tenantContext);
            var list = await service.GetVehicleModelsAsync(cid, ct);
            return Results.Ok(list);
        }).WithName("FleetTaxonomy_GetModels");

        fleetTaxonomyGroup.MapGet("/models/{id:int}", async (
            int id,
            [FromQuery] int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? companyIdHeader,
            ITenantContext tenantContext, IFleetEquipmentTaxonomyService service,
            CancellationToken ct) =>
        {
            var cid = ResolveCompanyId(companyId, companyIdHeader, tenantContext);
            var item = await service.GetVehicleModelByIdAsync(id, cid, ct);
            return item is not null ? Results.Ok(item) : Results.NotFound(new { error = $"Modelo {id} no encontrado." });
        }).WithName("FleetTaxonomy_GetModelById");

        fleetTaxonomyGroup.MapPost("/models", async (
            [FromQuery] int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? companyIdHeader,
            [FromBody] CreateVehicleModelRequest request,
            IValidator<CreateVehicleModelRequest> validator,
            ITenantContext tenantContext, IFleetEquipmentTaxonomyService service,
            CancellationToken ct) =>
        {
            var cid = companyId ?? companyIdHeader ?? request.CompanyId;
            var req = request with { CompanyId = cid };
            var validation = await validator.ValidateAsync(req, ct);
            if (!validation.IsValid)
                return Results.BadRequest(new { errors = validation.Errors.Select(e => e.ErrorMessage) });

            var result = await service.CreateVehicleModelAsync(req, ct);
            return Results.Created($"/api/v1/fleet-taxonomy/models/{result.Id}", result);
        }).WithName("FleetTaxonomy_CreateVehicleModel");

        fleetTaxonomyGroup.MapGet("/families", async (
            [FromQuery] int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? companyIdHeader,
            ITenantContext tenantContext, IFleetEquipmentTaxonomyService service,
            CancellationToken ct) =>
        {
            var cid = ResolveCompanyId(companyId, companyIdHeader, tenantContext);
            var list = await service.GetProductFamiliesAsync(cid, ct);
            return Results.Ok(list);
        }).WithName("FleetTaxonomy_GetProductFamilies");

        fleetTaxonomyGroup.MapGet("/families/{id:int}", async (
            int id,
            [FromQuery] int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? companyIdHeader,
            ITenantContext tenantContext, IFleetEquipmentTaxonomyService service,
            CancellationToken ct) =>
        {
            var cid = ResolveCompanyId(companyId, companyIdHeader, tenantContext);
            var item = await service.GetProductFamilyByIdAsync(id, cid, ct);
            return item is not null ? Results.Ok(item) : Results.NotFound(new { error = $"Familia {id} no encontrada." });
        }).WithName("FleetTaxonomy_GetProductFamilyById");

        fleetTaxonomyGroup.MapPost("/families", async (
            [FromQuery] int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? companyIdHeader,
            [FromBody] CreateProductFamilyRequest request,
            IValidator<CreateProductFamilyRequest> validator,
            ITenantContext tenantContext, IFleetEquipmentTaxonomyService service,
            CancellationToken ct) =>
        {
            var cid = companyId ?? companyIdHeader ?? request.CompanyId;
            var req = request with { CompanyId = cid };
            var validation = await validator.ValidateAsync(req, ct);
            if (!validation.IsValid)
                return Results.BadRequest(new { errors = validation.Errors.Select(e => e.ErrorMessage) });

            var result = await service.CreateProductFamilyAsync(req, ct);
            return Results.Created($"/api/v1/fleet-taxonomy/families/{result.Id}", result);
        }).WithName("FleetTaxonomy_CreateProductFamily");

        fleetTaxonomyGroup.MapGet("/series", async (
            [FromQuery] int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? companyIdHeader,
            ITenantContext tenantContext, IFleetEquipmentTaxonomyService service,
            CancellationToken ct) =>
        {
            var cid = ResolveCompanyId(companyId, companyIdHeader, tenantContext);
            var list = await service.GetEquipmentSeriesAsync(cid, ct);
            return Results.Ok(list);
        }).WithName("FleetTaxonomy_GetEquipmentSeries");

        fleetTaxonomyGroup.MapGet("/series/{id:int}", async (
            int id,
            [FromQuery] int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? companyIdHeader,
            ITenantContext tenantContext, IFleetEquipmentTaxonomyService service,
            CancellationToken ct) =>
        {
            var cid = ResolveCompanyId(companyId, companyIdHeader, tenantContext);
            var item = await service.GetEquipmentSeriesByIdAsync(id, cid, ct);
            return item is not null ? Results.Ok(item) : Results.NotFound(new { error = $"Serie {id} no encontrada." });
        }).WithName("FleetTaxonomy_GetEquipmentSeriesById");

        fleetTaxonomyGroup.MapPost("/series", async (
            [FromQuery] int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? companyIdHeader,
            [FromBody] CreateEquipmentSeriesRequest request,
            IValidator<CreateEquipmentSeriesRequest> validator,
            ITenantContext tenantContext, IFleetEquipmentTaxonomyService service,
            CancellationToken ct) =>
        {
            var cid = companyId ?? companyIdHeader ?? request.CompanyId;
            var req = request with { CompanyId = cid };
            var validation = await validator.ValidateAsync(req, ct);
            if (!validation.IsValid)
                return Results.BadRequest(new { errors = validation.Errors.Select(e => e.ErrorMessage) });

            var result = await service.CreateEquipmentSeriesAsync(req, ct);
            return Results.Created($"/api/v1/fleet-taxonomy/series/{result.Id}", result);
        }).WithName("FleetTaxonomy_CreateEquipmentSeries");

        fleetTaxonomyGroup.MapGet("/serial-numbers", async (
            [FromQuery] int? companyId,
            [FromQuery] int? seriesId,
            [FromHeader(Name = "X-Company-Id")] int? companyIdHeader,
            ITenantContext tenantContext, IFleetEquipmentTaxonomyService service,
            CancellationToken ct) =>
        {
            var cid = ResolveCompanyId(companyId, companyIdHeader, tenantContext);
            var list = await service.GetSerialNumbersAsync(cid, seriesId, ct);
            return Results.Ok(list);
        }).WithName("FleetTaxonomy_GetSerialNumbers");

        fleetTaxonomyGroup.MapPost("/serial-numbers", async (
            [FromQuery] int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? companyIdHeader,
            [FromBody] RegisterSerialNumberRequest request,
            IValidator<RegisterSerialNumberRequest> validator,
            ITenantContext tenantContext, IFleetEquipmentTaxonomyService service,
            CancellationToken ct) =>
        {
            var cid = companyId ?? companyIdHeader ?? request.CompanyId;
            var req = request with { CompanyId = cid };
            var validation = await validator.ValidateAsync(req, ct);
            if (!validation.IsValid)
                return Results.BadRequest(new { errors = validation.Errors.Select(e => e.ErrorMessage) });

            var result = await service.RegisterSerialNumberAsync(req, ct);
            return Results.Created($"/api/v1/fleet-taxonomy/serial-numbers/{result.Id}", result);
        }).WithName("FleetTaxonomy_RegisterSerialNumber");

        fleetTaxonomyGroup.MapGet("/cargo-types", async (
            [FromQuery] int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? companyIdHeader,
            ITenantContext tenantContext, IFleetEquipmentTaxonomyService service,
            CancellationToken ct) =>
        {
            var cid = ResolveCompanyId(companyId, companyIdHeader, tenantContext);
            var list = await service.GetCargoTypesAsync(cid, ct);
            return Results.Ok(list);
        }).WithName("FleetTaxonomy_GetCargoTypes");

        fleetTaxonomyGroup.MapPost("/cargo-types", async (
            [FromQuery] int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? companyIdHeader,
            [FromBody] CreateCargoTypeRequest request,
            IValidator<CreateCargoTypeRequest> validator,
            ITenantContext tenantContext, IFleetEquipmentTaxonomyService service,
            CancellationToken ct) =>
        {
            var cid = companyId ?? companyIdHeader ?? request.CompanyId;
            var req = request with { CompanyId = cid };
            var validation = await validator.ValidateAsync(req, ct);
            if (!validation.IsValid)
                return Results.BadRequest(new { errors = validation.Errors.Select(e => e.ErrorMessage) });

            var result = await service.CreateCargoTypeAsync(req, ct);
            return Results.Created($"/api/v1/fleet-taxonomy/cargo-types/{result.Id}", result);
        }).WithName("FleetTaxonomy_CreateCargoType");

        fleetTaxonomyGroup.MapGet("/vehicle-configs", async (
            [FromQuery] int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? companyIdHeader,
            ITenantContext tenantContext, IFleetEquipmentTaxonomyService service,
            CancellationToken ct) =>
        {
            var cid = ResolveCompanyId(companyId, companyIdHeader, tenantContext);
            var list = await service.GetVehicleConfigurationsAsync(cid, ct);
            return Results.Ok(list);
        }).WithName("FleetTaxonomy_GetVehicleConfigs");

        fleetTaxonomyGroup.MapPost("/vehicle-configs", async (
            [FromQuery] int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? companyIdHeader,
            [FromBody] CreateVehicleConfigRequest request,
            IValidator<CreateVehicleConfigRequest> validator,
            ITenantContext tenantContext, IFleetEquipmentTaxonomyService service,
            CancellationToken ct) =>
        {
            var cid = companyId ?? companyIdHeader ?? request.CompanyId;
            var req = request with { CompanyId = cid };
            var validation = await validator.ValidateAsync(req, ct);
            if (!validation.IsValid)
                return Results.BadRequest(new { errors = validation.Errors.Select(e => e.ErrorMessage) });

            var result = await service.CreateVehicleConfigurationAsync(req, ct);
            return Results.Created($"/api/v1/fleet-taxonomy/vehicle-configs/{result.Id}", result);
        }).WithName("FleetTaxonomy_CreateVehicleConfig");

        fleetTaxonomyGroup.MapGet("/fuel-targets", async (
            [FromQuery] int? companyId,
            [FromQuery] int? vehicleModelId,
            [FromHeader(Name = "X-Company-Id")] int? companyIdHeader,
            ITenantContext tenantContext, IFleetEquipmentTaxonomyService service,
            CancellationToken ct) =>
        {
            var cid = ResolveCompanyId(companyId, companyIdHeader, tenantContext);
            var list = await service.GetModelYearFuelTargetsAsync(cid, vehicleModelId, ct);
            return Results.Ok(list);
        }).WithName("FleetTaxonomy_GetFuelTargets");

        fleetTaxonomyGroup.MapPost("/fuel-targets", async (
            [FromQuery] int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? companyIdHeader,
            [FromBody] CreateModelYearFuelTargetRequest request,
            IValidator<CreateModelYearFuelTargetRequest> validator,
            ITenantContext tenantContext, IFleetEquipmentTaxonomyService service,
            CancellationToken ct) =>
        {
            var cid = companyId ?? companyIdHeader ?? request.CompanyId;
            var req = request with { CompanyId = cid };
            var validation = await validator.ValidateAsync(req, ct);
            if (!validation.IsValid)
                return Results.BadRequest(new { errors = validation.Errors.Select(e => e.ErrorMessage) });

            var result = await service.CreateModelYearFuelTargetAsync(req, ct);
            return Results.Created($"/api/v1/fleet-taxonomy/fuel-targets/{result.Id}", result);
        }).WithName("FleetTaxonomy_CreateModelYearFuelTarget");

        MapPerformanceCategoriesParity(fleetTaxonomyGroup);
        MapManufacturersLegacyParity(fleetTaxonomyGroup);
        MapProductFamiliesLegacyParity(fleetTaxonomyGroup);
        MapVehicleBrandsLegacyParity(fleetTaxonomyGroup);
        MapProductBrandsLegacyParity(fleetTaxonomyGroup);
        MapVehicleModelsLegacyParity(fleetTaxonomyGroup);
        MapHeavyVehicleModelsLegacyParity(fleetTaxonomyGroup);
        MapModelYearYieldTariffsLegacyParity(fleetTaxonomyGroup);
        MapD01105UnitAssetTypesLegacyParity(fleetTaxonomyGroup);
        MapD01106CargoTypesLegacyParity(fleetTaxonomyGroup);
        MapD01109VehicleTypesLegacyParity(fleetTaxonomyGroup);

        return app;
    }

    private static int ResolveCompanyId(int? companyId, int? companyIdHeader, ITenantContext ctx) =>
        companyId ?? companyIdHeader ?? (ctx.CurrentCompanyId > 0 ? ctx.CurrentCompanyId : 1);
}
