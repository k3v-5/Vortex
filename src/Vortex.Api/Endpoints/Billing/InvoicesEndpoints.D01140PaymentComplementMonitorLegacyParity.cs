using System.Threading;
using FluentValidation;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Routing;
using Vortex.Api.Extensions;
using Vortex.Application.Dtos;
using Vortex.Application.Features.Billing.Services;
using Vortex.Application.Tenancy;

namespace Vortex.Api.Endpoints.Billing;

public static partial class InvoicesEndpoints
{
    private static void MapD01140PaymentComplementMonitorLegacyParity(RouteGroupBuilder group)
    {
        group.MapGet("/payment-complements-monitor", async (
            string? folio,
            string? series,
            string? customerName,
            string? customerRfc,
            string? fiscalUuid,
            string? status,
            bool? isReconciled,
            int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? headerCompanyId,
            ITenantContext tenantContext,
            IValidator<PaymentComplementMonitorFilterLegacyRequest> validator,
            IInvoiceService service,
            CancellationToken ct) =>
        {
            var resolvedCompanyId = EndpointTenantResolver.ResolveStrictCompanyId(companyId, headerCompanyId, null, tenantContext);
            var req = new PaymentComplementMonitorFilterLegacyRequest(
                resolvedCompanyId, folio, series, customerName, customerRfc, fiscalUuid, status, isReconciled);
            var validationError = await EndpointTenantResolver.ValidateRequestAsync(validator, req, ct);
            if (validationError != null) return validationError;

            var result = await service.MonitorPaymentComplementsAsync(req, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : EndpointTenantResolver.MapFailure(result);
        }).RequireAuthorization().WithName("MonitorPaymentComplementsD01140");

        group.MapGet("/payment-complements-monitor/pending-sat-checks", async (
            string? fiscalUuid,
            int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? headerCompanyId,
            ITenantContext tenantContext,
            IInvoiceService service,
            CancellationToken ct) =>
        {
            var resolvedCompanyId = EndpointTenantResolver.ResolveStrictCompanyId(companyId, headerCompanyId, null, tenantContext);
            var result = await service.GetPendingSatStatusCheckComplementsAsync(resolvedCompanyId, fiscalUuid, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : EndpointTenantResolver.MapFailure(result);
        }).RequireAuthorization().WithName("GetPendingSatStatusCheckComplementsD01140");
    }
}
