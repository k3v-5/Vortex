using System;
using System.Threading;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Routing;
using Vortex.Application.Features.AdvancedBilling.DTOs;
using Vortex.Application.Features.AdvancedBilling.Services;

namespace Vortex.Api.Endpoints.Billing;

public static class AdvancedBillingEndpoints
{
    public static IEndpointRouteBuilder MapAdvancedBillingEndpoints(this IEndpointRouteBuilder app)
    {
        var advancedBillingGroup = app.MapGroup("/api/v1/advanced-billing").WithTags("Advanced Billing CFDI 4.0, Fiscal Vault & SAT Cancellations");

        advancedBillingGroup.MapGet("/kpis", async (IAdvancedBillingService service, CancellationToken ct) =>
        {
            var kpis = await service.GetSummaryKpisAsync(ct);
            return Results.Ok(kpis);
        }).WithName("AdvancedBilling_GetSummaryKpis");

        advancedBillingGroup.MapGet("/invoices", async (
            [FromQuery] string? search,
            [FromQuery] string? status,
            [FromQuery] DateTime? fromDate,
            [FromQuery] DateTime? toDate,
            IAdvancedBillingService service,
            CancellationToken ct) =>
        {
            var list = await service.GetInvoicesAsync(search, status, fromDate, toDate, ct);
            return Results.Ok(list);
        }).WithName("AdvancedBilling_GetInvoices");

        advancedBillingGroup.MapGet("/invoices/{id:int}", async (int id, IAdvancedBillingService service, CancellationToken ct) =>
        {
            var invoice = await service.GetInvoiceByIdAsync(id, ct);
            return invoice != null ? Results.Ok(invoice) : Results.NotFound(new { error = $"Factura {id} no encontrada." });
        }).WithName("AdvancedBilling_GetInvoiceById");

        advancedBillingGroup.MapPost("/invoices", async (
            [FromBody] CreateBillingInvoiceRequest request,
            IAdvancedBillingService service,
            CancellationToken ct) =>
        {
            var result = await service.CreateInvoiceAsync(request, ct);
            return result.IsSuccess ? Results.Created($"/api/v1/advanced-billing/invoices/{result.Value.Id}", result.Value) : Results.BadRequest(new { error = result.Error });
        }).WithName("AdvancedBilling_CreateInvoice");

        advancedBillingGroup.MapPost("/invoices/{id:int}/stamp", async (int id, IAdvancedBillingService service, CancellationToken ct) =>
        {
            var result = await service.StampInvoiceAsync(id, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(new { error = result.Error });
        }).WithName("AdvancedBilling_StampInvoice");

        advancedBillingGroup.MapPost("/invoices/{id:int}/add-orders", async (
            int id,
            [FromBody] AddOrdersToInvoiceRequest request,
            IAdvancedBillingService service,
            CancellationToken ct) =>
        {
            var adjustedRequest = request with { InvoiceId = id };
            var result = await service.CreateOrdersToInvoiceAsync(adjustedRequest, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(new { error = result.Error });
        }).WithName("AdvancedBilling_AddOrdersToInvoice");

        advancedBillingGroup.MapPost("/invoices/{id:int}/cancel", async (
            int id,
            [FromBody] CancelInvoiceSatRequest request,
            IAdvancedBillingService service,
            CancellationToken ct) =>
        {
            var adjustedRequest = request with { InvoiceId = id };
            var result = await service.CancelInvoiceSatAsync(adjustedRequest, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(new { error = result.Error });
        }).WithName("AdvancedBilling_CancelInvoiceSat");

        advancedBillingGroup.MapPost("/invoices/{id:int}/release", async (
            int id,
            [FromBody] ReleaseRetainedInvoiceRequest request,
            IAdvancedBillingService service,
            CancellationToken ct) =>
        {
            var adjustedRequest = request with { InvoiceId = id };
            var result = await service.ReleaseRetainedInvoiceAsync(adjustedRequest, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(new { error = result.Error });
        }).WithName("AdvancedBilling_ReleaseRetainedInvoice");

        advancedBillingGroup.MapGet("/pending-orders", async (
            [FromQuery] string? search,
            IAdvancedBillingService service,
            CancellationToken ct) =>
        {
            var list = await service.GetPendingOrdersToInvoiceAsync(search, ct);
            return Results.Ok(list);
        }).WithName("AdvancedBilling_GetPendingOrders");

        advancedBillingGroup.MapGet("/concept-groups", async (
            [FromQuery] string? search,
            IAdvancedBillingService service,
            CancellationToken ct) =>
        {
            var list = await service.GetConceptGroupsAsync(search, ct);
            return Results.Ok(list);
        }).WithName("AdvancedBilling_GetConceptGroups");

        advancedBillingGroup.MapGet("/concept-groups/{id:int}", async (
            int id,
            IAdvancedBillingService service,
            CancellationToken ct) =>
        {
            var result = await service.GetConceptGroupByIdAsync(id, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.NotFound(new { error = result.Error });
        }).WithName("AdvancedBilling_GetConceptGroupById");

        advancedBillingGroup.MapPost("/concept-groups", async (
            [FromBody] CreateConceptGroupRequest request,
            IAdvancedBillingService service,
            CancellationToken ct) =>
        {
            var result = await service.CreateConceptGroupAsync(request, ct);
            return result.IsSuccess ? Results.Created($"/api/v1/advanced-billing/concept-groups/{result.Value.Id}", result.Value) : Results.BadRequest(new { error = result.Error });
        }).WithName("AdvancedBilling_CreateConceptGroup");

        advancedBillingGroup.MapPut("/concept-groups/{id:int}", async (
            int id,
            [FromBody] UpdateConceptGroupRequest request,
            IAdvancedBillingService service,
            CancellationToken ct) =>
        {
            var result = await service.UpdateConceptGroupAsync(id, request, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(new { error = result.Error });
        }).WithName("AdvancedBilling_UpdateConceptGroup");

        advancedBillingGroup.MapDelete("/concept-groups/{id:int}", async (
            int id,
            IAdvancedBillingService service,
            CancellationToken ct) =>
        {
            var result = await service.DeleteConceptGroupAsync(id, ct);
            return result.IsSuccess ? Results.Ok(new { success = true }) : Results.BadRequest(new { error = result.Error });
        }).WithName("AdvancedBilling_DeleteConceptGroup");

        advancedBillingGroup.MapGet("/client-frequencies", async (
            [FromQuery] string? search,
            IAdvancedBillingService service,
            CancellationToken ct) =>
        {
            var list = await service.GetClientFrequenciesAsync(search, ct);
            return Results.Ok(list);
        }).WithName("AdvancedBilling_GetClientFrequencies");

        advancedBillingGroup.MapPost("/client-frequencies", async (
            [FromBody] SetClientFrequencyRequest request,
            IAdvancedBillingService service,
            CancellationToken ct) =>
        {
            var result = await service.SetClientFrequencyAsync(request, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(new { error = result.Error });
        }).WithName("AdvancedBilling_SetClientFrequency");

        advancedBillingGroup.MapGet("/vault-documents", async (
            [FromQuery] string? docType,
            [FromQuery] string? search,
            IAdvancedBillingService service,
            CancellationToken ct) =>
        {
            var list = await service.GetVaultDocumentsAsync(docType, search, ct);
            return Results.Ok(list);
        }).WithName("AdvancedBilling_GetVaultDocuments");

        advancedBillingGroup.MapPost("/vault-documents", async (
            [FromBody] UploadVaultDocumentRequest request,
            IAdvancedBillingService service,
            CancellationToken ct) =>
        {
            var result = await service.UploadVaultDocumentAsync(request, ct);
            return result.IsSuccess ? Results.Created($"/api/v1/advanced-billing/vault-documents/{result.Value.Id}", result.Value) : Results.BadRequest(new { error = result.Error });
        }).WithName("AdvancedBilling_UploadVaultDocument");

        advancedBillingGroup.MapGet("/cancellations", async (
            [FromQuery] string? search,
            IAdvancedBillingService service,
            CancellationToken ct) =>
        {
            var list = await service.GetCancellationRecordsAsync(search, ct);
            return Results.Ok(list);
        }).WithName("AdvancedBilling_GetCancellations");

        return app;
    }
}
