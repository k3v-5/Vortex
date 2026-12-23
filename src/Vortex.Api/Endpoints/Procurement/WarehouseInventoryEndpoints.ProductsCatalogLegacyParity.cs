using System.Threading;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Routing;
using Vortex.Application.Dtos;
using Vortex.Application.Interfaces;
using Vortex.Application.Tenancy;

namespace Vortex.Api.Endpoints.Procurement;

public static class WarehouseInventoryEndpointsProductsCatalogLegacyParity
{
    public static void MapWarehouseProductsCatalogLegacyEndpoints(this RouteGroupBuilder warehouseGroup)
    {
        warehouseGroup.MapPost("/products-catalog/legacy", async (
            [FromBody] SaveProductMasterLegacyRequest request,
            [FromHeader(Name = "X-Company-Id")] int? companyIdHeader,
            ITenantContext tenantContext,
            IWarehouseInventoryService service,
            CancellationToken ct) =>
        {
            var cid = request.CompanyId > 0 ? request.CompanyId : (companyIdHeader ?? tenantContext.CurrentCompanyId);
            if (cid <= 0)
                return Results.BadRequest(new { error = "Empresa requerida." });

            var result = await service.SaveProductMasterLegacyAsync(request with { CompanyId = cid }, ct);
            if (!result.IsSuccess)
                return Results.BadRequest(new { error = result.Error });

            return result.Value.StatusCode < 0 ? Results.Conflict(result.Value) : Results.Ok(result.Value);
        }).WithName("Warehouse_SaveProductMasterLegacy");

        warehouseGroup.MapPost("/products-catalog/legacy/{id:int}/reactivate", async (
            int id,
            [FromQuery] int? companyId,
            [FromQuery] string? user,
            ITenantContext tenantContext,
            IWarehouseInventoryService service,
            CancellationToken ct) =>
        {
            var cid = companyId ?? tenantContext.CurrentCompanyId;
            if (cid <= 0)
                return Results.BadRequest(new { error = "Empresa requerida." });

            var result = await service.ReactivateProductMasterLegacyAsync(cid, id, user ?? tenantContext.CurrentUser ?? "SYSTEM", ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(new { error = result.Error });
        }).WithName("Warehouse_ReactivateProductMasterLegacy");

        warehouseGroup.MapGet("/products-catalog/legacy/{id:int}", async (
            int id,
            [FromQuery] int? companyId,
            ITenantContext tenantContext,
            IWarehouseInventoryService service,
            CancellationToken ct) =>
        {
            var cid = companyId ?? tenantContext.CurrentCompanyId;
            if (cid <= 0)
                return Results.BadRequest(new { error = "Empresa requerida." });

            var result = await service.GetProductMasterByIdLegacyAsync(cid, id, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(new { error = result.Error });
        }).WithName("Warehouse_GetProductMasterByIdLegacy");

        warehouseGroup.MapDelete("/products-catalog/legacy/{id:int}", async (
            int id,
            [FromQuery] int? companyId,
            [FromQuery] string? user,
            ITenantContext tenantContext,
            IWarehouseInventoryService service,
            CancellationToken ct) =>
        {
            var cid = companyId ?? tenantContext.CurrentCompanyId;
            if (cid <= 0)
                return Results.BadRequest(new { error = "Empresa requerida." });

            var result = await service.DeleteProductMasterLegacyAsync(cid, id, user ?? "SYSTEM", ct);
            return result.IsSuccess ? Results.Ok(new { message = result.Value }) : Results.BadRequest(new { error = result.Error });
        }).WithName("Warehouse_DeleteProductMasterLegacy");

        warehouseGroup.MapGet("/products-catalog/legacy/{productId:int}/warehouses", async (
            int productId,
            [FromQuery] int? companyId,
            ITenantContext tenantContext,
            IWarehouseInventoryService service,
            CancellationToken ct) =>
        {
            var cid = companyId ?? tenantContext.CurrentCompanyId;
            if (cid <= 0)
                return Results.BadRequest(new { error = "Empresa requerida." });

            var result = await service.ListProductWarehousesLegacyAsync(cid, productId, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(new { error = result.Error });
        }).WithName("Warehouse_ListProductWarehousesLegacy");

        warehouseGroup.MapPost("/products-catalog/legacy/warehouses", async (
            [FromBody] AssignProductWarehouseRequest request,
            ITenantContext tenantContext,
            IWarehouseInventoryService service,
            CancellationToken ct) =>
        {
            var cid = request.CompanyId > 0 ? request.CompanyId : tenantContext.CurrentCompanyId;
            if (cid <= 0)
                return Results.BadRequest(new { error = "Empresa requerida." });

            var result = await service.AssignProductWarehouseLegacyAsync(request with { CompanyId = cid }, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(new { error = result.Error });
        }).WithName("Warehouse_AssignProductWarehouseLegacy");

        warehouseGroup.MapDelete("/products-catalog/legacy/{productId:int}/warehouses/{warehouseId:int}", async (
            int productId,
            int warehouseId,
            [FromQuery] int? companyId,
            [FromQuery] string? user,
            ITenantContext tenantContext,
            IWarehouseInventoryService service,
            CancellationToken ct) =>
        {
            var cid = companyId ?? tenantContext.CurrentCompanyId;
            if (cid <= 0)
                return Results.BadRequest(new { error = "Empresa requerida." });

            var result = await service.UnassignProductWarehouseLegacyAsync(cid, productId, warehouseId, user ?? "SYSTEM", ct);
            return result.IsSuccess ? Results.Ok(new { message = result.Value }) : Results.BadRequest(new { error = result.Error });
        }).WithName("Warehouse_UnassignProductWarehouseLegacy");

        warehouseGroup.MapGet("/products-catalog/legacy/{productId:int}/barcodes", async (
            int productId,
            [FromQuery] int? companyId,
            ITenantContext tenantContext,
            IWarehouseInventoryService service,
            CancellationToken ct) =>
        {
            var cid = companyId ?? tenantContext.CurrentCompanyId;
            if (cid <= 0)
                return Results.BadRequest(new { error = "Empresa requerida." });

            var result = await service.ListProductBarcodesLegacyAsync(cid, productId, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(new { error = result.Error });
        }).WithName("Warehouse_ListProductBarcodesLegacy");

        warehouseGroup.MapPost("/products-catalog/legacy/barcodes", async (
            [FromBody] AddProductBarcodeLegacyRequest request,
            ITenantContext tenantContext,
            IWarehouseInventoryService service,
            CancellationToken ct) =>
        {
            var cid = request.CompanyId > 0 ? request.CompanyId : tenantContext.CurrentCompanyId;
            if (cid <= 0)
                return Results.BadRequest(new { error = "Empresa requerida." });

            var result = await service.AddProductBarcodeLegacyAsync(request with { CompanyId = cid }, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(new { error = result.Error });
        }).WithName("Warehouse_AddProductBarcodeLegacy");

        warehouseGroup.MapDelete("/products-catalog/legacy/barcodes/{barcodeId:int}", async (
            int barcodeId,
            [FromQuery] int? companyId,
            [FromQuery] string? user,
            ITenantContext tenantContext,
            IWarehouseInventoryService service,
            CancellationToken ct) =>
        {
            var cid = companyId ?? tenantContext.CurrentCompanyId;
            if (cid <= 0)
                return Results.BadRequest(new { error = "Empresa requerida." });

            var result = await service.DeleteProductBarcodeLegacyAsync(cid, barcodeId, user ?? "SYSTEM", ct);
            return result.IsSuccess ? Results.Ok(new { message = result.Value }) : Results.BadRequest(new { error = result.Error });
        }).WithName("Warehouse_DeleteProductBarcodeLegacy");

        warehouseGroup.MapGet("/products-catalog/legacy/{productId:int}/taxes", async (
            int productId,
            [FromQuery] int? companyId,
            ITenantContext tenantContext,
            IWarehouseInventoryService service,
            CancellationToken ct) =>
        {
            var cid = companyId ?? tenantContext.CurrentCompanyId;
            if (cid <= 0)
                return Results.BadRequest(new { error = "Empresa requerida." });

            var result = await service.ListProductTaxesLegacyAsync(cid, productId, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(new { error = result.Error });
        }).WithName("Warehouse_ListProductTaxesLegacy");

        warehouseGroup.MapPost("/products-catalog/legacy/taxes", async (
            [FromBody] AddProductTaxAssignmentLegacyRequest request,
            ITenantContext tenantContext,
            IWarehouseInventoryService service,
            CancellationToken ct) =>
        {
            var cid = request.CompanyId > 0 ? request.CompanyId : tenantContext.CurrentCompanyId;
            if (cid <= 0)
                return Results.BadRequest(new { error = "Empresa requerida." });

            var result = await service.AddProductTaxLegacyAsync(request with { CompanyId = cid }, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(new { error = result.Error });
        }).WithName("Warehouse_AddProductTaxLegacy");

        warehouseGroup.MapDelete("/products-catalog/legacy/taxes/{assignmentId:int}", async (
            int assignmentId,
            [FromQuery] int? companyId,
            [FromQuery] string? user,
            ITenantContext tenantContext,
            IWarehouseInventoryService service,
            CancellationToken ct) =>
        {
            var cid = companyId ?? tenantContext.CurrentCompanyId;
            if (cid <= 0)
                return Results.BadRequest(new { error = "Empresa requerida." });

            var result = await service.DeleteProductTaxLegacyAsync(cid, assignmentId, user ?? "SYSTEM", ct);
            return result.IsSuccess ? Results.Ok(new { message = result.Value }) : Results.BadRequest(new { error = result.Error });
        }).WithName("Warehouse_DeleteProductTaxLegacy");
    }
}
