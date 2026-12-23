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
    private static void MapMaterialRequisitionsLegacyParity(RouteGroupBuilder group)
    {
        group.MapGet("/material-requisitions/legacy/bases", async (
            [FromQuery] int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? companyIdHeader,
            ITenantContext tenantContext, IProcurementSupplierService service, CancellationToken ct) =>
        {
            var cid = ResolveStrictSupplierCompanyId(companyId, companyIdHeader, null, tenantContext);
            if (cid <= 0) return Results.BadRequest(new { error = "Empresa requerida." });
            var res = await service.ListOperatingBasesLegacyAsync(cid, ct);
            return res.IsSuccess ? Results.Ok(res.Value) : Results.BadRequest(new { error = res.Error });
        }).WithName("ProcurementSupplier_ListMaterialReqBasesLegacy");

        group.MapGet("/material-requisitions/legacy/products", async (
            [FromQuery] long? warehouseId,
            [FromQuery] string? filter,
            [FromQuery] int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? companyIdHeader,
            ITenantContext tenantContext, IProcurementSupplierService service, CancellationToken ct) =>
        {
            var cid = ResolveStrictSupplierCompanyId(companyId, companyIdHeader, null, tenantContext);
            if (cid <= 0) return Results.BadRequest(new { error = "Empresa requerida." });
            var res = await service.SearchMaterialRequisitionProductsLegacyAsync(cid, warehouseId, filter, ct);
            return res.IsSuccess ? Results.Ok(res.Value) : Results.BadRequest(new { error = res.Error });
        }).WithName("ProcurementSupplier_SearchMaterialReqProductsLegacy");

        group.MapGet("/material-requisitions/legacy/{id:int}", async (
            int id,
            [FromQuery] int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? companyIdHeader,
            ITenantContext tenantContext, IProcurementSupplierService service, CancellationToken ct) =>
        {
            var cid = ResolveStrictSupplierCompanyId(companyId, companyIdHeader, null, tenantContext);
            if (cid <= 0) return Results.BadRequest(new { error = "Empresa requerida." });
            var res = await service.GetMaterialRequisitionLegacyByIdAsync(cid, id, ct);
            return res.IsSuccess ? Results.Ok(res.Value) : Results.BadRequest(new { error = res.Error });
        }).WithName("ProcurementSupplier_GetMaterialReqLegacy");

        group.MapPost("/material-requisitions/legacy", async (
            [FromBody] SaveMaterialRequisitionHeaderRequest request,
            [FromQuery] int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? companyIdHeader,
            ITenantContext tenantContext, IProcurementSupplierService service, CancellationToken ct) =>
        {
            var cid = ResolveStrictSupplierCompanyId(companyId, companyIdHeader, null, tenantContext);
            if (cid <= 0) return Results.BadRequest(new { error = "Empresa requerida." });
            var actor = string.IsNullOrWhiteSpace(tenantContext.CurrentUser) ? "SYSTEM" : tenantContext.CurrentUser;
            var res = await service.SaveMaterialRequisitionHeaderLegacyAsync(cid, request, actor, ct);
            return res.IsSuccess ? Results.Ok(res.Value) : Results.BadRequest(new { error = res.Error });
        }).WithName("ProcurementSupplier_SaveMaterialReqHeaderLegacy");

        group.MapPost("/material-requisitions/legacy/items", async (
            [FromBody] SaveMaterialRequisitionItemRequest request,
            [FromQuery] int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? companyIdHeader,
            ITenantContext tenantContext, IProcurementSupplierService service, CancellationToken ct) =>
        {
            var cid = ResolveStrictSupplierCompanyId(companyId, companyIdHeader, null, tenantContext);
            if (cid <= 0) return Results.BadRequest(new { error = "Empresa requerida." });
            var actor = string.IsNullOrWhiteSpace(tenantContext.CurrentUser) ? "SYSTEM" : tenantContext.CurrentUser;
            var res = await service.SaveMaterialRequisitionItemLegacyAsync(cid, request, actor, ct);
            return res.IsSuccess ? Results.Ok(res.Value) : Results.BadRequest(new { error = res.Error });
        }).WithName("ProcurementSupplier_SaveMaterialReqItemLegacy");

        group.MapDelete("/material-requisitions/legacy/items/{itemId:int}", async (
            int itemId,
            [FromQuery] int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? companyIdHeader,
            ITenantContext tenantContext, IProcurementSupplierService service, CancellationToken ct) =>
        {
            var cid = ResolveStrictSupplierCompanyId(companyId, companyIdHeader, null, tenantContext);
            if (cid <= 0) return Results.BadRequest(new { error = "Empresa requerida." });
            var actor = string.IsNullOrWhiteSpace(tenantContext.CurrentUser) ? "SYSTEM" : tenantContext.CurrentUser;
            var res = await service.CancelMaterialRequisitionItemLegacyAsync(cid, itemId, actor, ct);
            return res.IsSuccess ? Results.Ok(new { message = res.Value }) : Results.BadRequest(new { error = res.Error });
        }).WithName("ProcurementSupplier_CancelMaterialReqItemLegacy");

        group.MapDelete("/material-requisitions/legacy/{id:int}", async (
            int id,
            [FromQuery] int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? companyIdHeader,
            ITenantContext tenantContext, IProcurementSupplierService service, CancellationToken ct) =>
        {
            var cid = ResolveStrictSupplierCompanyId(companyId, companyIdHeader, null, tenantContext);
            if (cid <= 0) return Results.BadRequest(new { error = "Empresa requerida." });
            var actor = string.IsNullOrWhiteSpace(tenantContext.CurrentUser) ? "SYSTEM" : tenantContext.CurrentUser;
            var res = await service.CancelMaterialRequisitionLegacyAsync(cid, id, actor, ct);
            return res.IsSuccess ? Results.Ok(new { message = res.Value }) : Results.BadRequest(new { error = res.Error });
        }).WithName("ProcurementSupplier_CancelMaterialReqLegacy");

        group.MapPost("/material-requisitions/legacy/{id:int}/finish", async (
            int id,
            [FromQuery] int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? companyIdHeader,
            ITenantContext tenantContext, IProcurementSupplierService service, CancellationToken ct) =>
        {
            var cid = ResolveStrictSupplierCompanyId(companyId, companyIdHeader, null, tenantContext);
            if (cid <= 0) return Results.BadRequest(new { error = "Empresa requerida." });
            var actor = string.IsNullOrWhiteSpace(tenantContext.CurrentUser) ? "SYSTEM" : tenantContext.CurrentUser;
            var res = await service.FinishMaterialRequisitionLegacyAsync(cid, id, actor, ct);
            return res.IsSuccess ? Results.Ok(new { message = res.Value }) : Results.BadRequest(new { error = res.Error });
        }).WithName("ProcurementSupplier_FinishMaterialReqLegacy");

        group.MapPost("/material-requisitions/legacy/attachments", async (
            [FromBody] UploadMaterialRequisitionAttachmentRequest request,
            [FromQuery] int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? companyIdHeader,
            ITenantContext tenantContext, IProcurementSupplierService service, CancellationToken ct) =>
        {
            var cid = ResolveStrictSupplierCompanyId(companyId, companyIdHeader, null, tenantContext);
            if (cid <= 0) return Results.BadRequest(new { error = "Empresa requerida." });
            var actor = string.IsNullOrWhiteSpace(tenantContext.CurrentUser) ? "SYSTEM" : tenantContext.CurrentUser;
            var res = await service.AddMaterialRequisitionAttachmentLegacyAsync(cid, request, actor, ct);
            return res.IsSuccess ? Results.Ok(res.Value) : Results.BadRequest(new { error = res.Error });
        }).WithName("ProcurementSupplier_AddMaterialReqAttachmentLegacy");

        group.MapDelete("/material-requisitions/legacy/attachments/{attachmentId:int}", async (
            int attachmentId,
            [FromQuery] int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? companyIdHeader,
            ITenantContext tenantContext, IProcurementSupplierService service, CancellationToken ct) =>
        {
            var cid = ResolveStrictSupplierCompanyId(companyId, companyIdHeader, null, tenantContext);
            if (cid <= 0) return Results.BadRequest(new { error = "Empresa requerida." });
            var actor = string.IsNullOrWhiteSpace(tenantContext.CurrentUser) ? "SYSTEM" : tenantContext.CurrentUser;
            var res = await service.DeleteMaterialRequisitionAttachmentLegacyAsync(cid, attachmentId, actor, ct);
            return res.IsSuccess ? Results.Ok(new { message = res.Value }) : Results.BadRequest(new { error = res.Error });
        }).WithName("ProcurementSupplier_DeleteMaterialReqAttachmentLegacy");
    }
}
