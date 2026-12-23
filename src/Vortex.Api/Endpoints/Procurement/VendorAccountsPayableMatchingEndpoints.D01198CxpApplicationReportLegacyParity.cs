using System;
using System.Threading;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Routing;
using Vortex.Api.Extensions;
using Vortex.Application.Features.VendorAccountsPayableMatching.Services;
using Vortex.Application.Tenancy;

namespace Vortex.Api.Endpoints.Procurement;

public static partial class VendorAccountsPayableMatchingEndpoints
{
    private static void MapD01198CxpApplicationReportLegacyParity(RouteGroupBuilder group)
    {
        // L1074 brwReporteCXPAplicacion.aspx
        group.MapGet("/legacy/cxp-application-report", async (
            [FromQuery] int? bankLayoutOrVoucherId,
            [FromQuery] int? beneficiaryId,
            [FromQuery] DateTime? startDateUtc,
            [FromQuery] DateTime? endDateUtc,
            [FromQuery] int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? headerCompanyId,
            ITenantContext tenantContext,
            IVendorAccountsPayableMatchingService service,
            CancellationToken ct) =>
        {
            var cid = EndpointTenantResolver.ResolveStrictCompanyId(companyId, headerCompanyId, null, tenantContext);
            var res = await service.QueryCxpPaymentApplicationsReportLegacyAsync(
                cid,
                bankLayoutOrVoucherId,
                beneficiaryId,
                startDateUtc,
                endDateUtc,
                ct);
            return res.IsSuccess ? Results.Ok(res.Value) : EndpointTenantResolver.MapFailure(res);
        }).RequireAuthorization().WithName("VendorPayable_CxpApplicationReportD01198");
    }
}
