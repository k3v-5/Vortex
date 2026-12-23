using System.Threading;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Routing;
using Vortex.Application.Dtos;
using Vortex.Application.Features.IndustrialFormulasWarehouse.Services;
using Vortex.Application.Tenancy;

namespace Vortex.Api.Endpoints.Operations;

public static partial class IndustrialFormulasWarehouseEndpoints
{
    private static void MapKitsLegacyParity(RouteGroupBuilder group)
    {
        group.MapGet("/kits/legacy/{kitId:int}", async (
            int kitId,
            [FromQuery] int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? companyIdHeader,
            ITenantContext tenantContext,
            IIndustrialFormulasWarehouseService service,
            CancellationToken ct) =>
        {
            var cid = ResolveStrictKitCid(companyId, companyIdHeader, null, tenantContext);
            if (cid <= 0) return Results.BadRequest(new { error = "Empresa requerida." });
            var res = await service.GetProductKitLegacyByIdAsync(cid, kitId, ct);
            return res.IsSuccess ? Results.Ok(res.Value) : Results.NotFound(new { error = res.Error });
        }).WithName("IndustrialFormulasWarehouse_GetLegacyKitById");

        group.MapPost("/kits/legacy", async (
            [FromBody] SaveProductKitHeaderLegacyRequest request,
            [FromQuery] int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? companyIdHeader,
            ITenantContext tenantContext,
            IIndustrialFormulasWarehouseService service,
            CancellationToken ct) =>
        {
            var cid = ResolveStrictKitCid(companyId, companyIdHeader, request.CompanyId, tenantContext);
            if (cid <= 0) return Results.BadRequest(new { error = "Empresa requerida." });
            var actor = !string.IsNullOrWhiteSpace(request.User) ? request.User : (tenantContext.CurrentUser ?? "SYSTEM");
            var res = await service.SaveProductKitHeaderLegacyAsync(cid, request, actor, ct);
            return res.IsSuccess ? Results.Ok(res.Value) : Results.BadRequest(new { error = res.Error });
        }).WithName("IndustrialFormulasWarehouse_SaveLegacyKitHeader");

        group.MapGet("/kits/legacy/{kitId:int}/items", async (
            int kitId,
            [FromQuery] int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? companyIdHeader,
            ITenantContext tenantContext,
            IIndustrialFormulasWarehouseService service,
            CancellationToken ct) =>
        {
            var cid = ResolveStrictKitCid(companyId, companyIdHeader, null, tenantContext);
            if (cid <= 0) return Results.BadRequest(new { error = "Empresa requerida." });
            var res = await service.ListProductKitItemsLegacyAsync(cid, kitId, ct);
            return res.IsSuccess ? Results.Ok(res.Value) : Results.BadRequest(new { error = res.Error });
        }).WithName("IndustrialFormulasWarehouse_ListLegacyKitItems");

        group.MapPost("/kits/legacy/{kitId:int}/items", async (
            int kitId,
            [FromBody] SaveProductKitItemLegacyRequest request,
            [FromQuery] int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? companyIdHeader,
            ITenantContext tenantContext,
            IIndustrialFormulasWarehouseService service,
            CancellationToken ct) =>
        {
            var cid = ResolveStrictKitCid(companyId, companyIdHeader, request.CompanyId, tenantContext);
            if (cid <= 0) return Results.BadRequest(new { error = "Empresa requerida." });
            var effective = request with { KitId = kitId > 0 ? kitId : request.KitId };
            var actor = !string.IsNullOrWhiteSpace(request.User) ? request.User : (tenantContext.CurrentUser ?? "SYSTEM");
            var res = await service.SaveProductKitItemLegacyAsync(cid, effective, actor, ct);
            return res.IsSuccess ? Results.Ok(res.Value) : Results.BadRequest(new { error = res.Error });
        }).WithName("IndustrialFormulasWarehouse_SaveLegacyKitItem");

        group.MapDelete("/kits/legacy/{kitId:int}/items/{itemId:int}", async (
            int kitId,
            int itemId,
            [FromQuery] int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? companyIdHeader,
            [FromQuery] string? user,
            ITenantContext tenantContext,
            IIndustrialFormulasWarehouseService service,
            CancellationToken ct) =>
        {
            var cid = ResolveStrictKitCid(companyId, companyIdHeader, null, tenantContext);
            if (cid <= 0) return Results.BadRequest(new { error = "Empresa requerida." });
            var actor = !string.IsNullOrWhiteSpace(user) ? user : (tenantContext.CurrentUser ?? "SYSTEM");
            var res = await service.DeleteProductKitItemLegacyAsync(cid, kitId, itemId, actor, ct);
            return res.IsSuccess ? Results.Ok(new { message = res.Value }) : Results.BadRequest(new { error = res.Error });
        }).WithName("IndustrialFormulasWarehouse_DeleteLegacyKitItem");
    }

    private static int ResolveStrictKitCid(int? q, int? h, int? b, ITenantContext ctx) =>
        q is > 0 ? q.Value : (h is > 0 ? h.Value : (b is > 0 ? b.Value : (ctx.CurrentCompanyId > 0 ? ctx.CurrentCompanyId : 0)));
}
