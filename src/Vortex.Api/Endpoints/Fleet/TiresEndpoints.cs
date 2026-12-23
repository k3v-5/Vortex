using System.Linq;
using System.Threading;
using FluentValidation;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Routing;
using Vortex.Application.Dtos;
using Vortex.Application.Interfaces;
using Vortex.Common.Results;

namespace Vortex.Api.Endpoints.Fleet;

public static partial class TiresEndpoints
{
    public static IEndpointRouteBuilder MapTiresEndpoints(this IEndpointRouteBuilder app)
    {
        var tiresGroup = app.MapGroup("/api/v1/tires").WithTags("Tire Management & TPMS");

        tiresGroup.MapGet("/summary", async (
            ITireManagementService service,
            CancellationToken ct) =>
        {
            var result = await service.GetSummaryAsync(ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(result);
        }).WithName("GetTireManagementSummary");

        tiresGroup.MapGet("", async (
            string? status,
            string? axleType,
            ITireManagementService service,
            CancellationToken ct) =>
        {
            var result = await service.GetTiresAsync(status, axleType, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(result);
        }).WithName("GetTires");

        tiresGroup.MapGet("/{id:int}", async (
            int id,
            ITireManagementService service,
            CancellationToken ct) =>
        {
            var result = await service.GetTireByIdAsync(id, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.NotFound(result);
        }).WithName("GetTireManagementById");

        tiresGroup.MapPost("", async (
            CreateTireAssetRequest request,
            IValidator<CreateTireAssetRequest> validator,
            ITireManagementService service,
            CancellationToken ct) =>
        {
            var validationResult = await validator.ValidateAsync(request, ct);
            if (!validationResult.IsValid)
            {
                return Results.BadRequest(Result<TireAssetDto>.Failure(
                    string.Join("; ", validationResult.Errors.Select(e => e.ErrorMessage)), "VALIDATION_ERROR"));
            }

            var result = await service.CreateTireAsync(request, ct);
            return result.IsSuccess ? Results.Created($"/api/v1/tires/{result.Value.Id}", result.Value) : Results.BadRequest(result);
        }).WithName("CreateTireManagementAsset");

        tiresGroup.MapPost("/mount", async (
            MountTireRequest request,
            IValidator<MountTireRequest> validator,
            ITireManagementService service,
            CancellationToken ct) =>
        {
            var validationResult = await validator.ValidateAsync(request, ct);
            if (!validationResult.IsValid)
            {
                return Results.BadRequest(Result<TirePositionAssignmentDto>.Failure(
                    string.Join("; ", validationResult.Errors.Select(e => e.ErrorMessage)), "VALIDATION_ERROR"));
            }

            var result = await service.MountTireAsync(request, ct);
            return result.IsSuccess ? Results.Created($"/api/v1/tires/assignments/{result.Value.Id}", result.Value) : Results.BadRequest(result);
        }).WithName("MountTirePosition");

        tiresGroup.MapPost("/{id:int}/dismount", async (
            int id,
            DismountTireRequest request,
            IValidator<DismountTireRequest> validator,
            ITireManagementService service,
            CancellationToken ct) =>
        {
            var validationResult = await validator.ValidateAsync(request, ct);
            if (!validationResult.IsValid)
            {
                return Results.BadRequest(Result<TirePositionAssignmentDto>.Failure(
                    string.Join("; ", validationResult.Errors.Select(e => e.ErrorMessage)), "VALIDATION_ERROR"));
            }

            var result = await service.DismountTireAsync(id, request, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(result);
        }).WithName("DismountTire");

        tiresGroup.MapGet("/assignments", async (
            int? unitId,
            ITireManagementService service,
            CancellationToken ct) =>
        {
            var result = await service.GetActiveAssignmentsAsync(unitId, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(result);
        }).WithName("GetActiveTireAssignments");

        tiresGroup.MapPost("/inspections", async (
            RecordTireInspectionRequest request,
            IValidator<RecordTireInspectionRequest> validator,
            ITireManagementService service,
            CancellationToken ct) =>
        {
            var validationResult = await validator.ValidateAsync(request, ct);
            if (!validationResult.IsValid)
            {
                return Results.BadRequest(Result<TireInspectionLogDto>.Failure(
                    string.Join("; ", validationResult.Errors.Select(e => e.ErrorMessage)), "VALIDATION_ERROR"));
            }

            var result = await service.CreateInspectionAsync(request, ct);
            return result.IsSuccess ? Results.Created($"/api/v1/tires/inspections/{result.Value.Id}", result.Value) : Results.BadRequest(result);
        }).WithName("RecordTireInspection");

        tiresGroup.MapGet("/inspections", async (
            int? tireId,
            int? unitId,
            ITireManagementService service,
            CancellationToken ct) =>
        {
            var result = await service.GetInspectionsAsync(tireId, unitId, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(result);
        }).WithName("GetTireInspections");

        tiresGroup.MapPost("/retreads", async (
            CreateTireRetreadOrderRequest request,
            IValidator<CreateTireRetreadOrderRequest> validator,
            ITireManagementService service,
            CancellationToken ct) =>
        {
            var validationResult = await validator.ValidateAsync(request, ct);
            if (!validationResult.IsValid)
            {
                return Results.BadRequest(Result<TireRetreadOrderDto>.Failure(
                    string.Join("; ", validationResult.Errors.Select(e => e.ErrorMessage)), "VALIDATION_ERROR"));
            }

            var result = await service.CreateRetreadOrderAsync(request, ct);
            return result.IsSuccess ? Results.Created($"/api/v1/tires/retreads/{result.Value.Id}", result.Value) : Results.BadRequest(result);
        }).WithName("CreateTireRetreadOrder");

        tiresGroup.MapPost("/retreads/{id:int}/receive", async (
            int id,
            ReceiveRetreadOrderRequest request,
            ITireManagementService service,
            CancellationToken ct) =>
        {
            var result = await service.ReceiveRetreadOrderAsync(id, request, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(result);
        }).WithName("ReceiveRetreadOrder");

        tiresGroup.MapGet("/retreads", async (
            string? status,
            ITireManagementService service,
            CancellationToken ct) =>
        {
            var result = await service.GetRetreadOrdersAsync(status, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(result);
        }).WithName("GetTireRetreadOrders");

        tiresGroup.MapPost("/tpms/telemetry", async (
            IngestTpmsTelemetryRequest request,
            IValidator<IngestTpmsTelemetryRequest> validator,
            ITireManagementService service,
            CancellationToken ct) =>
        {
            var validationResult = await validator.ValidateAsync(request, ct);
            if (!validationResult.IsValid)
            {
                return Results.BadRequest(Result<TireTpmsSensorTelemetryDto>.Failure(
                    string.Join("; ", validationResult.Errors.Select(e => e.ErrorMessage)), "VALIDATION_ERROR"));
            }

            var result = await service.IngestTpmsTelemetryAsync(request, ct);
            return result.IsSuccess ? Results.Created($"/api/v1/tires/tpms/telemetry/{result.Value.Id}", result.Value) : Results.BadRequest(result);
        }).WithName("IngestTpmsTelemetry");

        tiresGroup.MapGet("/tpms/telemetry", async (
            int? unitId,
            bool onlyAlerts,
            ITireManagementService service,
            CancellationToken ct) =>
        {
            var result = await service.GetLatestTpmsReadingsAsync(unitId, onlyAlerts, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(result);
        }).WithName("GetLatestTpmsReadings");

        MapWave14TiresPickEndpoints(tiresGroup);
        MapWave18TiresOtherEndpoints(tiresGroup);
        MapWave21TiresOtherEndpoints(tiresGroup);
        MapWave22TiresOtherEndpoints(tiresGroup);
        MapWave23TiresOtherEndpoints(tiresGroup);

        return app;
    }
}
