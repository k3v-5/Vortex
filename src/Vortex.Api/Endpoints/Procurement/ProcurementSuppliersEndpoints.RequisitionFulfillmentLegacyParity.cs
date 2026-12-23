using System.Threading;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Routing;
using Vortex.Application.Dtos;
using Vortex.Application.Features.Procurement.Services;
using Vortex.Application.Tenancy;

namespace Vortex.Api.Endpoints.Procurement;

public static partial class ProcurementSuppliersEndpoints
{
    private static void MapRequisitionFulfillmentLegacyParity(RouteGroupBuilder group)
    {
        group.MapGet("/material-requisitions/legacy/fulfillment/warehouses", async (
            [FromQuery] int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? companyIdHeader,
            ITenantContext tenantContext, IProcurementSupplierService service, CancellationToken ct) =>
        {
            var cid = ResolveStrictSupplierCompanyId(companyId, companyIdHeader, null, tenantContext);
            if (cid <= 0) return Results.BadRequest(new { error = "Empresa requerida." });
            var res = await service.ListFulfillmentWarehousesLegacyAsync(cid, ct);
            return res.IsSuccess ? Results.Ok(res.Value) : Results.BadRequest(new { error = res.Error });
        }).WithName("ProcurementSupplier_ListFulfillmentWarehousesLegacy");

        group.MapGet("/material-requisitions/legacy/fulfillment/{requisitionId:int}", async (
            int requisitionId,
            [FromQuery] int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? companyIdHeader,
            ITenantContext tenantContext, IProcurementSupplierService service, CancellationToken ct) =>
        {
            var cid = ResolveStrictSupplierCompanyId(companyId, companyIdHeader, null, tenantContext);
            if (cid <= 0) return Results.BadRequest(new { error = "Empresa requerida." });
            var res = await service.GetRequisitionFulfillmentDetailLegacyAsync(cid, requisitionId, ct);
            return res.IsSuccess ? Results.Ok(res.Value) : Results.NotFound(new { error = res.Error });
        }).WithName("ProcurementSupplier_GetRequisitionFulfillmentDetailLegacy");

        group.MapPost("/material-requisitions/legacy/fulfillment/authorize-item", async (
            [FromBody] AuthorizeRequisitionItemFulfillmentRequest request,
            [FromQuery] int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? companyIdHeader,
            ITenantContext tenantContext, IProcurementSupplierService service, CancellationToken ct) =>
        {
            var cid = ResolveStrictSupplierCompanyId(companyId, companyIdHeader, request.CompanyId, tenantContext);
            if (cid <= 0) return Results.BadRequest(new { error = "Empresa requerida." });
            var actor = string.IsNullOrWhiteSpace(request.User)
                ? (string.IsNullOrWhiteSpace(tenantContext.CurrentUser) ? "SYSTEM" : tenantContext.CurrentUser)
                : request.User.Trim();
            var res = await service.AuthorizeRequisitionItemFulfillmentLegacyAsync(cid, request, actor, ct);
            return res.IsSuccess ? Results.Ok(res.Value) : Results.BadRequest(new { error = res.Error });
        }).WithName("ProcurementSupplier_AuthorizeRequisitionItemFulfillmentLegacy");

        group.MapDelete("/material-requisitions/legacy/fulfillment/items/{requisitionItemId:int}", async (
            int requisitionItemId,
            [FromQuery] string? comments,
            [FromQuery] int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? companyIdHeader,
            ITenantContext tenantContext, IProcurementSupplierService service, CancellationToken ct) =>
        {
            var cid = ResolveStrictSupplierCompanyId(companyId, companyIdHeader, null, tenantContext);
            if (cid <= 0) return Results.BadRequest(new { error = "Empresa requerida." });
            var actor = string.IsNullOrWhiteSpace(tenantContext.CurrentUser) ? "SYSTEM" : tenantContext.CurrentUser;
            var res = await service.CancelRequisitionItemFulfillmentLegacyAsync(cid, requisitionItemId, comments, actor, ct);
            return res.IsSuccess ? Results.Ok(new { message = res.Value }) : Results.BadRequest(new { error = res.Error });
        }).WithName("ProcurementSupplier_CancelRequisitionItemFulfillmentLegacy");

        group.MapPost("/material-requisitions/legacy/fulfillment/dispatch", async (
            [FromBody] DispatchRequisitionItemRequest request,
            [FromQuery] int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? companyIdHeader,
            ITenantContext tenantContext, IProcurementSupplierService service, CancellationToken ct) =>
        {
            var cid = ResolveStrictSupplierCompanyId(companyId, companyIdHeader, request.CompanyId, tenantContext);
            if (cid <= 0) return Results.BadRequest(new { error = "Empresa requerida." });
            var actor = string.IsNullOrWhiteSpace(request.User)
                ? (string.IsNullOrWhiteSpace(tenantContext.CurrentUser) ? "SYSTEM" : tenantContext.CurrentUser)
                : request.User.Trim();
            var res = await service.DispatchRequisitionItemLegacyAsync(cid, request, actor, ct);
            return res.IsSuccess ? Results.Ok(res.Value) : Results.BadRequest(new { error = res.Error });
        }).WithName("ProcurementSupplier_DispatchRequisitionItemLegacy");
    }
}
