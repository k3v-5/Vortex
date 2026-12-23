using System.Threading;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Routing;
using Vortex.Application.Features.Procurement.Dtos;
using Vortex.Application.Features.Procurement.Services;
using Vortex.Application.Tenancy;

namespace Vortex.Api.Endpoints.Procurement;

public static class ProcurementPaymentsEndpoints
{
    public static IEndpointRouteBuilder MapProcurementPaymentsEndpoints(this IEndpointRouteBuilder app)
    {
        var procPaymentGroup = app.MapGroup("/api/v1/procurement-payments")
            .WithTags("Cuentas por Pagar, Compras y Programación de Pagos");

        procPaymentGroup.MapGet("/kpis", async (
            [FromQuery] int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? companyIdHeader,
            ITenantContext tenantContext, IProcurementPaymentService service,
            CancellationToken ct) =>
        {
            var cid = ResolveCompanyId(companyId, companyIdHeader, tenantContext);
            var kpis = await service.GetKpisAsync(cid, ct);
            return Results.Ok(kpis);
        }).WithName("ProcurementPayment_GetKpis");

        procPaymentGroup.MapGet("/authorizations", async (
            [FromQuery] int? companyId,
            [FromQuery] string? status,
            [FromHeader(Name = "X-Company-Id")] int? companyIdHeader,
            ITenantContext tenantContext, IProcurementPaymentService service,
            CancellationToken ct) =>
        {
            var cid = ResolveCompanyId(companyId, companyIdHeader, tenantContext);
            var list = await service.GetAuthorizationsAsync(cid, status, ct);
            return Results.Ok(list);
        }).WithName("ProcurementPayment_GetAuthorizations");

        procPaymentGroup.MapPost("/authorizations", async (
            [FromBody] CreatePurchaseOrderAuthorizationRequest request,
            [FromQuery] int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? companyIdHeader,
            ITenantContext tenantContext, IProcurementPaymentService service,
            CancellationToken ct) =>
        {
            var cid = ResolveCompanyId(companyId, companyIdHeader, tenantContext);
            var result = await service.CreateAuthorizationAsync(request, cid, ct);
            return Results.Created($"/api/v1/procurement-payments/authorizations/{result.Id}", result);
        }).WithName("ProcurementPayment_CreateAuthorization");

        procPaymentGroup.MapPost("/authorizations/decide", async (
            [FromBody] DecidePurchaseOrderAuthorizationRequest request,
            [FromQuery] int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? companyIdHeader,
            ITenantContext tenantContext, IProcurementPaymentService service,
            CancellationToken ct) =>
        {
            var cid = ResolveCompanyId(companyId, companyIdHeader, tenantContext);
            var result = await service.DecideAuthorizationAsync(request, cid, ct);
            return Results.Ok(result);
        }).WithName("ProcurementPayment_DecideAuthorization");

        procPaymentGroup.MapGet("/line-items", async (
            [FromQuery] int purchaseOrderId,
            [FromQuery] int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? companyIdHeader,
            ITenantContext tenantContext, IProcurementPaymentService service,
            CancellationToken ct) =>
        {
            var cid = ResolveCompanyId(companyId, companyIdHeader, tenantContext);
            var list = await service.GetLineItemsAsync(purchaseOrderId, cid, ct);
            return Results.Ok(list);
        }).WithName("ProcurementPayment_GetLineItems");

        procPaymentGroup.MapPost("/line-items", async (
            [FromBody] CreatePurchaseOrderLineItemRequest request,
            [FromQuery] int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? companyIdHeader,
            ITenantContext tenantContext, IProcurementPaymentService service,
            CancellationToken ct) =>
        {
            var cid = ResolveCompanyId(companyId, companyIdHeader, tenantContext);
            var result = await service.CreateLineItemAsync(request, cid, ct);
            return Results.Created($"/api/v1/procurement-payments/line-items/{result.Id}", result);
        }).WithName("ProcurementPayment_CreateLineItem");

        procPaymentGroup.MapGet("/invoice-links", async (
            [FromQuery] int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? companyIdHeader,
            ITenantContext tenantContext, IProcurementPaymentService service,
            CancellationToken ct) =>
        {
            var cid = ResolveCompanyId(companyId, companyIdHeader, tenantContext);
            var list = await service.GetInvoiceLinksAsync(cid, ct);
            return Results.Ok(list);
        }).WithName("ProcurementPayment_GetInvoiceLinks");

        procPaymentGroup.MapPost("/invoice-links", async (
            [FromBody] LinkInvoicePurchaseOrderRequest request,
            [FromQuery] int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? companyIdHeader,
            ITenantContext tenantContext, IProcurementPaymentService service,
            CancellationToken ct) =>
        {
            var cid = ResolveCompanyId(companyId, companyIdHeader, tenantContext);
            var result = await service.LinkInvoiceAsync(request, cid, ct);
            return Results.Created($"/api/v1/procurement-payments/invoice-links/{result.Id}", result);
        }).WithName("ProcurementPayment_LinkInvoice");

        procPaymentGroup.MapGet("/invoice-parts", async (
            [FromQuery] int? companyId,
            [FromQuery] int? invoiceId,
            [FromHeader(Name = "X-Company-Id")] int? companyIdHeader,
            ITenantContext tenantContext, IProcurementPaymentService service,
            CancellationToken ct) =>
        {
            var cid = ResolveCompanyId(companyId, companyIdHeader, tenantContext);
            var list = await service.GetInvoicePartsAsync(cid, invoiceId, ct);
            return Results.Ok(list);
        }).WithName("ProcurementPayment_GetInvoiceParts");

        procPaymentGroup.MapPost("/invoice-parts", async (
            [FromBody] CreateInvoicePartRelationshipRequest request,
            [FromQuery] int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? companyIdHeader,
            ITenantContext tenantContext, IProcurementPaymentService service,
            CancellationToken ct) =>
        {
            var cid = ResolveCompanyId(companyId, companyIdHeader, tenantContext);
            var result = await service.CreateInvoicePartAsync(request, cid, ct);
            return Results.Created($"/api/v1/procurement-payments/invoice-parts/{result.Id}", result);
        }).WithName("ProcurementPayment_CreateInvoicePart");

        procPaymentGroup.MapGet("/payment-batches", async (
            [FromQuery] int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? companyIdHeader,
            ITenantContext tenantContext, IProcurementPaymentService service,
            CancellationToken ct) =>
        {
            var cid = ResolveCompanyId(companyId, companyIdHeader, tenantContext);
            var list = await service.GetPaymentBatchesAsync(cid, ct);
            return Results.Ok(list);
        }).WithName("ProcurementPayment_GetPaymentBatches");

        procPaymentGroup.MapPost("/payment-batches", async (
            [FromBody] CreatePaymentSchedulingBatchRequest request,
            [FromQuery] int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? companyIdHeader,
            ITenantContext tenantContext, IProcurementPaymentService service,
            CancellationToken ct) =>
        {
            var cid = ResolveCompanyId(companyId, companyIdHeader, tenantContext);
            var result = await service.CreatePaymentBatchAsync(request, cid, ct);
            return Results.Created($"/api/v1/procurement-payments/payment-batches/{result.Id}", result);
        }).WithName("ProcurementPayment_CreatePaymentBatch");

        procPaymentGroup.MapGet("/payment-items", async (
            [FromQuery] int batchId,
            [FromQuery] int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? companyIdHeader,
            ITenantContext tenantContext, IProcurementPaymentService service,
            CancellationToken ct) =>
        {
            var cid = ResolveCompanyId(companyId, companyIdHeader, tenantContext);
            var list = await service.GetPaymentItemsAsync(batchId, cid, ct);
            return Results.Ok(list);
        }).WithName("ProcurementPayment_GetPaymentItems");

        procPaymentGroup.MapPost("/payment-items", async (
            [FromBody] AddPaymentSchedulingItemRequest request,
            [FromQuery] int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? companyIdHeader,
            ITenantContext tenantContext, IProcurementPaymentService service,
            CancellationToken ct) =>
        {
            var cid = ResolveCompanyId(companyId, companyIdHeader, tenantContext);
            var result = await service.AddPaymentItemAsync(request, cid, ct);
            return Results.Created($"/api/v1/procurement-payments/payment-items/{result.Id}", result);
        }).WithName("ProcurementPayment_AddPaymentItem");

        procPaymentGroup.MapGet("/disbursements", async (
            [FromQuery] int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? companyIdHeader,
            ITenantContext tenantContext, IProcurementPaymentService service,
            CancellationToken ct) =>
        {
            var cid = ResolveCompanyId(companyId, companyIdHeader, tenantContext);
            var list = await service.GetDisbursementsAsync(cid, ct);
            return Results.Ok(list);
        }).WithName("ProcurementPayment_GetDisbursements");

        procPaymentGroup.MapPost("/disbursements", async (
            [FromBody] ExecuteMassivePaymentDisbursementRequest request,
            [FromQuery] int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? companyIdHeader,
            ITenantContext tenantContext, IProcurementPaymentService service,
            CancellationToken ct) =>
        {
            var cid = ResolveCompanyId(companyId, companyIdHeader, tenantContext);
            var result = await service.ExecuteDisbursementAsync(request, cid, ct);
            return Results.Created($"/api/v1/procurement-payments/disbursements/{result.Id}", result);
        }).WithName("ProcurementPayment_ExecuteDisbursement");

        procPaymentGroup.MapGet("/requisitions", async (
            [FromQuery] int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? companyIdHeader,
            ITenantContext tenantContext, IProcurementPaymentService service,
            CancellationToken ct) =>
        {
            var cid = ResolveCompanyId(companyId, companyIdHeader, tenantContext);
            var list = await service.GetRequisitionsAsync(cid, ct);
            return Results.Ok(list);
        }).WithName("ProcurementPayment_GetRequisitions");

        procPaymentGroup.MapPost("/requisitions", async (
            [FromBody] CreateWarehousePurchaseRequisitionRequest request,
            [FromQuery] int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? companyIdHeader,
            ITenantContext tenantContext, IProcurementPaymentService service,
            CancellationToken ct) =>
        {
            var cid = ResolveCompanyId(companyId, companyIdHeader, tenantContext);
            var result = await service.CreateRequisitionAsync(request, cid, ct);
            return Results.Created($"/api/v1/procurement-payments/requisitions/{result.Id}", result);
        }).WithName("ProcurementPayment_CreateRequisition");

        procPaymentGroup.MapGet("/receipts", async (
            [FromQuery] int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? companyIdHeader,
            ITenantContext tenantContext, IProcurementPaymentService service,
            CancellationToken ct) =>
        {
            var cid = ResolveCompanyId(companyId, companyIdHeader, tenantContext);
            var list = await service.GetReceiptsAsync(cid, ct);
            return Results.Ok(list);
        }).WithName("ProcurementPayment_GetReceipts");

        procPaymentGroup.MapPost("/receipts", async (
            [FromBody] CreateGoodsReceiptConfirmationRequest request,
            [FromQuery] int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? companyIdHeader,
            ITenantContext tenantContext, IProcurementPaymentService service,
            CancellationToken ct) =>
        {
            var cid = ResolveCompanyId(companyId, companyIdHeader, tenantContext);
            var result = await service.CreateReceiptAsync(request, cid, ct);
            return Results.Created($"/api/v1/procurement-payments/receipts/{result.Id}", result);
        }).WithName("ProcurementPayment_CreateReceipt");

        procPaymentGroup.MapPost("/receipts/{receiptId:int}/liberate", async (
            int receiptId,
            [FromQuery] int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? companyIdHeader,
            ITenantContext tenantContext, IProcurementPaymentService service,
            CancellationToken ct) =>
        {
            var cid = ResolveCompanyId(companyId, companyIdHeader, tenantContext);
            var result = await service.LiberateReceiptAsync(receiptId, cid, tenantContext.CurrentUser, ct);
            return Results.Ok(result);
        }).WithName("ProcurementPayment_LiberateReceipt");

        return app;
    }

    private static int ResolveCompanyId(int? companyId, int? companyIdHeader, ITenantContext ctx) =>
        companyId ?? companyIdHeader ?? (ctx.CurrentCompanyId > 0 ? ctx.CurrentCompanyId : 1);
}
