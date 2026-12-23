using System.Threading;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Routing;
using Vortex.Application.Dtos;
using Vortex.Application.Features.IndustrialFormulasWarehouse.Services;
using Vortex.Application.Tenancy;

namespace Vortex.Api.Endpoints.Operations;

internal static class IndustrialFormulasWarehouseEndpointsD0191BatchPrepLegacyParity
{
    internal static void MapD0191BatchPrepLegacyParity(RouteGroupBuilder group)
    {
        group.MapGet("/legacy/batch-prep/{mixId:int}", async (
            int mixId,
            [FromQuery] int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? companyIdHeader,
            ITenantContext tenantContext,
            IIndustrialFormulasWarehouseService service,
            CancellationToken ct) =>
        {
            int cid = ResolveStrictCompanyId(companyId, companyIdHeader, tenantContext);
            if (cid <= 0) return Results.BadRequest(new { error = "Empresa requerida." });
            var result = await service.GetBatchMixLegacyByIdAsync(cid, mixId, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.NotFound(new { error = result.Error });
        }).WithName("IndustrialFormulasWarehouse_GetBatchPrepLegacyById");

        group.MapGet("/legacy/batch-prep/conversion-factor", async (
            [FromQuery] int articleUnitId,
            [FromQuery] int requestedUnitId,
            [FromQuery] int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? companyIdHeader,
            ITenantContext tenantContext,
            IIndustrialFormulasWarehouseService service,
            CancellationToken ct) =>
        {
            int cid = ResolveStrictCompanyId(companyId, companyIdHeader, tenantContext);
            if (cid <= 0) return Results.BadRequest(new { error = "Empresa requerida." });
            var result = await service.GetMixUnitConversionFactorLegacyAsync(cid, articleUnitId, requestedUnitId, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(new { error = result.Error });
        }).WithName("IndustrialFormulasWarehouse_GetMixConversionFactorLegacy");

        group.MapGet("/legacy/batch-prep/purchase-units", async (
            [FromQuery] int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? companyIdHeader,
            ITenantContext tenantContext,
            IIndustrialFormulasWarehouseService service,
            CancellationToken ct) =>
        {
            int cid = ResolveStrictCompanyId(companyId, companyIdHeader, tenantContext);
            if (cid <= 0) return Results.BadRequest(new { error = "Empresa requerida." });
            var result = await service.ListPurchaseUnitsLegacyAsync(cid, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(new { error = result.Error });
        }).WithName("IndustrialFormulasWarehouse_ListPurchaseUnitsLegacy");

        group.MapPost("/legacy/batch-prep/save", async (
            [FromBody] SaveBatchMixPrepLegacyRequest request,
            [FromQuery] int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? companyIdHeader,
            ITenantContext tenantContext,
            IIndustrialFormulasWarehouseService service,
            CancellationToken ct) =>
        {
            int cid = ResolveStrictCompanyId(companyId, companyIdHeader, tenantContext);
            if (cid <= 0) return Results.BadRequest(new { error = "Empresa requerida." });
            var user = string.IsNullOrWhiteSpace(tenantContext.CurrentUser) ? "SYSTEM" : tenantContext.CurrentUser;
            var result = await service.SaveBatchMixPreparationLegacyAsync(cid, request, user, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(new { error = result.Error });
        }).WithName("IndustrialFormulasWarehouse_SaveBatchPrepLegacy");

        group.MapDelete("/legacy/batch-prep/{mixId:int}", async (
            int mixId,
            [FromQuery] int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? companyIdHeader,
            ITenantContext tenantContext,
            IIndustrialFormulasWarehouseService service,
            CancellationToken ct) =>
        {
            int cid = ResolveStrictCompanyId(companyId, companyIdHeader, tenantContext);
            if (cid <= 0) return Results.BadRequest(new { error = "Empresa requerida." });
            var user = string.IsNullOrWhiteSpace(tenantContext.CurrentUser) ? "SYSTEM" : tenantContext.CurrentUser;
            var result = await service.DeleteBatchMixLegacyAsync(cid, mixId, user, ct);
            return result.IsSuccess ? Results.Ok(new { message = result.Value }) : Results.BadRequest(new { error = result.Error });
        }).WithName("IndustrialFormulasWarehouse_DeleteBatchPrepLegacy");

        group.MapDelete("/legacy/batch-prep/{mixId:int}/details/{detailId:int}", async (
            int mixId,
            int detailId,
            [FromQuery] int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? companyIdHeader,
            ITenantContext tenantContext,
            IIndustrialFormulasWarehouseService service,
            CancellationToken ct) =>
        {
            int cid = ResolveStrictCompanyId(companyId, companyIdHeader, tenantContext);
            if (cid <= 0) return Results.BadRequest(new { error = "Empresa requerida." });
            var user = string.IsNullOrWhiteSpace(tenantContext.CurrentUser) ? "SYSTEM" : tenantContext.CurrentUser;
            var result = await service.DeleteBatchMixDetailLegacyAsync(cid, mixId, detailId, user, ct);
            return result.IsSuccess ? Results.Ok(new { message = result.Value }) : Results.BadRequest(new { error = result.Error });
        }).WithName("IndustrialFormulasWarehouse_DeleteBatchPrepDetailLegacy");
    }

    private static int ResolveStrictCompanyId(int? queryCid, int? headerCid, ITenantContext ctx)
    {
        if (queryCid.HasValue && queryCid.Value > 0) return queryCid.Value;
        if (headerCid.HasValue && headerCid.Value > 0) return headerCid.Value;
        return ctx.CurrentCompanyId;
    }
}
