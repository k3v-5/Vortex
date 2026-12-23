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
    private static void MapD01201BillingBalancesReportLegacyParity(RouteGroupBuilder group)
    {
        // L1091-L1093 brwReporteFacturacionSaldo[_v2 / DetalleAbono].aspx
        group.MapGet("/legacy/billing-balances-report/series", async (
            [FromQuery] int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? headerCompanyId,
            ITenantContext tenantContext,
            ITreasuryService service,
            CancellationToken ct) =>
        {
            var cid = EndpointTenantResolver.ResolveStrictCompanyId(companyId, headerCompanyId, null, tenantContext);
            var res = await service.GetBillingSeriesOptionsLegacyAsync(cid, ct);
            return res.IsSuccess ? Results.Ok(res.Value) : EndpointTenantResolver.MapFailure(res);
        }).RequireAuthorization().WithName("Treasury_BillingSeriesOptionsD01201");

        group.MapGet("/legacy/billing-balances-report", async (
            [FromQuery] int? customerId,
            [FromQuery] string? customerNameFilter,
            [FromQuery] DateTime? startDateUtc,
            [FromQuery] DateTime? endDateUtc,
            [FromQuery] int? balanceFilterMode,
            [FromQuery] string? alias,
            [FromQuery] string? serie,
            [FromQuery] bool? includeInTransit,
            [FromQuery] bool? contraReceiptFilter,
            [FromQuery] bool? includeCreditNotes,
            [FromQuery] bool? includeCancelled,
            [FromQuery] DateTime? paymentStartDateUtc,
            [FromQuery] DateTime? paymentEndDateUtc,
            [FromQuery] int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? headerCompanyId,
            ITenantContext tenantContext,
            ITreasuryService service,
            CancellationToken ct) =>
        {
            var cid = EndpointTenantResolver.ResolveStrictCompanyId(companyId, headerCompanyId, null, tenantContext);
            var res = await service.QueryBillingBalancesReportLegacyAsync(
                cid,
                customerId,
                customerNameFilter,
                startDateUtc,
                endDateUtc,
                balanceFilterMode ?? 0,
                alias,
                serie,
                includeInTransit ?? false,
                contraReceiptFilter,
                includeCreditNotes ?? false,
                includeCancelled ?? false,
                paymentStartDateUtc,
                paymentEndDateUtc,
                ct);
            return res.IsSuccess ? Results.Ok(res.Value) : EndpointTenantResolver.MapFailure(res);
        }).RequireAuthorization().WithName("Treasury_BillingBalancesReportD01201");
    }
}
