using System;
using System.Threading;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Routing;
using Vortex.Api.Extensions;
using Vortex.Application.Interfaces;
using Vortex.Application.Tenancy;

namespace Vortex.Api.Endpoints.Operations;

public static partial class FuelAndDieselEndpoints
{
    private static void MapD01194DieselReportLegacyParity(RouteGroupBuilder group)
    {
        // L1048 brwReporteCargasDiesel.aspx
        group.MapGet("/legacy/diesel-charges-report", async (
            [FromQuery] DateTime? startDateUtc,
            [FromQuery] DateTime? endDateUtc,
            [FromQuery] string? tripFolio,
            [FromQuery] string? driverName,
            [FromQuery] string? unitCode,
            [FromQuery] string? stationName,
            [FromQuery] int? chargeId,
            [FromQuery] int? settledMode,
            [FromQuery] decimal? minLiters,
            [FromQuery] int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? headerCompanyId,
            ITenantContext tenantContext,
            IFuelAndDieselService service,
            CancellationToken ct) =>
        {
            var resolvedCompanyId = EndpointTenantResolver.ResolveStrictCompanyId(companyId, headerCompanyId, null, tenantContext);
            var res = await service.QueryDieselFuelChargesReportLegacyAsync(
                resolvedCompanyId,
                startDateUtc,
                endDateUtc,
                tripFolio,
                driverName,
                unitCode,
                stationName,
                chargeId,
                settledMode,
                minLiters,
                ct);
            return res.IsSuccess ? Results.Ok(res.Value) : EndpointTenantResolver.MapFailure(res);
        }).RequireAuthorization().WithName("FuelAndDiesel_DieselChargesReportD01194");
    }
}
