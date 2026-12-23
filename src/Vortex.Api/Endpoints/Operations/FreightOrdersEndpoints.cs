using System.Threading;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Routing;
using Vortex.Application.Dtos;
using Vortex.Application.Interfaces;
using Vortex.Application.Tenancy;

namespace Vortex.Api.Endpoints.Operations;

public static partial class FreightOrdersEndpoints
{
    public static IEndpointRouteBuilder MapFreightOrdersEndpoints(this IEndpointRouteBuilder app)
    {
        var freightOrdersGroup = app.MapGroup("/api/v1/freight-orders").WithTags("FreightOrders");

        freightOrdersGroup.MapGet("/summary", async (int? companyId, ITenantContext tenantContext, IFreightOrderService service, CancellationToken ct) =>
        {
            var cid = ResolveCompanyId(companyId, tenantContext);
            var result = await service.GetSummaryAsync(cid, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(result.Error);
        }).WithName("FreightOrders_GetSummary");

        freightOrdersGroup.MapGet("/orders", async (int? companyId, string? filter, string? status, ITenantContext tenantContext, IFreightOrderService service, CancellationToken ct) =>
        {
            var cid = ResolveCompanyId(companyId, tenantContext);
            var result = await service.GetOrdersAsync(cid, filter, status, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(result.Error);
        }).WithName("FreightOrders_GetOrders");

        freightOrdersGroup.MapGet("/orders/{id:int}", async (int id, IFreightOrderService service, CancellationToken ct) =>
        {
            var result = await service.GetOrderByIdAsync(id, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.NotFound(result.Error);
        }).WithName("FreightOrders_GetOrderById");

        freightOrdersGroup.MapGet("/orders/pending-assignment", async (int? companyId, ITenantContext tenantContext, IFreightOrderService service, CancellationToken ct) =>
        {
            var cid = ResolveCompanyId(companyId, tenantContext);
            var result = await service.GetPendingAssignmentOrdersAsync(cid, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(result.Error);
        }).WithName("FreightOrders_GetPendingAssignment");

        freightOrdersGroup.MapGet("/orders/pending-dispatch", async (int? companyId, ITenantContext tenantContext, IFreightOrderService service, CancellationToken ct) =>
        {
            var cid = ResolveCompanyId(companyId, tenantContext);
            var result = await service.GetPendingDispatchOrdersAsync(cid, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(result.Error);
        }).WithName("FreightOrders_GetPendingDispatch");

        freightOrdersGroup.MapGet("/orders/pending-invoicing", async (int? companyId, ITenantContext tenantContext, IFreightOrderService service, CancellationToken ct) =>
        {
            var cid = ResolveCompanyId(companyId, tenantContext);
            var result = await service.GetPendingInvoicingOrdersAsync(cid, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(result.Error);
        }).WithName("FreightOrders_GetPendingInvoicing");

        freightOrdersGroup.MapPost("/orders", async (CreateFreightOrderDto dto, IFreightOrderService service, CancellationToken ct) =>
        {
            var result = await service.CreateOrderAsync(dto, ct);
            return result.IsSuccess ? Results.Created($"/api/v1/freight-orders/orders/{result.Value.Id}", result.Value) : Results.BadRequest(result.Error);
        }).WithName("FreightOrders_CreateOrder");

        freightOrdersGroup.MapPost("/orders/{id:int}/confirm", async (int id, string confirmedByUser, IFreightOrderService service, CancellationToken ct) =>
        {
            var result = await service.ConfirmOrderAsync(id, confirmedByUser, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(result.Error);
        }).WithName("FreightOrders_ConfirmOrder");

        freightOrdersGroup.MapPut("/orders/{id:int}/status", async (int id, UpdateFreightOrderStatusDto dto, IFreightOrderService service, CancellationToken ct) =>
        {
            if (id != dto.Id) return Results.BadRequest("El ID del parámetro no coincide.");
            var result = await service.UpdateOrderStatusAsync(dto, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(result.Error);
        }).WithName("FreightOrders_UpdateStatus");

        freightOrdersGroup.MapPost("/orders/{id:int}/assign-dispatch", async (int id, AssignFreightOrderToDispatchDto dto, IFreightOrderService service, CancellationToken ct) =>
        {
            if (id != dto.Id) return Results.BadRequest("El ID del parámetro no coincide.");
            var result = await service.AssignToDispatchAsync(dto, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(result.Error);
        }).WithName("FreightOrders_AssignDispatch");

        freightOrdersGroup.MapPost("/orders/{id:int}/deliver", async (int id, MarkFreightOrderDeliveredDto dto, IFreightOrderService service, CancellationToken ct) =>
        {
            if (id != dto.Id) return Results.BadRequest("El ID del parámetro no coincide.");
            var result = await service.MarkDeliveredAsync(dto, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(result.Error);
        }).WithName("FreightOrders_MarkDelivered");

        freightOrdersGroup.MapPost("/orders/{id:int}/invoice", async (int id, InvoiceFreightOrderDto dto, IFreightOrderService service, CancellationToken ct) =>
        {
            if (id != dto.Id) return Results.BadRequest("El ID del parámetro no coincide.");
            var result = await service.InvoiceOrderAsync(dto, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(result.Error);
        }).WithName("FreightOrders_InvoiceOrder");

        freightOrdersGroup.MapPost("/orders/{id:int}/cancel", async (int id, string cancelReason, string cancelledByUser, IFreightOrderService service, CancellationToken ct) =>
        {
            var result = await service.CancelOrderAsync(id, cancelReason, cancelledByUser, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(result.Error);
        }).WithName("FreightOrders_CancelOrder");

        freightOrdersGroup.MapGet("/orders/{id:int}/products", async (int id, IFreightOrderService service, CancellationToken ct) =>
        {
            var result = await service.GetProductsByOrderIdAsync(id, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(result.Error);
        }).WithName("FreightOrders_GetProducts");

        freightOrdersGroup.MapPost("/orders/{id:int}/products", async (int id, AddFreightOrderProductDto dto, IFreightOrderService service, CancellationToken ct) =>
        {
            if (id != dto.FreightOrderId) return Results.BadRequest("El ID del pedido no coincide.");
            var result = await service.CreateProductAsync(dto, ct);
            return result.IsSuccess ? Results.Created($"/api/v1/freight-orders/products/{result.Value.Id}", result.Value) : Results.BadRequest(result.Error);
        }).WithName("FreightOrders_AddProduct");

        freightOrdersGroup.MapDelete("/products/{id:int}", async (int id, IFreightOrderService service, CancellationToken ct) =>
        {
            var result = await service.DeleteProductAsync(id, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(result.Error);
        }).WithName("FreightOrders_RemoveProduct");

        freightOrdersGroup.MapGet("/orders/{id:int}/charges", async (int id, IFreightOrderService service, CancellationToken ct) =>
        {
            var result = await service.GetChargesByOrderIdAsync(id, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(result.Error);
        }).WithName("FreightOrders_GetCharges");

        freightOrdersGroup.MapPost("/orders/{id:int}/charges", async (int id, AddFreightOrderChargeDto dto, IFreightOrderService service, CancellationToken ct) =>
        {
            if (id != dto.FreightOrderId) return Results.BadRequest("El ID del pedido no coincide.");
            var result = await service.CreateChargeAsync(dto, ct);
            return result.IsSuccess ? Results.Created($"/api/v1/freight-orders/charges/{result.Value.Id}", result.Value) : Results.BadRequest(result.Error);
        }).WithName("FreightOrders_AddCharge");

        freightOrdersGroup.MapGet("/orders/{id:int}/attachments", async (int id, IFreightOrderService service, CancellationToken ct) =>
        {
            var result = await service.GetAttachmentsByOrderIdAsync(id, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(result.Error);
        }).WithName("FreightOrders_GetAttachments");

        freightOrdersGroup.MapPost("/orders/{id:int}/attachments", async (int id, AddFreightOrderAttachmentDto dto, IFreightOrderService service, CancellationToken ct) =>
        {
            if (id != dto.FreightOrderId) return Results.BadRequest("El ID del pedido no coincide.");
            var result = await service.CreateAttachmentAsync(dto, ct);
            return result.IsSuccess ? Results.Created($"/api/v1/freight-orders/attachments/{result.Value.Id}", result.Value) : Results.BadRequest(result.Error);
        }).WithName("FreightOrders_AddAttachment");

        freightOrdersGroup.MapPost("/orders/clone", async (CloneFreightOrderDto dto, IFreightOrderService service, CancellationToken ct) =>
        {
            var result = await service.CloneOrderAsync(dto, ct);
            return result.IsSuccess ? Results.Created($"/api/v1/freight-orders/orders/{result.Value.Id}", result.Value) : Results.BadRequest(result.Error);
        }).WithName("FreightOrders_CloneOrder");

        freightOrdersGroup.MapGet("/cloning-logs", async (int? companyId, ITenantContext tenantContext, IFreightOrderService service, CancellationToken ct) =>
        {
            var cid = ResolveCompanyId(companyId, tenantContext);
            var result = await service.GetCloningLogsAsync(cid, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(result.Error);
        }).WithName("FreightOrders_GetCloningLogs");

        MapWave01OrderReportsLegacyParity(freightOrdersGroup);
        MapWave02OrderBillingReportsLegacyParity(freightOrdersGroup);
        MapWave03TripTrackingLegacyParity(freightOrdersGroup);
        MapWave04FreightAndRoutesEndpoints(freightOrdersGroup);
        MapWave07FreightOrderPickEndpoints(freightOrdersGroup);

        MapWave10FreightOrdersPickEndpoints(freightOrdersGroup);
        MapWave11FreightOrdersPickEndpoints(freightOrdersGroup);
        MapWave12FreightOrdersPickEndpoints(freightOrdersGroup);
        MapWave13FreightOrdersPickEndpoints(freightOrdersGroup);
        MapWave14FreightOrdersPickEndpoints(freightOrdersGroup);
        MapWave17FreightOrdersOtherEndpoints(freightOrdersGroup);
        MapWave18FreightOrdersOtherEndpoints(freightOrdersGroup);
        MapWave25FreightOrdersOtherEndpoints(freightOrdersGroup);

        return app;
    }

    private static int ResolveCompanyId(int? companyId, ITenantContext ctx) =>
        companyId.HasValue && companyId.Value > 0 ? companyId.Value : (ctx.CurrentCompanyId > 0 ? ctx.CurrentCompanyId : 1);
}
