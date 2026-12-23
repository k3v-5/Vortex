using System;
using System.Threading;
using FluentValidation;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Routing;
using Vortex.Api.Extensions;
using Vortex.Application.Dtos;
using Vortex.Application.Features.CommercialAgreementsPricing.Services;
using Vortex.Application.Tenancy;

namespace Vortex.Api.Endpoints.Commercial;

public static partial class CommercialAgreementsPricingEndpoints
{
    private static void MapD01140CollectionVsPayableComparisonLegacyParityEndpoints(RouteGroupBuilder group)
    {
        group.MapGet("/collection-vs-payable-comparison", async (
            DateTime? cutoffDateUtc,
            int? intervalDays,
            int? customerId,
            int? vendorId,
            string? purchaseOrderFolio,
            string? series,
            string? invoiceFolio,
            string? fiscalUuid,
            bool? onlyPending,
            string? validityStatus,
            int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? headerCompanyId,
            ITenantContext tenantContext,
            IValidator<CollectionVsPayableComparisonFilterLegacyRequest> validator,
            ICommercialAgreementsPricingService service,
            CancellationToken ct) =>
        {
            var resolvedCompanyId = EndpointTenantResolver.ResolveStrictCompanyId(companyId, headerCompanyId, null, tenantContext);
            var req = new CollectionVsPayableComparisonFilterLegacyRequest(
                resolvedCompanyId,
                cutoffDateUtc ?? DateTime.UtcNow,
                intervalDays ?? 10,
                customerId,
                vendorId,
                purchaseOrderFolio,
                series,
                invoiceFolio,
                fiscalUuid,
                onlyPending ?? true,
                validityStatus);
            var validationError = await EndpointTenantResolver.ValidateRequestAsync(validator, req, ct);
            if (validationError != null) return validationError;

            var result = await service.GetCollectionVsPayableComparisonAsync(req, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : EndpointTenantResolver.MapFailure(result);
        }).RequireAuthorization().WithName("GetCollectionVsPayableComparisonD01140");

        group.MapPost("/collection-vs-payable-comparison/validate-payment", async (
            ValidatePayablePaymentSelectionLegacyRequest request,
            int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? headerCompanyId,
            ITenantContext tenantContext,
            IValidator<ValidatePayablePaymentSelectionLegacyRequest> validator,
            ICommercialAgreementsPricingService service,
            CancellationToken ct) =>
        {
            var normalized = request with
            {
                CompanyId = EndpointTenantResolver.ResolveStrictCompanyId(companyId, headerCompanyId, request.CompanyId, tenantContext)
            };
            var validationError = await EndpointTenantResolver.ValidateRequestAsync(validator, normalized, ct);
            if (validationError != null) return validationError;

            var result = await service.ValidatePayablePaymentSelectionAsync(normalized, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : EndpointTenantResolver.MapFailure(result);
        }).RequireAuthorization().WithName("ValidatePayablePaymentSelectionD01140");
    }
}
