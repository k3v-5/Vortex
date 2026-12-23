using System.Threading;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Routing;
using Vortex.Application.Dtos;
using Vortex.Application.Interfaces;
using Vortex.Application.Tenancy;

namespace Vortex.Api.Endpoints.Procurement;

public static class WarehouseInventoryEndpointsReceiptAdjustmentsLegacyParity
{
    public static RouteGroupBuilder MapWarehouseReceiptAdjustmentsLegacyEndpoints(this RouteGroupBuilder group)
    {
        group.MapPost("/receipt-adjustments/legacy", async (
            [FromBody] SaveWarehouseReceiptAdjustmentLegacyRequest request,
            IWarehouseInventoryService service,
            CancellationToken ct) =>
        {
            var result = await service.SaveWarehouseReceiptAdjustmentLegacyAsync(request, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(new { error = result.Error });
        }).WithName("WarehouseInventory_SaveReceiptAdjustmentLegacy");

        group.MapDelete("/receipt-adjustments/{id:long}/legacy", async (
            long id,
            [FromQuery] int? companyId,
            [FromQuery] string? user,
            ITenantContext tenantContext,
            IWarehouseInventoryService service,
            CancellationToken ct) =>
        {
            var cid = companyId ?? (tenantContext.CurrentCompanyId > 0 ? tenantContext.CurrentCompanyId : 1);
            var result = await service.DeleteWarehouseReceiptAdjustmentLegacyAsync(cid, id, user ?? "SYSTEM", ct);
            return result.IsSuccess ? Results.Ok(new { message = result.Value }) : Results.BadRequest(new { error = result.Error });
        }).WithName("WarehouseInventory_DeleteReceiptAdjustmentLegacy");

        group.MapGet("/receipt-adjustments/{id:long}/legacy", async (
            long id,
            [FromQuery] int? companyId,
            ITenantContext tenantContext,
            IWarehouseInventoryService service,
            CancellationToken ct) =>
        {
            var cid = companyId ?? (tenantContext.CurrentCompanyId > 0 ? tenantContext.CurrentCompanyId : 1);
            var result = await service.GetWarehouseReceiptAdjustmentByIdLegacyAsync(cid, id, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(new { error = result.Error });
        }).WithName("WarehouseInventory_GetReceiptAdjustmentByIdLegacy");

        group.MapGet("/receipt-adjustments/legacy", async (
            [FromQuery] int? companyId,
            ITenantContext tenantContext,
            IWarehouseInventoryService service,
            CancellationToken ct) =>
        {
            var cid = companyId ?? (tenantContext.CurrentCompanyId > 0 ? tenantContext.CurrentCompanyId : 1);
            var result = await service.GetWarehouseReceiptAdjustmentsLegacyAsync(cid, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(new { error = result.Error });
        }).WithName("WarehouseInventory_GetReceiptAdjustmentsLegacy");

        return group;
    }
}
