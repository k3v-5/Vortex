using System;
using System.Threading;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Routing;
using Vortex.Application.Dtos;
using Vortex.Application.Interfaces;
using Vortex.Application.Tenancy;

namespace Vortex.Api.Endpoints.Operations;

public static class ShippingOrdersEndpoints
{
    public static IEndpointRouteBuilder MapShippingOrdersEndpoints(this IEndpointRouteBuilder app)
    {
        var shippingOrdersGroup = app.MapGroup("/api/v1/shipping-orders")
            .WithTags("Shipping Orders, Vehicle Equipment Matching, EDI & Dispatch Control Tower");

        shippingOrdersGroup.MapGet("/kpis", async (IShippingOrderService service, CancellationToken ct) =>
        {
            var result = await service.GetKpiSummaryAsync(ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(result.Error);
        }).WithName("ShippingOrders_GetKpis");

        shippingOrdersGroup.MapGet("/pending-assignment", async (IShippingOrderService service, CancellationToken ct) =>
        {
            var result = await service.GetPendingAssignmentOrdersAsync(ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(result.Error);
        }).WithName("ShippingOrders_GetPendingAssignment");

        shippingOrdersGroup.MapGet("/paged", async (int? page, int? pageSize, string? search, string? status, int? customerId, DateTime? fromDate, DateTime? toDate, IShippingOrderService service, CancellationToken ct) =>
        {
            var result = await service.GetPagedOrdersAsync(page ?? 1, pageSize ?? 20, search, status, customerId, fromDate, toDate, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(result.Error);
        }).WithName("ShippingOrders_GetPaged");

        shippingOrdersGroup.MapGet("/{id:int}", async (int id, ITenantContext tenantContext, IShippingOrderService service, CancellationToken ct) =>
        {
            var result = await service.GetOrderByIdAsync(id, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.NotFound(result.Error);
        }).WithName("ShippingOrders_GetById");

        shippingOrdersGroup.MapGet("/by-folio/{folio}", async (string folio, IShippingOrderService service, CancellationToken ct) =>
        {
            var result = await service.GetOrderByFolioAsync(folio, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.NotFound(result.Error);
        }).WithName("ShippingOrders_GetByFolio");

        shippingOrdersGroup.MapPost("/", async (CreateShippingOrderRequest request, ITenantContext tenantContext, IShippingOrderService service, CancellationToken ct) =>
        {
            var result = await service.CreateOrderAsync(request, ResolveUser(tenantContext), ct);
            return result.IsSuccess ? Results.Created($"/api/v1/shipping-orders/{result.Value.Id}", result.Value) : Results.BadRequest(result.Error);
        }).WithName("ShippingOrders_CreateOrder");

        shippingOrdersGroup.MapPut("/{id:int}", async (int id, UpdateShippingOrderRequest request, ITenantContext tenantContext, IShippingOrderService service, CancellationToken ct) =>
        {
            var result = await service.UpdateOrderAsync(id, request, ResolveUser(tenantContext), ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(result.Error);
        }).WithName("ShippingOrders_UpdateOrder");

        shippingOrdersGroup.MapDelete("/{id:int}", async (int id, ITenantContext tenantContext, IShippingOrderService service, CancellationToken ct) =>
        {
            var result = await service.DeleteOrderAsync(id, ResolveUser(tenantContext), ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(result.Error);
        }).WithName("ShippingOrders_DeleteOrder");

        shippingOrdersGroup.MapPost("/{id:int}/assign-vehicle", async (int id, AssignVehicleRequest request, ITenantContext tenantContext, IShippingOrderService service, CancellationToken ct) =>
        {
            var result = await service.AssignVehicleAsync(id, request, ResolveUser(tenantContext), ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(result.Error);
        }).WithName("ShippingOrders_AssignVehicle");

        shippingOrdersGroup.MapPost("/{id:int}/release-assignment", async (int id, ITenantContext tenantContext, IShippingOrderService service, CancellationToken ct) =>
        {
            var result = await service.ReleaseVehicleAssignmentAsync(id, ResolveUser(tenantContext), ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(result.Error);
        }).WithName("ShippingOrders_ReleaseAssignment");

        shippingOrdersGroup.MapPost("/{id:int}/cargo-items", async (int id, CreateCargoItemRequest request, ITenantContext tenantContext, IShippingOrderService service, CancellationToken ct) =>
        {
            var result = await service.CreateCargoItemAsync(id, request, ResolveUser(tenantContext), ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(result.Error);
        }).WithName("ShippingOrders_AddCargoItem");

        shippingOrdersGroup.MapDelete("/{id:int}/cargo-items/{itemId:int}", async (int id, int itemId, ITenantContext tenantContext, IShippingOrderService service, CancellationToken ct) =>
        {
            var result = await service.DeleteCargoItemAsync(id, itemId, ResolveUser(tenantContext), ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(result.Error);
        }).WithName("ShippingOrders_RemoveCargoItem");

        shippingOrdersGroup.MapPost("/{id:int}/machinery", async (int id, UpsertMachinerySpecRequest request, ITenantContext tenantContext, IShippingOrderService service, CancellationToken ct) =>
        {
            var result = await service.UpdateMachinerySpecAsync(id, request, ResolveUser(tenantContext), ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(result.Error);
        }).WithName("ShippingOrders_UpsertMachinery");

        shippingOrdersGroup.MapPost("/edi/204", async (IngestEdi204Request request, IShippingOrderService service, CancellationToken ct) =>
        {
            var result = await service.IngestEdi204TenderAsync(request, "EDI_SERVICE", ct);
            return result.IsSuccess ? Results.Created($"/api/v1/shipping-orders/{result.Value.Id}", result.Value) : Results.BadRequest(result.Error);
        }).WithName("ShippingOrders_IngestEdi204");

        shippingOrdersGroup.MapPost("/{id:int}/edi/990", async (int id, RespondEdi990Request request, IShippingOrderService service, CancellationToken ct) =>
        {
            var result = await service.RespondEdi990Async(id, request, "DISPATCHER", ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(result.Error);
        }).WithName("ShippingOrders_RespondEdi990");

        shippingOrdersGroup.MapPost("/{id:int}/documents", async (int id, UploadDocumentAttachmentRequest request, IShippingOrderService service, CancellationToken ct) =>
        {
            var result = await service.UploadDocumentAttachmentAsync(id, request, "DOCUMENT_OPERATOR", ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(result.Error);
        }).WithName("ShippingOrders_UploadDocument");

        shippingOrdersGroup.MapDelete("/{id:int}/documents/{attachmentId:int}", async (int id, int attachmentId, IShippingOrderService service, CancellationToken ct) =>
        {
            var result = await service.DeleteDocumentAttachmentAsync(id, attachmentId, "DOCUMENT_OPERATOR", ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(result.Error);
        }).WithName("ShippingOrders_DeleteDocument");

        shippingOrdersGroup.MapPost("/{id:int}/link-usa-invoice", async (int id, LinkUsaInvoiceRequest request, IShippingOrderService service, CancellationToken ct) =>
        {
            var result = await service.LinkUsaCommercialInvoiceAsync(id, request.InvoiceFolio, request.InvoiceDate, "INVOICE_OPERATOR", ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(result.Error);
        }).WithName("ShippingOrders_LinkUsaInvoice");

        return app;
    }

    private static string ResolveUser(ITenantContext ctx) =>
        !string.IsNullOrWhiteSpace(ctx.CurrentUser) ? ctx.CurrentUser : "system";
}
