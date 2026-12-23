using System.Threading;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Routing;
using Vortex.Application.Dtos;
using Vortex.Application.Interfaces;

namespace Vortex.Api.Endpoints.Fleet;

public static partial class TireLifecycleTelemetryEndpoints
{
    public static IEndpointRouteBuilder MapTireLifecycleTelemetryEndpoints(this IEndpointRouteBuilder app)
    {
        var tireLifecycleGroup = app.MapGroup("/api/v1/tire-lifecycle-telemetry").WithTags("Tire Lifecycle, Telemetry & Retreading (Phase 88)");

        tireLifecycleGroup.MapGet("/dashboard-summary", async (ITireLifecycleTelemetryService service, CancellationToken ct) =>
        {
            var result = await service.GetDashboardSummaryAsync(ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(result.Error);
        }).WithName("TireLifecycle_GetDashboardSummary");

        tireLifecycleGroup.MapGet("/axle-positions", async (string? vehicleConfig, ITireLifecycleTelemetryService service, CancellationToken ct) =>
        {
            var result = await service.GetAxleSchemePositionsAsync(vehicleConfig, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(result.Error);
        }).WithName("TireLifecycle_GetAxleSchemePositions");

        tireLifecycleGroup.MapPost("/axle-positions", async (CreateTireAxleSchemePositionDto request, ITireLifecycleTelemetryService service, CancellationToken ct) =>
        {
            var result = await service.CreateAxleSchemePositionAsync(request, ct);
            return result.IsSuccess ? Results.Created($"/api/v1/tire-lifecycle-telemetry/axle-positions/{result.Value.Id}", result.Value) : Results.BadRequest(result.Error);
        }).WithName("TireLifecycle_CreateAxleSchemePosition");

        tireLifecycleGroup.MapGet("/model-designs", async (string? brand, ITireLifecycleTelemetryService service, CancellationToken ct) =>
        {
            var result = await service.GetModelDesignsAsync(brand, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(result.Error);
        }).WithName("TireLifecycle_GetModelDesigns");

        tireLifecycleGroup.MapPost("/model-designs", async (CreateTireModelDesignDto request, ITireLifecycleTelemetryService service, CancellationToken ct) =>
        {
            var result = await service.CreateModelDesignAsync(request, ct);
            return result.IsSuccess ? Results.Created($"/api/v1/tire-lifecycle-telemetry/model-designs/{result.Value.Id}", result.Value) : Results.BadRequest(result.Error);
        }).WithName("TireLifecycle_CreateModelDesign");

        tireLifecycleGroup.MapGet("/specifications", async (string? condition, bool? isMounted, ITireLifecycleTelemetryService service, CancellationToken ct) =>
        {
            var result = await service.GetTireSpecificationsAsync(condition, isMounted, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(result.Error);
        }).WithName("TireLifecycle_GetTireSpecifications");

        tireLifecycleGroup.MapPost("/specifications", async (CreateTireSpecificationDto request, ITireLifecycleTelemetryService service, CancellationToken ct) =>
        {
            var result = await service.CreateTireSpecificationAsync(request, ct);
            return result.IsSuccess ? Results.Created($"/api/v1/tire-lifecycle-telemetry/specifications/{result.Value.Id}", result.Value) : Results.BadRequest(result.Error);
        }).WithName("TireLifecycle_CreateTireSpecification");

        tireLifecycleGroup.MapPost("/mount", async (MountTireRequestDto request, ITireLifecycleTelemetryService service, CancellationToken ct) =>
        {
            var result = await service.MountTireAsync(request, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(result.Error);
        }).WithName("TireLifecycle_MountTire");

        tireLifecycleGroup.MapPost("/dismount", async (DismountTireRequestDto request, ITireLifecycleTelemetryService service, CancellationToken ct) =>
        {
            var result = await service.DismountTireAsync(request, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(result.Error);
        }).WithName("TireLifecycle_DismountTire");

        tireLifecycleGroup.MapGet("/damage-diagnoses", async (string? tireCode, ITireLifecycleTelemetryService service, CancellationToken ct) =>
        {
            var result = await service.GetDamageDiagnosesAsync(tireCode, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(result.Error);
        }).WithName("TireLifecycle_GetDamageDiagnoses");

        tireLifecycleGroup.MapPost("/damage-diagnoses", async (CreateTireDamageDiagnosisDto request, ITireLifecycleTelemetryService service, CancellationToken ct) =>
        {
            var result = await service.CreateDamageDiagnosisAsync(request, ct);
            return result.IsSuccess ? Results.Created($"/api/v1/tire-lifecycle-telemetry/damage-diagnoses/{result.Value.Id}", result.Value) : Results.BadRequest(result.Error);
        }).WithName("TireLifecycle_CreateDamageDiagnosis");

        tireLifecycleGroup.MapGet("/roadside-services", async (string? unitPlate, ITireLifecycleTelemetryService service, CancellationToken ct) =>
        {
            var result = await service.GetRoadsideEmergencyServicesAsync(unitPlate, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(result.Error);
        }).WithName("TireLifecycle_GetRoadsideServices");

        tireLifecycleGroup.MapPost("/roadside-services", async (CreateRoadsideEmergencyServiceDto request, ITireLifecycleTelemetryService service, CancellationToken ct) =>
        {
            var result = await service.CreateRoadsideEmergencyServiceAsync(request, ct);
            return result.IsSuccess ? Results.Created($"/api/v1/tire-lifecycle-telemetry/roadside-services/{result.Value.Id}", result.Value) : Results.BadRequest(result.Error);
        }).WithName("TireLifecycle_CreateRoadsideService");

        tireLifecycleGroup.MapGet("/retread-batches", async (string? batchFolio, ITireLifecycleTelemetryService service, CancellationToken ct) =>
        {
            var result = await service.GetRetreadBatchItemsAsync(batchFolio, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(result.Error);
        }).WithName("TireLifecycle_GetRetreadBatches");

        tireLifecycleGroup.MapPost("/retread-batches", async (CreateRetreadBatchItemDto request, ITireLifecycleTelemetryService service, CancellationToken ct) =>
        {
            var result = await service.CreateRetreadBatchItemAsync(request, ct);
            return result.IsSuccess ? Results.Created($"/api/v1/tire-lifecycle-telemetry/retread-batches/{result.Value.Id}", result.Value) : Results.BadRequest(result.Error);
        }).WithName("TireLifecycle_CreateRetreadBatchItem");

        MapRoadsideTalachasLegacyParity(tireLifecycleGroup);

        return app;
    }
}
