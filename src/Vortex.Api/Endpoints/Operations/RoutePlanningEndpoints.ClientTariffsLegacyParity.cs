using System.Threading;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Routing;
using Vortex.Application.Dtos;
using Vortex.Application.Features.RoutePlanning;
using Vortex.Application.Tenancy;

namespace Vortex.Api.Endpoints.Operations;

public static class RoutePlanningEndpointsClientTariffsLegacyParity
{
    public static void MapClientTariffsLegacyParity(RouteGroupBuilder routePlanningGroup)
    {
        routePlanningGroup.MapGet("/legacy/client-tariffs/config", async (
            [FromQuery] int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? companyIdHeader,
            ITenantContext tenantContext,
            IRoutePlanningService service,
            CancellationToken ct) =>
        {
            var cid = ResolveStrictCid(0, companyId, companyIdHeader, tenantContext);
            if (cid <= 0) return Results.BadRequest(new { error = "Empresa requerida." });
            var res = await service.GetClientRouteTariffConfigLegacyAsync(cid, ct);
            return res.IsSuccess ? Results.Ok(res.Value) : Results.BadRequest(new { error = res.Error });
        }).WithName("RoutePlanning_GetClientRouteTariffConfigLegacy");

        routePlanningGroup.MapGet("/legacy/client-tariffs", async (
            [FromQuery] int? customerId,
            [FromQuery] int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? companyIdHeader,
            ITenantContext tenantContext,
            IRoutePlanningService service,
            CancellationToken ct) =>
        {
            var cid = ResolveStrictCid(0, companyId, companyIdHeader, tenantContext);
            if (cid <= 0) return Results.BadRequest(new { error = "Empresa requerida." });
            var res = await service.ListClientRouteTariffsLegacyAsync(cid, customerId, ct);
            return res.IsSuccess ? Results.Ok(res.Value) : Results.BadRequest(new { error = res.Error });
        }).WithName("RoutePlanning_ListClientRouteTariffsLegacy");

        routePlanningGroup.MapGet("/legacy/client-tariffs/{id:int}", async (
            int id,
            [FromQuery] int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? companyIdHeader,
            ITenantContext tenantContext,
            IRoutePlanningService service,
            CancellationToken ct) =>
        {
            var cid = ResolveStrictCid(0, companyId, companyIdHeader, tenantContext);
            if (cid <= 0) return Results.BadRequest(new { error = "Empresa requerida." });
            var res = await service.GetClientRouteTariffByIdLegacyAsync(cid, id, ct);
            return res.IsSuccess ? Results.Ok(res.Value) : Results.NotFound(new { error = res.Error });
        }).WithName("RoutePlanning_GetClientRouteTariffByIdLegacy");

        routePlanningGroup.MapPost("/legacy/client-tariffs", async (
            [FromBody] SaveClientRouteTariffLegacyRequest request,
            [FromQuery] int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? companyIdHeader,
            ITenantContext tenantContext,
            IRoutePlanningService service,
            CancellationToken ct) =>
        {
            var cid = ResolveStrictCid(request.CompanyId, companyId, companyIdHeader, tenantContext);
            if (cid <= 0) return Results.BadRequest(new { error = "Empresa requerida." });
            var actor = tenantContext.CurrentUser ?? "SYSTEM";
            var res = await service.SaveClientRouteTariffLegacyAsync(cid, request, actor, ct);
            return res.IsSuccess ? Results.Ok(res.Value) : Results.BadRequest(new { error = res.Error });
        }).WithName("RoutePlanning_SaveClientRouteTariffLegacy");

        routePlanningGroup.MapDelete("/legacy/client-tariffs/{tariffId:int}", async (
            int tariffId,
            [FromQuery] string? user,
            [FromQuery] int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? companyIdHeader,
            ITenantContext tenantContext,
            IRoutePlanningService service,
            CancellationToken ct) =>
        {
            var cid = ResolveStrictCid(0, companyId, companyIdHeader, tenantContext);
            if (cid <= 0) return Results.BadRequest(new { error = "Empresa requerida." });
            var actor = !string.IsNullOrWhiteSpace(user) ? user : (tenantContext.CurrentUser ?? "SYSTEM");
            var res = await service.DeleteClientRouteTariffLegacyAsync(cid, tariffId, actor, ct);
            return res.IsSuccess ? Results.Ok(new { message = res.Value }) : Results.BadRequest(new { error = res.Error });
        }).WithName("RoutePlanning_DeleteClientRouteTariffLegacy");

        routePlanningGroup.MapDelete("/legacy/client-tariffs/{tariffId:int}/rates/{rateDetailId:int}", async (
            int tariffId,
            int rateDetailId,
            [FromQuery] string? user,
            [FromQuery] int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? companyIdHeader,
            ITenantContext tenantContext,
            IRoutePlanningService service,
            CancellationToken ct) =>
        {
            var cid = ResolveStrictCid(0, companyId, companyIdHeader, tenantContext);
            if (cid <= 0) return Results.BadRequest(new { error = "Empresa requerida." });
            var actor = !string.IsNullOrWhiteSpace(user) ? user : (tenantContext.CurrentUser ?? "SYSTEM");
            var res = await service.DeleteClientRouteTariffRateLegacyAsync(cid, tariffId, rateDetailId, actor, ct);
            return res.IsSuccess ? Results.Ok(new { message = res.Value }) : Results.BadRequest(new { error = res.Error });
        }).WithName("RoutePlanning_DeleteClientRouteTariffRateLegacy");

        routePlanningGroup.MapPost("/legacy/client-tariffs/{tariffId:int}/brands", async (
            int tariffId,
            [FromBody] AddClientRouteTariffBrandLegacyRequest request,
            [FromQuery] int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? companyIdHeader,
            ITenantContext tenantContext,
            IRoutePlanningService service,
            CancellationToken ct) =>
        {
            var cid = ResolveStrictCid(request.CompanyId, companyId, companyIdHeader, tenantContext);
            if (cid <= 0) return Results.BadRequest(new { error = "Empresa requerida." });
            var actor = tenantContext.CurrentUser ?? "SYSTEM";
            var res = await service.AddClientRouteTariffBrandLegacyAsync(cid, tariffId, request, actor, ct);
            return res.IsSuccess ? Results.Ok(res.Value) : Results.BadRequest(new { error = res.Error });
        }).WithName("RoutePlanning_AddClientRouteTariffBrandLegacy");

        routePlanningGroup.MapDelete("/legacy/client-tariffs/{tariffId:int}/brands/{brandLinkId:int}", async (
            int tariffId,
            int brandLinkId,
            [FromQuery] string? user,
            [FromQuery] int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? companyIdHeader,
            ITenantContext tenantContext,
            IRoutePlanningService service,
            CancellationToken ct) =>
        {
            var cid = ResolveStrictCid(0, companyId, companyIdHeader, tenantContext);
            if (cid <= 0) return Results.BadRequest(new { error = "Empresa requerida." });
            var actor = !string.IsNullOrWhiteSpace(user) ? user : (tenantContext.CurrentUser ?? "SYSTEM");
            var res = await service.DeleteClientRouteTariffBrandLegacyAsync(cid, tariffId, brandLinkId, actor, ct);
            return res.IsSuccess ? Results.Ok(new { message = res.Value }) : Results.BadRequest(new { error = res.Error });
        }).WithName("RoutePlanning_DeleteClientRouteTariffBrandLegacy");

        routePlanningGroup.MapGet("/legacy/client-tariffs/{tariffId:int}/concepts", async (
            int tariffId,
            [FromQuery] int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? companyIdHeader,
            ITenantContext tenantContext,
            IRoutePlanningService service,
            CancellationToken ct) =>
        {
            var cid = ResolveStrictCid(0, companyId, companyIdHeader, tenantContext);
            if (cid <= 0) return Results.BadRequest(new { error = "Empresa requerida." });
            var res = await service.ListClientRouteTariffConceptsLegacyAsync(cid, tariffId, ct);
            return res.IsSuccess ? Results.Ok(res.Value) : Results.BadRequest(new { error = res.Error });
        }).WithName("RoutePlanning_ListClientRouteTariffConceptsLegacy");

        routePlanningGroup.MapPost("/legacy/client-tariffs/{tariffId:int}/concepts", async (
            int tariffId,
            [FromBody] SaveClientRouteTariffConceptLegacyRequest request,
            [FromQuery] int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? companyIdHeader,
            ITenantContext tenantContext,
            IRoutePlanningService service,
            CancellationToken ct) =>
        {
            var cid = ResolveStrictCid(request.CompanyId, companyId, companyIdHeader, tenantContext);
            if (cid <= 0) return Results.BadRequest(new { error = "Empresa requerida." });
            var actor = tenantContext.CurrentUser ?? "SYSTEM";
            var res = await service.SaveClientRouteTariffConceptLegacyAsync(cid, tariffId, request, actor, ct);
            return res.IsSuccess ? Results.Ok(res.Value) : Results.BadRequest(new { error = res.Error });
        }).WithName("RoutePlanning_SaveClientRouteTariffConceptLegacy");

        routePlanningGroup.MapPost("/legacy/client-tariffs/{tariffId:int}/distributors", async (
            int tariffId,
            [FromBody] SaveClientRouteDistributorRateLegacyRequest request,
            [FromQuery] int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? companyIdHeader,
            ITenantContext tenantContext,
            IRoutePlanningService service,
            CancellationToken ct) =>
        {
            var cid = ResolveStrictCid(request.CompanyId, companyId, companyIdHeader, tenantContext);
            if (cid <= 0) return Results.BadRequest(new { error = "Empresa requerida." });
            var actor = tenantContext.CurrentUser ?? "SYSTEM";
            var res = await service.SaveClientRouteDistributorRateLegacyAsync(cid, tariffId, request, actor, ct);
            return res.IsSuccess ? Results.Ok(res.Value) : Results.BadRequest(new { error = res.Error });
        }).WithName("RoutePlanning_SaveClientRouteDistributorRateLegacy");

        routePlanningGroup.MapDelete("/legacy/client-tariffs/{tariffId:int}/distributors/{distributorRateId:int}", async (
            int tariffId,
            int distributorRateId,
            [FromQuery] string? user,
            [FromQuery] int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? companyIdHeader,
            ITenantContext tenantContext,
            IRoutePlanningService service,
            CancellationToken ct) =>
        {
            var cid = ResolveStrictCid(0, companyId, companyIdHeader, tenantContext);
            if (cid <= 0) return Results.BadRequest(new { error = "Empresa requerida." });
            var actor = !string.IsNullOrWhiteSpace(user) ? user : (tenantContext.CurrentUser ?? "SYSTEM");
            var res = await service.DeleteClientRouteDistributorRateLegacyAsync(cid, tariffId, distributorRateId, actor, ct);
            return res.IsSuccess ? Results.Ok(new { message = res.Value }) : Results.BadRequest(new { error = res.Error });
        }).WithName("RoutePlanning_DeleteClientRouteDistributorRateLegacy");
    }

    private static int ResolveStrictCid(
        int bodyCompanyId, int? queryCompanyId, int? headerCompanyId, ITenantContext tenantContext)
    {
        if (bodyCompanyId > 0) return bodyCompanyId;
        if (queryCompanyId is > 0) return queryCompanyId.Value;
        if (headerCompanyId is > 0) return headerCompanyId.Value;
        return tenantContext.CurrentCompanyId > 0 ? tenantContext.CurrentCompanyId : 0;
    }
}
