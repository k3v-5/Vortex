namespace Vortex.Api.Endpoints.Commercial;

using Microsoft.AspNetCore.Mvc;
using Vortex.Application.Features.CommercialPricing.DTOs;
using Vortex.Application.Features.CommercialPricing.Services;
using Vortex.Application.Tenancy;

public static class PricingAgreementsEndpoints
{
    public static IEndpointRouteBuilder MapPricingAgreementsEndpoints(this IEndpointRouteBuilder app)
    {
        var pricingAgreementsGroup = app.MapGroup("/api/v1/pricing-agreements").WithTags("Pricing Matrix & Customer Agreements");

        pricingAgreementsGroup.MapGet("/summary", async (
            ITenantContext tenantContext, IPricingMatrixAndCustomerAgreementService service,
            CancellationToken ct) =>
        {
            var result = await service.GetSummaryAsync(ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(new { error = result.Error });
        }).WithName("PricingAgreements_GetSummary");

        pricingAgreementsGroup.MapGet("/parameters", async (
            [FromQuery] string? search,
            ITenantContext tenantContext, IPricingMatrixAndCustomerAgreementService service,
            CancellationToken ct) =>
        {
            var result = await service.GetParametersAsync(search, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(new { error = result.Error });
        }).WithName("PricingAgreements_GetParameters");

        pricingAgreementsGroup.MapGet("/parameters/{id:int}", async (
            int id,
            ITenantContext tenantContext, IPricingMatrixAndCustomerAgreementService service,
            CancellationToken ct) =>
        {
            var result = await service.GetParameterByIdAsync(id, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.NotFound(new { error = result.Error });
        }).WithName("PricingAgreements_GetParameterById");

        pricingAgreementsGroup.MapPost("/parameters", async (
            CreateOrUpdateCommercialPricingParameterPayload payload,
            ITenantContext tenantContext, IPricingMatrixAndCustomerAgreementService service,
            CancellationToken ct) =>
        {
            var result = await service.CreateOrUpdateParameterAsync(payload, tenantContext.CurrentUser, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(new { error = result.Error });
        }).WithName("PricingAgreements_SaveParameter");

        pricingAgreementsGroup.MapGet("/rate-matrices", async (
            [FromQuery] string? travelType,
            [FromQuery] string? cargoType,
            ITenantContext tenantContext, IPricingMatrixAndCustomerAgreementService service,
            CancellationToken ct) =>
        {
            var result = await service.GetRateMatricesAsync(travelType, cargoType, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(new { error = result.Error });
        }).WithName("PricingAgreements_GetRateMatrices");

        pricingAgreementsGroup.MapPost("/rate-matrices", async (
            CreateOrUpdateCommercialPricingRateMatrixPayload payload,
            ITenantContext tenantContext, IPricingMatrixAndCustomerAgreementService service,
            CancellationToken ct) =>
        {
            var result = await service.CreateOrUpdateRateMatrixAsync(payload, tenantContext.CurrentUser, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(new { error = result.Error });
        }).WithName("PricingAgreements_SaveRateMatrix");

        pricingAgreementsGroup.MapGet("/agreements", async (
            [FromQuery] string? status,
            [FromQuery] string? search,
            ITenantContext tenantContext, IPricingMatrixAndCustomerAgreementService service,
            CancellationToken ct) =>
        {
            var result = await service.GetAgreementsAsync(status, search, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(new { error = result.Error });
        }).WithName("PricingAgreements_GetAgreements");

        pricingAgreementsGroup.MapGet("/agreements/{id:int}", async (
            int id,
            ITenantContext tenantContext, IPricingMatrixAndCustomerAgreementService service,
            CancellationToken ct) =>
        {
            var result = await service.GetAgreementByIdAsync(id, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.NotFound(new { error = result.Error });
        }).WithName("PricingAgreements_GetAgreementById");

        pricingAgreementsGroup.MapPost("/agreements", async (
            CreateOrUpdateCommercialCustomerAgreementPayload payload,
            ITenantContext tenantContext, IPricingMatrixAndCustomerAgreementService service,
            CancellationToken ct) =>
        {
            var result = await service.CreateOrUpdateAgreementAsync(payload, tenantContext.CurrentUser, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(new { error = result.Error });
        }).WithName("PricingAgreements_SaveAgreement");

        pricingAgreementsGroup.MapPost("/agreements/vehicle-rates", async (
            AddVehicleCategoryRatePayload payload,
            ITenantContext tenantContext, IPricingMatrixAndCustomerAgreementService service,
            CancellationToken ct) =>
        {
            var result = await service.CreateVehicleCategoryRateAsync(payload, tenantContext.CurrentUser, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(new { error = result.Error });
        }).WithName("PricingAgreements_AddVehicleRate");

        pricingAgreementsGroup.MapGet("/incidents", async (
            [FromQuery] string? status,
            [FromQuery] string? search,
            ITenantContext tenantContext, IPricingMatrixAndCustomerAgreementService service,
            CancellationToken ct) =>
        {
            var result = await service.GetIncidentsAsync(status, search, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(new { error = result.Error });
        }).WithName("PricingAgreements_GetIncidents");

        pricingAgreementsGroup.MapPost("/incidents", async (
            RegisterCommercialCustomerIncidentPayload payload,
            ITenantContext tenantContext, IPricingMatrixAndCustomerAgreementService service,
            CancellationToken ct) =>
        {
            var result = await service.CreateIncidentAsync(payload, tenantContext.CurrentUser, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(new { error = result.Error });
        }).WithName("PricingAgreements_RegisterIncident");

        pricingAgreementsGroup.MapPost("/incidents/resolve", async (
            ResolveCommercialCustomerIncidentPayload payload,
            ITenantContext tenantContext, IPricingMatrixAndCustomerAgreementService service,
            CancellationToken ct) =>
        {
            var result = await service.ResolveIncidentAsync(payload, tenantContext.CurrentUser, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(new { error = result.Error });
        }).WithName("PricingAgreements_ResolveIncident");

        pricingAgreementsGroup.MapGet("/authorizations", async (
            ITenantContext tenantContext, IPricingMatrixAndCustomerAgreementService service,
            CancellationToken ct) =>
        {
            var result = await service.GetAuthorizationsAsync(ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(new { error = result.Error });
        }).WithName("PricingAgreements_GetAuthorizations");

        pricingAgreementsGroup.MapPost("/authorizations", async (
            ConfigureCommercialPricingAuthorizationPayload payload,
            ITenantContext tenantContext, IPricingMatrixAndCustomerAgreementService service,
            CancellationToken ct) =>
        {
            var result = await service.ConfigureAuthorizationAsync(payload, tenantContext.CurrentUser, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(new { error = result.Error });
        }).WithName("PricingAgreements_ConfigureAuthorization");

        pricingAgreementsGroup.MapPost("/calculate-quote", async (
            QuoteCalculationRequestPayload payload,
            ITenantContext tenantContext, IPricingMatrixAndCustomerAgreementService service,
            CancellationToken ct) =>
        {
            var result = await service.CalculateQuoteAsync(payload, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(new { error = result.Error });
        }).WithName("PricingAgreements_CalculateQuote");

        return app;
    }
}