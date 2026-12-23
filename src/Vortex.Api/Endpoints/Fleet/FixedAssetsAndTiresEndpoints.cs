using System.Threading;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Routing;
using Vortex.Application.Features.FixedAssetsAndTires.DTOs;
using Vortex.Application.Features.FixedAssetsAndTires.Services;
using Vortex.Application.Tenancy;

namespace Vortex.Api.Endpoints.Fleet;

public static class FixedAssetsAndTiresEndpoints
{
    public static IEndpointRouteBuilder MapFixedAssetsAndTiresEndpoints(this IEndpointRouteBuilder app)
    {
        var assetTireGroup = app.MapGroup("/api/v1/fixed-assets-and-tires").WithTags("Fixed Assets, Tires & Insurance (Phase 16)");

        assetTireGroup.MapGet("/assets", async (
            int? companyId,
            string? assetType,
            ITenantContext tenantContext, IFixedAssetAndTireService service,
            CancellationToken ct) =>
        {
            var cid = ResolveCompanyId(companyId, tenantContext);
            var result = await service.GetAssetsAsync(cid, assetType, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(result);
        }).WithName("GetFixedAssets");

        assetTireGroup.MapGet("/assets/{id:int}", async (
            int id,
            ITenantContext tenantContext, IFixedAssetAndTireService service,
            CancellationToken ct) =>
        {
            var result = await service.GetAssetByIdAsync(id, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.NotFound(result);
        }).WithName("GetFixedAssetById");

        assetTireGroup.MapPost("/assets", async (
            CreateFixedAssetRequest request,
            ITenantContext tenantContext, IFixedAssetAndTireService service,
            CancellationToken ct) =>
        {
            var result = await service.CreateAssetAsync(request, ct);
            return result.IsSuccess ? Results.Created($"/api/v1/fixed-assets-and-tires/assets/{result.Value.Id}", result.Value) : Results.BadRequest(result);
        }).WithName("CreateFixedAsset");

        assetTireGroup.MapPost("/assets/{id:int}/depreciate", async (
            int id,
            GenerateDepreciationRequest request,
            ITenantContext tenantContext, IFixedAssetAndTireService service,
            CancellationToken ct) =>
        {
            if (request.FixedAssetId != id)
                request = request with { FixedAssetId = id };

            var result = await service.GenerateMonthlyDepreciationAsync(request, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(result);
        }).WithName("GenerateAssetDepreciation");

        assetTireGroup.MapGet("/tires", async (
            int? companyId,
            string? conditionStatus,
            ITenantContext tenantContext, IFixedAssetAndTireService service,
            CancellationToken ct) =>
        {
            var cid = ResolveCompanyId(companyId, tenantContext);
            var result = await service.GetTiresAsync(cid, conditionStatus, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(result);
        }).WithName("GetTireAssets");

        assetTireGroup.MapGet("/tires/{id:int}", async (
            int id,
            ITenantContext tenantContext, IFixedAssetAndTireService service,
            CancellationToken ct) =>
        {
            var result = await service.GetTireByIdAsync(id, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.NotFound(result);
        }).WithName("GetTireById");

        assetTireGroup.MapPost("/tires", async (
            CreateTireAssetRequest request,
            ITenantContext tenantContext, IFixedAssetAndTireService service,
            CancellationToken ct) =>
        {
            var result = await service.CreateTireAsync(request, ct);
            return result.IsSuccess ? Results.Created($"/api/v1/fixed-assets-and-tires/tires/{result.Value.Id}", result.Value) : Results.BadRequest(result);
        }).WithName("CreateTireAsset");

        assetTireGroup.MapPost("/tires/{id:int}/inspect", async (
            int id,
            InspectTireRequest request,
            ITenantContext tenantContext, IFixedAssetAndTireService service,
            CancellationToken ct) =>
        {
            if (request.TireAssetId != id)
                request = request with { TireAssetId = id };

            var result = await service.InspectTireAsync(request, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(result);
        }).WithName("InspectTire");

        assetTireGroup.MapPost("/tires/{id:int}/mount", async (
            int id,
            MountTireRequest request,
            ITenantContext tenantContext, IFixedAssetAndTireService service,
            CancellationToken ct) =>
        {
            if (request.TireAssetId != id)
                request = request with { TireAssetId = id };

            var result = await service.MountTireAsync(request, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(result);
        }).WithName("MountTire");

        assetTireGroup.MapPost("/tires/{id:int}/retread", async (
            int id,
            RetreadTireRequest request,
            ITenantContext tenantContext, IFixedAssetAndTireService service,
            CancellationToken ct) =>
        {
            if (request.TireAssetId != id)
                request = request with { TireAssetId = id };

            var result = await service.RetreadTireAsync(request, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(result);
        }).WithName("RetreadTire");

        assetTireGroup.MapGet("/insurance-policies", async (
            int? companyId,
            ITenantContext tenantContext, IFixedAssetAndTireService service,
            CancellationToken ct) =>
        {
            var cid = ResolveCompanyId(companyId, tenantContext);
            var result = await service.GetInsurancePoliciesAsync(cid, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(result);
        }).WithName("GetInsurancePolicies");

        assetTireGroup.MapPost("/insurance-policies", async (
            CreateVehicleInsurancePolicyRequest request,
            ITenantContext tenantContext, IFixedAssetAndTireService service,
            CancellationToken ct) =>
        {
            var result = await service.CreateInsurancePolicyAsync(request, ct);
            return result.IsSuccess ? Results.Created($"/api/v1/fixed-assets-and-tires/insurance-policies/{result.Value.Id}", result.Value) : Results.BadRequest(result);
        }).WithName("CreateInsurancePolicy");

        assetTireGroup.MapGet("/dashboard-summary", async (
            int? companyId,
            ITenantContext tenantContext, IFixedAssetAndTireService service,
            CancellationToken ct) =>
        {
            var cid = ResolveCompanyId(companyId, tenantContext);
            var result = await service.GetDashboardSummaryAsync(cid, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(result);
        }).WithName("GetFixedAssetAndTireDashboardSummary");

        return app;
    }

    private static int ResolveCompanyId(int? companyId, ITenantContext ctx) =>
        companyId.HasValue && companyId.Value > 0 ? companyId.Value : (ctx.CurrentCompanyId > 0 ? ctx.CurrentCompanyId : 1);
}
