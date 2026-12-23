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
    private static void MapTripCostParametersLegacyParity(RouteGroupBuilder tripCostsGroup)
    {
        tripCostsGroup.MapGet("/legacy/cost-parameters", async (
            [FromQuery] int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? companyIdHeader,
            ITenantContext tenantContext,
            ITripProfitabilityService service,
            CancellationToken ct) =>
        {
            var cid = ResolveStrictTripCostCompanyId(companyId, companyIdHeader, null, tenantContext);
            if (cid <= 0) return Results.BadRequest(new { error = "Empresa requerida." });

            var result = await service.GetTripCostParametersLegacyAsync(cid, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(new { error = result.Error });
        }).WithName("TripCosts_GetCostParametersLegacy");

        tripCostsGroup.MapPost("/legacy/cost-parameters", async (
            [FromQuery] int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? companyIdHeader,
            [FromBody] SaveTripCostParametersLegacyRequest request,
            ITenantContext tenantContext,
            ITripProfitabilityService service,
            CancellationToken ct) =>
        {
            var cid = ResolveStrictTripCostCompanyId(companyId, companyIdHeader, request.CompanyId, tenantContext);
            if (cid <= 0) return Results.BadRequest(new { error = "Empresa requerida." });

            var actor = !string.IsNullOrWhiteSpace(tenantContext.CurrentUser) ? tenantContext.CurrentUser : "SYSTEM";
            var result = await service.SaveTripCostParametersLegacyAsync(cid, request with { CompanyId = cid }, actor, ct);
            return result.IsSuccess
                ? Results.Ok(new { message = result.Value.Message, data = result.Value.Data })
                : Results.BadRequest(new { error = result.Error });
        }).WithName("TripCosts_SaveCostParametersLegacy");
    }
}
