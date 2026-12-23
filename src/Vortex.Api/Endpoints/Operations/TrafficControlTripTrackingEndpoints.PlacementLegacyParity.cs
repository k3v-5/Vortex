using System.Threading;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Routing;
using Vortex.Application.Dtos;
using Vortex.Application.Features.TrafficControlAndTripTracking.Services;
using Vortex.Application.Tenancy;

namespace Vortex.Api.Endpoints.Operations;

public static partial class TrafficControlTripTrackingEndpoints
{
    private static void MapPlacementLegacyParity(RouteGroupBuilder group)
    {
        group.MapGet("/placements/legacy/lookups", async (
            [FromQuery] int? customerId,
            [FromQuery] int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? companyIdHeader,
            ITenantContext tenantContext, ITrafficControlAndTripTrackingService service, CancellationToken ct) =>
        {
            var cid = ResolveStrictTrafficCompanyId(companyId, companyIdHeader, null, tenantContext);
            if (cid <= 0) return Results.BadRequest(new { error = "Empresa requerida." });
            var res = await service.GetPlacementLookupsLegacyAsync(cid, customerId, ct);
            return res.IsSuccess ? Results.Ok(res.Value) : Results.BadRequest(new { error = res.Error });
        }).WithName("TrafficControl_GetPlacementLookupsLegacy");

        group.MapGet("/placements/legacy/find-unit", async (
            [FromQuery] string economicNumber,
            [FromQuery] int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? companyIdHeader,
            ITenantContext tenantContext, ITrafficControlAndTripTrackingService service, CancellationToken ct) =>
        {
            var cid = ResolveStrictTrafficCompanyId(companyId, companyIdHeader, null, tenantContext);
            if (cid <= 0) return Results.BadRequest(new { error = "Empresa requerida." });
            var res = await service.FindUnitForPlacementLegacyAsync(cid, economicNumber, ct);
            return res.IsSuccess ? Results.Ok(res.Value) : Results.BadRequest(new { error = res.Error });
        }).WithName("TrafficControl_FindUnitForPlacementLegacy");

        group.MapGet("/placements/legacy/calculate-tariff", async (
            [FromQuery] int customerId,
            [FromQuery] int destinationId,
            [FromQuery] int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? companyIdHeader,
            ITenantContext tenantContext, ITrafficControlAndTripTrackingService service, CancellationToken ct) =>
        {
            var cid = ResolveStrictTrafficCompanyId(companyId, companyIdHeader, null, tenantContext);
            if (cid <= 0) return Results.BadRequest(new { error = "Empresa requerida." });
            var res = await service.CalculatePlacementTariffLegacyAsync(cid, customerId, destinationId, ct);
            return res.IsSuccess ? Results.Ok(new { tariffAmount = res.Value }) : Results.BadRequest(new { error = res.Error });
        }).WithName("TrafficControl_CalculatePlacementTariffLegacy");

        group.MapGet("/placements/legacy/{id:int}", async (
            int id,
            [FromQuery] int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? companyIdHeader,
            ITenantContext tenantContext, ITrafficControlAndTripTrackingService service, CancellationToken ct) =>
        {
            var cid = ResolveStrictTrafficCompanyId(companyId, companyIdHeader, null, tenantContext);
            if (cid <= 0) return Results.BadRequest(new { error = "Empresa requerida." });
            var res = await service.GetPlacementLegacyByIdAsync(cid, id, ct);
            return res.IsSuccess ? Results.Ok(res.Value) : Results.BadRequest(new { error = res.Error });
        }).WithName("TrafficControl_GetPlacementLegacyById");

        group.MapPost("/placements/legacy", async (
            [FromQuery] int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? companyIdHeader,
            [FromBody] SaveEquipmentPlacementLegacyRequest request,
            ITenantContext tenantContext, ITrafficControlAndTripTrackingService service, CancellationToken ct) =>
        {
            var cid = ResolveStrictTrafficCompanyId(companyId, companyIdHeader, request.CompanyId, tenantContext);
            if (cid <= 0) return Results.BadRequest(new { error = "Empresa requerida." });
            var actor = tenantContext.CurrentUser ?? request.User ?? "SYSTEM";
            var res = await service.SavePlacementLegacyAsync(cid, request, actor, ct);
            return res.IsSuccess ? Results.Ok(res.Value) : Results.BadRequest(new { error = res.Error });
        }).WithName("TrafficControl_SavePlacementLegacy");

        group.MapDelete("/placements/legacy/{id:int}", async (
            int id,
            [FromQuery] int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? companyIdHeader,
            ITenantContext tenantContext, ITrafficControlAndTripTrackingService service, CancellationToken ct) =>
        {
            var cid = ResolveStrictTrafficCompanyId(companyId, companyIdHeader, null, tenantContext);
            if (cid <= 0) return Results.BadRequest(new { error = "Empresa requerida." });
            var actor = tenantContext.CurrentUser ?? "SYSTEM";
            var res = await service.DeletePlacementLegacyAsync(cid, id, actor, ct);
            return res.IsSuccess ? Results.Ok(new { message = res.Value }) : Results.BadRequest(new { error = res.Error });
        }).WithName("TrafficControl_DeletePlacementLegacy");
    }

    private static int ResolveStrictTrafficCompanyId(
        int? queryCompanyId, int? headerCompanyId, int? bodyCompanyId, ITenantContext ctx)
    {
        if (queryCompanyId.HasValue && queryCompanyId.Value > 0) return queryCompanyId.Value;
        if (headerCompanyId.HasValue && headerCompanyId.Value > 0) return headerCompanyId.Value;
        if (bodyCompanyId.HasValue && bodyCompanyId.Value > 0) return bodyCompanyId.Value;
        return ctx.CurrentCompanyId > 0 ? ctx.CurrentCompanyId : 0;
    }
}
