using System.Threading;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Routing;
using Vortex.Application.Dtos;
using Vortex.Application.Interfaces;
using Vortex.Application.Tenancy;

namespace Vortex.Api.Endpoints.Settlement;

public static partial class TripCostsEndpoints
{
    private static void MapLegacyMatricesParityEndpoints(RouteGroupBuilder tripCostsGroup)
    {
        tripCostsGroup.MapGet("/matrices/legacy/latest", async (
            [FromQuery] int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? companyIdHeader,
            ITenantContext tenantContext,
            ITripProfitabilityService service,
            CancellationToken ct) =>
        {
            var cid = ResolveStrictTripCostCompanyId(companyId, companyIdHeader, null, tenantContext);
            if (cid <= 0)
            {
                return Results.BadRequest(new { error = "Empresa requerida." });
            }

            var result = await service.GetTop1TripCostMatrixLegacyAsync(cid, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(new { error = result.Error });
        }).WithName("TripCosts_GetTop1MatrixLegacy");

        tripCostsGroup.MapGet("/matrices/legacy", async (
            [FromQuery] int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? companyIdHeader,
            ITenantContext tenantContext,
            ITripProfitabilityService service,
            CancellationToken ct) =>
        {
            var cid = ResolveStrictTripCostCompanyId(companyId, companyIdHeader, null, tenantContext);
            if (cid <= 0)
            {
                return Results.BadRequest(new { error = "Empresa requerida." });
            }

            var result = await service.ListTripCostMatricesLegacyAsync(cid, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(new { error = result.Error });
        }).WithName("TripCosts_ListMatricesLegacy");

        tripCostsGroup.MapPost("/matrices/legacy", async (
            [FromQuery] int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? companyIdHeader,
            [FromBody] SaveTripCostMatrixLegacyRequest request,
            ITenantContext tenantContext,
            ITripProfitabilityService service,
            CancellationToken ct) =>
        {
            var cid = ResolveStrictTripCostCompanyId(companyId, companyIdHeader, request.CompanyId, tenantContext);
            if (cid <= 0)
            {
                return Results.BadRequest(new { error = "Empresa requerida." });
            }

            var actor = tenantContext.CurrentUser ?? request.User ?? "SYSTEM";
            var result = await service.SaveTripCostMatrixLegacyAsync(cid, request, actor, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(new { error = result.Error });
        }).WithName("TripCosts_SaveMatrixLegacy");

        tripCostsGroup.MapDelete("/matrices/legacy/{id:int}", async (
            int id,
            [FromQuery] int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? companyIdHeader,
            ITenantContext tenantContext,
            ITripProfitabilityService service,
            CancellationToken ct) =>
        {
            var cid = ResolveStrictTripCostCompanyId(companyId, companyIdHeader, null, tenantContext);
            if (cid <= 0)
            {
                return Results.BadRequest(new { error = "Empresa requerida." });
            }

            var actor = tenantContext.CurrentUser ?? "SYSTEM";
            var result = await service.DeleteTripCostMatrixLegacyAsync(cid, id, actor, ct);
            return result.IsSuccess ? Results.Ok(new { message = result.Value }) : Results.BadRequest(new { error = result.Error });
        }).WithName("TripCosts_DeleteMatrixLegacy");

        MapLegacyMatricesV2ParityEndpoints(tripCostsGroup);
        MapTripCostParametersLegacyParity(tripCostsGroup);
    }

    private static int ResolveStrictTripCostCompanyId(
        int? queryCompanyId, int? headerCompanyId, int? bodyCompanyId, ITenantContext ctx)
    {
        if (queryCompanyId.HasValue && queryCompanyId.Value > 0) return queryCompanyId.Value;
        if (headerCompanyId.HasValue && headerCompanyId.Value > 0) return headerCompanyId.Value;
        if (bodyCompanyId.HasValue && bodyCompanyId.Value > 0) return bodyCompanyId.Value;
        return ctx.CurrentCompanyId > 0 ? ctx.CurrentCompanyId : 0;
    }
}
