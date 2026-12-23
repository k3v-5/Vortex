using System;
using System.Threading;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Routing;
using Vortex.Application.Dtos;
using Vortex.Application.Features.AdvancedFreightOrders.Services;
using Vortex.Application.Tenancy;

namespace Vortex.Api.Endpoints.Operations;

internal static class AdvancedFreightOrdersEndpointsD0191PreOrderLegacyParity
{
    internal static void MapD0191PreOrderLegacyParity(RouteGroupBuilder group)
    {
        group.MapPost("/legacy/freight-pre-orders/import", async (
            [FromBody] ImportFreightPreOrdersLegacyRequest request,
            [FromQuery] int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? companyIdHeader,
            ITenantContext tenantContext,
            IAdvancedFreightOrderService service,
            CancellationToken ct) =>
        {
            int cid = ResolveStrictCompanyId(companyId, companyIdHeader, tenantContext);
            if (cid <= 0) return Results.BadRequest(new { error = "Empresa requerida." });
            var user = string.IsNullOrWhiteSpace(tenantContext.CurrentUser) ? "SYSTEM" : tenantContext.CurrentUser;
            var result = await service.ImportFreightPreOrdersLayoutLegacyAsync(cid, request, user, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(new { error = result.Error });
        }).WithName("AdvancedFreightOrders_ImportPreOrdersLegacy");

        group.MapGet("/legacy/freight-pre-orders", async (
            [FromQuery] int? companyId,
            [FromQuery] string? claveOperacion,
            [FromQuery] string? claveConvenio,
            [FromQuery] string? folio,
            [FromQuery] string? folioEntrega,
            [FromQuery] DateTime? fechaIni,
            [FromQuery] DateTime? fechaFin,
            [FromQuery] string? token,
            [FromHeader(Name = "X-Company-Id")] int? companyIdHeader,
            ITenantContext tenantContext,
            IAdvancedFreightOrderService service,
            CancellationToken ct) =>
        {
            int cid = ResolveStrictCompanyId(companyId, companyIdHeader, tenantContext);
            if (cid <= 0) return Results.BadRequest(new { error = "Empresa requerida." });
            var filter = new SearchFreightPreOrdersLegacyRequest(claveOperacion, claveConvenio, folio, folioEntrega, fechaIni, fechaFin, token);
            var result = await service.ListFreightPreOrdersLegacyAsync(cid, filter, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(new { error = result.Error });
        }).WithName("AdvancedFreightOrders_ListPreOrdersLegacy");

        group.MapPut("/legacy/freight-pre-orders/{id:int}", async (
            int id,
            [FromBody] UpdateFreightPreOrderLegacyRequest request,
            [FromQuery] int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? companyIdHeader,
            ITenantContext tenantContext,
            IAdvancedFreightOrderService service,
            CancellationToken ct) =>
        {
            int cid = ResolveStrictCompanyId(companyId, companyIdHeader, tenantContext);
            if (cid <= 0) return Results.BadRequest(new { error = "Empresa requerida." });
            var user = string.IsNullOrWhiteSpace(tenantContext.CurrentUser) ? "SYSTEM" : tenantContext.CurrentUser;
            var result = await service.UpdateFreightPreOrderLegacyAsync(cid, id, request, user, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(new { error = result.Error });
        }).WithName("AdvancedFreightOrders_UpdatePreOrderLegacy");

        group.MapDelete("/legacy/freight-pre-orders/{id:int}", async (
            int id,
            [FromQuery] int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? companyIdHeader,
            ITenantContext tenantContext,
            IAdvancedFreightOrderService service,
            CancellationToken ct) =>
        {
            int cid = ResolveStrictCompanyId(companyId, companyIdHeader, tenantContext);
            if (cid <= 0) return Results.BadRequest(new { error = "Empresa requerida." });
            var user = string.IsNullOrWhiteSpace(tenantContext.CurrentUser) ? "SYSTEM" : tenantContext.CurrentUser;
            var result = await service.DeleteFreightPreOrderLegacyAsync(cid, id, user, ct);
            return result.IsSuccess ? Results.Ok(new { message = result.Value }) : Results.BadRequest(new { error = result.Error });
        }).WithName("AdvancedFreightOrders_DeletePreOrderLegacy");
    }

    private static int ResolveStrictCompanyId(int? queryCid, int? headerCid, ITenantContext ctx)
    {
        if (queryCid.HasValue && queryCid.Value > 0) return queryCid.Value;
        if (headerCid.HasValue && headerCid.Value > 0) return headerCid.Value;
        return ctx.CurrentCompanyId;
    }
}
