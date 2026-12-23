using System;
using System.Threading;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Routing;
using Vortex.Application.Features.Procurement.DTOs;
using Vortex.Application.Features.Procurement.Services;
using Vortex.Application.Tenancy;

namespace Vortex.Api.Endpoints.Procurement;

public static partial class ProcurementSuppliersEndpoints
{
    public static IEndpointRouteBuilder MapProcurementSuppliersEndpoints(this IEndpointRouteBuilder app)
    {
        var procurementSuppliersGroup = app.MapGroup("/api/v1/procurement-suppliers").WithTags("Procurement & Suppliers");

        procurementSuppliersGroup.MapGet("/summary", async (
            [FromQuery] int? companyId,
            ITenantContext tenantContext, IProcurementSupplierService service,
            CancellationToken ct) =>
        {
            var result = await service.GetSummaryAsync(ResolveCompanyId(companyId, tenantContext), ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(new { error = result.Error });
        }).WithName("ProcurementSupplier_GetSummary");

        procurementSuppliersGroup.MapGet("/price-lists", async (
            [FromQuery] int? companyId,
            [FromQuery] int? supplierId,
            ITenantContext tenantContext, IProcurementSupplierService service,
            CancellationToken ct) =>
        {
            var result = await service.GetPriceListsAsync(ResolveCompanyId(companyId, tenantContext), supplierId, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(new { error = result.Error });
        }).WithName("ProcurementSupplier_GetPriceLists");

        procurementSuppliersGroup.MapPost("/price-lists", async (
            [FromBody] CreateOrUpdateSupplierPriceListRequest request,
            [FromQuery] int? companyId,
            ITenantContext tenantContext, IProcurementSupplierService service,
            CancellationToken ct) =>
        {
            var result = await service.CreateOrUpdatePriceListAsync(request, ResolveCompanyId(companyId, tenantContext), tenantContext.CurrentUser, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(new { error = result.Error });
        }).WithName("ProcurementSupplier_SavePriceList");

        procurementSuppliersGroup.MapGet("/price-lists/{priceListId:int}/items", async (
            int priceListId,
            [FromQuery] int? companyId,
            ITenantContext tenantContext, IProcurementSupplierService service,
            CancellationToken ct) =>
        {
            var result = await service.GetPriceListItemsAsync(ResolveCompanyId(companyId, tenantContext), priceListId, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(new { error = result.Error });
        }).WithName("ProcurementSupplier_GetPriceListItems");

        procurementSuppliersGroup.MapPost("/price-lists/items", async (
            [FromBody] CreateOrUpdatePriceListItemRequest request,
            [FromQuery] int? companyId,
            ITenantContext tenantContext, IProcurementSupplierService service,
            CancellationToken ct) =>
        {
            var result = await service.UpdatePriceListItemAsync(request, ResolveCompanyId(companyId, tenantContext), tenantContext.CurrentUser, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(new { error = result.Error });
        }).WithName("ProcurementSupplier_SavePriceListItem");

        procurementSuppliersGroup.MapGet("/supply-items", async (
            [FromQuery] int? companyId,
            [FromQuery] string? category,
            ITenantContext tenantContext, IProcurementSupplierService service,
            CancellationToken ct) =>
        {
            var result = await service.GetSupplyItemsAsync(ResolveCompanyId(companyId, tenantContext), category, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(new { error = result.Error });
        }).WithName("ProcurementSupplier_GetSupplyItems");

        procurementSuppliersGroup.MapPost("/supply-items", async (
            [FromBody] CreateOrUpdateSupplyItemRequest request,
            [FromQuery] int? companyId,
            ITenantContext tenantContext, IProcurementSupplierService service,
            CancellationToken ct) =>
        {
            var result = await service.CreateOrUpdateSupplyItemAsync(request, ResolveCompanyId(companyId, tenantContext), tenantContext.CurrentUser, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(new { error = result.Error });
        }).WithName("ProcurementSupplier_SaveSupplyItem");

        procurementSuppliersGroup.MapGet("/requisitions", async (
            [FromQuery] int? companyId,
            [FromQuery] string? status,
            [FromQuery] string? priority,
            ITenantContext tenantContext, IProcurementSupplierService service,
            CancellationToken ct) =>
        {
            var result = await service.GetRequisitionsAsync(ResolveCompanyId(companyId, tenantContext), status, priority, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(new { error = result.Error });
        }).WithName("ProcurementSupplier_GetRequisitions");

        procurementSuppliersGroup.MapPost("/requisitions", async (
            [FromBody] CreateSupplyRequisitionRequest request,
            [FromQuery] int? companyId,
            ITenantContext tenantContext, IProcurementSupplierService service,
            CancellationToken ct) =>
        {
            var result = await service.CreateRequisitionAsync(request, ResolveCompanyId(companyId, tenantContext), tenantContext.CurrentUser, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(new { error = result.Error });
        }).WithName("ProcurementSupplier_CreateRequisition");

        procurementSuppliersGroup.MapPost("/requisitions/authorize", async (
            [FromBody] AuthorizeRequisitionRequest request,
            [FromQuery] int? companyId,
            ITenantContext tenantContext, IProcurementSupplierService service,
            CancellationToken ct) =>
        {
            var result = await service.AuthorizeRequisitionAsync(request, ResolveCompanyId(companyId, tenantContext), tenantContext.CurrentUser, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(new { error = result.Error });
        }).WithName("ProcurementSupplier_AuthorizeRequisition");

        procurementSuppliersGroup.MapGet("/requisitions/{requisitionId:int}/items", async (
            int requisitionId,
            [FromQuery] int? companyId,
            ITenantContext tenantContext, IProcurementSupplierService service,
            CancellationToken ct) =>
        {
            var result = await service.GetRequisitionItemsAsync(ResolveCompanyId(companyId, tenantContext), requisitionId, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(new { error = result.Error });
        }).WithName("ProcurementSupplier_GetRequisitionItems");

        procurementSuppliersGroup.MapPost("/requisitions/dispense", async (
            [FromBody] DispenseRequisitionItemRequest request,
            [FromQuery] int? companyId,
            ITenantContext tenantContext, IProcurementSupplierService service,
            CancellationToken ct) =>
        {
            var result = await service.DispenseRequisitionItemAsync(request, ResolveCompanyId(companyId, tenantContext), tenantContext.CurrentUser, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(new { error = result.Error });
        }).WithName("ProcurementSupplier_DispenseRequisitionItem");

        procurementSuppliersGroup.MapGet("/warehouse-receipts", async (
            [FromQuery] int? companyId,
            [FromQuery] DateTime? fromDate,
            ITenantContext tenantContext, IProcurementSupplierService service,
            CancellationToken ct) =>
        {
            var result = await service.GetDirectWarehouseReceiptsAsync(ResolveCompanyId(companyId, tenantContext), fromDate, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(new { error = result.Error });
        }).WithName("ProcurementSupplier_GetWarehouseReceipts");

        procurementSuppliersGroup.MapPost("/warehouse-receipts", async (
            [FromBody] CreateDirectWarehouseReceiptRequest request,
            [FromQuery] int? companyId,
            ITenantContext tenantContext, IProcurementSupplierService service,
            CancellationToken ct) =>
        {
            var result = await service.CreateDirectWarehouseReceiptAsync(request, ResolveCompanyId(companyId, tenantContext), tenantContext.CurrentUser, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(new { error = result.Error });
        }).WithName("ProcurementSupplier_CreateWarehouseReceipt");

        procurementSuppliersGroup.MapGet("/invoice-matches", async (
            [FromQuery] int? companyId,
            [FromQuery] string? paymentStatus,
            ITenantContext tenantContext, IProcurementSupplierService service,
            CancellationToken ct) =>
        {
            var result = await service.GetSupplierInvoiceMatchesAsync(ResolveCompanyId(companyId, tenantContext), paymentStatus, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(new { error = result.Error });
        }).WithName("ProcurementSupplier_GetInvoiceMatches");

        procurementSuppliersGroup.MapPost("/invoice-matches", async (
            [FromBody] MatchSupplierInvoiceRequest request,
            [FromQuery] int? companyId,
            ITenantContext tenantContext, IProcurementSupplierService service,
            CancellationToken ct) =>
        {
            var result = await service.MatchSupplierInvoiceAsync(request, ResolveCompanyId(companyId, tenantContext), tenantContext.CurrentUser, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(new { error = result.Error });
        }).WithName("ProcurementSupplier_MatchInvoice");

        procurementSuppliersGroup.MapPost("/invoice-matches/payment-status", async (
            [FromBody] UpdateInvoicePaymentStatusRequest request,
            [FromQuery] int? companyId,
            ITenantContext tenantContext, IProcurementSupplierService service,
            CancellationToken ct) =>
        {
            var result = await service.UpdateInvoicePaymentStatusAsync(request, ResolveCompanyId(companyId, tenantContext), tenantContext.CurrentUser, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(new { error = result.Error });
        }).WithName("ProcurementSupplier_UpdatePaymentStatus");

        procurementSuppliersGroup.MapPost("/price-lists/bulk-import", async (
            [FromBody] BulkImportSupplierPriceListRequest request,
            [FromQuery] int? companyId,
            ITenantContext tenantContext, IProcurementSupplierService service,
            CancellationToken ct) =>
        {
            var result = await service.BulkImportSupplierPriceListAsync(
                request,
                ResolveCompanyId(companyId, tenantContext),
                tenantContext.CurrentUser ?? "SYSTEM",
                ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(new { error = result.Error });
        }).WithName("ProcurementSupplier_BulkImportPriceList");

        MapProductQuotationParityEndpoints(procurementSuppliersGroup);
        MapMaterialRequisitionsLegacyParity(procurementSuppliersGroup);
        MapRequisitionFulfillmentLegacyParity(procurementSuppliersGroup);

        return app;
    }

    private static int ResolveCompanyId(int? companyId, ITenantContext ctx) =>
        companyId.HasValue && companyId.Value > 0 ? companyId.Value : (ctx.CurrentCompanyId > 0 ? ctx.CurrentCompanyId : 1);
}
