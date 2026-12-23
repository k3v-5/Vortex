using System;
using System.Threading;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Routing;
using Vortex.Api.Extensions;
using Vortex.Application.Interfaces;
using Vortex.Application.Tenancy;

namespace Vortex.Api.Endpoints.Billing;

public static partial class BillingCfdiEndpoints
{
    private static void MapD01195StampedCfdisReportLegacyParity(RouteGroupBuilder group)
    {
        // L1053 brwReporteCFDISTimbrado.aspx
        group.MapGet("/legacy/stamped-cfdis-report", async (
            [FromQuery] DateTime? startDateUtc,
            [FromQuery] DateTime? endDateUtc,
            [FromQuery] string? folio,
            [FromQuery] string? serie,
            [FromQuery] string? tipoComprobante,
            [FromQuery] string? uuid,
            [FromQuery] string? rfcReceptor,
            [FromQuery] string? nombreReceptor,
            [FromQuery] string? estatus,
            [FromQuery] int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? headerCompanyId,
            ITenantContext tenantContext,
            IBillingAndCfdiService service,
            CancellationToken ct) =>
        {
            var resolvedCompanyId = EndpointTenantResolver.ResolveStrictCompanyId(companyId, headerCompanyId, null, tenantContext);
            var res = await service.QueryStampedCfdisReportLegacyAsync(
                resolvedCompanyId,
                startDateUtc,
                endDateUtc,
                folio,
                serie,
                tipoComprobante,
                uuid,
                rfcReceptor,
                nombreReceptor,
                estatus,
                ct);
            return res.IsSuccess ? Results.Ok(res.Value) : EndpointTenantResolver.MapFailure(res);
        }).RequireAuthorization().WithName("BillingCfdi_StampedCfdisReportD01195");
    }
}
