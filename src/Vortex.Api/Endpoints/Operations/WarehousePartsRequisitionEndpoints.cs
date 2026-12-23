using System.Threading;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Routing;
using Vortex.Application.Features.WarehousePartsRequisition;
using Vortex.Application.Features.WarehousePartsRequisition.Dtos;
using Vortex.Application.Tenancy;

namespace Vortex.Api.Endpoints.Operations;

public static partial class WarehousePartsRequisitionEndpoints
{
    public static IEndpointRouteBuilder MapWarehousePartsRequisitionEndpoints(this IEndpointRouteBuilder app)
    {
        var warehousePartsGroup = app.MapGroup("/api/v1/inventory/warehouse-parts")
            .WithTags("WarehousePartsRequisition");

        warehousePartsGroup.MapGet("/locations", async (
            [FromHeader(Name = "X-Company-Id")] int? companyId,
            ITenantContext tenantContext, IWarehousePartsRequisitionService service,
            CancellationToken ct) =>
        {
            var cid = ResolveCompanyId(companyId, tenantContext);
            var result = await service.GetWarehouseLocationsAsync(cid, ct);
            return Results.Ok(result);
        }).WithName("WarehouseParts_GetLocations");

        warehousePartsGroup.MapPost("/locations", async (
            [FromHeader(Name = "X-Company-Id")] int? companyId,
            CreateWarehouseLocationRequest request,
            ITenantContext tenantContext, IWarehousePartsRequisitionService service,
            CancellationToken ct) =>
        {
            var cid = ResolveCompanyId(companyId, tenantContext);
            var result = await service.CreateWarehouseLocationAsync(cid, request, ct);
            return Results.Ok(result);
        }).WithName("WarehouseParts_CreateLocation");

        warehousePartsGroup.MapGet("/part-items", async (
            [FromHeader(Name = "X-Company-Id")] int? companyId,
            [FromQuery] int? warehouseId,
            [FromQuery] string? search,
            ITenantContext tenantContext, IWarehousePartsRequisitionService service,
            CancellationToken ct) =>
        {
            var cid = ResolveCompanyId(companyId, tenantContext);
            var result = await service.GetPartItemsAsync(cid, warehouseId, search, ct);
            return Results.Ok(result);
        }).WithName("WarehouseParts_GetPartItems");

        warehousePartsGroup.MapPost("/part-items", async (
            [FromHeader(Name = "X-Company-Id")] int? companyId,
            CreatePartItemRequest request,
            ITenantContext tenantContext, IWarehousePartsRequisitionService service,
            CancellationToken ct) =>
        {
            var cid = ResolveCompanyId(companyId, tenantContext);
            var result = await service.CreatePartItemAsync(cid, request, ct);
            return Results.Ok(result);
        }).WithName("WarehouseParts_CreatePartItem");

        warehousePartsGroup.MapGet("/requisitions", async (
            [FromHeader(Name = "X-Company-Id")] int? companyId,
            [FromQuery] int? warehouseId,
            [FromQuery] string? status,
            ITenantContext tenantContext, IWarehousePartsRequisitionService service,
            CancellationToken ct) =>
        {
            var cid = ResolveCompanyId(companyId, tenantContext);
            var result = await service.GetRequisitionsAsync(cid, warehouseId, status, ct);
            return Results.Ok(result);
        }).WithName("WarehouseParts_GetRequisitions");

        warehousePartsGroup.MapPost("/requisitions", async (
            [FromHeader(Name = "X-Company-Id")] int? companyId,
            CreateWarehouseRequisitionRequest request,
            ITenantContext tenantContext, IWarehousePartsRequisitionService service,
            CancellationToken ct) =>
        {
            var cid = ResolveCompanyId(companyId, tenantContext);
            var result = await service.CreateRequisitionAsync(cid, request, ct);
            return Results.Ok(result);
        }).WithName("WarehouseParts_CreateRequisition");

        warehousePartsGroup.MapPost("/requisitions/{id:int}/approve", async (
            [FromHeader(Name = "X-Company-Id")] int? companyId,
            int id,
            [FromQuery] string? authorizedBy,
            ITenantContext tenantContext, IWarehousePartsRequisitionService service,
            CancellationToken ct) =>
        {
            var cid = ResolveCompanyId(companyId, tenantContext);
            var result = await service.ApproveRequisitionAsync(cid, id, authorizedBy ?? "Supervisor Almacén", ct);
            return Results.Ok(result);
        }).WithName("WarehouseParts_ApproveRequisition");

        warehousePartsGroup.MapGet("/movements", async (
            [FromHeader(Name = "X-Company-Id")] int? companyId,
            [FromQuery] int? warehouseId,
            ITenantContext tenantContext, IWarehousePartsRequisitionService service,
            CancellationToken ct) =>
        {
            var cid = ResolveCompanyId(companyId, tenantContext);
            var result = await service.GetStockMovementsAsync(cid, warehouseId, ct);
            return Results.Ok(result);
        }).WithName("WarehouseParts_GetMovements");

        warehousePartsGroup.MapPost("/movements", async (
            [FromHeader(Name = "X-Company-Id")] int? companyId,
            RegisterStockMovementRequest request,
            ITenantContext tenantContext, IWarehousePartsRequisitionService service,
            CancellationToken ct) =>
        {
            var cid = ResolveCompanyId(companyId, tenantContext);
            var result = await service.RegisterStockMovementAsync(cid, request, ct);
            return Results.Ok(result);
        }).WithName("WarehouseParts_RegisterMovement");

        warehousePartsGroup.MapGet("/material-recoveries", async (
            [FromHeader(Name = "X-Company-Id")] int? companyId,
            [FromQuery] int? warehouseId,
            ITenantContext tenantContext, IWarehousePartsRequisitionService service,
            CancellationToken ct) =>
        {
            var cid = ResolveCompanyId(companyId, tenantContext);
            var result = await service.GetMaterialRecoveriesAsync(cid, warehouseId, ct);
            return Results.Ok(result);
        }).WithName("WarehouseParts_GetMaterialRecoveries");

        warehousePartsGroup.MapPost("/material-recoveries", async (
            [FromHeader(Name = "X-Company-Id")] int? companyId,
            RegisterMaterialRecoveryRequest request,
            ITenantContext tenantContext, IWarehousePartsRequisitionService service,
            CancellationToken ct) =>
        {
            var cid = ResolveCompanyId(companyId, tenantContext);
            var result = await service.RegisterMaterialRecoveryAsync(cid, request, ct);
            return Results.Ok(result);
        }).WithName("WarehouseParts_RegisterMaterialRecovery");

        warehousePartsGroup.MapGet("/inter-transfers", async (
            [FromHeader(Name = "X-Company-Id")] int? companyId,
            ITenantContext tenantContext, IWarehousePartsRequisitionService service,
            CancellationToken ct) =>
        {
            var cid = ResolveCompanyId(companyId, tenantContext);
            var result = await service.GetInterTransfersAsync(cid, ct);
            return Results.Ok(result);
        }).WithName("WarehouseParts_GetInterTransfers");

        warehousePartsGroup.MapPost("/inter-transfers", async (
            [FromHeader(Name = "X-Company-Id")] int? companyId,
            CreateInterTransferRequest request,
            ITenantContext tenantContext, IWarehousePartsRequisitionService service,
            CancellationToken ct) =>
        {
            var cid = ResolveCompanyId(companyId, tenantContext);
            var result = await service.CreateInterTransferAsync(cid, request, ct);
            return Results.Ok(result);
        }).WithName("WarehouseParts_CreateInterTransfer");

        warehousePartsGroup.MapGet("/consignments", async (
            [FromHeader(Name = "X-Company-Id")] int? companyId,
            ITenantContext tenantContext, IWarehousePartsRequisitionService service,
            CancellationToken ct) =>
        {
            var cid = ResolveCompanyId(companyId, tenantContext);
            var result = await service.GetConsignmentReconciliationsAsync(cid, ct);
            return Results.Ok(result);
        }).WithName("WarehouseParts_GetConsignments");

        warehousePartsGroup.MapPost("/consignments", async (
            [FromHeader(Name = "X-Company-Id")] int? companyId,
            CreateConsignmentReconciliationRequest request,
            ITenantContext tenantContext, IWarehousePartsRequisitionService service,
            CancellationToken ct) =>
        {
            var cid = ResolveCompanyId(companyId, tenantContext);
            var result = await service.CreateConsignmentReconciliationAsync(cid, request, ct);
            return Results.Ok(result);
        }).WithName("WarehouseParts_CreateConsignment");

        warehousePartsGroup.MapGet("/kpi-summary", async (
            [FromHeader(Name = "X-Company-Id")] int? companyId,
            ITenantContext tenantContext, IWarehousePartsRequisitionService service,
            CancellationToken ct) =>
        {
            var cid = ResolveCompanyId(companyId, tenantContext);
            var result = await service.GetKpiSummaryAsync(cid, ct);
            return Results.Ok(result);
        }).WithName("WarehouseParts_GetKpiSummary");

        MapRecoverArticleLegacyParity(warehousePartsGroup);
        MapExpressIssueLegacyParity(warehousePartsGroup);
        MapSupplyRequestsLegacyParity(warehousePartsGroup);

        return app;
    }

    private static int ResolveCompanyId(int? companyId, ITenantContext ctx) =>
        companyId.HasValue && companyId.Value > 0 ? companyId.Value : (ctx.CurrentCompanyId > 0 ? ctx.CurrentCompanyId : 1);
}
