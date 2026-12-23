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
    private static void MapSubLotD01140PaymentComplementBrowserLegacyParity(RouteGroupBuilder group)
    {
        group.MapGet("/payment-complements-browser", async (
            string? search,
            string? status,
            string? clientRfc,
            DateTime? startDateUtc,
            DateTime? endDateUtc,
            int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? headerCompanyId,
            ITenantContext tenantContext,
            IValidator<PaymentComplementBrowserFilterLegacyRequest> validator,
            ITreasuryService service,
            CancellationToken ct) =>
        {
            var resolvedCompanyId = EndpointTenantResolver.ResolveStrictCompanyId(companyId, headerCompanyId, null, tenantContext);
            var req = new PaymentComplementBrowserFilterLegacyRequest(resolvedCompanyId, search, status, clientRfc, startDateUtc, endDateUtc);
            var validationError = await EndpointTenantResolver.ValidateRequestAsync(validator, req, ct);
            if (validationError != null) return validationError;

            var result = await service.BrowsePaymentComplementsAsync(req, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : EndpointTenantResolver.MapFailure(result);
        }).RequireAuthorization().WithName("BrowsePaymentComplementsD01140");

        group.MapPost("/payment-complements-browser/sat-status", async (
            UpdatePaymentComplementSatCheckStatusLegacyRequest request,
            int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? headerCompanyId,
            ITenantContext tenantContext,
            IValidator<UpdatePaymentComplementSatCheckStatusLegacyRequest> validator,
            ITreasuryService service,
            CancellationToken ct) =>
        {
            var normalized = request with
            {
                CompanyId = EndpointTenantResolver.ResolveStrictCompanyId(companyId, headerCompanyId, request.CompanyId, tenantContext),
                User = EndpointTenantResolver.ResolveActor(request.User, tenantContext)
            };
            var validationError = await EndpointTenantResolver.ValidateRequestAsync(validator, normalized, ct);
            if (validationError != null) return validationError;

            var result = await service.UpdatePaymentComplementSatCheckStatusAsync(normalized, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : EndpointTenantResolver.MapFailure(result);
        }).RequireAuthorization().WithName("UpdatePaymentComplementSatCheckStatusD01140");

        group.MapPut("/payment-complements-browser/related-document-sat", async (
            UpdatePaymentComplementRelDocSatFieldsLegacyRequest request,
            int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? headerCompanyId,
            ITenantContext tenantContext,
            IValidator<UpdatePaymentComplementRelDocSatFieldsLegacyRequest> validator,
            ITreasuryService service,
            CancellationToken ct) =>
        {
            var normalized = request with
            {
                CompanyId = EndpointTenantResolver.ResolveStrictCompanyId(companyId, headerCompanyId, request.CompanyId, tenantContext),
                User = EndpointTenantResolver.ResolveActor(request.User, tenantContext)
            };
            var validationError = await EndpointTenantResolver.ValidateRequestAsync(validator, normalized, ct);
            if (validationError != null) return validationError;

            var result = await service.UpdatePaymentComplementRelDocSatFieldsAsync(normalized, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : EndpointTenantResolver.MapFailure(result);
        }).RequireAuthorization().WithName("UpdatePaymentComplementRelDocSatFieldsD01140");
    }
}
