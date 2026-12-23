using System;
using System.Threading;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Routing;
using Vortex.Api.Extensions;
using Vortex.Application.Interfaces;
using Vortex.Application.Tenancy;

namespace Vortex.Api.Endpoints.Procurement;

public static partial class WarehouseInventoryEndpoints
{
    private static void MapD01200InboundAndStockReportsLegacyParity(RouteGroupBuilder group)
    {
        // L1084 brwReporteEntradaAlmacen.aspx
        group.MapGet("/legacy/warehouse-inbound-report", async (
            [FromQuery] DateTime? startDateUtc,
            [FromQuery] DateTime? endDateUtc,
            [FromQuery] long? receiptId,
            [FromQuery] string? purchaseOrderFolio,
            [FromQuery] string? supplierName,
            [FromQuery] string? productCode,
            [FromQuery] string? partDescription,
            [FromQuery] long? warehouseStoreId,
            [FromQuery] int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? headerCompanyId,
            ITenantContext tenantContext,
            IWarehouseInventoryService service,
            CancellationToken ct) =>
        {
            var cid = EndpointTenantResolver.ResolveStrictCompanyId(companyId, headerCompanyId, null, tenantContext);
            var res = await service.QueryWarehouseInboundReportLegacyAsync(
                cid,
                startDateUtc,
                endDateUtc,
                receiptId,
                purchaseOrderFolio,
                supplierName,
                productCode,
                partDescription,
                warehouseStoreId,
                ct);
            return res.IsSuccess ? Results.Ok(res.Value) : EndpointTenantResolver.MapFailure(res);
        }).RequireAuthorization().WithName("Warehouse_InboundReportD01200");

        // L1087 brwReporteExistenciaPorAlmacen.aspx
        group.MapGet("/legacy/stock-by-warehouse-report", async (
            [FromQuery] string? productDescription,
            [FromQuery] string? productCode,
            [FromQuery] string? warehouseCode,
            [FromQuery] string? binLocation,
            [FromQuery] string? aisle,
            [FromQuery] string? rack,
            [FromQuery] string? shelf,
            [FromQuery] string? familyCategory,
            [FromQuery] int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? headerCompanyId,
            ITenantContext tenantContext,
            IWarehouseInventoryService service,
            CancellationToken ct) =>
        {
            var cid = EndpointTenantResolver.ResolveStrictCompanyId(companyId, headerCompanyId, null, tenantContext);
            var res = await service.QueryWarehouseStockByWarehouseReportLegacyAsync(
                cid,
                productDescription,
                productCode,
                warehouseCode,
                binLocation,
                aisle,
                rack,
                shelf,
                familyCategory,
                ct);
            return res.IsSuccess ? Results.Ok(res.Value) : EndpointTenantResolver.MapFailure(res);
        }).RequireAuthorization().WithName("Warehouse_StockByWarehouseReportD01200");
    }
}
