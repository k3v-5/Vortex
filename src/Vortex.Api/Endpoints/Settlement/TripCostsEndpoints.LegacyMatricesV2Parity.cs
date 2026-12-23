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
    private static void MapLegacyMatricesV2ParityEndpoints(RouteGroupBuilder tripCostsGroup)
    {
        tripCostsGroup.MapGet("/matrices/legacy/v2/latest", async (
            [FromQuery] int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? companyIdHeader,
            ITenantContext tenantContext,
            ITripProfitabilityService service,
            CancellationToken ct) =>
        {
            var cid = ResolveStrictTripCostCompanyId(companyId, companyIdHeader, null, tenantContext);
            if (cid <= 0) return Results.BadRequest(new { error = "Empresa requerida." });

            var result = await service.GetTop1TripCostMatrixV2LegacyAsync(cid, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(new { error = result.Error });
        }).WithName("TripCosts_GetTop1MatrixV2Legacy");

        tripCostsGroup.MapGet("/matrices/legacy/v2", async (
            [FromQuery] int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? companyIdHeader,
            ITenantContext tenantContext,
            ITripProfitabilityService service,
            CancellationToken ct) =>
        {
            var cid = ResolveStrictTripCostCompanyId(companyId, companyIdHeader, null, tenantContext);
            if (cid <= 0) return Results.BadRequest(new { error = "Empresa requerida." });

            var result = await service.ListTripCostMatricesV2LegacyAsync(cid, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(new { error = result.Error });
        }).WithName("TripCosts_ListMatricesV2Legacy");

        tripCostsGroup.MapGet("/matrices/legacy/v2/{id:int}", async (
            int id,
            [FromQuery] int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? companyIdHeader,
            ITenantContext tenantContext,
            ITripProfitabilityService service,
            CancellationToken ct) =>
        {
            var cid = ResolveStrictTripCostCompanyId(companyId, companyIdHeader, null, tenantContext);
            if (cid <= 0) return Results.BadRequest(new { error = "Empresa requerida." });

            var result = await service.GetTripCostMatrixV2ByIdLegacyAsync(cid, id, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(new { error = result.Error });
        }).WithName("TripCosts_GetMatrixV2ByIdLegacy");

        tripCostsGroup.MapPost("/matrices/legacy/v2", async (
            [FromQuery] int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? companyIdHeader,
            [FromBody] SaveTripCostMatrixV2LegacyRequest request,
            ITenantContext tenantContext,
            ITripProfitabilityService service,
            CancellationToken ct) =>
        {
            var cid = ResolveStrictTripCostCompanyId(companyId, companyIdHeader, request.CompanyId, tenantContext);
            if (cid <= 0) return Results.BadRequest(new { error = "Empresa requerida." });

            var actor = tenantContext.CurrentUser ?? request.User ?? "SYSTEM";
            var result = await service.SaveTripCostMatrixV2LegacyAsync(cid, request, actor, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(new { error = result.Error });
        }).WithName("TripCosts_SaveMatrixV2Legacy");

        tripCostsGroup.MapDelete("/matrices/legacy/v2/{id:int}", async (
            int id,
            [FromQuery] int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? companyIdHeader,
            ITenantContext tenantContext,
            ITripProfitabilityService service,
            CancellationToken ct) =>
        {
            var cid = ResolveStrictTripCostCompanyId(companyId, companyIdHeader, null, tenantContext);
            if (cid <= 0) return Results.BadRequest(new { error = "Empresa requerida." });

            var actor = tenantContext.CurrentUser ?? "SYSTEM";
            var result = await service.DeleteTripCostMatrixV2LegacyAsync(cid, id, actor, ct);
            return result.IsSuccess ? Results.Ok(new { message = result.Value }) : Results.BadRequest(new { error = result.Error });
        }).WithName("TripCosts_DeleteMatrixV2Legacy");
    }
}
