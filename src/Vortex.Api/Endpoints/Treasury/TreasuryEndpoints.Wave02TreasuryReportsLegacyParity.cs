using System;
using System.Threading;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Routing;
using Vortex.Api.Extensions;
using Vortex.Application.Features.Treasury.Services;
using Vortex.Application.Tenancy;

namespace Vortex.Api.Endpoints.Treasury;

public static partial class TreasuryEndpoints
{
    private static void MapWave02TreasuryReportsLegacyParity(RouteGroupBuilder group)
    {
        group.MapGet("/legacy/remittance-report", async (
            [FromQuery] DateTime? startDateUtc,
            [FromQuery] DateTime? endDateUtc,
            [FromQuery] string? category,
            [FromQuery] string? referenceSearch,
            [FromQuery] int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? headerCompanyId,
            ITenantContext tenantContext,
            ITreasuryService service,
            CancellationToken ct) =>
        {
            var cid = EndpointTenantResolver.ResolveStrictCompanyId(companyId, headerCompanyId, null, tenantContext);
            var res = await service.QueryRemittanceReportWave02Async(cid, startDateUtc, endDateUtc, category, referenceSearch, ct);
            return res.IsSuccess ? Results.Ok(res.Value) : EndpointTenantResolver.MapFailure(res);
        }).RequireAuthorization().WithName("Treasury_RemittanceReportWave02");

        group.MapGet("/legacy/overdue-collected-balance-report", async (
            [FromQuery] DateTime? cutoffDateUtc,
            [FromQuery] int? intervalDays,
            [FromQuery] string? customerSearch,
            [FromQuery] bool? includeDetail,
            [FromQuery] int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? headerCompanyId,
            ITenantContext tenantContext,
            ITreasuryService service,
            CancellationToken ct) =>
        {
            var cid = EndpointTenantResolver.ResolveStrictCompanyId(companyId, headerCompanyId, null, tenantContext);
            var res = await service.QueryOverdueCollectedBalanceWave02Async(cid, cutoffDateUtc, intervalDays ?? 30, customerSearch, includeDetail ?? true, ct);
            return res.IsSuccess ? Results.Ok(res.Value) : EndpointTenantResolver.MapFailure(res);
        }).RequireAuthorization().WithName("Treasury_OverdueCollectedBalanceReportWave02");
    }
}
