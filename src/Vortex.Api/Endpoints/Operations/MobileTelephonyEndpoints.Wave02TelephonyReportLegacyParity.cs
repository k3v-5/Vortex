using System.Threading;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Routing;
using Vortex.Api.Extensions;
using Vortex.Application.Interfaces;
using Vortex.Application.Tenancy;

namespace Vortex.Api.Endpoints.Operations;

public static partial class MobileTelephonyEndpoints
{
    private static void MapWave02TelephonyReportLegacyParity(RouteGroupBuilder group)
    {
        group.MapGet("/legacy/telephony-report", async (
            [FromQuery] string? employeeSearch,
            [FromQuery] string? phoneNumber,
            [FromQuery] string? accountNumber,
            [FromQuery] bool? parentAccountOnly,
            [FromQuery] string? status,
            [FromQuery] int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? headerCompanyId,
            ITenantContext tenantContext,
            IMobileTelephonyService service,
            CancellationToken ct) =>
        {
            var cid = EndpointTenantResolver.ResolveStrictCompanyId(companyId, headerCompanyId, null, tenantContext);
            var res = await service.QueryTelephonyReportWave02Async(cid, employeeSearch, phoneNumber, accountNumber, parentAccountOnly, status, ct);
            return res.IsSuccess ? Results.Ok(res.Value) : EndpointTenantResolver.MapFailure(res);
        }).RequireAuthorization().WithName("MobileTelephony_TelephonyReportWave02");
    }
}
