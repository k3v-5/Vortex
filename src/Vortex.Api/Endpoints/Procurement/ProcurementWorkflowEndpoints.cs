namespace Vortex.Api.Endpoints.Procurement;

using Microsoft.AspNetCore.Mvc;
using Vortex.Application.Features.ProcurementWorkflow;
using Vortex.Application.Features.ProcurementWorkflow.Dtos;
using Vortex.Application.Tenancy;

public static partial class ProcurementWorkflowEndpoints
{
    public static IEndpointRouteBuilder MapProcurementWorkflowEndpoints(this IEndpointRouteBuilder app)
    {
        var procurementWorkflowGroup = app.MapGroup("/api/v1/procurement/workflow")
            .WithTags("ProcurementWorkflow");

        procurementWorkflowGroup.MapGet("/purchase-orders", async (
            [FromHeader(Name = "X-Company-Id")] int? companyId,
            [FromQuery] string? status,
            [FromQuery] int? vendorId,
            ITenantContext tenantContext, IProcurementWorkflowService service,
            CancellationToken ct) =>
        {
            var cid = ResolveCompanyId(companyId, tenantContext);
            var result = await service.GetPurchaseOrdersAsync(status, vendorId, cid, ct);
            return Results.Ok(result);
        }).WithName("Procurement_GetPurchaseOrders");

        procurementWorkflowGroup.MapGet("/purchase-orders/{id:int}", async (
            [FromHeader(Name = "X-Company-Id")] int? companyId,
            int id,
            ITenantContext tenantContext, IProcurementWorkflowService service,
            CancellationToken ct) =>
        {
            var cid = ResolveCompanyId(companyId, tenantContext);
            var result = await service.GetPurchaseOrderByIdAsync(id, cid, ct);
            return result != null ? Results.Ok(result) : Results.NotFound();
        }).WithName("Procurement_GetPurchaseOrderById");

        procurementWorkflowGroup.MapPost("/purchase-orders", async (
            [FromHeader(Name = "X-Company-Id")] int? companyId,
            CreateProcurementWorkflowOrderRequest request,
            ITenantContext tenantContext, IProcurementWorkflowService service,
            CancellationToken ct) =>
        {
            var cid = ResolveCompanyId(companyId, tenantContext);
            var result = await service.CreatePurchaseOrderAsync(request, cid, ct);
            return Results.Created($"/api/v1/procurement/workflow/purchase-orders/{result.Id}", result);
        }).WithName("Procurement_CreatePurchaseOrder");

        procurementWorkflowGroup.MapPost("/purchase-orders/{id:int}/authorize", async (
            [FromHeader(Name = "X-Company-Id")] int? companyId,
            int id,
            AuthorizePurchaseOrderRequest request,
            ITenantContext tenantContext, IProcurementWorkflowService service,
            CancellationToken ct) =>
        {
            var cid = ResolveCompanyId(companyId, tenantContext);
            var result = await service.AuthorizePurchaseOrderAsync(id, request, cid, ct);
            return Results.Ok(result);
        }).WithName("Procurement_AuthorizePurchaseOrder");

        procurementWorkflowGroup.MapPost("/purchase-orders/{id:int}/reject", async (
            [FromHeader(Name = "X-Company-Id")] int? companyId,
            int id,
            AuthorizePurchaseOrderRequest request,
            ITenantContext tenantContext, IProcurementWorkflowService service,
            CancellationToken ct) =>
        {
            var cid = ResolveCompanyId(companyId, tenantContext);
            var result = await service.RejectPurchaseOrderAsync(id, request, cid, ct);
            return Results.Ok(result);
        }).WithName("Procurement_RejectPurchaseOrder");

        procurementWorkflowGroup.MapGet("/purchase-orders/{id:int}/items", async (
            int id,
            ITenantContext tenantContext, IProcurementWorkflowService service,
            CancellationToken ct) =>
        {
            var result = await service.GetPurchaseOrderItemsAsync(id, ct);
            return Results.Ok(result);
        }).WithName("Procurement_GetPurchaseOrderItems");

        procurementWorkflowGroup.MapGet("/invoices", async (
            [FromHeader(Name = "X-Company-Id")] int? companyId,
            [FromQuery] int? purchaseOrderId,
            [FromQuery] int? vendorId,
            ITenantContext tenantContext, IProcurementWorkflowService service,
            CancellationToken ct) =>
        {
            var cid = ResolveCompanyId(companyId, tenantContext);
            var result = await service.GetVendorInvoicesAsync(purchaseOrderId, vendorId, cid, ct);
            return Results.Ok(result);
        }).WithName("Procurement_GetVendorInvoices");

        procurementWorkflowGroup.MapPost("/invoices", async (
            [FromHeader(Name = "X-Company-Id")] int? companyId,
            RegisterProcurementInvoiceRequest request,
            ITenantContext tenantContext, IProcurementWorkflowService service,
            CancellationToken ct) =>
        {
            var cid = ResolveCompanyId(companyId, tenantContext);
            var result = await service.CreateVendorInvoiceAsync(request, cid, ct);
            return Results.Ok(result);
        }).WithName("Procurement_RegisterVendorInvoice");

        procurementWorkflowGroup.MapGet("/payments", async (
            [FromHeader(Name = "X-Company-Id")] int? companyId,
            [FromQuery] int? invoiceId,
            ITenantContext tenantContext, IProcurementWorkflowService service,
            CancellationToken ct) =>
        {
            var cid = ResolveCompanyId(companyId, tenantContext);
            var result = await service.GetPurchasePaymentsAsync(invoiceId, cid, ct);
            return Results.Ok(result);
        }).WithName("Procurement_GetPurchasePayments");

        procurementWorkflowGroup.MapPost("/payments", async (
            [FromHeader(Name = "X-Company-Id")] int? companyId,
            RegisterPurchasePaymentRequest request,
            ITenantContext tenantContext, IProcurementWorkflowService service,
            CancellationToken ct) =>
        {
            var cid = ResolveCompanyId(companyId, tenantContext);
            var result = await service.RegisterPurchasePaymentAsync(request, cid, ct);
            return Results.Ok(result);
        }).WithName("Procurement_RegisterPurchasePayment");

        procurementWorkflowGroup.MapPost("/payments/{id:int}/confirm", async (
            [FromHeader(Name = "X-Company-Id")] int? companyId,
            int id,
            [FromQuery] string? confirmedBy,
            ITenantContext tenantContext, IProcurementWorkflowService service,
            CancellationToken ct) =>
        {
            var cid = ResolveCompanyId(companyId, tenantContext);
            var result = await service.ConfirmPurchasePaymentAsync(id, confirmedBy ?? "TREASURY_AGENT", cid, ct);
            return Results.Ok(result);
        }).WithName("Procurement_ConfirmPurchasePayment");

        procurementWorkflowGroup.MapGet("/price-lists", async (
            [FromHeader(Name = "X-Company-Id")] int? companyId,
            [FromQuery] int? vendorId,
            ITenantContext tenantContext, IProcurementWorkflowService service,
            CancellationToken ct) =>
        {
            var cid = ResolveCompanyId(companyId, tenantContext);
            var result = await service.GetVendorPriceListsAsync(vendorId, cid, ct);
            return Results.Ok(result);
        }).WithName("Procurement_GetVendorPriceLists");

        procurementWorkflowGroup.MapPost("/price-lists", async (
            [FromHeader(Name = "X-Company-Id")] int? companyId,
            CreateVendorPriceListRequest request,
            ITenantContext tenantContext, IProcurementWorkflowService service,
            CancellationToken ct) =>
        {
            var cid = ResolveCompanyId(companyId, tenantContext);
            var result = await service.CreateVendorPriceListAsync(request, cid, ct);
            return Results.Ok(result);
        }).WithName("Procurement_CreateVendorPriceList");

        procurementWorkflowGroup.MapGet("/warranty-providers", async (
            [FromHeader(Name = "X-Company-Id")] int? companyId,
            ITenantContext tenantContext, IProcurementWorkflowService service,
            CancellationToken ct) =>
        {
            var cid = ResolveCompanyId(companyId, tenantContext);
            var result = await service.GetWarrantyProvidersAsync(cid, ct);
            return Results.Ok(result);
        }).WithName("Procurement_GetWarrantyProviders");

        procurementWorkflowGroup.MapPost("/warranty-providers", async (
            [FromHeader(Name = "X-Company-Id")] int? companyId,
            RegisterWarrantyProviderRequest request,
            ITenantContext tenantContext, IProcurementWorkflowService service,
            CancellationToken ct) =>
        {
            var cid = ResolveCompanyId(companyId, tenantContext);
            var result = await service.RegisterWarrantyProviderAsync(request, cid, ct);
            return Results.Ok(result);
        }).WithName("Procurement_RegisterWarrantyProvider");

        procurementWorkflowGroup.MapGet("/kpi-summary", async (
            [FromHeader(Name = "X-Company-Id")] int? companyId,
            ITenantContext tenantContext, IProcurementWorkflowService service,
            CancellationToken ct) =>
        {
            var cid = ResolveCompanyId(companyId, tenantContext);
            var result = await service.GetProcurementKpiSummaryAsync(cid, ct);
            return Results.Ok(result);
        }).WithName("Procurement_GetKpiSummary");

        MapWarrantyProvidersLegacyParity(procurementWorkflowGroup);

        return app;
    }

    private static int ResolveCompanyId(int? companyId, ITenantContext ctx) =>
        companyId.HasValue && companyId.Value > 0 ? companyId.Value : (ctx.CurrentCompanyId > 0 ? ctx.CurrentCompanyId : 1);
}
