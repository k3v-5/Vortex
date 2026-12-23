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
    private static void MapD01141MonthlyTollPayableReconciliationLegacyParity(RouteGroupBuilder group)
    {
        group.MapGet("/monthly-toll-reconciliations", async (
            string? search,
            string? tagProvider,
            string? reconciliationStatus,
            int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? headerCompanyId,
            ITenantContext tenantContext,
            IValidator<MonthlyTollPayableReconciliationFilterLegacyRequest> validator,
            IInvoiceService service,
            CancellationToken ct) =>
        {
            var resolvedCompanyId = EndpointTenantResolver.ResolveStrictCompanyId(companyId, headerCompanyId, null, tenantContext);
            var req = new MonthlyTollPayableReconciliationFilterLegacyRequest(resolvedCompanyId, search, tagProvider, reconciliationStatus);
            var validationError = await EndpointTenantResolver.ValidateRequestAsync(validator, req, ct);
            if (validationError != null) return validationError;

            var result = await service.BrowseMonthlyTollPayableReconciliationsAsync(req, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : EndpointTenantResolver.MapFailure(result);
        }).RequireAuthorization().WithName("BrowseMonthlyTollPayableReconciliationsD01141");

        group.MapPost("/monthly-toll-reconciliations", async (
            CreateOrRecalculateMonthlyTollPayableReconciliationRequest request,
            int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? headerCompanyId,
            ITenantContext tenantContext,
            IValidator<CreateOrRecalculateMonthlyTollPayableReconciliationRequest> validator,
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

            var result = await service.CreateOrRecalculateMonthlyTollPayableReconciliationAsync(normalized, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : EndpointTenantResolver.MapFailure(result);
        }).RequireAuthorization().WithName("CreateMonthlyTollPayableReconciliationD01141");

        group.MapPost("/monthly-toll-reconciliations/authorize", async (
            AuthorizeMonthlyTollPayableDiscrepancyRequest request,
            int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? headerCompanyId,
            ITenantContext tenantContext,
            IValidator<AuthorizeMonthlyTollPayableDiscrepancyRequest> validator,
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

            var result = await service.AuthorizeMonthlyTollPayableDiscrepancyAsync(normalized, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : EndpointTenantResolver.MapFailure(result);
        }).RequireAuthorization().WithName("AuthorizeMonthlyTollPayableDiscrepancyD01141");
    }
}
