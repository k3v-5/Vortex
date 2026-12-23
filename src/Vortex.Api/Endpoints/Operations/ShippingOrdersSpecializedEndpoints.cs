using System.Threading;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Routing;
using Vortex.Application.Features.ShippingOrdersSpecialized;
using Vortex.Application.Features.ShippingOrdersSpecialized.Dtos;
using Vortex.Application.Tenancy;

namespace Vortex.Api.Endpoints.Operations;

public static partial class ShippingOrdersSpecializedEndpoints
{
    public static IEndpointRouteBuilder MapShippingOrdersSpecializedEndpoints(this IEndpointRouteBuilder app)
    {
        var specializedOrdersGroup = app.MapGroup("/api/v1/shipping-orders/specialized").WithTags("ShippingOrdersSpecialized");

        specializedOrdersGroup.MapGet("/pricing-items", async (
            [FromHeader(Name = "X-Company-Id")] int? companyId, ITenantContext tenantContext,
            [FromQuery] int? shippingOrderId,
            IShippingOrderSpecializedService service,
            CancellationToken ct) =>
        {
            var cid = ResolveCompanyId(companyId, tenantContext);
            var result = await service.GetOrderPricingItemsAsync(cid, shippingOrderId ?? 0, ct);
            return Results.Ok(result);
        }).WithName("SpecializedOrders_GetPricingItems");

        specializedOrdersGroup.MapGet("/pricing-history", async (
            [FromHeader(Name = "X-Company-Id")] int? companyId, ITenantContext tenantContext,
            [FromQuery] int? shippingOrderId,
            IShippingOrderSpecializedService service,
            CancellationToken ct) =>
        {
            var cid = ResolveCompanyId(companyId, tenantContext);
            var result = await service.GetPricingHistoryAsync(cid, shippingOrderId ?? 0, ct);
            return Results.Ok(result);
        }).WithName("SpecializedOrders_GetPricingHistory");

        specializedOrdersGroup.MapPost("/pricing-items/update", async (
            [FromHeader(Name = "X-Company-Id")] int? companyId, ITenantContext tenantContext,
            [FromBody] UpdateOrderPricingRequest request,
            IShippingOrderSpecializedService service,
            CancellationToken ct) =>
        {
            var cid = ResolveCompanyId(companyId, tenantContext);
            var result = await service.UpdateOrderPricingAsync(cid, request, ct);
            return Results.Ok(result);
        }).WithName("SpecializedOrders_UpdateOrderPricing");

        specializedOrdersGroup.MapGet("/products", async (
            [FromHeader(Name = "X-Company-Id")] int? companyId, ITenantContext tenantContext,
            [FromQuery] int? shippingOrderId,
            IShippingOrderSpecializedService service,
            CancellationToken ct) =>
        {
            var cid = ResolveCompanyId(companyId, tenantContext);
            var result = await service.GetOrderProductsAsync(cid, shippingOrderId ?? 0, ct);
            return Results.Ok(result);
        }).WithName("SpecializedOrders_GetProducts");

        specializedOrdersGroup.MapPost("/products", async (
            [FromHeader(Name = "X-Company-Id")] int? companyId, ITenantContext tenantContext,
            [FromBody] AddSpecializedProductRequest request,
            IShippingOrderSpecializedService service,
            CancellationToken ct) =>
        {
            var cid = ResolveCompanyId(companyId, tenantContext);
            var result = await service.AddSpecializedProductAsync(cid, request, ct);
            return Results.Ok(result);
        }).WithName("SpecializedOrders_AddProduct");

        specializedOrdersGroup.MapPost("/products/cofepris", async (
            [FromHeader(Name = "X-Company-Id")] int? companyId, ITenantContext tenantContext,
            [FromBody] RegisterCofeprisDetailRequest request,
            IShippingOrderSpecializedService service,
            CancellationToken ct) =>
        {
            var cid = ResolveCompanyId(companyId, tenantContext);
            var result = await service.RegisterCofeprisDetailAsync(cid, request, ct);
            return Results.Ok(result);
        }).WithName("SpecializedOrders_RegisterCofepris");

        specializedOrdersGroup.MapPost("/products/international", async (
            [FromHeader(Name = "X-Company-Id")] int? companyId, ITenantContext tenantContext,
            [FromBody] RegisterInternationalCargoRequest request,
            IShippingOrderSpecializedService service,
            CancellationToken ct) =>
        {
            var cid = ResolveCompanyId(companyId, tenantContext);
            var result = await service.RegisterInternationalCargoAsync(cid, request, ct);
            return Results.Ok(result);
        }).WithName("SpecializedOrders_RegisterInternational");

        specializedOrdersGroup.MapPost("/products/tanker", async (
            [FromHeader(Name = "X-Company-Id")] int? companyId, ITenantContext tenantContext,
            [FromBody] RegisterTankerDetailRequest request,
            IShippingOrderSpecializedService service,
            CancellationToken ct) =>
        {
            var cid = ResolveCompanyId(companyId, tenantContext);
            var result = await service.RegisterTankerDetailAsync(cid, request, ct);
            return Results.Ok(result);
        }).WithName("SpecializedOrders_RegisterTanker");

        specializedOrdersGroup.MapGet("/pickup-stops", async (
            [FromHeader(Name = "X-Company-Id")] int? companyId, ITenantContext tenantContext,
            [FromQuery] int? shippingOrderId,
            IShippingOrderSpecializedService service,
            CancellationToken ct) =>
        {
            var cid = ResolveCompanyId(companyId, tenantContext);
            var result = await service.GetOrderPickupStopsAsync(cid, shippingOrderId ?? 0, ct);
            return Results.Ok(result);
        }).WithName("SpecializedOrders_GetPickupStops");

        specializedOrdersGroup.MapPost("/pickup-stops", async (
            [FromHeader(Name = "X-Company-Id")] int? companyId, ITenantContext tenantContext,
            [FromBody] AddPickupStopRequest request,
            IShippingOrderSpecializedService service,
            CancellationToken ct) =>
        {
            var cid = ResolveCompanyId(companyId, tenantContext);
            var result = await service.AddPickupStopAsync(cid, request, ct);
            return Results.Ok(result);
        }).WithName("SpecializedOrders_AddPickupStop");

        specializedOrdersGroup.MapGet("/pending-invoicing", async (
            [FromHeader(Name = "X-Company-Id")] int? companyId, ITenantContext tenantContext,
            [FromQuery] string? search,
            IShippingOrderSpecializedService service,
            CancellationToken ct) =>
        {
            var cid = ResolveCompanyId(companyId, tenantContext);
            var result = await service.GetOrdersPendingInvoicingAsync(cid, search, ct);
            return Results.Ok(result);
        }).WithName("SpecializedOrders_GetPendingInvoicing");

        specializedOrdersGroup.MapGet("/kpi-summary", async (
            [FromHeader(Name = "X-Company-Id")] int? companyId, ITenantContext tenantContext,
            IShippingOrderSpecializedService service,
            CancellationToken ct) =>
        {
            var cid = ResolveCompanyId(companyId, tenantContext);
            var result = await service.GetPricingKpiSummaryAsync(cid, ct);
            return Results.Ok(result);
        }).WithName("SpecializedOrders_GetKpiSummary");

        MapShippingOrderValidationLegacyParity(specializedOrdersGroup);
        MapShippingOrderOrdersAndLeasingLegacyParity(specializedOrdersGroup);
        MapModifiedOrdersLegacyParity(specializedOrdersGroup);

        return app;
    }

    private static int ResolveCompanyId(int? companyId, ITenantContext ctx) =>
        companyId.HasValue && companyId.Value > 0 ? companyId.Value : (ctx.CurrentCompanyId > 0 ? ctx.CurrentCompanyId : 1);
}
