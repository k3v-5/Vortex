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
    private static void MapSubLotD01147PaymentConfirmationLegacyParity(RouteGroupBuilder group)
    {
        group.MapGet("/supplier-payment-confirmations", async (
            string? purchaseOrderNumber,
            string? supplierName,
            string? series,
            string? invoiceNumber,
            string? fiscalUuid,
            int? balanceMode,
            DateTime? startDateUtc,
            DateTime? endDateUtc,
            int? expensePolicyNumber,
            string? reference,
            string? expenseConcept,
            int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? headerCompanyId,
            ITenantContext tenantContext,
            ITreasuryService service,
            CancellationToken ct) =>
        {
            var resolvedCompanyId = EndpointTenantResolver.ResolveStrictCompanyId(companyId, headerCompanyId, null, tenantContext);
            var filter = new SupplierPaymentConfirmationFilterLegacyRequest(
                resolvedCompanyId,
                purchaseOrderNumber,
                supplierName,
                series,
                invoiceNumber,
                fiscalUuid,
                balanceMode ?? 0,
                startDateUtc,
                endDateUtc,
                expensePolicyNumber,
                reference,
                expenseConcept);
            var result = await service.QuerySupplierPaymentConfirmationsLegacyAsync(filter, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : EndpointTenantResolver.MapFailure(result);
        }).RequireAuthorization().WithName("QuerySupplierPaymentConfirmationsD01147");

        group.MapPost("/supplier-payment-confirmations", async (
            UpsertSupplierPaymentConfirmationLegacyRequest request,
            int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? headerCompanyId,
            ITenantContext tenantContext,
            IValidator<UpsertSupplierPaymentConfirmationLegacyRequest> validator,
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

            var result = await service.UpsertSupplierPaymentConfirmationLegacyAsync(normalized, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : EndpointTenantResolver.MapFailure(result);
        }).RequireAuthorization().WithName("UpsertSupplierPaymentConfirmationD01147");
    }
}
