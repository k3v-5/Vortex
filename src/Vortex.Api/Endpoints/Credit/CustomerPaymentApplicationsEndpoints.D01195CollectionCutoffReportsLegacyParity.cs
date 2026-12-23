using System;
using System.Threading;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Routing;
using Vortex.Api.Extensions;
using Vortex.Application.Services;
using Vortex.Application.Tenancy;

namespace Vortex.Api.Endpoints.Credit;

public static partial class CustomerPaymentApplicationsEndpoints
{
    public static RouteGroupBuilder MapSubLotD01195CollectionCutoffReportsLegacyParity(this RouteGroupBuilder group)
    {
        // L1054 brwReporteCobranzaCorteMensual.aspx
        group.MapGet("/legacy/collection-monthly-cutoff", async (
            [FromQuery] DateTime? startDateUtc,
            [FromQuery] DateTime? endDateUtc,
            [FromQuery] int? clientId,
            [FromQuery] string? clientName,
            [FromQuery] string? bankName,
            [FromQuery] int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? headerCompanyId,
            ITenantContext tenantContext,
            ICustomerPaymentApplicationService service,
            CancellationToken ct) =>
        {
            var resolvedCompanyId = EndpointTenantResolver.ResolveStrictCompanyId(companyId, headerCompanyId, null, tenantContext);
            var res = await service.QueryCollectionMonthlyCutoffReportLegacyAsync(
                resolvedCompanyId,
                startDateUtc,
                endDateUtc,
                clientId,
                clientName,
                bankName,
                ct);
            return res.IsSuccess ? Results.Ok(res.Value) : EndpointTenantResolver.MapFailure(res);
        }).RequireAuthorization().WithName("CustomerPayment_CollectionMonthlyCutoffD01195");

        // L1055 brwReporteCobranzaCorteSemanal.aspx
        group.MapGet("/legacy/collection-weekly-cutoff", async (
            [FromQuery] DateTime? startDateUtc,
            [FromQuery] DateTime? endDateUtc,
            [FromQuery] int? clientId,
            [FromQuery] string? clientName,
            [FromQuery] int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? headerCompanyId,
            ITenantContext tenantContext,
            ICustomerPaymentApplicationService service,
            CancellationToken ct) =>
        {
            var resolvedCompanyId = EndpointTenantResolver.ResolveStrictCompanyId(companyId, headerCompanyId, null, tenantContext);
            var res = await service.QueryCollectionWeeklyCutoffReportLegacyAsync(
                resolvedCompanyId,
                startDateUtc,
                endDateUtc,
                clientId,
                clientName,
                ct);
            return res.IsSuccess ? Results.Ok(res.Value) : EndpointTenantResolver.MapFailure(res);
        }).RequireAuthorization().WithName("CustomerPayment_CollectionWeeklyCutoffD01195");

        return group;
    }
}
