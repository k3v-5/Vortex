using System;
using System.Threading;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Routing;
using Vortex.Application.Dtos;
using Vortex.Application.Interfaces;

namespace Vortex.Api.Endpoints.Credit;

public static partial class CollectionsAndAgingEndpoints
{
    public static IEndpointRouteBuilder MapCollectionsAndAgingEndpoints(this IEndpointRouteBuilder app)
    {
        var collectionsGroup = app.MapGroup("/api/v1/collections").WithTags("CollectionsAndAging");

        collectionsGroup.MapGet("/invoices", async (int? customerId, bool? isOverdue, ICollectionsAndAgingService service, CancellationToken ct) =>
        {
            var result = await service.GetInvoicesAsync(customerId, isOverdue, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(result.Error);
        }).WithName("Collections_GetInvoices");

        collectionsGroup.MapGet("/invoices/{id:int}", async (int id, ICollectionsAndAgingService service, CancellationToken ct) =>
        {
            var result = await service.GetInvoiceByIdAsync(id, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.NotFound(result.Error);
        }).WithName("Collections_GetInvoiceById");

        collectionsGroup.MapGet("/invoices/folio/{folio}", async (string folio, ICollectionsAndAgingService service, CancellationToken ct) =>
        {
            var result = await service.GetInvoiceByFolioAsync(folio, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.NotFound(result.Error);
        }).WithName("Collections_GetInvoiceByFolio");

        collectionsGroup.MapPost("/invoices", async (CreateAccountsReceivableInvoiceRequest request, ICollectionsAndAgingService service, CancellationToken ct) =>
        {
            var result = await service.CreateInvoiceAsync(request, ct);
            return result.IsSuccess ? Results.Created($"/api/v1/collections/invoices/{result.Value.Id}", result.Value) : Results.BadRequest(result.Error);
        }).WithName("Collections_CreateInvoice");

        collectionsGroup.MapPost("/invoices/recalculate-aging", async (ICollectionsAndAgingService service, CancellationToken ct) =>
        {
            var result = await service.RecalculateInvoicesAgingAsync(ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(result.Error);
        }).WithName("Collections_RecalculateAging");

        collectionsGroup.MapGet("/aging-summary", async (DateTime? asOfDate, ICollectionsAndAgingService service, CancellationToken ct) =>
        {
            var result = await service.GetAgingReportSummaryAsync(asOfDate, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(result.Error);
        }).WithName("Collections_GetAgingSummary");

        collectionsGroup.MapPost("/forecasts", async (CreateCollectionForecastRequest request, ICollectionsAndAgingService service, CancellationToken ct) =>
        {
            var result = await service.CreateForecastAsync(request, ct);
            return result.IsSuccess ? Results.Created($"/api/v1/collections/forecasts/{result.Value.Id}", result.Value) : Results.BadRequest(result.Error);
        }).WithName("Collections_CreateForecast");

        collectionsGroup.MapGet("/forecasts/{id:int}", async (int id, ICollectionsAndAgingService service, CancellationToken ct) =>
        {
            var result = await service.GetForecastByIdAsync(id, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.NotFound(result.Error);
        }).WithName("Collections_GetForecastById");

        collectionsGroup.MapGet("/forecasts", async (bool? isClosed, ICollectionsAndAgingService service, CancellationToken ct) =>
        {
            var result = await service.GetForecastsAsync(isClosed, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(result.Error);
        }).WithName("Collections_GetForecasts");

        collectionsGroup.MapPost("/forecasts/reconcile", async (ReconcileForecastCollectionRequest request, ICollectionsAndAgingService service, CancellationToken ct) =>
        {
            var result = await service.ReconcileForecastCollectionAsync(request, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(result.Error);
        }).WithName("Collections_ReconcileForecast");

        collectionsGroup.MapPost("/forecasts/close", async (CloseCollectionForecastRequest request, ICollectionsAndAgingService service, CancellationToken ct) =>
        {
            var result = await service.CloseForecastAsync(request, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(result.Error);
        }).WithName("Collections_CloseForecast");

        collectionsGroup.MapGet("/addendas/invoice/{invoiceId:int}", async (int invoiceId, ICollectionsAndAgingService service, CancellationToken ct) =>
        {
            var result = await service.GetAddendaByInvoiceIdAsync(invoiceId, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.NotFound(result.Error);
        }).WithName("Collections_GetAddendaByInvoiceId");

        collectionsGroup.MapPost("/addendas", async (AttachRetailAddendaRequest request, ICollectionsAndAgingService service, CancellationToken ct) =>
        {
            var result = await service.AttachRetailAddendaAsync(request, ct);
            return result.IsSuccess ? Results.Created($"/api/v1/collections/addendas/{result.Value.Id}", result.Value) : Results.BadRequest(result.Error);
        }).WithName("Collections_AttachAddenda");

        collectionsGroup.MapPost("/addendas/{id:int}/validate", async (int id, ICollectionsAndAgingService service, CancellationToken ct) =>
        {
            var result = await service.ValidateAndInjectAddendaAsync(id, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(result.Error);
        }).WithName("Collections_ValidateAddenda");

        collectionsGroup.MapGet("/frequency-rules", async (ICollectionsAndAgingService service, CancellationToken ct) =>
        {
            var result = await service.GetBillingFrequencyRulesAsync(ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(result.Error);
        }).WithName("Collections_GetFrequencyRules");

        collectionsGroup.MapPost("/frequency-rules", async (SaveBillingFrequencyRuleRequest request, ICollectionsAndAgingService service, CancellationToken ct) =>
        {
            var result = await service.UpdateBillingFrequencyRuleAsync(request, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(result.Error);
        }).WithName("Collections_SaveFrequencyRule");

        collectionsGroup.MapGet("/dashboard-summary", async (ICollectionsAndAgingService service, CancellationToken ct) =>
        {
            var result = await service.GetDashboardSummaryAsync(ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(result.Error);
        }).WithName("Collections_GetDashboardSummary");

        MapD01187ForecastsLegacyParity(collectionsGroup);

        return app;
    }
}
