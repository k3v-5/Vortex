using System;
using System.Threading;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Routing;
using Vortex.Application.Dtos;
using Vortex.Application.Features.CommercialAgreementsPricing.Services;
using Vortex.Application.Tenancy;

namespace Vortex.Api.Endpoints.Commercial;

public static partial class CommercialAgreementsPricingEndpoints
{
    private static void MapD01184QuoteAuthorizationsLegacyParity(RouteGroupBuilder pricingGroup)
    {
        pricingGroup.MapGet("/legacy/quote-authorizations-v2", async (
            int? companyId,
            bool? includePending,
            bool? includeAuthorized,
            DateTime? startDateUtc,
            DateTime? endDateUtc,
            string? search,
            ICommercialAgreementsPricingService service,
            ITenantContext ctx,
            CancellationToken ct) =>
        {
            int cid = ResolveCompanyId(companyId, ctx);
            var res = await service.QueryPricingQuoteRouteAuthorizationsLegacyAsync(
                cid, includePending ?? true, includeAuthorized ?? false, startDateUtc, endDateUtc, search, ct);
            return res.IsSuccess ? Results.Ok(res.Value) : Results.BadRequest(new { error = res.Error, code = res.ErrorCode });
        }).WithName("CommercialPricing_D01184QueryQuoteRoutes").RequireAuthorization();

        pricingGroup.MapPost("/legacy/quote-authorizations-v2", async (
            [FromBody] SavePricingQuoteRouteAuthorizationLegacyRequest request,
            ICommercialAgreementsPricingService service,
            ITenantContext ctx,
            CancellationToken ct) =>
        {
            var req = request with
            {
                CompanyId = request.CompanyId > 0 ? request.CompanyId : ResolveCompanyId(null, ctx),
                PerformedBy = ResolveUser(request.PerformedBy, ctx)
            };
            var res = await service.SavePricingQuoteRouteAuthorizationLegacyAsync(req, ct);
            return res.IsSuccess ? Results.Ok(res.Value) : Results.BadRequest(new { error = res.Error, code = res.ErrorCode });
        }).WithName("CommercialPricing_D01184SaveQuoteRoute").RequireAuthorization();

        pricingGroup.MapPost("/legacy/quote-authorizations-v2/decision", async (
            [FromBody] DecidePricingQuoteRouteLegacyRequest request,
            ICommercialAgreementsPricingService service,
            ITenantContext ctx,
            CancellationToken ct) =>
        {
            var req = request with
            {
                CompanyId = request.CompanyId > 0 ? request.CompanyId : ResolveCompanyId(null, ctx),
                PerformedBy = ResolveUser(request.PerformedBy, ctx)
            };
            var res = await service.DecidePricingQuoteRouteAuthorizationLegacyAsync(req, ct);
            return res.IsSuccess ? Results.Ok(res.Value)
                : res.ErrorCode == "NOT_FOUND" ? Results.NotFound(new { error = res.Error, code = res.ErrorCode })
                : Results.BadRequest(new { error = res.Error, code = res.ErrorCode });
        }).WithName("CommercialPricing_D01184DecideQuoteRoute").RequireAuthorization();

        pricingGroup.MapPost("/legacy/quote-authorizations-v2/send-email", async (
            [FromBody] SendPricingQuoteRouteEmailLegacyRequest request,
            ICommercialAgreementsPricingService service,
            ITenantContext ctx,
            CancellationToken ct) =>
        {
            var req = request with
            {
                CompanyId = request.CompanyId > 0 ? request.CompanyId : ResolveCompanyId(null, ctx),
                PerformedBy = ResolveUser(request.PerformedBy, ctx)
            };
            var res = await service.SendPricingQuoteRouteEmailLegacyAsync(req, ct);
            return res.IsSuccess ? Results.Ok(res.Value)
                : res.ErrorCode == "NOT_FOUND" ? Results.NotFound(new { error = res.Error, code = res.ErrorCode })
                : Results.BadRequest(new { error = res.Error, code = res.ErrorCode });
        }).WithName("CommercialPricing_D01184SendQuoteRouteEmail").RequireAuthorization();
    }
}
