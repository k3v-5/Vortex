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
    public static RouteGroupBuilder MapSubLotD01192PaymentReportsLegacyParity(this RouteGroupBuilder group)
    {
        // L1034 brwReporteAplicacionCobranza.aspx
        group.MapGet("/legacy/collection-applications-report", async (
            [FromQuery] DateTime? startDateUtc,
            [FromQuery] DateTime? endDateUtc,
            [FromQuery] int? clientId,
            [FromQuery] string? bankName,
            [FromQuery] string? invoiceFolio,
            [FromQuery] string? paymentFolio,
            [FromQuery] string? clientName,
            [FromQuery] int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? headerCompanyId,
            ITenantContext tenantContext,
            ICustomerPaymentApplicationService service,
            CancellationToken ct) =>
        {
            var resolvedCompanyId = EndpointTenantResolver.ResolveStrictCompanyId(companyId, headerCompanyId, null, tenantContext);
            var res = await service.QueryCollectionApplicationsReportLegacyAsync(
                resolvedCompanyId,
                startDateUtc,
                endDateUtc,
                clientId,
                bankName,
                invoiceFolio,
                paymentFolio,
                clientName,
                ct);
            return res.IsSuccess ? Results.Ok(res.Value) : EndpointTenantResolver.MapFailure(res);
        }).RequireAuthorization().WithName("CustomerPayment_CollectionApplicationsReportD01192");

        // L1035 brwReporteAplicacionPagos.aspx
        group.MapGet("/legacy/payment-applications-report", async (
            [FromQuery] DateTime? startDateUtc,
            [FromQuery] DateTime? endDateUtc,
            [FromQuery] int? clientId,
            [FromQuery] string? invoiceFolio,
            [FromQuery] int? depositId,
            [FromQuery] string? bankAccount,
            [FromQuery] string? fiscalUuid,
            [FromQuery] int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? headerCompanyId,
            ITenantContext tenantContext,
            ICustomerPaymentApplicationService service,
            CancellationToken ct) =>
        {
            var resolvedCompanyId = EndpointTenantResolver.ResolveStrictCompanyId(companyId, headerCompanyId, null, tenantContext);
            var res = await service.QueryPaymentApplicationsReportLegacyAsync(
                resolvedCompanyId,
                startDateUtc,
                endDateUtc,
                clientId,
                invoiceFolio,
                depositId,
                bankAccount,
                fiscalUuid,
                ct);
            return res.IsSuccess ? Results.Ok(res.Value) : EndpointTenantResolver.MapFailure(res);
        }).RequireAuthorization().WithName("CustomerPayment_PaymentApplicationsReportD01192");

        return group;
    }
}
