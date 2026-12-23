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

public static partial class TripCashAdvancesEndpoints
{
    private static void MapD01191TravelAdvancesReportLegacyParity(RouteGroupBuilder tripAdvancesGroup)
    {
        tripAdvancesGroup.MapGet("/legacy/travel-advances-report", async (
            int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? headerCompanyId,
            DateTime? startDateUtc,
            DateTime? endDateUtc,
            string? operatorSearch,
            string? status,
            ITenantContext tenantContext,
            ITripCashAdvanceService service,
            CancellationToken ct) =>
        {
            var cid = EndpointTenantResolver.ResolveStrictCompanyId(companyId, headerCompanyId, null, tenantContext);
            var res = await service.QueryTravelExpenseAdvancesReportLegacyAsync(cid, startDateUtc, endDateUtc, operatorSearch, status, ct);
            return res.IsSuccess ? Results.Ok(res.Value) : EndpointTenantResolver.MapFailure(res);
        }).RequireAuthorization().WithName("TripAdvances_D01191TravelAdvancesReportLegacy");
    }
}
