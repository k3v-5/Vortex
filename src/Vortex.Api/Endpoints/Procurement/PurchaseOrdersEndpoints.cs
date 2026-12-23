using System.Linq;
using System.Threading;
using FluentValidation;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Routing;
using Vortex.Application.Features.Procurement.DTOs;
using Vortex.Application.Features.Procurement.Services;
using Vortex.Application.Features.Procurement.Validators;
using Vortex.Application.Tenancy;
using Vortex.Common.Results;

namespace Vortex.Api.Endpoints.Procurement;

public static partial class PurchaseOrdersEndpoints
{
    public static IEndpointRouteBuilder MapPurchaseOrdersEndpoints(this IEndpointRouteBuilder app)
    {
        var purchaseOrdersGroup = app.MapGroup("/api/v1/purchase-orders").WithTags("Procurement & Warehousing");

        purchaseOrdersGroup.MapGet("/", async (
            int? companyId,
            string? status,
            IPurchaseOrderService service,
            ITenantContext tenantContext,
            CancellationToken ct) =>
        {
            var targetCompany = companyId.GetValueOrDefault(tenantContext.CurrentCompanyId > 0 ? tenantContext.CurrentCompanyId : 1);
            var result = await service.ListAsync(targetCompany, status, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(result);
        }).WithName("ListPurchaseOrders");

        purchaseOrdersGroup.MapGet("/{id:int}", async (
            int id,
            IPurchaseOrderService service,
            CancellationToken ct) =>
        {
            var result = await service.GetByIdAsync(id, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.NotFound(result);
        }).WithName("GetPurchaseOrderById");

        purchaseOrdersGroup.MapPost("/", async (
            CreatePurchaseOrderRequest request,
            IValidator<CreatePurchaseOrderRequest> validator,
            IPurchaseOrderService service,
            ITenantContext tenantContext,
            CancellationToken ct) =>
        {
            var validation = await validator.ValidateAsync(request, ct);
            if (!validation.IsValid)
            {
                var errors = string.Join("; ", validation.Errors.Select(e => e.ErrorMessage));
                return Results.BadRequest(Result<int>.Failure(errors, "VALIDATION_FAILED"));
            }

            var currentUser = tenantContext.CurrentUser;
            var result = await service.CreateAsync(request, currentUser, ct);
            return result.IsSuccess
                ? Results.Created($"/api/v1/purchase-orders/{result.Value}", result.Value)
                : Results.BadRequest(result);
        }).WithName("CreatePurchaseOrder");

        purchaseOrdersGroup.MapPost("/{id:int}/items", async (
            int id,
            AddPurchaseOrderItemRequest request,
            IValidator<AddPurchaseOrderItemRequest> validator,
            IPurchaseOrderService service,
            ITenantContext tenantContext,
            CancellationToken ct) =>
        {
            var validation = await validator.ValidateAsync(request, ct);
            if (!validation.IsValid)
            {
                var errors = string.Join("; ", validation.Errors.Select(e => e.ErrorMessage));
                return Results.BadRequest(Result<bool>.Failure(errors, "VALIDATION_FAILED"));
            }

            var currentUser = tenantContext.CurrentUser;
            var result = await service.CreateItemAsync(id, request, currentUser, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(result);
        }).WithName("AddPurchaseOrderItem");

        purchaseOrdersGroup.MapPost("/{id:int}/authorize", async (
            int id,
            IPurchaseOrderService service,
            ITenantContext tenantContext,
            CancellationToken ct) =>
        {
            var approver = tenantContext.CurrentUser;
            var result = await service.AuthorizeAsync(id, approver, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(result);
        }).WithName("AuthorizePurchaseOrder");

        purchaseOrdersGroup.MapPost("/{id:int}/receive", async (
            int id,
            IPurchaseOrderService service,
            ITenantContext tenantContext,
            CancellationToken ct) =>
        {
            var currentUser = tenantContext.CurrentUser;
            var result = await service.MarkReceivedAsync(id, currentUser, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(result);
        }).WithName("ReceivePurchaseOrder");

        purchaseOrdersGroup.MapPost("/{id:int}/cancel", async (
            int id,
            string? reason,
            IPurchaseOrderService service,
            ITenantContext tenantContext,
            CancellationToken ct) =>
        {
            var currentUser = tenantContext.CurrentUser;
            var result = await service.CancelAsync(id, reason ?? "Cancelación solicitada por usuario", currentUser, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(result);
        }).WithName("CancelPurchaseOrder");

        purchaseOrdersGroup.MapPut("/{id:int}/status", async (
            int id,
            UpdatePurchaseOrderStatusRequest request,
            IValidator<UpdatePurchaseOrderStatusRequest> validator,
            IPurchaseOrderService service,
            ITenantContext tenantContext,
            CancellationToken ct) =>
        {
            var validation = await validator.ValidateAsync(request, ct);
            if (!validation.IsValid)
            {
                var errors = string.Join("; ", validation.Errors.Select(e => e.ErrorMessage));
                return Results.BadRequest(Result<bool>.Failure(errors, "VALIDATION_FAILED"));
            }

            var currentUser = tenantContext.CurrentUser;
            var result = await service.UpdateStatusAsync(id, request, currentUser, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(result);
        }).WithName("UpdatePurchaseOrderStatus");

        PurchaseOrdersEndpointsD0191PreOrderLegacyParity.MapD0191PreOrderLegacyParity(purchaseOrdersGroup);
        MapD01196PurchaseReportsLegacyParity(purchaseOrdersGroup);
        MapWave03RequisitionsToPoLegacyParity(purchaseOrdersGroup);
        MapWave04QuoteExpirationEndpoints(purchaseOrdersGroup);
        MapWave09PurchaseOrdersPickEndpoints(purchaseOrdersGroup);
        MapWave10PurchaseOrdersPickEndpoints(purchaseOrdersGroup);
        MapWave11PurchaseOrdersPickEndpoints(purchaseOrdersGroup);

        return app;
    }
}
