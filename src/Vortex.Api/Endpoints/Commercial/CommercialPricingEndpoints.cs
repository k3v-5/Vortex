using System.Threading;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Routing;
using Vortex.Application.Features.CommercialPricing.DTOs;
using Vortex.Application.Features.CommercialPricing.Interfaces;
using Vortex.Application.Tenancy;

namespace Vortex.Api.Endpoints.Commercial;

public static class CommercialPricingEndpoints
{
    public static IEndpointRouteBuilder MapCommercialPricingEndpoints(this IEndpointRouteBuilder app)
    {
        var commercialPricingGroup = app.MapGroup("/api/v1/commercial-pricing").WithTags("Commercial Pricing & Rate Agreements");

        commercialPricingGroup.MapGet("/agreements", async (
            int? companyId, ITenantContext tenantContext,
            ICommercialPricingService service,
            CancellationToken ct) =>
        {
            var cid = ResolveCompanyId(companyId, tenantContext);
            var result = await service.GetAgreementsAsync(cid, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(result);
        }).WithName("GetCommercialAgreements");

        commercialPricingGroup.MapGet("/agreements/{id:int}", async (
            int id,
            int? companyId, ITenantContext tenantContext,
            ICommercialPricingService service,
            CancellationToken ct) =>
        {
            var cid = ResolveCompanyId(companyId, tenantContext);
            var result = await service.GetAgreementByIdAsync(id, cid, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.NotFound(result);
        }).WithName("GetCommercialAgreementById");

        commercialPricingGroup.MapPost("/agreements", async (
            CreateCommercialAgreementDto dto,
            int? companyId,
            ITenantContext tenantContext,
            ICommercialPricingService service,
            CancellationToken ct) =>
        {
            var cid = ResolveCompanyId(companyId, tenantContext);
            var result = await service.CreateAgreementAsync(cid, dto, tenantContext.CurrentUser, ct);
            return result.IsSuccess ? Results.Created($"/api/v1/commercial-pricing/agreements/{result.Value.Id}", result.Value) : Results.BadRequest(result);
        }).WithName("CreateCommercialAgreement");

        commercialPricingGroup.MapGet("/routes", async (
            int? companyId, ITenantContext tenantContext,
            int? agreementId,
            ICommercialPricingService service,
            CancellationToken ct) =>
        {
            var cid = ResolveCompanyId(companyId, tenantContext);
            var result = await service.GetRoutesAsync(cid, agreementId, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(result);
        }).WithName("GetRouteRateItems");

        commercialPricingGroup.MapPost("/routes", async (
            CreateRouteRateItemDto dto,
            int? companyId,
            ITenantContext tenantContext,
            ICommercialPricingService service,
            CancellationToken ct) =>
        {
            var cid = ResolveCompanyId(companyId, tenantContext);
            var result = await service.CreateRouteAsync(cid, dto, tenantContext.CurrentUser, ct);
            return result.IsSuccess ? Results.Created($"/api/v1/commercial-pricing/routes/{result.Value.Id}", result.Value) : Results.BadRequest(result);
        }).WithName("CreateRouteRateItem");

        commercialPricingGroup.MapPost("/quote", async (
            CommercialQuotationInputDto dto,
            int? companyId, ITenantContext tenantContext,
            ICommercialPricingService service,
            CancellationToken ct) =>
        {
            var cid = ResolveCompanyId(companyId, tenantContext);
            var result = await service.CalculateQuoteAsync(cid, dto, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(result);
        }).WithName("CalculateFreightQuote");

        commercialPricingGroup.MapPost("/routes/{id:int}/authorize", async (
            int id,
            int? companyId,
            string? notes,
            ITenantContext tenantContext,
            ICommercialPricingService service,
            CancellationToken ct) =>
        {
            var cid = ResolveCompanyId(companyId, tenantContext);
            var result = await service.AuthorizeRouteRateAsync(id, cid, tenantContext.CurrentUser, notes ?? "Autorizado por Dirección", ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(result);
        }).WithName("AuthorizeRouteRate");

        commercialPricingGroup.MapGet("/dashboard-summary", async (
            int? companyId, ITenantContext tenantContext,
            ICommercialPricingService service,
            CancellationToken ct) =>
        {
            var cid = ResolveCompanyId(companyId, tenantContext);
            var result = await service.GetDashboardSummaryAsync(cid, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(result);
        }).WithName("GetCommercialPricingDashboardSummary");

        return app;
    }

    private static int ResolveCompanyId(int? companyId, ITenantContext ctx) =>
        companyId.HasValue && companyId.Value > 0 ? companyId.Value : (ctx.CurrentCompanyId > 0 ? ctx.CurrentCompanyId : 1);
}
