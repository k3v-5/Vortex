using System;
using System.Threading;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Routing;
using Vortex.Api.Extensions;
using Vortex.Application.Interfaces;
using Vortex.Application.Tenancy;

namespace Vortex.Api.Endpoints.Settlement;

public static partial class TripAdvanceEndpoints
{
    private static void MapD01198AdvancesReportLegacyParity(RouteGroupBuilder group)
    {
        // L1075 brwReporteDeAnticipos.aspx
        group.MapGet("/legacy/advances-report", async (
            [FromQuery] DateTime? startDateUtc,
            [FromQuery] DateTime? endDateUtc,
            [FromQuery] string? status,
            [FromQuery] string? operatorName,
            [FromQuery] string? createdByUser,
            [FromQuery] int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? headerCompanyId,
            ITenantContext tenantContext,
            ITripAdvanceService service,
            CancellationToken ct) =>
        {
            var cid = EndpointTenantResolver.ResolveStrictCompanyId(companyId, headerCompanyId, null, tenantContext);
            var res = await service.QueryTripAdvancesReportLegacyAsync(
                cid,
                startDateUtc,
                endDateUtc,
                status,
                operatorName,
                createdByUser,
                ct);
            return res.IsSuccess ? Results.Ok(res.Value) : EndpointTenantResolver.MapFailure(res);
        }).RequireAuthorization().WithName("TripAdvance_AdvancesReportD01198");
    }
}
