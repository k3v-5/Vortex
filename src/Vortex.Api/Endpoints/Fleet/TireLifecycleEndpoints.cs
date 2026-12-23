using System.Threading;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Routing;
using Vortex.Application.Features.TireLifecycle.Dtos;
using Vortex.Application.Features.TireLifecycle.Services;

namespace Vortex.Api.Endpoints.Fleet;

public static partial class TireLifecycleEndpoints
{
    public static IEndpointRouteBuilder MapTireLifecycleEndpoints(this IEndpointRouteBuilder app)
    {
        var tireLifecyclePhase193Group = app.MapGroup("/api/v1/tire-lifecycle")
            .WithTags("TireLifecycle")
            .RequireAuthorization();

        tireLifecyclePhase193Group.MapGet("/metrics", async (
            ITireLifecycleService service,
            CancellationToken ct) =>
        {
            var result = await service.GetMetricsAsync(ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(new { error = result.Error });
        }).WithName("TireLifecyclePhase193_GetMetrics");

        tireLifecyclePhase193Group.MapGet("/tires", async (
            [FromQuery] string? status,
            [FromQuery] int? warehouseId,
            ITireLifecycleService service,
            CancellationToken ct) =>
        {
            var result = await service.GetAllTiresAsync(status, warehouseId, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(new { error = result.Error });
        }).WithName("TireLifecyclePhase193_GetAllTires");

        tireLifecyclePhase193Group.MapGet("/tires/{id:int}", async (
            int id,
            ITireLifecycleService service,
            CancellationToken ct) =>
        {
            var result = await service.GetTireByIdAsync(id, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.NotFound(new { error = result.Error });
        }).WithName("TireLifecyclePhase193_GetTireById");

        tireLifecyclePhase193Group.MapPost("/tires", async (
            [FromBody] CreateTireMasterRequest request,
            ITireLifecycleService service,
            CancellationToken ct) =>
        {
            var result = await service.CreateTireAsync(request, ct);
            return result.IsSuccess
                ? Results.Created($"/api/v1/tire-lifecycle/tires/{result.Value!.Id}", result.Value)
                : Results.BadRequest(new { error = result.Error });
        }).WithName("TireLifecyclePhase193_CreateTire");

        tireLifecyclePhase193Group.MapPut("/tires/{id:int}", async (
            int id,
            [FromBody] UpdateTireMasterRequest request,
            ITireLifecycleService service,
            CancellationToken ct) =>
        {
            if (id != request.Id) return Results.BadRequest(new { error = "El ID de la ruta no coincide con el payload." });
            var result = await service.UpdateTireAsync(request, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(new { error = result.Error });
        }).WithName("TireLifecyclePhase193_UpdateTire");

        tireLifecyclePhase193Group.MapPost("/mounts", async (
            [FromBody] MountTireRequest request,
            ITireLifecycleService service,
            CancellationToken ct) =>
        {
            var result = await service.MountTireAsync(request, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(new { error = result.Error });
        }).WithName("TireLifecyclePhase193_MountTire");

        tireLifecyclePhase193Group.MapPost("/unmounts", async (
            [FromBody] UnmountTireRequest request,
            ITireLifecycleService service,
            CancellationToken ct) =>
        {
            var result = await service.UnmountTireAsync(request, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(new { error = result.Error });
        }).WithName("TireLifecyclePhase193_UnmountTire");

        tireLifecyclePhase193Group.MapGet("/mounts/tire/{tireId:int}", async (
            int tireId,
            ITireLifecycleService service,
            CancellationToken ct) =>
        {
            var result = await service.GetMountHistoryAsync(tireId, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(new { error = result.Error });
        }).WithName("TireLifecyclePhase193_GetMountHistory");

        tireLifecyclePhase193Group.MapGet("/mounts/unit/{unitId:int}", async (
            int unitId,
            ITireLifecycleService service,
            CancellationToken ct) =>
        {
            var result = await service.GetCurrentUnitTiresAsync(unitId, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(new { error = result.Error });
        }).WithName("TireLifecyclePhase193_GetCurrentUnitTires");

        tireLifecyclePhase193Group.MapPost("/inspections", async (
            [FromBody] RecordTireLifecycleInspectionRequest request,
            ITireLifecycleService service,
            CancellationToken ct) =>
        {
            var result = await service.CreateInspectionAsync(request, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(new { error = result.Error });
        }).WithName("TireLifecyclePhase193_RecordInspection");

        tireLifecyclePhase193Group.MapGet("/inspections/tire/{tireId:int}", async (
            int tireId,
            ITireLifecycleService service,
            CancellationToken ct) =>
        {
            var result = await service.GetTireInspectionsAsync(tireId, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(new { error = result.Error });
        }).WithName("TireLifecyclePhase193_GetTireInspections");

        tireLifecyclePhase193Group.MapGet("/retread-orders", async (
            [FromQuery] string? status,
            ITireLifecycleService service,
            CancellationToken ct) =>
        {
            var result = await service.GetRetreadOrdersAsync(status, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(new { error = result.Error });
        }).WithName("TireLifecyclePhase193_GetRetreadOrders");

        tireLifecyclePhase193Group.MapPost("/retread-orders", async (
            [FromBody] CreateRetreadOrderRequest request,
            ITireLifecycleService service,
            CancellationToken ct) =>
        {
            var result = await service.CreateRetreadOrderAsync(request, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(new { error = result.Error });
        }).WithName("TireLifecyclePhase193_CreateRetreadOrder");

        tireLifecyclePhase193Group.MapPost("/retread-orders/receive", async (
            [FromBody] ReceiveRetreadOrderRequest request,
            ITireLifecycleService service,
            CancellationToken ct) =>
        {
            var result = await service.ReceiveRetreadOrderAsync(request, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(new { error = result.Error });
        }).WithName("TireLifecyclePhase193_ReceiveRetreadOrder");

        tireLifecyclePhase193Group.MapPost("/scraps", async (
            [FromBody] ScrapTireRequest request,
            ITireLifecycleService service,
            CancellationToken ct) =>
        {
            var result = await service.ScrapTireAsync(request, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(new { error = result.Error });
        }).WithName("TireLifecyclePhase193_ScrapTire");

        tireLifecyclePhase193Group.MapGet("/scraps", async (
            ITireLifecycleService service,
            CancellationToken ct) =>
        {
            var result = await service.GetScrappedTiresAsync(ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(new { error = result.Error });
        }).WithName("TireLifecyclePhase193_GetScrappedTires");

        tireLifecyclePhase193Group.MapPost("/check-dual", async (
            [FromBody] DualPairingCheckRequest request,
            ITireLifecycleService service,
            CancellationToken ct) =>
        {
            var result = await service.CheckDualPairingAsync(request, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(new { error = result.Error });
        }).WithName("TireLifecyclePhase193_CheckDualPairing");

        tireLifecyclePhase193Group.MapGet("/brands", async (
            ITireLifecycleService service,
            CancellationToken ct) =>
        {
            var result = await service.GetBrandsAsync(ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(new { error = result.Error });
        }).WithName("TireLifecyclePhase193_GetBrands");

        tireLifecyclePhase193Group.MapPost("/brands", async (
            [FromBody] CreateTireBrandRequest request,
            ITireLifecycleService service,
            CancellationToken ct) =>
        {
            var result = await service.CreateBrandAsync(request, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(new { error = result.Error });
        }).WithName("TireLifecyclePhase193_CreateBrand");

        tireLifecyclePhase193Group.MapGet("/sizes", async (
            ITireLifecycleService service,
            CancellationToken ct) =>
        {
            var result = await service.GetSizesAsync(ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(new { error = result.Error });
        }).WithName("TireLifecyclePhase193_GetSizes");

        tireLifecyclePhase193Group.MapPost("/sizes", async (
            [FromBody] CreateTireSizeRequest request,
            ITireLifecycleService service,
            CancellationToken ct) =>
        {
            var result = await service.CreateSizeAsync(request, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(new { error = result.Error });
        }).WithName("TireLifecyclePhase193_CreateSize");

        tireLifecyclePhase193Group.MapGet("/models", async (
            ITireLifecycleService service,
            CancellationToken ct) =>
        {
            var result = await service.GetModelsAsync(ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(new { error = result.Error });
        }).WithName("TireLifecyclePhase193_GetModels");

        tireLifecyclePhase193Group.MapPost("/models", async (
            [FromBody] CreateTireModelRequest request,
            ITireLifecycleService service,
            CancellationToken ct) =>
        {
            var result = await service.CreateModelAsync(request, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(new { error = result.Error });
        }).WithName("TireLifecyclePhase193_CreateModel");

        tireLifecyclePhase193Group.MapGet("/positions", async (
            ITireLifecycleService service,
            CancellationToken ct) =>
        {
            var result = await service.GetPositionSchemesAsync(ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(new { error = result.Error });
        }).WithName("TireLifecyclePhase193_GetPositions");

        tireLifecyclePhase193Group.MapPost("/positions", async (
            [FromBody] CreateTirePositionSchemeRequest request,
            ITireLifecycleService service,
            CancellationToken ct) =>
        {
            var result = await service.CreatePositionSchemeAsync(request, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(new { error = result.Error });
        }).WithName("TireLifecyclePhase193_CreatePosition");

        tireLifecyclePhase193Group.MapGet("/damages", async (
            ITireLifecycleService service,
            CancellationToken ct) =>
        {
            var result = await service.GetDamageTypesAsync(ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(new { error = result.Error });
        }).WithName("TireLifecyclePhase193_GetDamages");

        tireLifecyclePhase193Group.MapPost("/damages", async (
            [FromBody] CreateTireDamageTypeRequest request,
            ITireLifecycleService service,
            CancellationToken ct) =>
        {
            var result = await service.CreateDamageTypeAsync(request, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(new { error = result.Error });
        }).WithName("TireLifecyclePhase193_CreateDamage");

        MapDamageClassificationsLegacyParity(tireLifecyclePhase193Group);
        MapTireDamageCatalogLegacyParity(tireLifecyclePhase193Group);
        MapInspectionsLegacyParity(tireLifecyclePhase193Group);
        MapTiresAndRetreadLegacyParity(tireLifecyclePhase193Group);
        MapMarcaLlantasLegacyParity(tireLifecyclePhase193Group);
        MapMedidasLlantasLegacyParity(tireLifecyclePhase193Group);
        MapTireModelsLegacyParity(tireLifecyclePhase193Group);
        TireLifecycleEndpointsD0191TirePositionsLegacyParity.MapD0191TirePositionsLegacyParity(tireLifecyclePhase193Group);
        MapD01106TireUsageTypesLegacyParity(tireLifecyclePhase193Group);
        MapD01107TireTypesLegacyParity(tireLifecyclePhase193Group);
        MapD01204TireReportsLegacyParity(tireLifecyclePhase193Group);
        MapWave03TrafficLightLegacyParity(tireLifecyclePhase193Group);

        return app;
    }
}
