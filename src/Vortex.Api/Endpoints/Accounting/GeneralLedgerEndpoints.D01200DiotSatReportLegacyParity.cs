using System.Threading;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Routing;
using Vortex.Api.Extensions;
using Vortex.Application.Features.GeneralLedger;
using Vortex.Application.Tenancy;

namespace Vortex.Api.Endpoints.Accounting;

public static partial class GeneralLedgerEndpoints
{
    private static void MapD01200DiotSatReportLegacyParity(RouteGroupBuilder group)
    {
        // L1083 brwreportediotsat.aspx
        group.MapGet("/legacy/diot-sat-report", async (
            [FromQuery] int? fiscalYear,
            [FromQuery] int? fiscalMonth,
            [FromQuery] string? vendorRfc,
            [FromQuery] string? vendorName,
            [FromQuery] string? thirdPartyType,
            [FromQuery] string? operationType,
            [FromQuery] int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? headerCompanyId,
            ITenantContext tenantContext,
            IGeneralLedgerService service,
            CancellationToken ct) =>
        {
            var cid = EndpointTenantResolver.ResolveStrictCompanyId(companyId, headerCompanyId, null, tenantContext);
            var res = await service.QueryDiotSatReportLegacyAsync(
                cid,
                fiscalYear,
                fiscalMonth,
                vendorRfc,
                vendorName,
                thirdPartyType,
                operationType,
                ct);
            return res.IsSuccess ? Results.Ok(res.Value) : EndpointTenantResolver.MapFailure(res);
        }).RequireAuthorization().WithName("GeneralLedger_DiotSatReportD01200");
    }
}
