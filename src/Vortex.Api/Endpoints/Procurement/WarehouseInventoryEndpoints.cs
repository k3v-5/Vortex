using System;
using System.Collections.Generic;
using System.Threading;
using FluentValidation;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Routing;
using Vortex.Application.Dtos;
using Vortex.Application.Interfaces;
using Vortex.Domain.Entities;
using Vortex.Application.Tenancy;

namespace Vortex.Api.Endpoints.Procurement;

public static partial class WarehouseInventoryEndpoints
{
    public static IEndpointRouteBuilder MapWarehouseInventoryEndpoints(this IEndpointRouteBuilder app)
    {
        var warehouseGroup = app.MapGroup("/api/v1/warehouse-inventory").WithTags("WarehouseInventory");

        warehouseGroup.MapGet("/dashboard", async (
            int? companyId,
            ITenantContext tenantContext, IWarehouseInventoryService service,
            CancellationToken ct) =>
        {
            var cid = ResolveCompanyId(companyId, tenantContext);
            var result = await service.GetDashboardSummaryAsync(cid, ct);
            return Results.Ok(result);
        }).WithName("GetWarehouseDashboardSummary");

        warehouseGroup.MapGet("/stores", async (
            int? companyId,
            ITenantContext tenantContext, IWarehouseInventoryService service,
            CancellationToken ct) =>
        {
            var cid = ResolveCompanyId(companyId, tenantContext);
            var result = await service.GetWarehouseStoresAsync(cid, ct);
            return Results.Ok(result);
        }).WithName("GetWarehouseStores");

        warehouseGroup.MapGet("/stores/{id:int}", async (
            int id,
            ITenantContext tenantContext, IWarehouseInventoryService service,
            CancellationToken ct) =>
        {
            try
            {
                var result = await service.GetWarehouseStoreByIdAsync(id, ct);
                return Results.Ok(result);
            }
            catch (KeyNotFoundException ex)
            {
                return Results.NotFound(new { message = ex.Message });
            }
        }).WithName("GetWarehouseStoreById");

        warehouseGroup.MapPost("/stores", async (
            CreateWarehouseStoreDto request,
            IValidator<CreateWarehouseStoreDto> validator,
            ITenantContext tenantContext, IWarehouseInventoryService service,
            CancellationToken ct) =>
        {
            var validation = await validator.ValidateAsync(request, ct);
            if (!validation.IsValid)
                return Results.BadRequest(validation.ToDictionary());

            var result = await service.CreateWarehouseStoreAsync(request, ct);
            return Results.Created($"/api/v1/warehouse-inventory/stores/{result.Id}", result);
        }).WithName("CreateWarehouseStore");

        warehouseGroup.MapGet("/stock-items", async (
            int? companyId,
            int? warehouseStoreId,
            string? search,
            bool? belowReorderPoint,
            int? pageNumber,
            int? pageSize,
            ITenantContext tenantContext, IWarehouseInventoryService service,
            CancellationToken ct) =>
        {
            var cid = ResolveCompanyId(companyId, tenantContext);
            var result = await service.GetStockItemsAsync(
                cid,
                warehouseStoreId,
                search,
                belowReorderPoint,
                pageNumber ?? 1,
                pageSize ?? 20,
                ct);
            return Results.Ok(result);
        }).WithName("GetWarehouseStockItems");

        warehouseGroup.MapPost("/stock-items", async (
            CreateWarehouseStockItemDto request,
            IValidator<CreateWarehouseStockItemDto> validator,
            ITenantContext tenantContext, IWarehouseInventoryService service,
            CancellationToken ct) =>
        {
            var validation = await validator.ValidateAsync(request, ct);
            if (!validation.IsValid)
                return Results.BadRequest(validation.ToDictionary());

            var result = await service.CreateOrUpdateStockItemAsync(request, ct);
            return Results.Ok(result);
        }).WithName("CreateOrUpdateStockItem");

        warehouseGroup.MapGet("/inbound-receipts", async (
            int? companyId,
            int? warehouseStoreId,
            WarehouseInboundStatus? status,
            string? search,
            int? pageNumber,
            int? pageSize,
            ITenantContext tenantContext, IWarehouseInventoryService service,
            CancellationToken ct) =>
        {
            var cid = ResolveCompanyId(companyId, tenantContext);
            var result = await service.GetInboundReceiptsAsync(
                cid,
                warehouseStoreId,
                status,
                search,
                pageNumber ?? 1,
                pageSize ?? 20,
                ct);
            return Results.Ok(result);
        }).WithName("GetWarehouseInboundReceipts");

        warehouseGroup.MapGet("/inbound-receipts/{id:int}", async (
            int id,
            ITenantContext tenantContext, IWarehouseInventoryService service,
            CancellationToken ct) =>
        {
            try
            {
                var result = await service.GetInboundReceiptByIdAsync(id, ct);
                return Results.Ok(result);
            }
            catch (KeyNotFoundException ex)
            {
                return Results.NotFound(new { message = ex.Message });
            }
        }).WithName("GetWarehouseInboundReceiptById");

        warehouseGroup.MapPost("/inbound-receipts", async (
            CreateWarehouseInboundReceiptDto request,
            IValidator<CreateWarehouseInboundReceiptDto> validator,
            ITenantContext tenantContext, IWarehouseInventoryService service,
            CancellationToken ct) =>
        {
            var validation = await validator.ValidateAsync(request, ct);
            if (!validation.IsValid)
                return Results.BadRequest(validation.ToDictionary());

            var result = await service.CreateInboundReceiptAsync(request, ct);
            return Results.Created($"/api/v1/warehouse-inventory/inbound-receipts/{result.Id}", result);
        }).WithName("CreateWarehouseInboundReceipt");

        warehouseGroup.MapPost("/inbound-receipts/{id:int}/receive", async (
            int id,
            string? inspectedBy,
            ITenantContext tenantContext, IWarehouseInventoryService service,
            CancellationToken ct) =>
        {
            try
            {
                var result = await service.ReceiveAndStockInboundReceiptAsync(id, inspectedBy ?? "JEFE_ALMACEN", ct);
                return Results.Ok(result);
            }
            catch (Exception ex)
            {
                return Results.BadRequest(new { message = ex.Message });
            }
        }).WithName("ReceiveAndStockInboundReceipt");

        warehouseGroup.MapGet("/outbound-dispatches", async (
            int? companyId,
            int? warehouseStoreId,
            WarehouseDispatchStatus? status,
            WarehouseDispatchType? dispatchType,
            string? search,
            int? pageNumber,
            int? pageSize,
            ITenantContext tenantContext, IWarehouseInventoryService service,
            CancellationToken ct) =>
        {
            var cid = ResolveCompanyId(companyId, tenantContext);
            var result = await service.GetOutboundDispatchesAsync(
                cid,
                warehouseStoreId,
                status,
                dispatchType,
                search,
                pageNumber ?? 1,
                pageSize ?? 20,
                ct);
            return Results.Ok(result);
        }).WithName("GetWarehouseOutboundDispatches");

        warehouseGroup.MapGet("/outbound-dispatches/{id:int}", async (
            int id,
            ITenantContext tenantContext, IWarehouseInventoryService service,
            CancellationToken ct) =>
        {
            try
            {
                var result = await service.GetOutboundDispatchByIdAsync(id, ct);
                return Results.Ok(result);
            }
            catch (KeyNotFoundException ex)
            {
                return Results.NotFound(new { message = ex.Message });
            }
        }).WithName("GetWarehouseOutboundDispatchById");

        warehouseGroup.MapPost("/outbound-dispatches", async (
            CreateWarehouseOutboundDispatchDto request,
            IValidator<CreateWarehouseOutboundDispatchDto> validator,
            ITenantContext tenantContext, IWarehouseInventoryService service,
            CancellationToken ct) =>
        {
            var validation = await validator.ValidateAsync(request, ct);
            if (!validation.IsValid)
                return Results.BadRequest(validation.ToDictionary());

            try
            {
                var result = await service.CreateOutboundDispatchAsync(request, ct);
                return Results.Created($"/api/v1/warehouse-inventory/outbound-dispatches/{result.Id}", result);
            }
            catch (Exception ex)
            {
                return Results.BadRequest(new { message = ex.Message });
            }
        }).WithName("CreateWarehouseOutboundDispatch");

        warehouseGroup.MapPost("/outbound-dispatches/{id:int}/authorize-and-dispatch", async (
            int id,
            string? dispatchedByUser,
            ITenantContext tenantContext, IWarehouseInventoryService service,
            CancellationToken ct) =>
        {
            try
            {
                var actor = !string.IsNullOrWhiteSpace(dispatchedByUser) ? dispatchedByUser : tenantContext.CurrentUser;
                var result = await service.DispatchAndRelieveStockAsync(id, actor, ct);
                return Results.Ok(result);
            }
            catch (Exception ex)
            {
                return Results.BadRequest(new { message = ex.Message });
            }
        }).WithName("AuthorizeAndDispatchOutboundDispatch");

        warehouseGroup.MapGet("/physical-audits", async (
            int? companyId,
            int? warehouseStoreId,
            PhysicalAuditStatus? status,
            int? pageNumber,
            int? pageSize,
            ITenantContext tenantContext, IWarehouseInventoryService service,
            CancellationToken ct) =>
        {
            var cid = ResolveCompanyId(companyId, tenantContext);
            var result = await service.GetPhysicalAuditsAsync(
                cid,
                warehouseStoreId,
                status,
                pageNumber ?? 1,
                pageSize ?? 20,
                ct);
            return Results.Ok(result);
        }).WithName("GetPhysicalInventoryAudits");

        warehouseGroup.MapGet("/physical-audits/{id:int}", async (
            int id,
            ITenantContext tenantContext, IWarehouseInventoryService service,
            CancellationToken ct) =>
        {
            try
            {
                var result = await service.GetPhysicalAuditByIdAsync(id, ct);
                return Results.Ok(result);
            }
            catch (KeyNotFoundException ex)
            {
                return Results.NotFound(new { message = ex.Message });
            }
        }).WithName("GetPhysicalInventoryAuditById");

        warehouseGroup.MapPost("/physical-audits", async (
            CreatePhysicalInventoryAuditDto request,
            IValidator<CreatePhysicalInventoryAuditDto> validator,
            ITenantContext tenantContext, IWarehouseInventoryService service,
            CancellationToken ct) =>
        {
            var validation = await validator.ValidateAsync(request, ct);
            if (!validation.IsValid)
                return Results.BadRequest(validation.ToDictionary());

            var result = await service.CreatePhysicalAuditAsync(request, ct);
            return Results.Created($"/api/v1/warehouse-inventory/physical-audits/{result.Id}", result);
        }).WithName("CreatePhysicalInventoryAudit");

        warehouseGroup.MapPost("/physical-audits/reconcile", async (
            ReconcilePhysicalAuditDto request,
            IValidator<ReconcilePhysicalAuditDto> validator,
            ITenantContext tenantContext, IWarehouseInventoryService service,
            CancellationToken ct) =>
        {
            var validation = await validator.ValidateAsync(request, ct);
            if (!validation.IsValid)
                return Results.BadRequest(validation.ToDictionary());

            try
            {
                var result = await service.ReconcilePhysicalAuditAsync(request, ct);
                return Results.Ok(result);
            }
            catch (Exception ex)
            {
                return Results.BadRequest(new { message = ex.Message });
            }
        }).WithName("ReconcilePhysicalInventoryAudit");

        warehouseGroup.MapGet("/kardex", async (
            int? companyId,
            int? warehouseStoreId,
            string? productCode,
            int? pageNumber,
            int? pageSize,
            ITenantContext tenantContext, IWarehouseInventoryService service,
            CancellationToken ct) =>
        {
            var cid = ResolveCompanyId(companyId, tenantContext);
            var result = await service.GetKardexMovementsAsync(
                cid,
                warehouseStoreId,
                productCode,
                pageNumber ?? 1,
                pageSize ?? 50,
                ct);
            return Results.Ok(result);
        }).WithName("GetInventoryKardexMovements");

        warehouseGroup.MapWarehouseReceiptAdjustmentsLegacyEndpoints();
        warehouseGroup.MapWarehouseStockAdjustmentsLegacyEndpoints();
        warehouseGroup.MapWarehouseProductsCatalogLegacyEndpoints();
        warehouseGroup.MapAlmacenesCiclicosLegacyEndpoints();
        MapD01122WarehouseAdjustmentsLegacyParity(warehouseGroup);
        MapD01186BarcodesAndGeneralStockLegacyParity(warehouseGroup);
        MapD01189InvoiceSparePartsLegacyParity(warehouseGroup);
        MapD01199ReorderPointReportLegacyParity(warehouseGroup);
        MapD01200InboundAndStockReportsLegacyParity(warehouseGroup);
        MapWave02RequisitionsByUserLegacyParity(warehouseGroup);
        MapWave03OutboundReportsLegacyParity(warehouseGroup);
        MapWave04WarehouseEndpoints(warehouseGroup);

        MapWave09WarehousePickEndpoints(warehouseGroup);
        MapWave10WarehousePickEndpoints(warehouseGroup);
        MapWave12WarehousePickEndpoints(warehouseGroup);
        MapWave13WarehousePickEndpoints(warehouseGroup);
        MapWave14WarehousePickEndpoints(warehouseGroup);
        MapWave16WarehouseOtherEndpoints(warehouseGroup);
        MapWave17WarehouseOtherEndpoints(warehouseGroup);

        return app;
    }

    private static int ResolveCompanyId(int? companyId, ITenantContext ctx) =>
        companyId.HasValue && companyId.Value > 0 ? companyId.Value : (ctx.CurrentCompanyId > 0 ? ctx.CurrentCompanyId : 1);
}
