using System.Threading;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Routing;
using Vortex.Application.Features.AdvancedBillingReconciliation.Dtos;
using Vortex.Application.Features.AdvancedBillingReconciliation.Services;
using Vortex.Application.Tenancy;

namespace Vortex.Api.Endpoints.Billing;

public static class AdvancedBillingReconciliationEndpoints
{
    public static IEndpointRouteBuilder MapAdvancedBillingReconciliationEndpoints(this IEndpointRouteBuilder app)
    {
        var advancedBillingGroup = app.MapGroup("/api/v1/advanced-billing")
            .WithTags("Facturación Avanzada Master y Conciliación");

        advancedBillingGroup.MapGet("/kpis", async (
            [FromHeader(Name = "X-Company-Id")] int? companyId, ITenantContext tenantContext,
            IAdvancedBillingReconciliationService service,
            CancellationToken ct) =>
        {
            var cid = ResolveCompanyId(companyId, tenantContext);
            var result = await service.GetKpisAsync(cid, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(new { error = result.Error });
        }).WithName("AdvancedBilling_GetKpis");

        advancedBillingGroup.MapGet("/master-invoices", async (
            [FromHeader(Name = "X-Company-Id")] int? companyId, ITenantContext tenantContext,
            [FromQuery] int? pageNumber,
            [FromQuery] int? pageSize,
            [FromQuery] string? searchTerm,
            [FromQuery] string? status,
            IAdvancedBillingReconciliationService service,
            CancellationToken ct) =>
        {
            var cid = ResolveCompanyId(companyId, tenantContext);
            var result = await service.GetMasterInvoicesAsync(cid, pageNumber ?? 1, pageSize ?? 20, searchTerm, status, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(new { error = result.Error });
        }).WithName("AdvancedBilling_GetMasterInvoices");

        advancedBillingGroup.MapGet("/master-invoices/{id:int}", async (
            int id,
            IAdvancedBillingReconciliationService service,
            CancellationToken ct) =>
        {
            var result = await service.GetMasterInvoiceByIdAsync(id, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.NotFound(new { error = result.Error });
        }).WithName("AdvancedBilling_GetMasterInvoiceById");

        advancedBillingGroup.MapPost("/master-invoices", async (
            [FromHeader(Name = "X-Company-Id")] int? companyId, ITenantContext tenantContext,
            [FromBody] CreateMasterInvoiceCommand command,
            IAdvancedBillingReconciliationService service,
            CancellationToken ct) =>
        {
            var cid = ResolveCompanyId(companyId, tenantContext);
            var adjusted = command with { CompanyId = cid };
            var result = await service.CreateMasterInvoiceAsync(adjusted, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(new { error = result.Error });
        }).WithName("AdvancedBilling_CreateMasterInvoice");

        advancedBillingGroup.MapPost("/master-invoices/{id:int}/stamp", async (
            int id,
            [FromBody] StampMasterInvoiceCommand command,
            IAdvancedBillingReconciliationService service,
            CancellationToken ct) =>
        {
            var adjusted = command with { Id = id };
            var result = await service.StampMasterInvoiceAsync(adjusted, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(new { error = result.Error });
        }).WithName("AdvancedBilling_StampMasterInvoice");

        advancedBillingGroup.MapPost("/master-invoices/{id:int}/cancel", async (
            int id,
            [FromBody] CancelMasterInvoiceCommand command,
            IAdvancedBillingReconciliationService service,
            CancellationToken ct) =>
        {
            var adjusted = command with { Id = id };
            var result = await service.CancelMasterInvoiceAsync(adjusted, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(new { error = result.Error });
        }).WithName("AdvancedBilling_CancelMasterInvoice");

        advancedBillingGroup.MapGet("/master-invoices/{id:int}/lines", async (
            int id,
            IAdvancedBillingReconciliationService service,
            CancellationToken ct) =>
        {
            var result = await service.GetInvoiceLineItemsAsync(id, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(new { error = result.Error });
        }).WithName("AdvancedBilling_GetInvoiceLineItems");

        advancedBillingGroup.MapPost("/master-invoices/{id:int}/lines", async (
            [FromHeader(Name = "X-Company-Id")] int? companyId, ITenantContext tenantContext,
            int id,
            [FromBody] CreateMasterInvoiceLineItemCommand command,
            IAdvancedBillingReconciliationService service,
            CancellationToken ct) =>
        {
            var cid = ResolveCompanyId(companyId, tenantContext);
            var adjusted = command with { CompanyId = cid, MasterInvoiceId = id };
            var result = await service.CreateInvoiceLineItemAsync(adjusted, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(new { error = result.Error });
        }).WithName("AdvancedBilling_AddInvoiceLineItem");

        advancedBillingGroup.MapGet("/xml-batches", async (
            [FromHeader(Name = "X-Company-Id")] int? companyId, ITenantContext tenantContext,
            [FromQuery] int? pageNumber,
            [FromQuery] int? pageSize,
            IAdvancedBillingReconciliationService service,
            CancellationToken ct) =>
        {
            var cid = ResolveCompanyId(companyId, tenantContext);
            var result = await service.GetXmlBatchesAsync(cid, pageNumber ?? 1, pageSize ?? 20, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(new { error = result.Error });
        }).WithName("AdvancedBilling_GetXmlBatches");

        advancedBillingGroup.MapPost("/xml-batches", async (
            [FromHeader(Name = "X-Company-Id")] int? companyId, ITenantContext tenantContext,
            [FromBody] CreateXmlIngestionBatchCommand command,
            IAdvancedBillingReconciliationService service,
            CancellationToken ct) =>
        {
            var cid = ResolveCompanyId(companyId, tenantContext);
            var adjusted = command with { CompanyId = cid };
            var result = await service.CreateXmlBatchAsync(adjusted, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(new { error = result.Error });
        }).WithName("AdvancedBilling_CreateXmlBatch");

        advancedBillingGroup.MapGet("/xml-batches/{id:int}/records", async (
            int id,
            IAdvancedBillingReconciliationService service,
            CancellationToken ct) =>
        {
            var result = await service.GetXmlParsedRecordsAsync(id, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(new { error = result.Error });
        }).WithName("AdvancedBilling_GetXmlParsedRecords");

        advancedBillingGroup.MapPost("/xml-batches/{id:int}/records", async (
            [FromHeader(Name = "X-Company-Id")] int? companyId, ITenantContext tenantContext,
            int id,
            [FromBody] CreateXmlParsedRecordCommand command,
            IAdvancedBillingReconciliationService service,
            CancellationToken ct) =>
        {
            var cid = ResolveCompanyId(companyId, tenantContext);
            var adjusted = command with { CompanyId = cid, BatchPackageId = id };
            var result = await service.CreateXmlParsedRecordAsync(adjusted, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(new { error = result.Error });
        }).WithName("AdvancedBilling_AddXmlParsedRecord");

        advancedBillingGroup.MapGet("/pending-document-alerts", async (
            [FromHeader(Name = "X-Company-Id")] int? companyId, ITenantContext tenantContext,
            [FromQuery] int? pageNumber,
            [FromQuery] int? pageSize,
            [FromQuery] bool? onlyUnresolved,
            IAdvancedBillingReconciliationService service,
            CancellationToken ct) =>
        {
            var cid = ResolveCompanyId(companyId, tenantContext);
            var result = await service.GetPendingDocumentAlertsAsync(cid, pageNumber ?? 1, pageSize ?? 20, onlyUnresolved ?? true, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(new { error = result.Error });
        }).WithName("AdvancedBilling_GetPendingDocumentAlerts");

        advancedBillingGroup.MapPost("/pending-document-alerts", async (
            [FromHeader(Name = "X-Company-Id")] int? companyId, ITenantContext tenantContext,
            [FromBody] CreatePendingDocumentAlertCommand command,
            IAdvancedBillingReconciliationService service,
            CancellationToken ct) =>
        {
            var cid = ResolveCompanyId(companyId, tenantContext);
            var adjusted = command with { CompanyId = cid };
            var result = await service.CreatePendingDocumentAlertAsync(adjusted, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(new { error = result.Error });
        }).WithName("AdvancedBilling_CreatePendingDocumentAlert");

        advancedBillingGroup.MapPost("/pending-document-alerts/{id:int}/resolve", async (
            int id,
            [FromBody] ResolvePendingDocumentAlertCommand command,
            IAdvancedBillingReconciliationService service,
            CancellationToken ct) =>
        {
            var adjusted = command with { Id = id };
            var result = await service.ResolvePendingDocumentAlertAsync(adjusted, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(new { error = result.Error });
        }).WithName("AdvancedBilling_ResolvePendingDocumentAlert");

        advancedBillingGroup.MapGet("/payment-reconciliations", async (
            [FromHeader(Name = "X-Company-Id")] int? companyId, ITenantContext tenantContext,
            [FromQuery] int? pageNumber,
            [FromQuery] int? pageSize,
            IAdvancedBillingReconciliationService service,
            CancellationToken ct) =>
        {
            var cid = ResolveCompanyId(companyId, tenantContext);
            var result = await service.GetPaymentReconciliationsAsync(cid, pageNumber ?? 1, pageSize ?? 20, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(new { error = result.Error });
        }).WithName("AdvancedBilling_GetPaymentReconciliations");

        advancedBillingGroup.MapPost("/payment-reconciliations", async (
            [FromHeader(Name = "X-Company-Id")] int? companyId, ITenantContext tenantContext,
            [FromBody] CreatePaymentReconciliationCommand command,
            IAdvancedBillingReconciliationService service,
            CancellationToken ct) =>
        {
            var cid = ResolveCompanyId(companyId, tenantContext);
            var adjusted = command with { CompanyId = cid };
            var result = await service.CreatePaymentReconciliationAsync(adjusted, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(new { error = result.Error });
        }).WithName("AdvancedBilling_CreatePaymentReconciliation");

        advancedBillingGroup.MapGet("/debit-notes", async (
            [FromHeader(Name = "X-Company-Id")] int? companyId, ITenantContext tenantContext,
            [FromQuery] int? pageNumber,
            [FromQuery] int? pageSize,
            IAdvancedBillingReconciliationService service,
            CancellationToken ct) =>
        {
            var cid = ResolveCompanyId(companyId, tenantContext);
            var result = await service.GetDebitNotesAsync(cid, pageNumber ?? 1, pageSize ?? 20, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(new { error = result.Error });
        }).WithName("AdvancedBilling_GetDebitNotes");

        advancedBillingGroup.MapPost("/debit-notes", async (
            [FromHeader(Name = "X-Company-Id")] int? companyId, ITenantContext tenantContext,
            [FromBody] CreateCustomerDebitNoteCommand command,
            IAdvancedBillingReconciliationService service,
            CancellationToken ct) =>
        {
            var cid = ResolveCompanyId(companyId, tenantContext);
            var adjusted = command with { CompanyId = cid };
            var result = await service.CreateDebitNoteAsync(adjusted, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(new { error = result.Error });
        }).WithName("AdvancedBilling_CreateDebitNote");

        advancedBillingGroup.MapPost("/debit-notes/{id:int}/approve", async (
            int id,
            [FromBody] ApproveCustomerDebitNoteCommand command,
            IAdvancedBillingReconciliationService service,
            CancellationToken ct) =>
        {
            var adjusted = command with { Id = id };
            var result = await service.ApproveDebitNoteAsync(adjusted, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(new { error = result.Error });
        }).WithName("AdvancedBilling_ApproveDebitNote");

        advancedBillingGroup.MapGet("/frequencies", async (
            [FromHeader(Name = "X-Company-Id")] int? companyId, ITenantContext tenantContext,
            IAdvancedBillingReconciliationService service,
            CancellationToken ct) =>
        {
            var cid = ResolveCompanyId(companyId, tenantContext);
            var result = await service.GetBillingFrequencySchedulesAsync(cid, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(new { error = result.Error });
        }).WithName("AdvancedBilling_GetBillingFrequencies");

        advancedBillingGroup.MapPost("/frequencies", async (
            [FromHeader(Name = "X-Company-Id")] int? companyId, ITenantContext tenantContext,
            [FromBody] CreateBillingFrequencyCommand command,
            IAdvancedBillingReconciliationService service,
            CancellationToken ct) =>
        {
            var cid = ResolveCompanyId(companyId, tenantContext);
            var adjusted = command with { CompanyId = cid };
            var result = await service.CreateBillingFrequencyScheduleAsync(adjusted, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(new { error = result.Error });
        }).WithName("AdvancedBilling_CreateBillingFrequency");

        advancedBillingGroup.MapGet("/payment-terms", async (
            [FromHeader(Name = "X-Company-Id")] int? companyId, ITenantContext tenantContext,
            IAdvancedBillingReconciliationService service,
            CancellationToken ct) =>
        {
            var cid = ResolveCompanyId(companyId, tenantContext);
            var result = await service.GetPaymentTermsCategoriesAsync(cid, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(new { error = result.Error });
        }).WithName("AdvancedBilling_GetPaymentTerms");

        advancedBillingGroup.MapGet("/vendor-observations", async (
            [FromHeader(Name = "X-Company-Id")] int? companyId, ITenantContext tenantContext,
            IAdvancedBillingReconciliationService service,
            CancellationToken ct) =>
        {
            var cid = ResolveCompanyId(companyId, tenantContext);
            var result = await service.GetVendorBillingObservationsAsync(cid, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(new { error = result.Error });
        }).WithName("AdvancedBilling_GetVendorObservations");

        advancedBillingGroup.MapPost("/vendor-observations", async (
            [FromHeader(Name = "X-Company-Id")] int? companyId, ITenantContext tenantContext,
            [FromBody] CreateVendorObservationCommand command,
            IAdvancedBillingReconciliationService service,
            CancellationToken ct) =>
        {
            var cid = ResolveCompanyId(companyId, tenantContext);
            var adjusted = command with { CompanyId = cid };
            var result = await service.CreateVendorBillingObservationAsync(adjusted, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(new { error = result.Error });
        }).WithName("AdvancedBilling_CreateVendorObservation");

        return app;
    }

    private static int ResolveCompanyId(int? companyId, ITenantContext ctx) =>
        companyId.HasValue && companyId.Value > 0 ? companyId.Value : (ctx.CurrentCompanyId > 0 ? ctx.CurrentCompanyId : 1);
}
