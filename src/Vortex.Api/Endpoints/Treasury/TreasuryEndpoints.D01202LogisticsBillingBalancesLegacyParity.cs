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
    private static void MapD01202LogisticsBillingBalancesLegacyParity(RouteGroupBuilder group)
    {
        // L1094 brwReporteFacturacionSaldoLogistica.aspx
        group.MapGet("/legacy/logistics-billing-balances-report", async (
            [FromQuery] int? clientId,
            [FromQuery] DateTime? startDateUtc,
            [FromQuery] DateTime? endDateUtc,
            [FromQuery] int? balanceFilterMode,
            [FromQuery] string? alias,
            [FromQuery] int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? headerCompanyId,
            ITenantContext tenantContext,
            ITreasuryService service,
            CancellationToken ct) =>
        {
            var cid = EndpointTenantResolver.ResolveStrictCompanyId(companyId, headerCompanyId, null, tenantContext);
            var res = await service.QueryLogisticsBillingBalancesReportLegacyAsync(
                cid,
                clientId,
                startDateUtc,
                endDateUtc,
                balanceFilterMode ?? 0,
                alias,
                ct);
            return res.IsSuccess ? Results.Ok(res.Value) : EndpointTenantResolver.MapFailure(res);
        }).RequireAuthorization().WithName("Treasury_LogisticsBillingBalancesReportD01202");
    }
}
