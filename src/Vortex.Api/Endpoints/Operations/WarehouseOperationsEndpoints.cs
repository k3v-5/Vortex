using System;
using System.Threading;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Routing;
using Vortex.Application.Dtos;
using Vortex.Application.Interfaces;
using Vortex.Domain.Entities;
using Vortex.Application.Tenancy;

namespace Vortex.Api.Endpoints.Operations;

public static class WarehouseOperationsEndpoints
{
    public static IEndpointRouteBuilder MapWarehouseOperationsEndpoints(this IEndpointRouteBuilder app)
    {
        var warehouseOpsGroup = app.MapGroup("/api/v1/warehouse-inventory").WithTags("Warehouse Inventory & Cyclic Stock Transfers");

        warehouseOpsGroup.MapGet("/kpis", async (long? companyId, ITenantContext tenantContext, IWarehouseInventoryService service, CancellationToken ct) =>
        {
            var result = await service.GetKpiSummaryAsync(ResolveCompanyId(companyId, tenantContext), ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(new { error = result.Error });
        }).WithName("WarehouseInventory_GetKpis");

        warehouseOpsGroup.MapGet("/warehouses", async (long? companyId, bool? activeOnly, ITenantContext tenantContext, IWarehouseInventoryService service, CancellationToken ct) =>
        {
            var result = await service.GetWarehousesAsync(ResolveCompanyId(companyId, tenantContext), activeOnly, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(new { error = result.Error });
        }).WithName("WarehouseInventory_GetWarehouses");

        warehouseOpsGroup.MapGet("/warehouses/{id:long}", async (long id, ITenantContext tenantContext, IWarehouseInventoryService service, CancellationToken ct) =>
        {
            var result = await service.GetWarehouseByIdAsync(id, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.NotFound(new { error = result.Error });
        }).WithName("WarehouseInventory_GetWarehouseById");

        warehouseOpsGroup.MapPost("/warehouses", async (CreateWarehouseRequest request, ITenantContext tenantContext, IWarehouseInventoryService service, CancellationToken ct) =>
        {
            var result = await service.CreateWarehouseAsync(request, ct);
            return result.IsSuccess ? Results.Created($"/api/v1/warehouse-inventory/warehouses/{result.Value.Id}", result.Value) : Results.BadRequest(new { error = result.Error });
        }).WithName("WarehouseInventory_CreateWarehouse");

        warehouseOpsGroup.MapPut("/warehouses/{id:long}", async (long id, UpdateWarehouseRequest request, ITenantContext tenantContext, IWarehouseInventoryService service, CancellationToken ct) =>
        {
            if (id != request.Id)
                return Results.BadRequest(new { error = "El ID en la URL no coincide con el cuerpo de la petición." });
            var result = await service.UpdateWarehouseAsync(request, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(new { error = result.Error });
        }).WithName("WarehouseInventory_UpdateWarehouse");

        warehouseOpsGroup.MapDelete("/warehouses/{id:long}", async (long id, long? companyId, ITenantContext tenantContext, IWarehouseInventoryService service, CancellationToken ct) =>
        {
            var resolvedCompanyId = ResolveCompanyId(companyId, tenantContext);
            var user = tenantContext.CurrentUser ?? "SYSTEM";
            var result = await service.DeleteWarehouseAsync(id, resolvedCompanyId, user, ct);
            return result.IsSuccess ? Results.Ok(new { message = "Almacén Eliminado." }) : Results.BadRequest(new { error = result.Error });
        }).WithName("WarehouseInventory_DeleteWarehouse");

        warehouseOpsGroup.MapGet("/stock", async (long? companyId, long? warehouseId, string? search, ITenantContext tenantContext, IWarehouseInventoryService service, CancellationToken ct) =>
        {
            var result = await service.GetStockItemsAsync(ResolveCompanyId(companyId, tenantContext), warehouseId, search, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(new { error = result.Error });
        }).WithName("WarehouseInventory_GetStock");

        warehouseOpsGroup.MapGet("/stock/{id:long}", async (long id, ITenantContext tenantContext, IWarehouseInventoryService service, CancellationToken ct) =>
        {
            var result = await service.GetStockItemDetailAsync(id, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.NotFound(new { error = result.Error });
        }).WithName("WarehouseInventory_GetStockById");

        warehouseOpsGroup.MapPost("/stock", async (CreateOrUpdateStockItemRequest request, ITenantContext tenantContext, IWarehouseInventoryService service, CancellationToken ct) =>
        {
            var result = await service.CreateOrUpdateStockItemAsync(request, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(new { error = result.Error });
        }).WithName("WarehouseInventory_CreateOrUpdateStock");

        warehouseOpsGroup.MapGet("/movements", async (long? companyId, WarehouseMovementDocumentType? docType, WarehouseMovementStatus? status, DateTime? fromDate, DateTime? toDate, ITenantContext tenantContext, IWarehouseInventoryService service, CancellationToken ct) =>
        {
            var result = await service.GetMovementsAsync(ResolveCompanyId(companyId, tenantContext), docType, status, fromDate, toDate, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(new { error = result.Error });
        }).WithName("WarehouseInventory_GetMovements");

        warehouseOpsGroup.MapGet("/movements/{id:long}", async (long id, ITenantContext tenantContext, IWarehouseInventoryService service, CancellationToken ct) =>
        {
            var result = await service.GetMovementByIdAsync(id, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.NotFound(new { error = result.Error });
        }).WithName("WarehouseInventory_GetMovementById");

        warehouseOpsGroup.MapPost("/movements/express-issue", async (RegisterExpressIssueRequest request, ITenantContext tenantContext, IWarehouseInventoryService service, CancellationToken ct) =>
        {
            var result = await service.CreateExpressIssueAsync(request, ct);
            return result.IsSuccess ? Results.Created($"/api/v1/warehouse-inventory/movements/{result.Value.Id}", result.Value) : Results.BadRequest(new { error = result.Error });
        }).WithName("WarehouseInventory_RegisterExpressIssue");

        warehouseOpsGroup.MapPost("/movements/purchase-receipt", async (RegisterReceiptPurchaseOrderRequest request, ITenantContext tenantContext, IWarehouseInventoryService service, CancellationToken ct) =>
        {
            var result = await service.CreateReceiptPurchaseOrderAsync(request, ct);
            return result.IsSuccess ? Results.Created($"/api/v1/warehouse-inventory/movements/{result.Value.Id}", result.Value) : Results.BadRequest(new { error = result.Error });
        }).WithName("WarehouseInventory_RegisterPurchaseReceipt");

        warehouseOpsGroup.MapPost("/movements/transfer", async (CreateInterWarehouseTransferRequest request, ITenantContext tenantContext, IWarehouseInventoryService service, CancellationToken ct) =>
        {
            var result = await service.CreateInterWarehouseTransferAsync(request, ct);
            return result.IsSuccess ? Results.Created($"/api/v1/warehouse-inventory/movements/{result.Value.Id}", result.Value) : Results.BadRequest(new { error = result.Error });
        }).WithName("WarehouseInventory_CreateTransfer");

        warehouseOpsGroup.MapPost("/movements/confirm-transfer", async (ConfirmTransferReceiptRequest request, ITenantContext tenantContext, IWarehouseInventoryService service, CancellationToken ct) =>
        {
            var result = await service.ConfirmTransferReceiptAsync(request, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(new { error = result.Error });
        }).WithName("WarehouseInventory_ConfirmTransfer");

        warehouseOpsGroup.MapGet("/cyclic-audits", async (long? companyId, long? warehouseId, WarehouseCyclicAuditStatus? status, ITenantContext tenantContext, IWarehouseInventoryService service, CancellationToken ct) =>
        {
            var result = await service.GetCyclicAuditsAsync(ResolveCompanyId(companyId, tenantContext), warehouseId, status, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(new { error = result.Error });
        }).WithName("WarehouseInventory_GetCyclicAudits");

        warehouseOpsGroup.MapGet("/cyclic-audits/{id:long}", async (long id, ITenantContext tenantContext, IWarehouseInventoryService service, CancellationToken ct) =>
        {
            var result = await service.GetCyclicAuditByIdAsync(id, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.NotFound(new { error = result.Error });
        }).WithName("WarehouseInventory_GetCyclicAuditById");

        warehouseOpsGroup.MapPost("/cyclic-audits/schedule", async (ScheduleCyclicAuditRequest request, ITenantContext tenantContext, IWarehouseInventoryService service, CancellationToken ct) =>
        {
            var result = await service.ScheduleCyclicAuditAsync(request, ct);
            return result.IsSuccess ? Results.Created($"/api/v1/warehouse-inventory/cyclic-audits/{result.Value.Id}", result.Value) : Results.BadRequest(new { error = result.Error });
        }).WithName("WarehouseInventory_ScheduleCyclicAudit");

        warehouseOpsGroup.MapPost("/cyclic-audits/counts", async (RecordCyclicAuditCountsRequest request, ITenantContext tenantContext, IWarehouseInventoryService service, CancellationToken ct) =>
        {
            var result = await service.CreateCyclicAuditCountsAsync(request, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(new { error = result.Error });
        }).WithName("WarehouseInventory_RecordCyclicCounts");

        warehouseOpsGroup.MapPost("/cyclic-audits/close", async (CloseCyclicAuditRequest request, ITenantContext tenantContext, IWarehouseInventoryService service, CancellationToken ct) =>
        {
            var result = await service.CloseCyclicAuditAsync(request, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(new { error = result.Error });
        }).WithName("WarehouseInventory_CloseCyclicAudit");

        return app;
    }

    private static long ResolveCompanyId(long? companyId, ITenantContext ctx) =>
        companyId.HasValue && companyId.Value > 0 ? companyId.Value : (ctx.CurrentCompanyId > 0 ? ctx.CurrentCompanyId : 1);
}
