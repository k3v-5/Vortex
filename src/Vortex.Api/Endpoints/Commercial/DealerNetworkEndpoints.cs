using System.Linq;
using System.Threading;
using FluentValidation;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Routing;
using Vortex.Application.Features.Distribution.Dtos;
using Vortex.Application.Features.Distribution.Services;
using Vortex.Application.Tenancy;

namespace Vortex.Api.Endpoints.Commercial;

public static partial class DealerNetworkEndpoints
{
    public static IEndpointRouteBuilder MapDealerNetworkEndpoints(this IEndpointRouteBuilder app)
    {
        var dealerNetworkGroup = app.MapGroup("/api/v1/dealer-network").WithTags("Red de Distribución y Concesionarios Automotrices");

        dealerNetworkGroup.MapGet("/kpis", async (
            [FromQuery] int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? companyIdHeader,
            ITenantContext tenantContext, IDealerNetworkAndPricingService service,
            CancellationToken ct) =>
        {
            var cid = ResolveCompanyId(companyId, companyIdHeader, tenantContext);
            var result = await service.GetKpisAsync(cid, ct);
            return Results.Ok(result);
        }).WithName("DealerNetwork_GetKpis");

        dealerNetworkGroup.MapGet("/dealers", async (
            [FromQuery] int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? companyIdHeader,
            ITenantContext tenantContext, IDealerNetworkAndPricingService service,
            CancellationToken ct) =>
        {
            var cid = ResolveCompanyId(companyId, companyIdHeader, tenantContext);
            var result = await service.GetDealersAsync(cid, ct);
            return Results.Ok(result);
        }).WithName("DealerNetwork_GetDealers");

        dealerNetworkGroup.MapPost("/dealers", async (
            [FromQuery] int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? companyIdHeader,
            [FromBody] CreateAutomotiveDealerRequest request,
            IValidator<CreateAutomotiveDealerRequest> validator,
            ITenantContext tenantContext, IDealerNetworkAndPricingService service,
            CancellationToken ct) =>
        {
            var cid = ResolveCompanyId(companyId, companyIdHeader, tenantContext);
            var validation = await validator.ValidateAsync(request, ct);
            if (!validation.IsValid)
                return Results.BadRequest(new { errors = validation.Errors.Select(e => e.ErrorMessage) });

            var result = await service.CreateDealerAsync(cid, request, ct);
            return Results.Created($"/api/v1/dealer-network/dealers/{result.Id}", result);
        }).WithName("DealerNetwork_CreateDealer");

        dealerNetworkGroup.MapGet("/relationships", async (
            [FromQuery] int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? companyIdHeader,
            [FromQuery] int? dealerId,
            ITenantContext tenantContext, IDealerNetworkAndPricingService service,
            CancellationToken ct) =>
        {
            var cid = ResolveCompanyId(companyId, companyIdHeader, tenantContext);
            var result = await service.GetDealerClientRelationshipsAsync(cid, dealerId, ct);
            return Results.Ok(result);
        }).WithName("DealerNetwork_GetRelationships");

        dealerNetworkGroup.MapPost("/relationships", async (
            [FromQuery] int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? companyIdHeader,
            [FromBody] CreateDealerClientRelationshipRequest request,
            IValidator<CreateDealerClientRelationshipRequest> validator,
            ITenantContext tenantContext, IDealerNetworkAndPricingService service,
            CancellationToken ct) =>
        {
            var cid = ResolveCompanyId(companyId, companyIdHeader, tenantContext);
            var validation = await validator.ValidateAsync(request, ct);
            if (!validation.IsValid)
                return Results.BadRequest(new { errors = validation.Errors.Select(e => e.ErrorMessage) });

            var result = await service.CreateDealerClientRelationshipAsync(cid, request, ct);
            return Results.Created($"/api/v1/dealer-network/relationships/{result.Id}", result);
        }).WithName("DealerNetwork_CreateRelationship");

        dealerNetworkGroup.MapGet("/transit-units", async (
            [FromQuery] int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? companyIdHeader,
            [FromQuery] int? dealerId,
            ITenantContext tenantContext, IDealerNetworkAndPricingService service,
            CancellationToken ct) =>
        {
            var cid = ResolveCompanyId(companyId, companyIdHeader, tenantContext);
            var result = await service.GetTransitUnitsAsync(cid, dealerId, ct);
            return Results.Ok(result);
        }).WithName("DealerNetwork_GetTransitUnits");

        dealerNetworkGroup.MapPost("/transit-units", async (
            [FromQuery] int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? companyIdHeader,
            [FromBody] RegisterDealerTransitUnitRequest request,
            IValidator<RegisterDealerTransitUnitRequest> validator,
            ITenantContext tenantContext, IDealerNetworkAndPricingService service,
            CancellationToken ct) =>
        {
            var cid = ResolveCompanyId(companyId, companyIdHeader, tenantContext);
            var validation = await validator.ValidateAsync(request, ct);
            if (!validation.IsValid)
                return Results.BadRequest(new { errors = validation.Errors.Select(e => e.ErrorMessage) });

            var result = await service.RegisterTransitUnitAsync(cid, request, ct);
            return Results.Created($"/api/v1/dealer-network/transit-units/{result.Id}", result);
        }).WithName("DealerNetwork_RegisterTransitUnit");

        dealerNetworkGroup.MapPost("/transit-units/status", async (
            [FromQuery] int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? companyIdHeader,
            [FromBody] UpdateTransitStatusRequest request,
            ITenantContext tenantContext, IDealerNetworkAndPricingService service,
            CancellationToken ct) =>
        {
            var cid = ResolveCompanyId(companyId, companyIdHeader, tenantContext);
            var result = await service.UpdateTransitStatusAsync(cid, request, ct);
            return Results.Ok(result);
        }).WithName("DealerNetwork_UpdateTransitStatus");

        dealerNetworkGroup.MapGet("/order-pricings", async (
            [FromQuery] int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? companyIdHeader,
            [FromQuery] int? orderId,
            ITenantContext tenantContext, IDealerNetworkAndPricingService service,
            CancellationToken ct) =>
        {
            var cid = ResolveCompanyId(companyId, companyIdHeader, tenantContext);
            var result = await service.GetOrderPricingsAsync(cid, orderId, ct);
            return Results.Ok(result);
        }).WithName("DealerNetwork_GetOrderPricings");

        dealerNetworkGroup.MapPost("/order-pricings", async (
            [FromQuery] int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? companyIdHeader,
            [FromBody] CreateFreightOrderPricingRequest request,
            IValidator<CreateFreightOrderPricingRequest> validator,
            ITenantContext tenantContext, IDealerNetworkAndPricingService service,
            CancellationToken ct) =>
        {
            var cid = ResolveCompanyId(companyId, companyIdHeader, tenantContext);
            var validation = await validator.ValidateAsync(request, ct);
            if (!validation.IsValid)
                return Results.BadRequest(new { errors = validation.Errors.Select(e => e.ErrorMessage) });

            var result = await service.CreateOrderPricingAsync(cid, request, ct);
            return Results.Created($"/api/v1/dealer-network/order-pricings/{result.Id}", result);
        }).WithName("DealerNetwork_CreateOrderPricing");

        dealerNetworkGroup.MapPost("/order-pricings/modify", async (
            [FromQuery] int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? companyIdHeader,
            [FromBody] ModifyFreightOrderPricingRequest request,
            IValidator<ModifyFreightOrderPricingRequest> validator,
            ITenantContext tenantContext, IDealerNetworkAndPricingService service,
            CancellationToken ct) =>
        {
            var cid = ResolveCompanyId(companyId, companyIdHeader, tenantContext);
            var validation = await validator.ValidateAsync(request, ct);
            if (!validation.IsValid)
                return Results.BadRequest(new { errors = validation.Errors.Select(e => e.ErrorMessage) });

            var result = await service.ModifyOrderPricingAsync(cid, request, ct);
            return Results.Ok(result);
        }).WithName("DealerNetwork_ModifyOrderPricing");

        dealerNetworkGroup.MapGet("/order-pricings/{orderId:int}/histories", async (
            [FromRoute] int orderId,
            [FromQuery] int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? companyIdHeader,
            ITenantContext tenantContext, IDealerNetworkAndPricingService service,
            CancellationToken ct) =>
        {
            var cid = ResolveCompanyId(companyId, companyIdHeader, tenantContext);
            var result = await service.GetPricingHistoriesAsync(cid, orderId, ct);
            return Results.Ok(result);
        }).WithName("DealerNetwork_GetPricingHistories");

        dealerNetworkGroup.MapGet("/agreement-pricings", async (
            [FromQuery] int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? companyIdHeader,
            ITenantContext tenantContext, IDealerNetworkAndPricingService service,
            CancellationToken ct) =>
        {
            var cid = ResolveCompanyId(companyId, companyIdHeader, tenantContext);
            var result = await service.GetAgreementPricingsAsync(cid, ct);
            return Results.Ok(result);
        }).WithName("DealerNetwork_GetAgreementPricings");

        dealerNetworkGroup.MapPost("/agreement-pricings", async (
            [FromQuery] int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? companyIdHeader,
            [FromBody] CreateCommercialAgreementPricingRequest request,
            IValidator<CreateCommercialAgreementPricingRequest> validator,
            ITenantContext tenantContext, IDealerNetworkAndPricingService service,
            CancellationToken ct) =>
        {
            var cid = ResolveCompanyId(companyId, companyIdHeader, tenantContext);
            var validation = await validator.ValidateAsync(request, ct);
            if (!validation.IsValid)
                return Results.BadRequest(new { errors = validation.Errors.Select(e => e.ErrorMessage) });

            var result = await service.CreateAgreementPricingAsync(cid, request, ct);
            return Results.Created($"/api/v1/dealer-network/agreement-pricings/{result.Id}", result);
        }).WithName("DealerNetwork_CreateAgreementPricing");

        dealerNetworkGroup.MapGet("/direct-payment-agreements", async (
            [FromQuery] int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? companyIdHeader,
            ITenantContext tenantContext, IDealerNetworkAndPricingService service,
            CancellationToken ct) =>
        {
            var cid = ResolveCompanyId(companyId, companyIdHeader, tenantContext);
            var result = await service.GetDirectPaymentAgreementsAsync(cid, ct);
            return Results.Ok(result);
        }).WithName("DealerNetwork_GetDirectPaymentAgreements");

        dealerNetworkGroup.MapPost("/direct-payment-agreements", async (
            [FromQuery] int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? companyIdHeader,
            [FromBody] CreateDirectPaymentAgreementRequest request,
            IValidator<CreateDirectPaymentAgreementRequest> validator,
            ITenantContext tenantContext, IDealerNetworkAndPricingService service,
            CancellationToken ct) =>
        {
            var cid = ResolveCompanyId(companyId, companyIdHeader, tenantContext);
            var validation = await validator.ValidateAsync(request, ct);
            if (!validation.IsValid)
                return Results.BadRequest(new { errors = validation.Errors.Select(e => e.ErrorMessage) });

            var result = await service.CreateDirectPaymentAgreementAsync(cid, request, ct);
            return Results.Created($"/api/v1/dealer-network/direct-payment-agreements/{result.Id}", result);
        }).WithName("DealerNetwork_CreateDirectPaymentAgreement");

        dealerNetworkGroup.MapGet("/projects", async (
            [FromQuery] int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? companyIdHeader,
            ITenantContext tenantContext, IDealerNetworkAndPricingService service,
            CancellationToken ct) =>
        {
            var cid = ResolveCompanyId(companyId, companyIdHeader, tenantContext);
            var result = await service.GetLogisticsProjectsAsync(cid, ct);
            return Results.Ok(result);
        }).WithName("DealerNetwork_GetProjects");

        dealerNetworkGroup.MapPost("/projects", async (
            [FromQuery] int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? companyIdHeader,
            [FromBody] CreateLogisticsProjectRequest request,
            IValidator<CreateLogisticsProjectRequest> validator,
            ITenantContext tenantContext, IDealerNetworkAndPricingService service,
            CancellationToken ct) =>
        {
            var cid = ResolveCompanyId(companyId, companyIdHeader, tenantContext);
            var validation = await validator.ValidateAsync(request, ct);
            if (!validation.IsValid)
                return Results.BadRequest(new { errors = validation.Errors.Select(e => e.ErrorMessage) });

            var result = await service.CreateLogisticsProjectAsync(cid, request, ct);
            return Results.Created($"/api/v1/dealer-network/projects/{result.Id}", result);
        }).WithName("DealerNetwork_CreateProject");

        dealerNetworkGroup.MapGet("/placements", async (
            [FromQuery] int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? companyIdHeader,
            ITenantContext tenantContext, IDealerNetworkAndPricingService service,
            CancellationToken ct) =>
        {
            var cid = ResolveCompanyId(companyId, companyIdHeader, tenantContext);
            var result = await service.GetPlacementOrdersAsync(cid, ct);
            return Results.Ok(result);
        }).WithName("DealerNetwork_GetPlacements");

        dealerNetworkGroup.MapPost("/placements", async (
            [FromQuery] int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? companyIdHeader,
            [FromBody] CreateDistributionPlacementOrderRequest request,
            IValidator<CreateDistributionPlacementOrderRequest> validator,
            ITenantContext tenantContext, IDealerNetworkAndPricingService service,
            CancellationToken ct) =>
        {
            var cid = ResolveCompanyId(companyId, companyIdHeader, tenantContext);
            var validation = await validator.ValidateAsync(request, ct);
            if (!validation.IsValid)
                return Results.BadRequest(new { errors = validation.Errors.Select(e => e.ErrorMessage) });

            var result = await service.CreatePlacementOrderAsync(cid, request, ct);
            return Results.Created($"/api/v1/dealer-network/placements/{result.Id}", result);
        }).WithName("DealerNetwork_CreatePlacement");

        MapProjectsLegacyParity(dealerNetworkGroup);

        return app;
    }

    private static int ResolveCompanyId(int? companyId, int? companyIdHeader, ITenantContext ctx) =>
        companyId ?? companyIdHeader ?? (ctx.CurrentCompanyId > 0 ? ctx.CurrentCompanyId : 1);
}
