using System.Threading;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Routing;
using Vortex.Application.Features.AdvancedInventory.Dtos;
using Vortex.Application.Features.AdvancedInventory.Services;
using Vortex.Application.Tenancy;

namespace Vortex.Api.Endpoints.Operations;

public static class AdvancedInventoryEndpoints
{
    public static IEndpointRouteBuilder MapAdvancedInventoryEndpoints(this IEndpointRouteBuilder app)
    {
        var advInvGroup = app.MapGroup("/api/v1/advanced-inventory")
            .WithTags("Advanced Warehouse & Inventory Management");

        advInvGroup.MapGet("/kpis", async (
            int? companyId,
            IAdvancedInventoryService service,
            ITenantContext tenantContext,
            CancellationToken ct) =>
        {
            int effectiveCompanyId = ResolveCompanyId(companyId, tenantContext);
            var result = await service.GetDashboardKpisAsync(effectiveCompanyId, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(result.Error);
        }).WithName("AdvancedInventory_GetDashboardKpis");

        advInvGroup.MapGet("/audits", async (
            int? companyId,
            int? page,
            int? pageSize,
            string? status,
            int? warehouseId,
            IAdvancedInventoryService service,
            ITenantContext tenantContext,
            CancellationToken ct) =>
        {
            int effectiveCompanyId = ResolveCompanyId(companyId, tenantContext);
            var paged = await service.GetPhysicalAuditsAsync(effectiveCompanyId, page ?? 1, pageSize ?? 20, status, warehouseId, ct);
            return Results.Ok(paged);
        }).WithName("AdvancedInventory_GetPhysicalAudits");

        advInvGroup.MapGet("/audits/{id:int}", async (
            int id,
            int? companyId,
            IAdvancedInventoryService service,
            ITenantContext tenantContext,
            CancellationToken ct) =>
        {
            int effectiveCompanyId = ResolveCompanyId(companyId, tenantContext);
            var result = await service.GetPhysicalAuditByIdAsync(effectiveCompanyId, id, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.NotFound(result.Error);
        }).WithName("AdvancedInventory_GetPhysicalAuditById");

        advInvGroup.MapPost("/audits", async (
            int? companyId,
            CreatePhysicalInventoryAuditRequest request,
            IAdvancedInventoryService service,
            ITenantContext tenantContext,
            CancellationToken ct) =>
        {
            int effectiveCompanyId = ResolveCompanyId(companyId, tenantContext);
            var result = await service.CreatePhysicalAuditAsync(effectiveCompanyId, request, ct);
            return result.IsSuccess ? Results.Created($"/api/v1/advanced-inventory/audits/{result.Value.Id}", result.Value) : Results.BadRequest(result.Error);
        }).WithName("AdvancedInventory_CreatePhysicalAudit");

        advInvGroup.MapGet("/audits/{id:int}/details", async (
            int id,
            int? companyId,
            IAdvancedInventoryService service,
            ITenantContext tenantContext,
            CancellationToken ct) =>
        {
            int effectiveCompanyId = ResolveCompanyId(companyId, tenantContext);
            var result = await service.GetAuditDetailsAsync(effectiveCompanyId, id, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(result.Error);
        }).WithName("AdvancedInventory_GetAuditDetails");

        advInvGroup.MapPost("/audits/{id:int}/items", async (
            int id,
            int? companyId,
            RecordPhysicalCountItemRequest request,
            IAdvancedInventoryService service,
            ITenantContext tenantContext,
            CancellationToken ct) =>
        {
            int effectiveCompanyId = ResolveCompanyId(companyId, tenantContext);
            var reqWithId = request with { AuditId = id };
            var result = await service.CreatePhysicalCountItemAsync(effectiveCompanyId, reqWithId, ct);
            return result.IsSuccess ? Results.Created($"/api/v1/advanced-inventory/audits/{id}/items/{result.Value.Id}", result.Value) : Results.BadRequest(result.Error);
        }).WithName("AdvancedInventory_RecordPhysicalCountItem");

        advInvGroup.MapPost("/audits/{id:int}/reconcile", async (
            int id,
            int? companyId,
            ReconcileAuditRequest request,
            IAdvancedInventoryService service,
            ITenantContext tenantContext,
            CancellationToken ct) =>
        {
            int effectiveCompanyId = ResolveCompanyId(companyId, tenantContext);
            var reqWithId = request with { AuditId = id };
            var result = await service.ReconcileAuditAsync(effectiveCompanyId, reqWithId, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(result.Error);
        }).WithName("AdvancedInventory_ReconcileAudit");

        advInvGroup.MapPost("/audits/{id:int}/apply", async (
            int id,
            int? companyId,
            ApplyAuditAdjustmentRequest request,
            IAdvancedInventoryService service,
            ITenantContext tenantContext,
            CancellationToken ct) =>
        {
            int effectiveCompanyId = ResolveCompanyId(companyId, tenantContext);
            var reqWithId = request with { AuditId = id };
            var result = await service.ApplyAuditAdjustmentAsync(effectiveCompanyId, reqWithId, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(result.Error);
        }).WithName("AdvancedInventory_ApplyAuditAdjustment");

        advInvGroup.MapGet("/transfers", async (
            int? companyId,
            int? page,
            int? pageSize,
            string? status,
            IAdvancedInventoryService service,
            ITenantContext tenantContext,
            CancellationToken ct) =>
        {
            int effectiveCompanyId = ResolveCompanyId(companyId, tenantContext);
            var paged = await service.GetStockTransfersAsync(effectiveCompanyId, page ?? 1, pageSize ?? 20, status, ct);
            return Results.Ok(paged);
        }).WithName("AdvancedInventory_GetStockTransfers");

        advInvGroup.MapGet("/transfers/{id:int}", async (
            int id,
            int? companyId,
            IAdvancedInventoryService service,
            ITenantContext tenantContext,
            CancellationToken ct) =>
        {
            int effectiveCompanyId = ResolveCompanyId(companyId, tenantContext);
            var result = await service.GetStockTransferByIdAsync(effectiveCompanyId, id, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.NotFound(result.Error);
        }).WithName("AdvancedInventory_GetStockTransferById");

        advInvGroup.MapPost("/transfers", async (
            int? companyId,
            CreateStockTransferRequest request,
            IAdvancedInventoryService service,
            ITenantContext tenantContext,
            CancellationToken ct) =>
        {
            int effectiveCompanyId = ResolveCompanyId(companyId, tenantContext);
            var result = await service.CreateStockTransferAsync(effectiveCompanyId, request, ct);
            return result.IsSuccess ? Results.Created($"/api/v1/advanced-inventory/transfers/{result.Value.Id}", result.Value) : Results.BadRequest(result.Error);
        }).WithName("AdvancedInventory_CreateStockTransfer");

        advInvGroup.MapPost("/transfers/{id:int}/receive", async (
            int id,
            int? companyId,
            ReceiveStockTransferRequest request,
            IAdvancedInventoryService service,
            ITenantContext tenantContext,
            CancellationToken ct) =>
        {
            int effectiveCompanyId = ResolveCompanyId(companyId, tenantContext);
            var reqWithId = request with { TransferId = id };
            var result = await service.ReceiveStockTransferAsync(effectiveCompanyId, reqWithId, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(result.Error);
        }).WithName("AdvancedInventory_ReceiveStockTransfer");

        advInvGroup.MapGet("/urea", async (
            int? companyId,
            int? page,
            int? pageSize,
            IAdvancedInventoryService service,
            ITenantContext tenantContext,
            CancellationToken ct) =>
        {
            int effectiveCompanyId = ResolveCompanyId(companyId, tenantContext);
            var paged = await service.GetUreaDispersionsAsync(effectiveCompanyId, page ?? 1, pageSize ?? 20, ct);
            return Results.Ok(paged);
        }).WithName("AdvancedInventory_GetUreaDispersions");

        advInvGroup.MapPost("/urea/dispatch", async (
            int? companyId,
            DispatchUreaRequest request,
            IAdvancedInventoryService service,
            ITenantContext tenantContext,
            CancellationToken ct) =>
        {
            int effectiveCompanyId = ResolveCompanyId(companyId, tenantContext);
            var result = await service.DispatchUreaAsync(effectiveCompanyId, request, ct);
            return result.IsSuccess ? Results.Created($"/api/v1/advanced-inventory/urea/{result.Value.Id}", result.Value) : Results.BadRequest(result.Error);
        }).WithName("AdvancedInventory_DispatchUrea");

        advInvGroup.MapGet("/valuations", async (
            int? companyId,
            int? page,
            int? pageSize,
            IAdvancedInventoryService service,
            ITenantContext tenantContext,
            CancellationToken ct) =>
        {
            int effectiveCompanyId = ResolveCompanyId(companyId, tenantContext);
            var paged = await service.GetValuationBatchesAsync(effectiveCompanyId, page ?? 1, pageSize ?? 20, ct);
            return Results.Ok(paged);
        }).WithName("AdvancedInventory_GetValuationBatches");

        advInvGroup.MapPost("/valuations/run", async (
            int? companyId,
            RunInventoryValuationRequest request,
            IAdvancedInventoryService service,
            ITenantContext tenantContext,
            CancellationToken ct) =>
        {
            int effectiveCompanyId = ResolveCompanyId(companyId, tenantContext);
            var result = await service.ProcessValuationAsync(effectiveCompanyId, request, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(result.Error);
        }).WithName("AdvancedInventory_RunValuation");

        advInvGroup.MapGet("/critical-stock", async (
            int? companyId,
            int? warehouseId,
            IAdvancedInventoryService service,
            ITenantContext tenantContext,
            CancellationToken ct) =>
        {
            int effectiveCompanyId = ResolveCompanyId(companyId, tenantContext);
            var result = await service.GetCriticalStockItemsAsync(effectiveCompanyId, warehouseId ?? 1, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(result.Error);
        }).WithName("AdvancedInventory_GetCriticalStockItems");

        advInvGroup.MapGet("/kits", async (
            int? companyId,
            int? page,
            int? pageSize,
            string? category,
            IAdvancedInventoryService service,
            ITenantContext tenantContext,
            CancellationToken ct) =>
        {
            int effectiveCompanyId = ResolveCompanyId(companyId, tenantContext);
            var paged = await service.GetProductKitsAsync(effectiveCompanyId, page ?? 1, pageSize ?? 20, category, ct);
            return Results.Ok(paged);
        }).WithName("AdvancedInventory_GetProductKits");

        advInvGroup.MapPost("/kits", async (
            int? companyId,
            CreateProductKitRequest request,
            IAdvancedInventoryService service,
            ITenantContext tenantContext,
            CancellationToken ct) =>
        {
            int effectiveCompanyId = ResolveCompanyId(companyId, tenantContext);
            var result = await service.CreateProductKitAsync(effectiveCompanyId, request, ct);
            return result.IsSuccess ? Results.Created($"/api/v1/advanced-inventory/kits/{result.Value.Id}", result.Value) : Results.BadRequest(result.Error);
        }).WithName("AdvancedInventory_CreateProductKit");

        advInvGroup.MapGet("/adjustments", async (
            int? companyId,
            int? page,
            int? pageSize,
            string? adjustmentType,
            IAdvancedInventoryService service,
            ITenantContext tenantContext,
            CancellationToken ct) =>
        {
            int effectiveCompanyId = ResolveCompanyId(companyId, tenantContext);
            var paged = await service.GetAdjustmentReceiptsAsync(effectiveCompanyId, page ?? 1, pageSize ?? 20, adjustmentType, ct);
            return Results.Ok(paged);
        }).WithName("AdvancedInventory_GetAdjustmentReceipts");

        advInvGroup.MapPost("/adjustments", async (
            int? companyId,
            CreateAdjustmentReceiptRequest request,
            IAdvancedInventoryService service,
            ITenantContext tenantContext,
            CancellationToken ct) =>
        {
            int effectiveCompanyId = ResolveCompanyId(companyId, tenantContext);
            var result = await service.CreateAdjustmentReceiptAsync(effectiveCompanyId, request, ct);
            return result.IsSuccess ? Results.Created($"/api/v1/advanced-inventory/adjustments/{result.Value.Id}", result.Value) : Results.BadRequest(result.Error);
        }).WithName("AdvancedInventory_CreateAdjustmentReceipt");

        advInvGroup.MapGet("/evidences", async (
            int? companyId,
            string entityType,
            int entityId,
            IAdvancedInventoryService service,
            ITenantContext tenantContext,
            CancellationToken ct) =>
        {
            int effectiveCompanyId = ResolveCompanyId(companyId, tenantContext);
            var result = await service.GetEvidenceDocumentsAsync(effectiveCompanyId, entityType, entityId, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(result.Error);
        }).WithName("AdvancedInventory_GetEvidenceDocuments");

        advInvGroup.MapPost("/evidences", async (
            int? companyId,
            AttachEvidenceDocumentRequest request,
            IAdvancedInventoryService service,
            ITenantContext tenantContext,
            CancellationToken ct) =>
        {
            int effectiveCompanyId = ResolveCompanyId(companyId, tenantContext);
            var result = await service.AttachEvidenceDocumentAsync(effectiveCompanyId, request, ct);
            return result.IsSuccess ? Results.Created($"/api/v1/advanced-inventory/evidences/{result.Value.Id}", result.Value) : Results.BadRequest(result.Error);
        }).WithName("AdvancedInventory_AttachEvidenceDocument");

        advInvGroup.MapPost("/simulate-reorder", async (
            int? companyId,
            StockReorderSimulationRequest request,
            IAdvancedInventoryService service,
            ITenantContext tenantContext,
            CancellationToken ct) =>
        {
            int effectiveCompanyId = ResolveCompanyId(companyId, tenantContext);
            var result = await service.CalculateStockReorderAsync(effectiveCompanyId, request, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(result.Error);
        }).WithName("AdvancedInventory_SimulateStockReorder");

        advInvGroup.MapGet("/marbetes/{tagNumber:int}", async (
            int tagNumber,
            int? companyId,
            int? auditId,
            IAdvancedInventoryService service,
            ITenantContext tenantContext,
            CancellationToken ct) =>
        {
            int effectiveCompanyId = ResolveCompanyId(companyId, tenantContext);
            var result = await service.LookupMarbeteByTagAsync(effectiveCompanyId, tagNumber, auditId, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(new { error = result.Error });
        }).WithName("AdvancedInventory_LookupMarbete");

        advInvGroup.MapPost("/marbetes/capture", async (
            int? companyId,
            CaptureInventoryMarbeteRequest request,
            IAdvancedInventoryService service,
            ITenantContext tenantContext,
            CancellationToken ct) =>
        {
            int effectiveCompanyId = ResolveCompanyId(companyId, tenantContext);
            var result = await service.CaptureMarbeteCountAsync(effectiveCompanyId, request, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(new { error = result.Error });
        }).WithName("AdvancedInventory_CaptureMarbete");

        return app;
    }

    private static int ResolveCompanyId(int? companyId, ITenantContext ctx) =>
        companyId.HasValue && companyId.Value > 0 ? companyId.Value : (ctx.CurrentCompanyId > 0 ? ctx.CurrentCompanyId : 1);
}
