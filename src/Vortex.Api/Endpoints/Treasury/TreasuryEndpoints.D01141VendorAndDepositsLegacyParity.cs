using System;
using System.Threading;
using FluentValidation;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Routing;
using Vortex.Api.Extensions;
using Vortex.Application.Dtos;
using Vortex.Application.Features.Treasury.Services;
using Vortex.Application.Tenancy;

namespace Vortex.Api.Endpoints.Treasury;

public static partial class TreasuryEndpoints
{
    private static void MapSubLotD01141VendorAndDepositsLegacyParity(RouteGroupBuilder group)
    {
        group.MapGet("/vendor-invoices-browser", async (
            string? filter,
            string? status,
            int? vendorId,
            DateTime? startDateUtc,
            DateTime? endDateUtc,
            bool? onlyPending,
            int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? headerCompanyId,
            ITenantContext tenantContext,
            IValidator<VendorInvoiceBrowserFilterLegacyRequest> validator,
            ITreasuryService service,
            CancellationToken ct) =>
        {
            var resolvedCompanyId = EndpointTenantResolver.ResolveStrictCompanyId(companyId, headerCompanyId, null, tenantContext);
            var req = new VendorInvoiceBrowserFilterLegacyRequest(
                resolvedCompanyId, filter, status, vendorId, startDateUtc, endDateUtc, onlyPending ?? false);
            var validationError = await EndpointTenantResolver.ValidateRequestAsync(validator, req, ct);
            if (validationError != null) return validationError;

            var result = await service.BrowseVendorInvoicesLegacyAsync(req, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : EndpointTenantResolver.MapFailure(result);
        }).RequireAuthorization().WithName("BrowseVendorInvoicesLegacyD01141");

        group.MapGet("/deposit-collection-applications", async (
            string? filter,
            string? status,
            string? paymentMethodSat,
            DateTime? startDateUtc,
            DateTime? endDateUtc,
            int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? headerCompanyId,
            ITenantContext tenantContext,
            IValidator<DepositCollectionApplicationFilterLegacyRequest> validator,
            ITreasuryService service,
            CancellationToken ct) =>
        {
            var resolvedCompanyId = EndpointTenantResolver.ResolveStrictCompanyId(companyId, headerCompanyId, null, tenantContext);
            var req = new DepositCollectionApplicationFilterLegacyRequest(
                resolvedCompanyId, filter, status, paymentMethodSat, startDateUtc, endDateUtc);
            var validationError = await EndpointTenantResolver.ValidateRequestAsync(validator, req, ct);
            if (validationError != null) return validationError;

            var result = await service.BrowseDepositCollectionApplicationsAsync(req, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : EndpointTenantResolver.MapFailure(result);
        }).RequireAuthorization().WithName("BrowseDepositCollectionApplicationsD01141");
    }
}
