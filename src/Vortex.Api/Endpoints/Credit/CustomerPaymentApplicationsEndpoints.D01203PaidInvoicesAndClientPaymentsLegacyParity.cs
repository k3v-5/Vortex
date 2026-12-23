using System;
using System.Threading;
using FluentValidation;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Routing;
using Vortex.Api.Extensions;
using Vortex.Application.Dtos;
using Vortex.Application.Services;
using Vortex.Application.Tenancy;

namespace Vortex.Api.Endpoints.Credit;

public static partial class CustomerPaymentApplicationsEndpoints
{
    public static RouteGroupBuilder MapSubLotD01203PaidInvoicesAndClientPaymentsLegacyParity(this RouteGroupBuilder group)
    {
        // L1100 brwReporteFacturasPagadasComplemento.aspx
        group.MapGet("/legacy/paid-invoices-vs-rep-report", async (
            [FromQuery] int? complementStatusFilter,
            [FromQuery] string? customerSearch,
            [FromQuery] string? serie,
            [FromQuery] string? folio,
            [FromQuery] int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? headerCompanyId,
            ITenantContext tenantContext,
            ICustomerPaymentApplicationService service,
            CancellationToken ct) =>
        {
            var cid = EndpointTenantResolver.ResolveStrictCompanyId(companyId, headerCompanyId, null, tenantContext);
            var res = await service.QueryPaidInvoicesVsRepReportLegacyAsync(
                cid,
                complementStatusFilter ?? -1,
                customerSearch,
                serie,
                folio,
                ct);
            return res.IsSuccess ? Results.Ok(res.Value) : EndpointTenantResolver.MapFailure(res);
        }).RequireAuthorization().WithName("CustomerPayment_PaidInvoicesVsRepReportD01203");

        // L1101 brwReporteFacturasPagosCliente.aspx
        group.MapGet("/legacy/client-payments-rep-report", async (
            [FromQuery] DateTime? startDateUtc,
            [FromQuery] DateTime? endDateUtc,
            [FromQuery] int? statusFilter,
            [FromQuery] int? invoiceId,
            [FromQuery] string? invoiceFolio,
            [FromQuery] int? depositId,
            [FromQuery] string? depositFolio,
            [FromQuery] string? customerName,
            [FromQuery] int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? headerCompanyId,
            ITenantContext tenantContext,
            ICustomerPaymentApplicationService service,
            CancellationToken ct) =>
        {
            var cid = EndpointTenantResolver.ResolveStrictCompanyId(companyId, headerCompanyId, null, tenantContext);
            var res = await service.QueryClientPaymentsRepReportLegacyAsync(
                cid,
                startDateUtc,
                endDateUtc,
                statusFilter ?? 0,
                invoiceId,
                invoiceFolio,
                depositId,
                depositFolio,
                customerName,
                ct);
            return res.IsSuccess ? Results.Ok(res.Value) : EndpointTenantResolver.MapFailure(res);
        }).RequireAuthorization().WithName("CustomerPayment_ClientPaymentsRepReportD01203");

        group.MapPost("/legacy/client-payments-rep-report/cancel", async (
            [FromBody] CancelClientPaymentRepLegacyRequest request,
            [FromQuery] int? companyId,
            [FromQuery] string? user,
            [FromHeader(Name = "X-Company-Id")] int? headerCompanyId,
            IValidator<CancelClientPaymentRepLegacyRequest> validator,
            ITenantContext tenantContext,
            ICustomerPaymentApplicationService service,
            CancellationToken ct) =>
        {
            var cid = EndpointTenantResolver.ResolveStrictCompanyId(companyId, headerCompanyId, request.CompanyId, tenantContext);
            var actor = EndpointTenantResolver.ResolveActor(user ?? request.PerformedBy, tenantContext);
            var normalized = request with { CompanyId = cid, PerformedBy = actor };
            var validationError = await EndpointTenantResolver.ValidateRequestAsync(validator, normalized, ct);
            if (validationError is not null) return validationError;
            var res = await service.CancelClientPaymentRepLegacyAsync(normalized, ct);
            return res.IsSuccess ? Results.Ok(res.Value) : EndpointTenantResolver.MapFailure(res);
        }).RequireAuthorization().WithName("CustomerPayment_CancelClientPaymentRepD01203");

        return group;
    }
}
