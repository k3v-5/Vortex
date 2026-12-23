using System.Threading;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Routing;
using Vortex.Application.Dtos;
using Vortex.Application.Features.WarehousePartsRequisition;
using Vortex.Application.Tenancy;

namespace Vortex.Api.Endpoints.Operations;

public static partial class WarehousePartsRequisitionEndpoints
{
    private static void MapSupplyRequestsLegacyParity(RouteGroupBuilder group)
    {
        group.MapGet("/legacy/solicitud-almacen", async (
            [FromQuery] int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? companyIdHeader,
            [FromQuery] string? status,
            ITenantContext tenantContext,
            IWarehousePartsRequisitionService service,
            CancellationToken ct) =>
        {
            var cid = ResolveStrictSupplyCompanyId(companyId, companyIdHeader, null, tenantContext);
            if (cid <= 0) return Results.BadRequest(new { error = "Empresa requerida." });
            var res = await service.ListSupplyRequestsLegacyAsync(cid, status, ct);
            return res.IsSuccess ? Results.Ok(res.Value) : Results.BadRequest(new { error = res.Error });
        }).WithName("WarehouseParts_Legacy_ListSupplyRequests");

        group.MapGet("/legacy/solicitud-almacen/{id:int}", async (
            int id,
            [FromQuery] int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? companyIdHeader,
            ITenantContext tenantContext,
            IWarehousePartsRequisitionService service,
            CancellationToken ct) =>
        {
            var cid = ResolveStrictSupplyCompanyId(companyId, companyIdHeader, null, tenantContext);
            if (cid <= 0) return Results.BadRequest(new { error = "Empresa requerida." });
            var res = await service.GetSupplyRequestLegacyByIdAsync(cid, id, ct);
            return res.IsSuccess ? Results.Ok(res.Value) : Results.NotFound(new { error = res.Error });
        }).WithName("WarehouseParts_Legacy_GetSupplyRequestById");

        group.MapPost("/legacy/solicitud-almacen", async (
            [FromBody] SaveWarehouseSupplyRequestLegacyRequest request,
            [FromQuery] int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? companyIdHeader,
            ITenantContext tenantContext,
            IWarehousePartsRequisitionService service,
            CancellationToken ct) =>
        {
            var cid = ResolveStrictSupplyCompanyId(companyId, companyIdHeader, request.CompanyId, tenantContext);
            if (cid <= 0) return Results.BadRequest(new { error = "Empresa requerida." });
            var actor = !string.IsNullOrWhiteSpace(request.User) ? request.User : tenantContext.CurrentUser;
            var res = await service.SaveSupplyRequestLegacyAsync(request with { CompanyId = cid, User = actor }, ct);
            return res.IsSuccess ? Results.Ok(res.Value) : Results.BadRequest(new { error = res.Error });
        }).WithName("WarehouseParts_Legacy_SaveSupplyRequest");

        group.MapPost("/legacy/solicitud-almacen/{id:int}/details", async (
            int id,
            [FromBody] AddWarehouseSupplyRequestDetailLegacyRequest request,
            [FromQuery] int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? companyIdHeader,
            ITenantContext tenantContext,
            IWarehousePartsRequisitionService service,
            CancellationToken ct) =>
        {
            var cid = ResolveStrictSupplyCompanyId(companyId, companyIdHeader, request.CompanyId, tenantContext);
            if (cid <= 0) return Results.BadRequest(new { error = "Empresa requerida." });
            var actor = !string.IsNullOrWhiteSpace(request.User) ? request.User : tenantContext.CurrentUser;
            var res = await service.AddSupplyRequestDetailLegacyAsync(
                request with { CompanyId = cid, SupplyRequestId = id, User = actor }, ct);
            return res.IsSuccess ? Results.Ok(res.Value) : Results.BadRequest(new { error = res.Error });
        }).WithName("WarehouseParts_Legacy_AddSupplyRequestDetail");

        group.MapDelete("/legacy/solicitud-almacen/details/{detailId:int}", async (
            int detailId,
            [FromQuery] int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? companyIdHeader,
            [FromQuery] string? comments,
            ITenantContext tenantContext,
            IWarehousePartsRequisitionService service,
            CancellationToken ct) =>
        {
            var cid = ResolveStrictSupplyCompanyId(companyId, companyIdHeader, null, tenantContext);
            if (cid <= 0) return Results.BadRequest(new { error = "Empresa requerida." });
            var actor = string.IsNullOrWhiteSpace(tenantContext.CurrentUser) ? "SYSTEM" : tenantContext.CurrentUser;
            var res = await service.CancelSupplyRequestDetailLegacyAsync(cid, detailId, comments, actor, ct);
            return res.IsSuccess ? Results.Ok(new { message = res.Value }) : Results.BadRequest(new { error = res.Error });
        }).WithName("WarehouseParts_Legacy_CancelSupplyRequestDetail");

        group.MapDelete("/legacy/solicitud-almacen/{id:int}", async (
            int id,
            [FromQuery] int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? companyIdHeader,
            ITenantContext tenantContext,
            IWarehousePartsRequisitionService service,
            CancellationToken ct) =>
        {
            var cid = ResolveStrictSupplyCompanyId(companyId, companyIdHeader, null, tenantContext);
            if (cid <= 0) return Results.BadRequest(new { error = "Empresa requerida." });
            var actor = string.IsNullOrWhiteSpace(tenantContext.CurrentUser) ? "SYSTEM" : tenantContext.CurrentUser;
            var res = await service.CancelSupplyRequestLegacyAsync(cid, id, actor, ct);
            return res.IsSuccess ? Results.Ok(new { message = res.Value }) : Results.BadRequest(new { error = res.Error, code = res.ErrorCode });
        }).WithName("WarehouseParts_Legacy_CancelSupplyRequest");
    }

    private static int ResolveStrictSupplyCompanyId(
        int? queryCompanyId,
        int? headerCompanyId,
        int? bodyCompanyId,
        ITenantContext ctx)
    {
        if (queryCompanyId is > 0) return queryCompanyId.Value;
        if (headerCompanyId is > 0) return headerCompanyId.Value;
        if (bodyCompanyId is > 0) return bodyCompanyId.Value;
        return ctx.CurrentCompanyId > 0 ? ctx.CurrentCompanyId : 0;
    }
}
