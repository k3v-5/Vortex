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
    public static void MapShippingOrderOrdersAndLeasingLegacyParity(RouteGroupBuilder group)
    {
        group.MapPost("/legacy/leasing-orders", async (
            [FromHeader(Name = "X-Company-Id")] int? companyId,
            [FromBody] SaveFreightOrderLeasingLegacyRequest request,
            IShippingOrderSpecializedService service,
            ITenantContext tenant,
            CancellationToken ct) =>
        {
            var cid = ResolveCompanyId(companyId, tenant);
            if (cid <= 0) return Results.BadRequest("Empresa requerida.");

            var user = tenant.CurrentUser ?? "SYSTEM";
            var result = await service.SaveFreightOrderLeasingLegacyAsync(cid, request, user, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(result.Error);
        }).WithName("SpecializedOrders_SaveFreightOrderLeasingLegacy");

        group.MapGet("/legacy/leasing-orders/{id:int}", async (
            int id,
            [FromHeader(Name = "X-Company-Id")] int? companyId,
            IShippingOrderSpecializedService service,
            ITenantContext tenant,
            CancellationToken ct) =>
        {
            var cid = ResolveCompanyId(companyId, tenant);
            if (cid <= 0) return Results.BadRequest("Empresa requerida.");

            var result = await service.GetFreightOrderLeasingByIdLegacyAsync(cid, id, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.NotFound(result.Error);
        }).WithName("SpecializedOrders_GetFreightOrderLeasingByIdLegacy");

        group.MapPost("/legacy/leasing-orders/delete", async (
            [FromHeader(Name = "X-Company-Id")] int? companyId,
            [FromBody] DeleteLeasingOrderLegacyRequest request,
            IShippingOrderSpecializedService service,
            ITenantContext tenant,
            CancellationToken ct) =>
        {
            var cid = ResolveCompanyId(companyId, tenant);
            if (cid <= 0) return Results.BadRequest("Empresa requerida.");

            var user = tenant.CurrentUser ?? "SYSTEM";
            var result = await service.DeleteFreightOrderLeasingLegacyAsync(cid, request, user, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(result.Error);
        }).WithName("SpecializedOrders_DeleteFreightOrderLeasingLegacy");

        group.MapPost("/legacy/external-metadata", async (
            [FromHeader(Name = "X-Company-Id")] int? companyId,
            [FromBody] SaveFreightOrderExternalMetadataLegacyRequest request,
            IShippingOrderSpecializedService service,
            ITenantContext tenant,
            CancellationToken ct) =>
        {
            var cid = ResolveCompanyId(companyId, tenant);
            if (cid <= 0) return Results.BadRequest("Empresa requerida.");

            var user = tenant.CurrentUser ?? "SYSTEM";
            var result = await service.SaveFreightOrderExternalMetadataLegacyAsync(cid, request, user, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(result.Error);
        }).WithName("SpecializedOrders_SaveFreightOrderExternalMetadataLegacy");

        group.MapGet("/legacy/external-metadata/{orderId:int}", async (
            int orderId,
            [FromHeader(Name = "X-Company-Id")] int? companyId,
            IShippingOrderSpecializedService service,
            ITenantContext tenant,
            CancellationToken ct) =>
        {
            var cid = ResolveCompanyId(companyId, tenant);
            if (cid <= 0) return Results.BadRequest("Empresa requerida.");

            var result = await service.GetFreightOrderExternalMetadataByOrderIdLegacyAsync(cid, orderId, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.NotFound(result.Error);
        }).WithName("SpecializedOrders_GetFreightOrderExternalMetadataByOrderIdLegacy");

        group.MapPost("/legacy/instruction-letters", async (
            [FromHeader(Name = "X-Company-Id")] int? companyId,
            [FromBody] SaveFreightOrderInstructionLetterLegacyRequest request,
            IShippingOrderSpecializedService service,
            ITenantContext tenant,
            CancellationToken ct) =>
        {
            var cid = ResolveCompanyId(companyId, tenant);
            if (cid <= 0) return Results.BadRequest("Empresa requerida.");

            var user = tenant.CurrentUser ?? "SYSTEM";
            var result = await service.SaveFreightOrderInstructionLetterLegacyAsync(cid, request, user, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(result.Error);
        }).WithName("SpecializedOrders_SaveFreightOrderInstructionLetterLegacy");

        group.MapGet("/legacy/instruction-letters/{orderId:int}", async (
            int orderId,
            [FromHeader(Name = "X-Company-Id")] int? companyId,
            IShippingOrderSpecializedService service,
            ITenantContext tenant,
            CancellationToken ct) =>
        {
            var cid = ResolveCompanyId(companyId, tenant);
            if (cid <= 0) return Results.BadRequest("Empresa requerida.");

            var result = await service.GetFreightOrderInstructionLetterByOrderIdLegacyAsync(cid, orderId, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.NotFound(result.Error);
        }).WithName("SpecializedOrders_GetFreightOrderInstructionLetterByOrderIdLegacy");

        group.MapPost("/legacy/sales-amount-visibility", async (
            [FromHeader(Name = "X-Company-Id")] int? companyId,
            [FromBody] SalesAmountVisibilityLegacyRequest request,
            IShippingOrderSpecializedService service,
            ITenantContext tenant,
            CancellationToken ct) =>
        {
            var cid = ResolveCompanyId(companyId, tenant);
            if (cid <= 0) return Results.BadRequest("Empresa requerida.");

            var result = await service.GetSalesAmountVisibilityLegacyAsync(cid, request, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(result.Error);
        }).WithName("SpecializedOrders_GetSalesAmountVisibilityLegacy");
    }
}
