using System;
using System.Threading;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Routing;
using Vortex.Api.Extensions;
using Vortex.Application.Features.FreightBilling.Interfaces;
using Vortex.Application.Tenancy;

namespace Vortex.Api.Endpoints.Billing;

public static partial class FreightBillingEndpoints
{
    private static void MapD01198ContraReceiptInvoiceReportLegacyParity(RouteGroupBuilder group)
    {
        // L1070 brwReporteContraReciboFactura.aspx
        group.MapGet("/legacy/contra-receipt-invoices-report", async (
            [FromQuery] string? beneficiaryName,
            [FromQuery] string? contraReceiptFolio,
            [FromQuery] DateTime? startDateUtc,
            [FromQuery] DateTime? endDateUtc,
            [FromQuery] int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? headerCompanyId,
            ITenantContext tenantContext,
            IFreightBillingService service,
            CancellationToken ct) =>
        {
            var cid = EndpointTenantResolver.ResolveStrictCompanyId(companyId, headerCompanyId, null, tenantContext);
            var res = await service.QueryContraReceiptInvoicesReportLegacyAsync(
                cid,
                beneficiaryName,
                contraReceiptFolio,
                startDateUtc,
                endDateUtc,
                ct);
            return res.IsSuccess ? Results.Ok(res.Value) : EndpointTenantResolver.MapFailure(res);
        }).RequireAuthorization().WithName("FreightBilling_ContraReceiptInvoicesReportD01198");
    }
}
