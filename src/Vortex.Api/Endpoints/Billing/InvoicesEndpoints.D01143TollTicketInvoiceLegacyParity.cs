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
    private static void MapD01143TollTicketInvoiceLegacyParity(RouteGroupBuilder group)
    {
        group.MapGet("/toll-ticket-reconciliation/pending", async (
            int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? headerCompanyId,
            ITenantContext tenantContext,
            IInvoiceService service,
            CancellationToken ct) =>
        {
            var resolvedCompanyId = EndpointTenantResolver.ResolveStrictCompanyId(companyId, headerCompanyId, null, tenantContext);
            var result = await service.ListPendingTollTicketsForInvoiceLegacyAsync(resolvedCompanyId, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : EndpointTenantResolver.MapFailure(result);
        }).RequireAuthorization().WithName("ListPendingTollTicketsForInvoiceD01143");

        group.MapGet("/toll-ticket-reconciliation/{vendorInvoiceId:int}/linked", async (
            int vendorInvoiceId,
            int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? headerCompanyId,
            ITenantContext tenantContext,
            IInvoiceService service,
            CancellationToken ct) =>
        {
            var resolvedCompanyId = EndpointTenantResolver.ResolveStrictCompanyId(companyId, headerCompanyId, null, tenantContext);
            var result = await service.ListLinkedTollTicketsForInvoiceLegacyAsync(resolvedCompanyId, vendorInvoiceId, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : EndpointTenantResolver.MapFailure(result);
        }).RequireAuthorization().WithName("ListLinkedTollTicketsForInvoiceD01143");

        group.MapPost("/toll-ticket-reconciliation/action", async (
            LinkOrUnlinkTollTicketsInvoiceLegacyRequest request,
            int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? headerCompanyId,
            ITenantContext tenantContext,
            IValidator<LinkOrUnlinkTollTicketsInvoiceLegacyRequest> validator,
            IInvoiceService service,
            CancellationToken ct) =>
        {
            var normalized = request with
            {
                CompanyId = EndpointTenantResolver.ResolveStrictCompanyId(companyId, headerCompanyId, request.CompanyId, tenantContext),
                User = EndpointTenantResolver.ResolveActor(request.User, tenantContext)
            };
            var validationError = await EndpointTenantResolver.ValidateRequestAsync(validator, normalized, ct);
            if (validationError != null) return validationError;

            var result = await service.LinkOrUnlinkTollTicketsInvoiceLegacyAsync(normalized, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : EndpointTenantResolver.MapFailure(result);
        }).RequireAuthorization().WithName("LinkOrUnlinkTollTicketsInvoiceD01143");

        group.MapPost("/toll-ticket-reconciliation/send-cxp", async (
            SendTollInvoiceToCxPLegacyRequest request,
            int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? headerCompanyId,
            ITenantContext tenantContext,
            IValidator<SendTollInvoiceToCxPLegacyRequest> validator,
            IInvoiceService service,
            CancellationToken ct) =>
        {
            var normalized = request with
            {
                CompanyId = EndpointTenantResolver.ResolveStrictCompanyId(companyId, headerCompanyId, request.CompanyId, tenantContext),
                User = EndpointTenantResolver.ResolveActor(request.User, tenantContext)
            };
            var validationError = await EndpointTenantResolver.ValidateRequestAsync(validator, normalized, ct);
            if (validationError != null) return validationError;

            var result = await service.SendTollInvoiceToCxPLegacyAsync(normalized, ct);
            return result.IsSuccess ? Results.Ok(new { sentCount = result.Value }) : EndpointTenantResolver.MapFailure(result);
        }).RequireAuthorization().WithName("SendTollInvoiceToCxPD01143");
    }
}
