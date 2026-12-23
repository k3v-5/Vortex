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
    private static void MapWave01ApConfirmationReportLegacyParity(RouteGroupBuilder group)
    {
        // L1128 brwReportePagosComprasConfirmacion.aspx
        group.MapGet("/legacy/ap-payment-confirmations-report", async (
            [FromQuery] DateTime? startDateUtc,
            [FromQuery] DateTime? endDateUtc,
            [FromQuery] int? confirmationId,
            [FromQuery] string? vendorName,
            [FromQuery] string? paymentReference,
            [FromQuery] int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? headerCompanyId,
            ITenantContext tenantContext,
            IVendorAccountsPayableMatchingService service,
            CancellationToken ct) =>
        {
            var cid = EndpointTenantResolver.ResolveStrictCompanyId(companyId, headerCompanyId, null, tenantContext);
            var res = await service.QueryApPaymentConfirmationsReportLegacyAsync(cid, startDateUtc, endDateUtc, confirmationId, vendorName, paymentReference, ct);
            return res.IsSuccess ? Results.Ok(res.Value) : EndpointTenantResolver.MapFailure(res);
        }).RequireAuthorization().WithName("VendorPayable_ApConfirmationsReportWave01");
    }
}
