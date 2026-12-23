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
    private static void MapD01199PettyCashClearanceReportLegacyParity(RouteGroupBuilder group)
    {
        // L1076 brwReporteDeComprobacionCajaChica.aspx
        group.MapGet("/legacy/petty-cash-clearance-report", async (
            [FromQuery] string? applicantName,
            [FromQuery] string? conceptName,
            [FromQuery] string? voucherType,
            [FromQuery] DateTime? startDateUtc,
            [FromQuery] DateTime? endDateUtc,
            [FromQuery] int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? headerCompanyId,
            ITenantContext tenantContext,
            ITreasuryService service,
            CancellationToken ct) =>
        {
            var cid = EndpointTenantResolver.ResolveStrictCompanyId(companyId, headerCompanyId, null, tenantContext);
            var res = await service.QueryPettyCashClearanceReportLegacyAsync(
                cid,
                applicantName,
                conceptName,
                voucherType,
                startDateUtc,
                endDateUtc,
                ct);
            return res.IsSuccess ? Results.Ok(res.Value) : EndpointTenantResolver.MapFailure(res);
        }).RequireAuthorization().WithName("Treasury_PettyCashClearanceReportD01199");
    }
}
