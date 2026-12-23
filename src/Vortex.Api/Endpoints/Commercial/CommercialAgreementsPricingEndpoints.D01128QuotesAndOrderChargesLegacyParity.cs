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
    private static void MapD01128QuotesAndOrderChargesLegacyParityEndpoints(RouteGroupBuilder group)
    {
        // L650: brwautorizacionsolicitudesnuevoscargospedido.aspx
        group.MapPost("/legacy/order-additional-charges/search", async (
            [FromBody] OrderAdditionalChargeAuthorizationSearchRequest request,
            [FromHeader(Name = "X-Company-Id")] int? companyIdHeader,
            ITenantContext tenantContext,
            ICommercialAgreementsPricingService service,
            CancellationToken ct) =>
        {
            var cid = EndpointTenantResolver.ResolveStrictCompanyId(request.CompanyId, companyIdHeader, null, tenantContext);
            var req = request with { CompanyId = cid };
            var res = await service.SearchOrderAdditionalChargeAuthorizationsLegacyAsync(req, ct);
            return res.IsSuccess ? Results.Ok(res.Value) : EndpointTenantResolver.MapFailure(res, false);
        }).RequireAuthorization().WithName("CommercialPricing_SearchOrderAdditionalChargesLegacy");

        group.MapPost("/legacy/order-additional-charges/authorize", async (
            [FromBody] AuthorizeOrderAdditionalChargeRequest request,
            [FromHeader(Name = "X-Company-Id")] int? companyIdHeader,
            ITenantContext tenantContext,
            IValidator<AuthorizeOrderAdditionalChargeRequest> validator,
            ICommercialAgreementsPricingService service,
            CancellationToken ct) =>
        {
            var valResult = await validator.ValidateAsync(request, ct);
            if (!valResult.IsValid) return Results.ValidationProblem(valResult.ToDictionary());

            var cid = EndpointTenantResolver.ResolveStrictCompanyId(request.CompanyId, companyIdHeader, null, tenantContext);
            var user = ResolveUser(null, tenantContext);
            var req = request with { CompanyId = cid };
            var res = await service.AuthorizeOrderAdditionalChargeLegacyAsync(req, user, ct);
            return res.IsSuccess ? Results.Ok(res.Value) : EndpointTenantResolver.MapFailure(res, false);
        }).RequireAuthorization().WithName("CommercialPricing_AuthorizeOrderAdditionalChargeLegacy");

        // L651: brwAutorizaCotizaciones.aspx
        group.MapPost("/legacy/commercial-quotes-auth/search", async (
            [FromBody] CommercialQuoteAuthorizationSearchRequest request,
            [FromHeader(Name = "X-Company-Id")] int? companyIdHeader,
            ITenantContext tenantContext,
            ICommercialAgreementsPricingService service,
            CancellationToken ct) =>
        {
            var cid = EndpointTenantResolver.ResolveStrictCompanyId(request.CompanyId, companyIdHeader, null, tenantContext);
            var req = request with { CompanyId = cid };
            var res = await service.SearchCommercialQuoteAuthorizationsLegacyAsync(req, ct);
            return res.IsSuccess ? Results.Ok(res.Value) : EndpointTenantResolver.MapFailure(res, false);
        }).RequireAuthorization().WithName("CommercialPricing_SearchCommercialQuotesAuthLegacy");

        group.MapPost("/legacy/commercial-quotes-auth/authorize", async (
            [FromBody] AuthorizeCommercialQuoteRequest request,
            [FromHeader(Name = "X-Company-Id")] int? companyIdHeader,
            ITenantContext tenantContext,
            IValidator<AuthorizeCommercialQuoteRequest> validator,
            ICommercialAgreementsPricingService service,
            CancellationToken ct) =>
        {
            var valResult = await validator.ValidateAsync(request, ct);
            if (!valResult.IsValid) return Results.ValidationProblem(valResult.ToDictionary());

            var cid = EndpointTenantResolver.ResolveStrictCompanyId(request.CompanyId, companyIdHeader, null, tenantContext);
            var user = ResolveUser(null, tenantContext);
            var req = request with { CompanyId = cid };
            var res = await service.AuthorizeCommercialQuoteLegacyAsync(req, user, ct);
            return res.IsSuccess ? Results.Ok(res.Value) : EndpointTenantResolver.MapFailure(res, false);
        }).RequireAuthorization().WithName("CommercialPricing_AuthorizeCommercialQuoteLegacy");

        group.MapPost("/legacy/commercial-quotes-auth/batch-authorize", async (
            [FromBody] BatchAuthorizeCommercialQuotesRequest request,
            [FromHeader(Name = "X-Company-Id")] int? companyIdHeader,
            ITenantContext tenantContext,
            IValidator<BatchAuthorizeCommercialQuotesRequest> validator,
            ICommercialAgreementsPricingService service,
            CancellationToken ct) =>
        {
            var valResult = await validator.ValidateAsync(request, ct);
            if (!valResult.IsValid) return Results.ValidationProblem(valResult.ToDictionary());

            var cid = EndpointTenantResolver.ResolveStrictCompanyId(request.CompanyId, companyIdHeader, null, tenantContext);
            var user = ResolveUser(null, tenantContext);
            var req = request with { CompanyId = cid };
            var res = await service.BatchAuthorizeCommercialQuotesLegacyAsync(req, user, ct);
            return res.IsSuccess ? Results.Ok(res.Value) : EndpointTenantResolver.MapFailure(res, false);
        }).RequireAuthorization().WithName("CommercialPricing_BatchAuthorizeCommercialQuotesLegacy");
    }
}
