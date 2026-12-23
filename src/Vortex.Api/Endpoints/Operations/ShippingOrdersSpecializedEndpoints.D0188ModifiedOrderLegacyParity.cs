using System.Threading;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Routing;
using Vortex.Application.Dtos;
using Vortex.Application.Features.ShippingOrdersSpecialized;
using Vortex.Application.Tenancy;

namespace Vortex.Api.Endpoints.Operations;

public static partial class ShippingOrdersSpecializedEndpoints
{
    public static void MapModifiedOrdersLegacyParity(RouteGroupBuilder group)
    {
        group.MapGet("/legacy/modified-orders/{id:int}", async (
            int id,
            [FromQuery] int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? headerCompanyId,
            ITenantContext tenant,
            IShippingOrderSpecializedService service,
            CancellationToken ct) =>
        {
            var cid = ResolveStrictModifiedOrderCompanyId(companyId, headerCompanyId, null, tenant);
            if (cid <= 0) return Results.BadRequest(new { error = "Empresa requerida." });

            var result = await service.GetModifiedOrderByIdLegacyAsync(cid, id, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.NotFound(new { error = result.Error });
        }).WithName("SpecializedOrders_GetModifiedOrderByIdLegacy");

        group.MapPost("/legacy/modified-orders", async (
            [FromQuery] int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? headerCompanyId,
            [FromBody] SaveModifiedShippingOrderLegacyRequest request,
            ITenantContext tenant,
            IShippingOrderSpecializedService service,
            CancellationToken ct) =>
        {
            var cid = ResolveStrictModifiedOrderCompanyId(companyId, headerCompanyId, request.CompanyId, tenant);
            if (cid <= 0) return Results.BadRequest(new { error = "Empresa requerida." });

            var result = await service.SaveModifiedOrderLegacyAsync(request with { CompanyId = cid }, ct);
            return result.IsSuccess
                ? Results.Ok(new { message = result.Value.Message, data = result.Value.Data })
                : Results.BadRequest(new { error = result.Error });
        }).WithName("SpecializedOrders_SaveModifiedOrderLegacy");

        group.MapGet("/legacy/modified-orders/{id:int}/assignment-lock", async (
            int id,
            [FromQuery] int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? headerCompanyId,
            ITenantContext tenant,
            IShippingOrderSpecializedService service,
            CancellationToken ct) =>
        {
            var cid = ResolveStrictModifiedOrderCompanyId(companyId, headerCompanyId, null, tenant);
            if (cid <= 0) return Results.BadRequest(new { error = "Empresa requerida." });

            var result = await service.VerifyModifiedOrderLockedInAssignmentsLegacyAsync(cid, id, ct);
            return result.IsSuccess ? Results.Ok(new { locked = result.Value }) : Results.BadRequest(new { error = result.Error });
        }).WithName("SpecializedOrders_VerifyModifiedOrderLockLegacy");

        group.MapPost("/legacy/modified-orders/{id:int}/clear-convention", async (
            int id,
            [FromQuery] int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? headerCompanyId,
            ITenantContext tenant,
            IShippingOrderSpecializedService service,
            CancellationToken ct) =>
        {
            var cid = ResolveStrictModifiedOrderCompanyId(companyId, headerCompanyId, null, tenant);
            if (cid <= 0) return Results.BadRequest(new { error = "Empresa requerida." });

            var user = tenant.CurrentUser ?? "SYSTEM";
            var result = await service.ClearConventionFromModifiedOrderLegacyAsync(cid, id, user, ct);
            return result.IsSuccess ? Results.Ok(new { status = result.Value }) : Results.BadRequest(new { error = result.Error });
        }).WithName("SpecializedOrders_ClearConventionModifiedOrderLegacy");

        group.MapPost("/legacy/modified-orders/cargo-products", async (
            [FromQuery] int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? headerCompanyId,
            [FromBody] AddModifiedOrderCargoProductLegacyRequest request,
            ITenantContext tenant,
            IShippingOrderSpecializedService service,
            CancellationToken ct) =>
        {
            var cid = ResolveStrictModifiedOrderCompanyId(companyId, headerCompanyId, null, tenant);
            if (cid <= 0) return Results.BadRequest(new { error = "Empresa requerida." });

            var result = await service.AddModifiedOrderCargoProductLegacyAsync(cid, request, tenant.CurrentUser ?? "SYSTEM", ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(new { error = result.Error });
        }).WithName("SpecializedOrders_AddModifiedOrderCargoLegacy");

        group.MapDelete("/legacy/modified-orders/{orderId:int}/cargo-products/{cargoItemId:int}", async (
            int orderId,
            int cargoItemId,
            [FromQuery] int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? headerCompanyId,
            ITenantContext tenant,
            IShippingOrderSpecializedService service,
            CancellationToken ct) =>
        {
            var cid = ResolveStrictModifiedOrderCompanyId(companyId, headerCompanyId, null, tenant);
            if (cid <= 0) return Results.BadRequest(new { error = "Empresa requerida." });

            var result = await service.DeleteModifiedOrderCargoProductLegacyAsync(cid, orderId, cargoItemId, tenant.CurrentUser ?? "SYSTEM", ct);
            return result.IsSuccess ? Results.Ok(new { message = result.Value }) : Results.BadRequest(new { error = result.Error });
        }).WithName("SpecializedOrders_DeleteModifiedOrderCargoLegacy");

        group.MapPost("/legacy/modified-orders/required-equipment", async (
            [FromQuery] int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? headerCompanyId,
            [FromBody] SaveModifiedOrderRequiredEquipmentLegacyRequest request,
            ITenantContext tenant,
            IShippingOrderSpecializedService service,
            CancellationToken ct) =>
        {
            var cid = ResolveStrictModifiedOrderCompanyId(companyId, headerCompanyId, null, tenant);
            if (cid <= 0) return Results.BadRequest(new { error = "Empresa requerida." });

            var result = await service.SaveModifiedOrderRequiredEquipmentLegacyAsync(cid, request, tenant.CurrentUser ?? "SYSTEM", ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(new { error = result.Error });
        }).WithName("SpecializedOrders_SaveModifiedOrderEquipmentLegacy");

        group.MapDelete("/legacy/modified-orders/{orderId:int}/required-equipment/{equipmentId:int}", async (
            int orderId,
            int equipmentId,
            [FromQuery] int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? headerCompanyId,
            ITenantContext tenant,
            IShippingOrderSpecializedService service,
            CancellationToken ct) =>
        {
            var cid = ResolveStrictModifiedOrderCompanyId(companyId, headerCompanyId, null, tenant);
            if (cid <= 0) return Results.BadRequest(new { error = "Empresa requerida." });

            var result = await service.DeleteModifiedOrderRequiredEquipmentLegacyAsync(cid, orderId, equipmentId, tenant.CurrentUser ?? "SYSTEM", ct);
            return result.IsSuccess ? Results.Ok(new { message = result.Value }) : Results.BadRequest(new { error = result.Error });
        }).WithName("SpecializedOrders_DeleteModifiedOrderEquipmentLegacy");

        group.MapPost("/legacy/modified-orders/attachments", async (
            [FromQuery] int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? headerCompanyId,
            [FromBody] AddModifiedOrderAttachmentLegacyRequest request,
            ITenantContext tenant,
            IShippingOrderSpecializedService service,
            CancellationToken ct) =>
        {
            var cid = ResolveStrictModifiedOrderCompanyId(companyId, headerCompanyId, null, tenant);
            if (cid <= 0) return Results.BadRequest(new { error = "Empresa requerida." });

            var result = await service.AddModifiedOrderAttachmentLegacyAsync(cid, request, tenant.CurrentUser ?? "SYSTEM", ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(new { error = result.Error });
        }).WithName("SpecializedOrders_AddModifiedOrderAttachmentLegacy");

        group.MapDelete("/legacy/modified-orders/{orderId:int}/attachments/{attachmentId:int}", async (
            int orderId,
            int attachmentId,
            [FromQuery] int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? headerCompanyId,
            ITenantContext tenant,
            IShippingOrderSpecializedService service,
            CancellationToken ct) =>
        {
            var cid = ResolveStrictModifiedOrderCompanyId(companyId, headerCompanyId, null, tenant);
            if (cid <= 0) return Results.BadRequest(new { error = "Empresa requerida." });

            var result = await service.DeleteModifiedOrderAttachmentLegacyAsync(cid, orderId, attachmentId, tenant.CurrentUser ?? "SYSTEM", ct);
            return result.IsSuccess ? Results.Ok(new { message = result.Value }) : Results.BadRequest(new { error = result.Error });
        }).WithName("SpecializedOrders_DeleteModifiedOrderAttachmentLegacy");
    }

    private static int ResolveStrictModifiedOrderCompanyId(
        int? queryCompanyId,
        int? headerCompanyId,
        int? bodyCompanyId,
        ITenantContext tenantContext)
    {
        if (queryCompanyId is > 0) return queryCompanyId.Value;
        if (headerCompanyId is > 0) return headerCompanyId.Value;
        if (bodyCompanyId is > 0) return bodyCompanyId.Value;
        return tenantContext.CurrentCompanyId > 0 ? tenantContext.CurrentCompanyId : 0;
    }
}
