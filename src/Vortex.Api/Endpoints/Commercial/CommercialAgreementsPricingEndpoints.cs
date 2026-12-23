using System.Threading;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Routing;
using Vortex.Application.Features.CommercialAgreementsPricing.Dtos;
using Vortex.Application.Features.CommercialAgreementsPricing.Services;
using Vortex.Application.Tenancy;

namespace Vortex.Api.Endpoints.Commercial;

public static partial class CommercialAgreementsPricingEndpoints
{
    public static IEndpointRouteBuilder MapCommercialAgreementsPricingEndpoints(this IEndpointRouteBuilder app)
    {
        var pricingPhase196Group = app.MapGroup("/api/v1/commercial-agreements-pricing")
            .WithTags("Convenios Comerciales y Pricing de Flete");

        pricingPhase196Group.MapGet("/kpis", async (
            [FromHeader(Name = "X-Company-Id")] int? companyId,
            ITenantContext tenantContext, ICommercialAgreementsPricingService service,
            CancellationToken ct) =>
        {
            var cid = ResolveCompanyId(companyId, tenantContext);
            var result = await service.GetKpisAsync(cid, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(new { error = result.Error });
        }).WithName("CommercialAgreementsPricing_GetKpis");

        pricingPhase196Group.MapGet("/agreements", async (
            [FromHeader(Name = "X-Company-Id")] int? companyId,
            string? status,
            ITenantContext tenantContext, ICommercialAgreementsPricingService service,
            CancellationToken ct) =>
        {
            var cid = ResolveCompanyId(companyId, tenantContext);
            var result = await service.GetAgreementsAsync(cid, status, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(new { error = result.Error });
        }).WithName("CommercialAgreementsPricing_GetAgreements");

        pricingPhase196Group.MapGet("/agreements/{id:int}", async (
            [FromHeader(Name = "X-Company-Id")] int? companyId,
            int id,
            ITenantContext tenantContext, ICommercialAgreementsPricingService service,
            CancellationToken ct) =>
        {
            var cid = ResolveCompanyId(companyId, tenantContext);
            var result = await service.GetAgreementByIdAsync(cid, id, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.NotFound(new { error = result.Error });
        }).WithName("CommercialAgreementsPricing_GetAgreementById");

        pricingPhase196Group.MapPost("/agreements", async (
            [FromHeader(Name = "X-Company-Id")] int? companyId,
            [FromBody] CreateCommercialFreightAgreementRequest request,
            ITenantContext tenantContext, ICommercialAgreementsPricingService service,
            CancellationToken ct) =>
        {
            var cid = ResolveCompanyId(companyId, tenantContext);
            var result = await service.CreateAgreementAsync(cid, request, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(new { error = result.Error });
        }).WithName("CommercialAgreementsPricing_CreateAgreement");

        pricingPhase196Group.MapPost("/agreements/{id:int}/routes", async (
            [FromHeader(Name = "X-Company-Id")] int? companyId,
            int id,
            [FromBody] CreateAgreementRouteTariffItemRequest request,
            ITenantContext tenantContext, ICommercialAgreementsPricingService service,
            CancellationToken ct) =>
        {
            var cid = ResolveCompanyId(companyId, tenantContext);
            var adjustedRequest = request with { CommercialFreightAgreementId = id };
            var result = await service.CreateAgreementRouteItemAsync(cid, adjustedRequest, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(new { error = result.Error });
        }).WithName("CommercialAgreementsPricing_AddAgreementRoute");

        pricingPhase196Group.MapPost("/agreements/{id:int}/approval", async (
            [FromHeader(Name = "X-Company-Id")] int? companyId,
            int id,
            [FromBody] ProcessAgreementApprovalRequest request,
            ITenantContext tenantContext, ICommercialAgreementsPricingService service,
            CancellationToken ct) =>
        {
            var cid = ResolveCompanyId(companyId, tenantContext);
            var adjustedRequest = request with { CommercialFreightAgreementId = id };
            var result = await service.ProcessAgreementApprovalAsync(cid, adjustedRequest, ct);
            return result.IsSuccess ? Results.Ok(new { success = true }) : Results.BadRequest(new { error = result.Error });
        }).WithName("CommercialAgreementsPricing_ProcessApproval");

        pricingPhase196Group.MapGet("/quotes", async (
            [FromHeader(Name = "X-Company-Id")] int? companyId,
            string? status,
            ITenantContext tenantContext, ICommercialAgreementsPricingService service,
            CancellationToken ct) =>
        {
            var cid = ResolveCompanyId(companyId, tenantContext);
            var result = await service.GetQuotesAsync(cid, status, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(new { error = result.Error });
        }).WithName("CommercialAgreementsPricing_GetQuotes");

        pricingPhase196Group.MapGet("/quotes/{id:int}", async (
            [FromHeader(Name = "X-Company-Id")] int? companyId,
            int id,
            ITenantContext tenantContext, ICommercialAgreementsPricingService service,
            CancellationToken ct) =>
        {
            var cid = ResolveCompanyId(companyId, tenantContext);
            var result = await service.GetQuoteByIdAsync(cid, id, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.NotFound(new { error = result.Error });
        }).WithName("CommercialAgreementsPricing_GetQuoteById");

        pricingPhase196Group.MapPost("/quotes", async (
            [FromHeader(Name = "X-Company-Id")] int? companyId,
            [FromBody] CreateFreightPricingQuoteRequest request,
            ITenantContext tenantContext, ICommercialAgreementsPricingService service,
            CancellationToken ct) =>
        {
            var cid = ResolveCompanyId(companyId, tenantContext);
            var result = await service.CreateQuoteAsync(cid, request, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(new { error = result.Error });
        }).WithName("CommercialAgreementsPricing_CreateQuote");

        pricingPhase196Group.MapPost("/quotes/{id:int}/accept", async (
            [FromHeader(Name = "X-Company-Id")] int? companyId,
            int id,
            [FromQuery] string? user,
            ITenantContext tenantContext, ICommercialAgreementsPricingService service,
            CancellationToken ct) =>
        {
            var cid = ResolveCompanyId(companyId, tenantContext);
            var result = await service.AcceptQuoteAsync(cid, id, ResolveUser(user, tenantContext), ct);
            return result.IsSuccess ? Results.Ok(new { success = true }) : Results.BadRequest(new { error = result.Error });
        }).WithName("CommercialAgreementsPricing_AcceptQuote");

        pricingPhase196Group.MapPost("/quotes/{id:int}/reject", async (
            [FromHeader(Name = "X-Company-Id")] int? companyId,
            int id,
            [FromQuery] string? reason,
            [FromQuery] string? user,
            ITenantContext tenantContext, ICommercialAgreementsPricingService service,
            CancellationToken ct) =>
        {
            var cid = ResolveCompanyId(companyId, tenantContext);
            var result = await service.RejectQuoteAsync(cid, id, reason ?? "Rechazada por cliente", ResolveUser(user, tenantContext), ct);
            return result.IsSuccess ? Results.Ok(new { success = true }) : Results.BadRequest(new { error = result.Error });
        }).WithName("CommercialAgreementsPricing_RejectQuote");

        pricingPhase196Group.MapPost("/quotes/simulate", async (
            [FromHeader(Name = "X-Company-Id")] int? companyId,
            [FromBody] RunFreightPricingSimulationRequest request,
            ITenantContext tenantContext, ICommercialAgreementsPricingService service,
            CancellationToken ct) =>
        {
            var cid = ResolveCompanyId(companyId, tenantContext);
            var result = await service.ProcessSimulationAsync(cid, request, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(new { error = result.Error });
        }).WithName("CommercialAgreementsPricing_RunSimulation");

        pricingPhase196Group.MapGet("/tariffs/km", async (
            [FromHeader(Name = "X-Company-Id")] int? companyId,
            string? vehicleType,
            ITenantContext tenantContext, ICommercialAgreementsPricingService service,
            CancellationToken ct) =>
        {
            var cid = ResolveCompanyId(companyId, tenantContext);
            var result = await service.GetKmTariffMatrixAsync(cid, vehicleType, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(new { error = result.Error });
        }).WithName("CommercialAgreementsPricing_GetKmTariffs");

        pricingPhase196Group.MapPost("/tariffs/km", async (
            [FromHeader(Name = "X-Company-Id")] int? companyId,
            [FromBody] UpsertDynamicKmTariffRequest request,
            ITenantContext tenantContext, ICommercialAgreementsPricingService service,
            CancellationToken ct) =>
        {
            var cid = ResolveCompanyId(companyId, tenantContext);
            var result = await service.UpdateKmTariffAsync(cid, request, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(new { error = result.Error });
        }).WithName("CommercialAgreementsPricing_UpsertKmTariff");

        pricingPhase196Group.MapGet("/tariffs/manuevers", async (
            [FromHeader(Name = "X-Company-Id")] int? companyId,
            ITenantContext tenantContext, ICommercialAgreementsPricingService service,
            CancellationToken ct) =>
        {
            var cid = ResolveCompanyId(companyId, tenantContext);
            var result = await service.GetManueverTariffsAsync(cid, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(new { error = result.Error });
        }).WithName("CommercialAgreementsPricing_GetManueverTariffs");

        pricingPhase196Group.MapPost("/tariffs/manuevers", async (
            [FromHeader(Name = "X-Company-Id")] int? companyId,
            [FromBody] UpsertManueverChargeTariffRequest request,
            ITenantContext tenantContext, ICommercialAgreementsPricingService service,
            CancellationToken ct) =>
        {
            var cid = ResolveCompanyId(companyId, tenantContext);
            var result = await service.UpdateManueverTariffAsync(cid, request, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(new { error = result.Error });
        }).WithName("CommercialAgreementsPricing_UpsertManueverTariff");

        pricingPhase196Group.MapGet("/clauses", async (
            [FromHeader(Name = "X-Company-Id")] int? companyId,
            ITenantContext tenantContext, ICommercialAgreementsPricingService service,
            CancellationToken ct) =>
        {
            var cid = ResolveCompanyId(companyId, tenantContext);
            var result = await service.GetClausesAsync(cid, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(new { error = result.Error });
        }).WithName("CommercialAgreementsPricing_GetClauses");

        pricingPhase196Group.MapGet("/parameters", async (
            [FromHeader(Name = "X-Company-Id")] int? companyId,
            ITenantContext tenantContext, ICommercialAgreementsPricingService service,
            CancellationToken ct) =>
        {
            var cid = ResolveCompanyId(companyId, tenantContext);
            var result = await service.GetSystemParametersAsync(cid, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(new { error = result.Error });
        }).WithName("CommercialAgreementsPricing_GetParameters");

        pricingPhase196Group.MapPost("/quotes/send-email", async (
            [FromHeader(Name = "X-Company-Id")] int? companyId,
            [FromBody] SendQuoteEmailRequest request,
            ITenantContext tenantContext, ICommercialAgreementsPricingService service,
            CancellationToken ct) =>
        {
            var cid = ResolveCompanyId(companyId, tenantContext);
            var result = await service.SendQuoteEmailAsync(cid, request, ct);
            return result.IsSuccess ? Results.Ok(new { success = true }) : Results.BadRequest(new { error = result.Error });
        }).WithName("CommercialAgreementsPricing_SendQuoteEmail");

        MapQuotationPdfConfigParity(pricingPhase196Group);
        MapCommercialAgreementB1ParityEndpoints(pricingPhase196Group);
        MapSalesQuotationParityEndpoints(pricingPhase196Group);
        MapQuoteLegendsLegacyParityEndpoints(pricingPhase196Group);
        MapModifyConvenioLegacyParityEndpoints(pricingPhase196Group);
        MapManeuverTariffLegacyParityEndpoints(pricingPhase196Group);
        MapPricingMailAndNotesLegacyParityEndpoints(pricingPhase196Group);
        MapPricingParametersAndPermissionsLegacyParityEndpoints(pricingPhase196Group);
        MapPricingSeriesAndTypeCatalogsLegacyParityEndpoints(pricingPhase196Group);
        MapD01128QuotesAndOrderChargesLegacyParityEndpoints(pricingPhase196Group);
        MapD01129FreightAndSalesAgreementsLegacyParityEndpoints(pricingPhase196Group);
        MapD01130SupplierQuoteLegacyParityEndpoints(pricingPhase196Group);
        MapD01140CollectionVsPayableComparisonLegacyParityEndpoints(pricingPhase196Group);
        MapD01150CrmRouteAndAlliesLegacyParity(pricingPhase196Group);
        MapD01151SalesAgreementsAndTariffsLegacyParity(pricingPhase196Group);
        MapD01151FreightAndCrmQuotationsLegacyParity(pricingPhase196Group);
        MapD01157CrmExecutivesLegacyParity(pricingPhase196Group);
        MapD01158CrmCompaniesLegacyParity(pricingPhase196Group);
        MapD01164ReeferInventoryLegacyParity(pricingPhase196Group);
        MapD01168DealerMapLegacyParity(pricingPhase196Group);
        MapD01169ImportedInvoiceClientLegacyParity(pricingPhase196Group);
        MapD01170WarrantyMonitorLegacyParity(pricingPhase196Group);
        MapD01184QuoteAuthorizationsLegacyParity(pricingPhase196Group);
        MapD01185ParameterValuesAndTariffsLegacyParity(pricingPhase196Group);
        MapWave07AgreementsPickEndpoints(pricingPhase196Group);

        MapWave09CommercialPickEndpoints(pricingPhase196Group);
        MapWave12CommercialPickEndpoints(pricingPhase196Group);
        MapWave13CommercialPickEndpoints(pricingPhase196Group);
        MapWave15CommercialOtherEndpoints(pricingPhase196Group);
        MapWave16CommercialOtherEndpoints(pricingPhase196Group);
        MapWave18CommercialOtherEndpoints(pricingPhase196Group);
        MapWave21CommercialOtherEndpoints(pricingPhase196Group);
        MapWave22CommercialOtherEndpoints(pricingPhase196Group);
        MapWave23CommercialOtherEndpoints(pricingPhase196Group);
        MapWave26CommercialOtherEndpoints(pricingPhase196Group);

        return app;
    }

    private static int ResolveCompanyId(int? companyId, ITenantContext ctx) =>
        companyId.HasValue && companyId.Value > 0 ? companyId.Value : (ctx.CurrentCompanyId > 0 ? ctx.CurrentCompanyId : 1);

    private static string ResolveUser(string? user, ITenantContext ctx) =>
        !string.IsNullOrWhiteSpace(user) ? user : (!string.IsNullOrWhiteSpace(ctx.CurrentUser) ? ctx.CurrentUser : "system");
}
