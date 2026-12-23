using System.Threading;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Routing;
using Vortex.Application.Dtos;
using ICommercialPricingService = Vortex.Application.Interfaces.ICommercialPricingService;

namespace Vortex.Api.Endpoints.Commercial;

public static class CommercialPricingQuotationsEndpoints
{
    public static IEndpointRouteBuilder MapCommercialPricingQuotationsEndpoints(this IEndpointRouteBuilder app)
    {
        var commercialPricingQuotationsGroup = app.MapGroup("/api/v1/commercial-pricing").WithTags("CommercialPricing");

        commercialPricingQuotationsGroup.MapGet("/summary", async (int? companyId, ICommercialPricingService service, CancellationToken ct) =>
        {
            var summary = await service.GetSummaryAsync(companyId, ct);
            return Results.Ok(summary);
        }).WithName("CommercialPricing_GetSummary");

        commercialPricingQuotationsGroup.MapGet("/quotations", async (int? companyId, string? filtro, string? customerCode, string? status, ICommercialPricingService service, CancellationToken ct) =>
        {
            var list = await service.GetQuotationsAsync(companyId, filtro, customerCode, status, ct);
            return Results.Ok(list);
        }).WithName("CommercialPricing_GetQuotations");

        commercialPricingQuotationsGroup.MapGet("/quotations/{id:int}", async (int id, int? companyId, ICommercialPricingService service, CancellationToken ct) =>
        {
            var result = await service.GetQuotationByIdAsync(id, companyId, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.NotFound(result.Error);
        }).WithName("CommercialPricing_GetQuotationById");

        commercialPricingQuotationsGroup.MapPost("/quotations", async (CreateCommercialPricingQuotationDto request, ICommercialPricingService service, CancellationToken ct) =>
        {
            var result = await service.CreateQuotationAsync(request, ct);
            return result.IsSuccess ? Results.Created($"/api/v1/commercial-pricing/quotations/{result.Value.Id}", result.Value) : Results.BadRequest(result.Error);
        }).WithName("CommercialPricing_CreateQuotation");

        commercialPricingQuotationsGroup.MapPost("/calculate-route-quote", async (CalculateRoutePricingQuoteDto request, ICommercialPricingService service, CancellationToken ct) =>
        {
            var result = await service.CalculateRouteQuoteAsync(request, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(result.Error);
        }).WithName("CommercialPricing_CalculateRouteQuote");

        commercialPricingQuotationsGroup.MapPost("/quotations/authorize", async (AuthorizeCommercialQuotationDto request, ICommercialPricingService service, CancellationToken ct) =>
        {
            var result = await service.AuthorizeQuotationAsync(request, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(result.Error);
        }).WithName("CommercialPricing_AuthorizeQuotation");

        commercialPricingQuotationsGroup.MapPost("/quotations/reject", async (RejectCommercialQuotationDto request, ICommercialPricingService service, CancellationToken ct) =>
        {
            var result = await service.RejectQuotationAsync(request, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(result.Error);
        }).WithName("CommercialPricing_RejectQuotation");

        commercialPricingQuotationsGroup.MapPost("/quotations/convert-agreement", async (ConvertToCommercialAgreementDto request, ICommercialPricingService service, CancellationToken ct) =>
        {
            var result = await service.ConvertToAgreementAsync(request, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(result.Error);
        }).WithName("CommercialPricing_ConvertToAgreement");

        commercialPricingQuotationsGroup.MapGet("/rate-configs", async (int? companyId, bool? activeOnly, ICommercialPricingService service, CancellationToken ct) =>
        {
            var list = await service.GetRateConfigsAsync(companyId, activeOnly ?? true, ct);
            return Results.Ok(list);
        }).WithName("CommercialPricing_GetRateConfigs");

        commercialPricingQuotationsGroup.MapPost("/rate-configs", async (CreatePricingRateConfigDto request, ICommercialPricingService service, CancellationToken ct) =>
        {
            var result = await service.CreateRateConfigAsync(request, ct);
            return result.IsSuccess ? Results.Created($"/api/v1/commercial-pricing/rate-configs/{result.Value.Id}", result.Value) : Results.BadRequest(result.Error);
        }).WithName("CommercialPricing_CreateRateConfig");

        commercialPricingQuotationsGroup.MapGet("/maneuver-rates", async (int? companyId, bool? activeOnly, ICommercialPricingService service, CancellationToken ct) =>
        {
            var list = await service.GetManeuverRatesAsync(companyId, activeOnly ?? true, ct);
            return Results.Ok(list);
        }).WithName("CommercialPricing_GetManeuverRates");

        commercialPricingQuotationsGroup.MapPost("/maneuver-rates", async (CreateCommercialManeuverRateDto request, ICommercialPricingService service, CancellationToken ct) =>
        {
            var result = await service.CreateManeuverRateAsync(request, ct);
            return result.IsSuccess ? Results.Created($"/api/v1/commercial-pricing/maneuver-rates/{result.Value.Id}", result.Value) : Results.BadRequest(result.Error);
        }).WithName("CommercialPricing_CreateManeuverRate");

        commercialPricingQuotationsGroup.MapGet("/clauses", async (int? companyId, ICommercialPricingService service, CancellationToken ct) =>
        {
            var list = await service.GetTemplateClausesAsync(companyId, ct);
            return Results.Ok(list);
        }).WithName("CommercialPricing_GetClauses");

        commercialPricingQuotationsGroup.MapPost("/clauses", async (CreateQuotationClauseDto request, ICommercialPricingService service, CancellationToken ct) =>
        {
            var result = await service.CreateTemplateClauseAsync(request, ct);
            return result.IsSuccess ? Results.Created($"/api/v1/commercial-pricing/clauses/{result.Value.Id}", result.Value) : Results.BadRequest(result.Error);
        }).WithName("CommercialPricing_CreateClause");

        return app;
    }
}
