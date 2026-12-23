using System.Threading;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Routing;
using Vortex.Application.Dtos;
using Vortex.Application.Interfaces;
using Vortex.Application.Tenancy;

namespace Vortex.Api.Endpoints.Procurement;

public static class WarehouseInventoryEndpointsStockAdjustmentsLegacyParity
{
    public static void MapWarehouseStockAdjustmentsLegacyEndpoints(this RouteGroupBuilder warehouseGroup)
    {
        warehouseGroup.MapPost("/stock-adjustments/legacy", async (
            [FromBody] LegacyWarehouseStockAdjustmentRequest request,
            [FromHeader(Name = "X-Company-Id")] int? companyIdHeader,
            ITenantContext tenantContext,
            IWarehouseInventoryService service,
            CancellationToken ct) =>
        {
            var cid = request.CompanyId > 0 ? request.CompanyId : (companyIdHeader ?? (tenantContext.CurrentCompanyId > 0 ? tenantContext.CurrentCompanyId : 1));
            var adjustedRequest = request with { CompanyId = cid };
            var result = await service.SaveWarehouseStockAdjustmentLegacyAsync(adjustedRequest, ct);
            return result.IsSuccess
                ? Results.Ok(result.Value)
                : Results.BadRequest(new { error = result.Error });
        }).WithName("Warehouse_SaveWarehouseStockAdjustmentLegacy");

        warehouseGroup.MapGet("/stock-adjustments/legacy/exchange-rate", async (
            [FromQuery] int productId,
            [FromQuery] int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? companyIdHeader,
            ITenantContext tenantContext,
            IWarehouseInventoryService service,
            CancellationToken ct) =>
        {
            var cid = companyId ?? companyIdHeader ?? (tenantContext.CurrentCompanyId > 0 ? tenantContext.CurrentCompanyId : 1);
            var result = await service.GetProductExchangeRateLegacyAsync(cid, productId, ct);
            return result.IsSuccess
                ? Results.Ok(result.Value)
                : Results.BadRequest(new { error = result.Error });
        }).WithName("Warehouse_GetProductExchangeRateLegacy");

        warehouseGroup.MapGet("/stock-adjustments/legacy/{id:long}", async (
            long id,
            [FromQuery] int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? companyIdHeader,
            ITenantContext tenantContext,
            IWarehouseInventoryService service,
            CancellationToken ct) =>
        {
            var cid = companyId ?? companyIdHeader ?? (tenantContext.CurrentCompanyId > 0 ? tenantContext.CurrentCompanyId : 1);
            var result = await service.GetWarehouseStockAdjustmentByIdLegacyAsync(cid, id, ct);
            return result.IsSuccess
                ? Results.Ok(result.Value)
                : Results.BadRequest(new { error = result.Error });
        }).WithName("Warehouse_GetWarehouseStockAdjustmentByIdLegacy");
    }
}
