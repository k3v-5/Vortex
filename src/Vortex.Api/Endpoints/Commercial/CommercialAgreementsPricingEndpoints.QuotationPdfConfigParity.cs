using System.Threading;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Routing;
using Vortex.Application.Features.CommercialAgreementsPricing.Dtos;
using Vortex.Application.Features.CommercialAgreementsPricing.Services;
using Vortex.Application.Tenancy;

namespace Vortex.Api.Endpoints.Commercial;

public static partial class CommercialAgreementsPricingEndpoints
{
    private static int TryResolveExplicitCompanyId(int? companyId, ITenantContext ctx) =>
        companyId.HasValue && companyId.Value > 0 ? companyId.Value : ctx.CurrentCompanyId;

    private static void MapQuotationPdfConfigParity(RouteGroupBuilder group)
    {
        group.MapGet("/quotation-pdf-config/legacy/terms", async (
            [FromHeader(Name = "X-Company-Id")] int? companyId,
            ITenantContext tenantContext,
            ICommercialAgreementsPricingService service,
            CancellationToken ct) =>
        {
            var cid = TryResolveExplicitCompanyId(companyId, tenantContext);
            var result = await service.GetQuotationPdfTermsLegacyAsync(cid, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(new { error = result.Error });
        }).WithName("CommercialAgreementsPricing_GetQuotationPdfTermsLegacy");

        group.MapPost("/quotation-pdf-config/legacy/terms", async (
            [FromHeader(Name = "X-Company-Id")] int? companyId,
            [FromBody] SaveQuotationPdfTermsLegacyRequest request,
            ITenantContext tenantContext,
            ICommercialAgreementsPricingService service,
            CancellationToken ct) =>
        {
            var cid = TryResolveExplicitCompanyId(companyId, tenantContext);
            var result = await service.SaveQuotationPdfTermsLegacyAsync(cid, request, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(new { error = result.Error });
        }).WithName("CommercialAgreementsPricing_SaveQuotationPdfTermsLegacy");

        group.MapGet("/quotation-pdf-config/legacy/trailer-costs", async (
            [FromHeader(Name = "X-Company-Id")] int? companyId,
            ITenantContext tenantContext,
            ICommercialAgreementsPricingService service,
            CancellationToken ct) =>
        {
            var cid = TryResolveExplicitCompanyId(companyId, tenantContext);
            var result = await service.GetQuotationTrailerCostsLegacyAsync(cid, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(new { error = result.Error });
        }).WithName("CommercialAgreementsPricing_GetQuotationTrailerCostsLegacy");

        group.MapGet("/quotation-pdf-config/legacy/trailer-costs/{id:int}", async (
            int id,
            [FromHeader(Name = "X-Company-Id")] int? companyId,
            ITenantContext tenantContext,
            ICommercialAgreementsPricingService service,
            CancellationToken ct) =>
        {
            var cid = TryResolveExplicitCompanyId(companyId, tenantContext);
            var result = await service.GetQuotationTrailerCostByIdLegacyAsync(cid, id, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.NotFound(new { error = result.Error });
        }).WithName("CommercialAgreementsPricing_GetQuotationTrailerCostByIdLegacy");

        group.MapPost("/quotation-pdf-config/legacy/trailer-costs", async (
            [FromHeader(Name = "X-Company-Id")] int? companyId,
            [FromBody] SaveQuotationPdfTrailerCostLegacyRequest request,
            ITenantContext tenantContext,
            ICommercialAgreementsPricingService service,
            CancellationToken ct) =>
        {
            var cid = TryResolveExplicitCompanyId(companyId, tenantContext);
            var result = await service.SaveQuotationTrailerCostLegacyAsync(cid, request, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(new { error = result.Error });
        }).WithName("CommercialAgreementsPricing_SaveQuotationTrailerCostLegacy");

        group.MapDelete("/quotation-pdf-config/legacy/trailer-costs/{id:int}", async (
            int id,
            string? user,
            [FromHeader(Name = "X-Company-Id")] int? companyId,
            ITenantContext tenantContext,
            ICommercialAgreementsPricingService service,
            CancellationToken ct) =>
        {
            var cid = TryResolveExplicitCompanyId(companyId, tenantContext);
            var result = await service.DeleteQuotationTrailerCostLegacyAsync(cid, id, user, ct);
            return result.IsSuccess ? Results.Ok(new { message = result.Value }) : Results.BadRequest(new { error = result.Error });
        }).WithName("CommercialAgreementsPricing_DeleteQuotationTrailerCostLegacy");
    }
}
