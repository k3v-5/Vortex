namespace Vortex.Api.Endpoints.Fleet;

using Microsoft.AspNetCore.Mvc;
using Vortex.Application.Features.FixedAssets.Dtos;
using Vortex.Application.Features.FixedAssets.Services;

public static class FixedAssetsEndpoints
{
    public static IEndpointRouteBuilder MapFixedAssetsEndpoints(this IEndpointRouteBuilder app)
    {
        var fixedAssetsGroup = app.MapGroup("/api/v1/fixed-assets").WithTags("FixedAssets - Activos Fijos, Flota Capitalizable y Telemetría");

        fixedAssetsGroup.MapGet("/assets", async (
            int? categoryId,
            int? status,
            string? searchTerm,
            IFixedAssetsService service,
            CancellationToken ct) =>
        {
            var result = await service.GetAssetsAsync(categoryId, status, searchTerm, ct);
            return Results.Ok(result);
        }).WithName("FixedAssets_GetAssets");

        fixedAssetsGroup.MapGet("/assets/{id:int}", async (
            int id,
            IFixedAssetsService service,
            CancellationToken ct) =>
        {
            var result = await service.GetAssetDetailAsync(id, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.NotFound(new { error = result.Error });
        }).WithName("FixedAssets_GetAssetDetail");

        fixedAssetsGroup.MapPost("/assets", async (
            CreateOrUpdateAssetPayload payload,
            IFixedAssetsService service,
            CancellationToken ct) =>
        {
            var result = await service.CreateOrUpdateAssetAsync(null, payload, ct);
            return result.IsSuccess ? Results.Created($"/api/v1/fixed-assets/assets/{result.Value!.Id}", result.Value) : Results.BadRequest(new { error = result.Error });
        }).WithName("FixedAssets_CreateAsset");

        fixedAssetsGroup.MapPut("/assets/{id:int}", async (
            int id,
            CreateOrUpdateAssetPayload payload,
            IFixedAssetsService service,
            CancellationToken ct) =>
        {
            var result = await service.CreateOrUpdateAssetAsync(id, payload, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(new { error = result.Error });
        }).WithName("FixedAssets_UpdateAsset");

        fixedAssetsGroup.MapGet("/categories", async (
            IFixedAssetsService service,
            CancellationToken ct) =>
        {
            var result = await service.GetCategoriesAsync(ct);
            return Results.Ok(result);
        }).WithName("FixedAssets_GetCategories");

        fixedAssetsGroup.MapPost("/categories", async (
            CreateAssetCategoryPayload payload,
            IFixedAssetsService service,
            CancellationToken ct) =>
        {
            var result = await service.CreateCategoryAsync(payload, ct);
            return result.IsSuccess ? Results.Created($"/api/v1/fixed-assets/categories/{result.Value!.Id}", result.Value) : Results.BadRequest(new { error = result.Error });
        }).WithName("FixedAssets_CreateCategory");

        fixedAssetsGroup.MapGet("/telemetry/positions", async (
            IFixedAssetsService service,
            CancellationToken ct) =>
        {
            var result = await service.GetFleetPositionsAsync(ct);
            return Results.Ok(result);
        }).WithName("FixedAssets_GetPositions");

        fixedAssetsGroup.MapPost("/telemetry/positions", async (
            IngestTelemetryPositionPayload payload,
            IFixedAssetsService service,
            CancellationToken ct) =>
        {
            var result = await service.IngestTelemetryPositionAsync(payload, ct);
            return result.IsSuccess ? Results.Created($"/api/v1/fixed-assets/telemetry/positions/{result.Value!.Id}", result.Value) : Results.BadRequest(new { error = result.Error });
        }).WithName("FixedAssets_IngestPosition");

        fixedAssetsGroup.MapGet("/invoices", async (
            bool? isExportUsa,
            IFixedAssetsService service,
            CancellationToken ct) =>
        {
            var result = await service.GetInvoicesAsync(isExportUsa, ct);
            return Results.Ok(result);
        }).WithName("FixedAssets_GetInvoices");

        fixedAssetsGroup.MapPost("/invoices", async (
            RegisterAssetInvoicePayload payload,
            IFixedAssetsService service,
            CancellationToken ct) =>
        {
            var result = await service.CreateInvoiceAsync(payload, ct);
            return result.IsSuccess ? Results.Created($"/api/v1/fixed-assets/invoices/{result.Value!.Id}", result.Value) : Results.BadRequest(new { error = result.Error });
        }).WithName("FixedAssets_RegisterInvoice");

        fixedAssetsGroup.MapPost("/depreciation/calculate", async (
            CalculateAssetDepreciationPayload payload,
            IFixedAssetsService service,
            CancellationToken ct) =>
        {
            var result = await service.CalculateDepreciationAsync(payload, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(new { error = result.Error });
        }).WithName("FixedAssets_CalculateDepreciation");

        fixedAssetsGroup.MapGet("/summary", async (
            IFixedAssetsService service,
            CancellationToken ct) =>
        {
            var result = await service.GetSummaryAsync(ct);
            return Results.Ok(result);
        }).WithName("FixedAssets_GetSummary");

        return app;
    }
}
