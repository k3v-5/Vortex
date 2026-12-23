using System.Threading;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Routing;
using Vortex.Application.Dtos;
using Vortex.Application.Interfaces;
using Vortex.Application.Tenancy;

namespace Vortex.Api.Endpoints.Operations;

public static partial class FuelAndDieselEndpoints
{
    private static void MapPurchaseCostingParityEndpoints(RouteGroupBuilder routeDieselGroup)
    {
        routeDieselGroup.MapGet("/purchase-costing/{id:int}", async (
            int id,
            [FromQuery] int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? companyIdHeader,
            ITenantContext tenantContext,
            IFuelAndDieselService service,
            CancellationToken ct) =>
        {
            var cid = ResolvePurchaseCostingCompanyId(companyId, companyIdHeader, null, tenantContext);
            if (cid <= 0)
            {
                return Results.BadRequest(new { error = "Empresa requerida." });
            }

            var result = await service.GetFuelPurchaseCostingByIdLegacyAsync(cid, id, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(new { error = result.Error });
        }).WithName("FuelAndDiesel_GetPurchaseCostingByIdLegacy");

        routeDieselGroup.MapPost("/purchase-costing/v1", async (
            [FromQuery] int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? companyIdHeader,
            [FromBody] SaveFuelPurchaseCostingHeaderLegacyRequest request,
            ITenantContext tenantContext,
            IFuelAndDieselService service,
            CancellationToken ct) =>
        {
            var cid = ResolvePurchaseCostingCompanyId(companyId, companyIdHeader, request.CompanyId, tenantContext);
            if (cid <= 0)
            {
                return Results.BadRequest(new { error = "Empresa requerida." });
            }

            var actor = tenantContext.CurrentUser ?? request.User ?? "SYSTEM";
            var result = await service.SaveFuelPurchaseCostingV1LegacyAsync(cid, request, actor, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(new { error = result.Error });
        }).WithName("FuelAndDiesel_SavePurchaseCostingV1Legacy");

        routeDieselGroup.MapPost("/purchase-costing/v2", async (
            [FromQuery] int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? companyIdHeader,
            [FromBody] SaveFuelPurchaseCostingHeaderLegacyRequest request,
            ITenantContext tenantContext,
            IFuelAndDieselService service,
            CancellationToken ct) =>
        {
            var cid = ResolvePurchaseCostingCompanyId(companyId, companyIdHeader, request.CompanyId, tenantContext);
            if (cid <= 0)
            {
                return Results.BadRequest(new { error = "Empresa requerida." });
            }

            var actor = tenantContext.CurrentUser ?? request.User ?? "SYSTEM";
            var result = await service.SaveFuelPurchaseCostingV2LegacyAsync(cid, request, actor, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(new { error = result.Error });
        }).WithName("FuelAndDiesel_SavePurchaseCostingV2Legacy");

        routeDieselGroup.MapDelete("/purchase-costing/{id:int}", async (
            int id,
            [FromQuery] int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? companyIdHeader,
            ITenantContext tenantContext,
            IFuelAndDieselService service,
            CancellationToken ct) =>
        {
            var cid = ResolvePurchaseCostingCompanyId(companyId, companyIdHeader, null, tenantContext);
            if (cid <= 0)
            {
                return Results.BadRequest(new { error = "Empresa requerida." });
            }

            var actor = tenantContext.CurrentUser ?? "SYSTEM";
            var result = await service.DeleteFuelPurchaseCostingLegacyAsync(cid, id, actor, ct);
            return result.IsSuccess ? Results.Ok(new { message = result.Value }) : Results.BadRequest(new { error = result.Error });
        }).WithName("FuelAndDiesel_DeletePurchaseCostingLegacy");

        routeDieselGroup.MapGet("/purchase-costing/{idCosteo:int}/details-v1", async (
            int idCosteo,
            [FromQuery] int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? companyIdHeader,
            ITenantContext tenantContext,
            IFuelAndDieselService service,
            CancellationToken ct) =>
        {
            var cid = ResolvePurchaseCostingCompanyId(companyId, companyIdHeader, null, tenantContext);
            if (cid <= 0)
            {
                return Results.BadRequest(new { error = "Empresa requerida." });
            }

            var result = await service.GetFuelPurchaseCostingDetailsV1LegacyAsync(cid, idCosteo, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(new { error = result.Error });
        }).WithName("FuelAndDiesel_GetPurchaseCostingDetailsV1Legacy");

        routeDieselGroup.MapPost("/purchase-costing/details-v1", async (
            [FromQuery] int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? companyIdHeader,
            [FromBody] SaveFuelPurchaseCostingDetailV1Request request,
            ITenantContext tenantContext,
            IFuelAndDieselService service,
            CancellationToken ct) =>
        {
            var cid = ResolvePurchaseCostingCompanyId(companyId, companyIdHeader, request.CompanyId, tenantContext);
            if (cid <= 0)
            {
                return Results.BadRequest(new { error = "Empresa requerida." });
            }

            var actor = tenantContext.CurrentUser ?? request.User ?? "SYSTEM";
            var result = await service.SaveFuelPurchaseCostingDetailV1LegacyAsync(cid, request, actor, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(new { error = result.Error });
        }).WithName("FuelAndDiesel_SavePurchaseCostingDetailV1Legacy");

        routeDieselGroup.MapDelete("/purchase-costing/details-v1/{detailId:int}", async (
            int detailId,
            [FromQuery] int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? companyIdHeader,
            ITenantContext tenantContext,
            IFuelAndDieselService service,
            CancellationToken ct) =>
        {
            var cid = ResolvePurchaseCostingCompanyId(companyId, companyIdHeader, null, tenantContext);
            if (cid <= 0)
            {
                return Results.BadRequest(new { error = "Empresa requerida." });
            }

            var actor = tenantContext.CurrentUser ?? "SYSTEM";
            var result = await service.DeleteFuelPurchaseCostingDetailV1LegacyAsync(cid, detailId, actor, ct);
            return result.IsSuccess ? Results.Ok(new { message = result.Value }) : Results.BadRequest(new { error = result.Error });
        }).WithName("FuelAndDiesel_DeletePurchaseCostingDetailV1Legacy");

        routeDieselGroup.MapGet("/purchase-costing/agreement-efficiency/{agreementId:int}", async (
            int agreementId,
            [FromQuery] int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? companyIdHeader,
            ITenantContext tenantContext,
            IFuelAndDieselService service,
            CancellationToken ct) =>
        {
            var cid = ResolvePurchaseCostingCompanyId(companyId, companyIdHeader, null, tenantContext);
            if (cid <= 0)
            {
                return Results.BadRequest(new { error = "Empresa requerida." });
            }

            var result = await service.GetAgreementEfficiencyLegacyAsync(cid, agreementId, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(new { error = result.Error });
        }).WithName("FuelAndDiesel_GetAgreementEfficiencyLegacy");

        routeDieselGroup.MapGet("/purchase-costing/{idCosteo:int}/details-v2", async (
            int idCosteo,
            [FromQuery] int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? companyIdHeader,
            ITenantContext tenantContext,
            IFuelAndDieselService service,
            CancellationToken ct) =>
        {
            var cid = ResolvePurchaseCostingCompanyId(companyId, companyIdHeader, null, tenantContext);
            if (cid <= 0)
            {
                return Results.BadRequest(new { error = "Empresa requerida." });
            }

            var result = await service.GetFuelPurchaseCostingDetailsV2LegacyAsync(cid, idCosteo, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(new { error = result.Error });
        }).WithName("FuelAndDiesel_GetPurchaseCostingDetailsV2Legacy");

        routeDieselGroup.MapPost("/purchase-costing/details-v2", async (
            [FromQuery] int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? companyIdHeader,
            [FromBody] SaveFuelPurchaseCostingDetailV2Request request,
            ITenantContext tenantContext,
            IFuelAndDieselService service,
            CancellationToken ct) =>
        {
            var cid = ResolvePurchaseCostingCompanyId(companyId, companyIdHeader, request.CompanyId, tenantContext);
            if (cid <= 0)
            {
                return Results.BadRequest(new { error = "Empresa requerida." });
            }

            var actor = tenantContext.CurrentUser ?? request.User ?? "SYSTEM";
            var result = await service.SaveFuelPurchaseCostingDetailV2LegacyAsync(cid, request, actor, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(new { error = result.Error });
        }).WithName("FuelAndDiesel_SavePurchaseCostingDetailV2Legacy");

        routeDieselGroup.MapDelete("/purchase-costing/details-v2/{detailId:int}", async (
            int detailId,
            [FromQuery] int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? companyIdHeader,
            ITenantContext tenantContext,
            IFuelAndDieselService service,
            CancellationToken ct) =>
        {
            var cid = ResolvePurchaseCostingCompanyId(companyId, companyIdHeader, null, tenantContext);
            if (cid <= 0)
            {
                return Results.BadRequest(new { error = "Empresa requerida." });
            }

            var actor = tenantContext.CurrentUser ?? "SYSTEM";
            var result = await service.DeleteFuelPurchaseCostingDetailV2LegacyAsync(cid, detailId, actor, ct);
            return result.IsSuccess ? Results.Ok(new { message = result.Value }) : Results.BadRequest(new { error = result.Error });
        }).WithName("FuelAndDiesel_DeletePurchaseCostingDetailV2Legacy");

        routeDieselGroup.MapDelete("/purchase-costing/{idCosteo:int}/details-v2", async (
            int idCosteo,
            [FromQuery] int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? companyIdHeader,
            ITenantContext tenantContext,
            IFuelAndDieselService service,
            CancellationToken ct) =>
        {
            var cid = ResolvePurchaseCostingCompanyId(companyId, companyIdHeader, null, tenantContext);
            if (cid <= 0)
            {
                return Results.BadRequest(new { error = "Empresa requerida." });
            }

            var actor = tenantContext.CurrentUser ?? "SYSTEM";
            var result = await service.DeleteAllFuelPurchaseCostingDetailsV2LegacyAsync(cid, idCosteo, actor, ct);
            return result.IsSuccess ? Results.Ok(new { message = result.Value }) : Results.BadRequest(new { error = result.Error });
        }).WithName("FuelAndDiesel_DeleteAllPurchaseCostingDetailsV2Legacy");
    }

    private static int ResolvePurchaseCostingCompanyId(
        int? queryCompanyId, int? headerCompanyId, int? bodyCompanyId, ITenantContext ctx)
    {
        if (queryCompanyId.HasValue && queryCompanyId.Value > 0) return queryCompanyId.Value;
        if (headerCompanyId.HasValue && headerCompanyId.Value > 0) return headerCompanyId.Value;
        if (bodyCompanyId.HasValue && bodyCompanyId.Value > 0) return bodyCompanyId.Value;
        return ctx.CurrentCompanyId > 0 ? ctx.CurrentCompanyId : 0;
    }
}
