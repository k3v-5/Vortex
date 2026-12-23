using System.Threading;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Routing;
using Vortex.Application.Dtos;
using Vortex.Application.Interfaces;
using Vortex.Common.Results;
using Vortex.Application.Tenancy;

namespace Vortex.Api.Endpoints.Operations;

public static partial class ReeferColdChainEndpoints
{
    public static IEndpointRouteBuilder MapReeferColdChainEndpoints(this IEndpointRouteBuilder app)
    {
        var reeferGroup = app.MapGroup("/api/v1/reefer-cold-chain").WithTags("ReeferColdChain");

        reeferGroup.MapGet("/summary", async (
            int? companyId,
            ITenantContext tenantContext, IReeferColdChainService service,
            CancellationToken ct) =>
        {
            var compId = ResolveCompanyId(companyId, tenantContext);
            var result = await service.GetDashboardSummaryAsync(compId, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(result);
        }).WithName("GetReeferColdChainDashboardSummary");

        reeferGroup.MapGet("/assets", async (
            int? companyId,
            int? page,
            int? pageSize,
            string? search,
            ITenantContext tenantContext, IReeferColdChainService service,
            CancellationToken ct) =>
        {
            var compId = ResolveCompanyId(companyId, tenantContext);
            var result = await service.GetReeferUnitAssetsAsync(compId, page ?? 1, pageSize ?? 20, search, ct);
            return Results.Ok(result);
        }).WithName("GetReeferUnitAssets");

        reeferGroup.MapGet("/assets/{id:int}", async (
            int id,
            int? companyId,
            ITenantContext tenantContext, IReeferColdChainService service,
            CancellationToken ct) =>
        {
            var compId = ResolveCompanyId(companyId, tenantContext);
            var result = await service.GetReeferUnitAssetByIdAsync(id, compId, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.NotFound(result);
        }).WithName("GetReeferUnitAssetById");

        reeferGroup.MapPost("/assets", async (
            CreateReeferUnitAssetDto dto,
            int? companyId,
            ITenantContext tenantContext, IReeferColdChainService service,
            CancellationToken ct) =>
        {
            var compId = ResolveCompanyId(companyId, tenantContext);
            var result = await service.CreateReeferUnitAssetAsync(dto, compId, "SISTEMAS", ct);
            return result.IsSuccess
                ? Results.Created($"/api/v1/reefer-cold-chain/assets/{result.Value.Id}", result.Value)
                : Results.BadRequest(result);
        }).WithName("CreateReeferUnitAsset");

        reeferGroup.MapGet("/trips", async (
            int? companyId,
            int? page,
            int? pageSize,
            string? status,
            string? cargoType,
            ITenantContext tenantContext, IReeferColdChainService service,
            CancellationToken ct) =>
        {
            var compId = ResolveCompanyId(companyId, tenantContext);
            var result = await service.GetColdChainTripOrdersAsync(compId, page ?? 1, pageSize ?? 20, status, cargoType, ct);
            return Results.Ok(result);
        }).WithName("GetColdChainTripOrders");

        reeferGroup.MapGet("/trips/{id:int}", async (
            int id,
            int? companyId,
            ITenantContext tenantContext, IReeferColdChainService service,
            CancellationToken ct) =>
        {
            var compId = ResolveCompanyId(companyId, tenantContext);
            var result = await service.GetColdChainTripOrderByIdAsync(id, compId, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.NotFound(result);
        }).WithName("GetColdChainTripOrderById");

        reeferGroup.MapPost("/trips", async (
            CreateColdChainTripOrderDto dto,
            int? companyId,
            ITenantContext tenantContext, IReeferColdChainService service,
            CancellationToken ct) =>
        {
            var compId = ResolveCompanyId(companyId, tenantContext);
            var result = await service.CreateColdChainTripOrderAsync(dto, compId, "DESPACHO", ct);
            return result.IsSuccess
                ? Results.Created($"/api/v1/reefer-cold-chain/trips/{result.Value.Id}", result.Value)
                : Results.BadRequest(result);
        }).WithName("CreateColdChainTripOrder");

        reeferGroup.MapPost("/trips/{id:int}/certify-precool", async (
            int id,
            int? companyId,
            string? certifiedBy,
            ITenantContext tenantContext, IReeferColdChainService service,
            CancellationToken ct) =>
        {
            var compId = ResolveCompanyId(companyId, tenantContext);
            var result = await service.CertifyPreCoolingAsync(id, compId, certifiedBy ?? "INSPECTOR", ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(result);
        }).WithName("CertifyTripPreCooling");

        reeferGroup.MapPost("/telemetry", async (
            IngestReeferTelemetryDto dto,
            int? companyId,
            ITenantContext tenantContext, IReeferColdChainService service,
            CancellationToken ct) =>
        {
            var compId = ResolveCompanyId(companyId, tenantContext);
            var result = await service.IngestReeferTelemetryAsync(dto, compId, "AVL_GATEWAY", ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(result);
        }).WithName("IngestReeferTelemetry");

        reeferGroup.MapGet("/trips/{id:int}/telemetry", async (
            int id,
            int? companyId,
            int? page,
            int? pageSize,
            ITenantContext tenantContext, IReeferColdChainService service,
            CancellationToken ct) =>
        {
            var compId = ResolveCompanyId(companyId, tenantContext);
            var result = await service.GetTelemetryHistoryByTripAsync(id, compId, page ?? 1, pageSize ?? 50, ct);
            return Results.Ok(result);
        }).WithName("GetReeferTripTelemetryHistory");

        reeferGroup.MapGet("/fuel-vouchers", async (
            int? companyId,
            int? page,
            int? pageSize,
            ITenantContext tenantContext, IReeferColdChainService service,
            CancellationToken ct) =>
        {
            var compId = ResolveCompanyId(companyId, tenantContext);
            var result = await service.GetFuelVouchersAsync(compId, page ?? 1, pageSize ?? 20, ct);
            return Results.Ok(result);
        }).WithName("GetReeferFuelVouchers");

        reeferGroup.MapPost("/fuel-vouchers", async (
            RegisterReeferFuelVoucherDto dto,
            int? companyId,
            ITenantContext tenantContext, IReeferColdChainService service,
            CancellationToken ct) =>
        {
            var compId = ResolveCompanyId(companyId, tenantContext);
            var result = await service.CreateReeferFuelVoucherAsync(dto, compId, "LIQUIDACIONES", ct);
            return result.IsSuccess
                ? Results.Created($"/api/v1/reefer-cold-chain/fuel-vouchers/{result.Value.Id}", result.Value)
                : Results.BadRequest(result);
        }).WithName("RegisterReeferFuelVoucher");

        reeferGroup.MapGet("/precool-certificates", async (
            int? companyId,
            int? page,
            int? pageSize,
            ITenantContext tenantContext, IReeferColdChainService service,
            CancellationToken ct) =>
        {
            var compId = ResolveCompanyId(companyId, tenantContext);
            var result = await service.GetPreCoolingCertificatesAsync(compId, page ?? 1, pageSize ?? 20, ct);
            return Results.Ok(result);
        }).WithName("GetPreCoolingInspectionCertificates");

        reeferGroup.MapPost("/precool-certificates", async (
            CreatePreCoolingInspectionCertificateDto dto,
            int? companyId,
            ITenantContext tenantContext, IReeferColdChainService service,
            CancellationToken ct) =>
        {
            var compId = ResolveCompanyId(companyId, tenantContext);
            var result = await service.CreatePreCoolingCertificateAsync(dto, compId, "PATIO_CONTROL", ct);
            return result.IsSuccess
                ? Results.Created($"/api/v1/reefer-cold-chain/precool-certificates/{result.Value.Id}", result.Value)
                : Results.BadRequest(result);
        }).WithName("CreatePreCoolingInspectionCertificate");

        MapReeferD01103LegacyParityEndpoints(reeferGroup);
        MapReeferD01115DieselThermosLegacyParityEndpoints(reeferGroup);
        MapWave04TemperatureTelemetryEndpoints(reeferGroup);

        return app;
    }

    private static int ResolveCompanyId(int? companyId, ITenantContext ctx) =>
        companyId.HasValue && companyId.Value > 0 ? companyId.Value : (ctx.CurrentCompanyId > 0 ? ctx.CurrentCompanyId : 1);
}
