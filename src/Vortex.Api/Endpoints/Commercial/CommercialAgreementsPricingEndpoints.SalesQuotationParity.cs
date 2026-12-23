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
    private static void MapSalesQuotationParityEndpoints(RouteGroupBuilder group)
    {
        group.MapGet("/sales-quotations/legacy", async (
            [FromQuery] int? companyId, [FromHeader(Name = "X-Company-Id")] int? companyIdHeader,
            ITenantContext tenantContext, ICommercialAgreementsPricingService service, CancellationToken ct) =>
        {
            var cid = ResolveStrictPricingCompanyId(companyId, companyIdHeader, null, tenantContext);
            if (cid <= 0) return Results.BadRequest(new { error = "Empresa requerida." });
            var res = await service.ListSalesQuotationsLegacyAsync(cid, ct);
            return res.IsSuccess ? Results.Ok(res.Value) : Results.BadRequest(new { error = res.Error });
        }).WithName("CommercialPricing_ListSalesQuotationsLegacy");

        group.MapGet("/sales-quotations/legacy/{id:int}", async (
            int id, [FromQuery] int? companyId, [FromHeader(Name = "X-Company-Id")] int? companyIdHeader,
            ITenantContext tenantContext, ICommercialAgreementsPricingService service, CancellationToken ct) =>
        {
            var cid = ResolveStrictPricingCompanyId(companyId, companyIdHeader, null, tenantContext);
            if (cid <= 0) return Results.BadRequest(new { error = "Empresa requerida." });
            var res = await service.GetSalesQuotationLegacyAsync(cid, id, ct);
            return res.IsSuccess ? Results.Ok(res.Value) : Results.BadRequest(new { error = res.Error });
        }).WithName("CommercialPricing_GetSalesQuotationLegacy");

        group.MapPost("/sales-quotations/legacy", async (
            [FromQuery] int? companyId, [FromHeader(Name = "X-Company-Id")] int? companyIdHeader,
            [FromBody] SaveSalesQuotationLegacyRequest request,
            ITenantContext tenantContext, ICommercialAgreementsPricingService service, CancellationToken ct) =>
        {
            var cid = ResolveStrictPricingCompanyId(companyId, companyIdHeader, request.CompanyId, tenantContext);
            if (cid <= 0) return Results.BadRequest(new { error = "Empresa requerida." });
            var res = await service.SaveSalesQuotationLegacyAsync(cid, request, tenantContext.CurrentUser ?? request.User ?? "SYSTEM", ct);
            return res.IsSuccess ? Results.Ok(res.Value) : Results.BadRequest(new { error = res.Error });
        }).WithName("CommercialPricing_SaveSalesQuotationLegacy");

        group.MapDelete("/sales-quotations/legacy/{id:int}", async (
            int id, [FromQuery] int? companyId, [FromHeader(Name = "X-Company-Id")] int? companyIdHeader,
            ITenantContext tenantContext, ICommercialAgreementsPricingService service, CancellationToken ct) =>
        {
            var cid = ResolveStrictPricingCompanyId(companyId, companyIdHeader, null, tenantContext);
            if (cid <= 0) return Results.BadRequest(new { error = "Empresa requerida." });
            var res = await service.DeleteSalesQuotationLegacyAsync(cid, id, tenantContext.CurrentUser ?? "SYSTEM", ct);
            return res.IsSuccess ? Results.Ok(new { message = res.Value }) : Results.BadRequest(new { error = res.Error });
        }).WithName("CommercialPricing_DeleteSalesQuotationLegacy");

        group.MapPost("/sales-quotations/legacy/authorize", async (
            [FromQuery] int? companyId, [FromHeader(Name = "X-Company-Id")] int? companyIdHeader,
            [FromBody] AuthorizeSalesQuotationLegacyRequest request,
            ITenantContext tenantContext, ICommercialAgreementsPricingService service, CancellationToken ct) =>
        {
            var cid = ResolveStrictPricingCompanyId(companyId, companyIdHeader, request.CompanyId, tenantContext);
            if (cid <= 0) return Results.BadRequest(new { error = "Empresa requerida." });
            var res = await service.AuthorizeSalesQuotationLegacyAsync(cid, request, tenantContext.CurrentUser ?? request.User ?? "SYSTEM", ct);
            return res.IsSuccess ? Results.Ok(res.Value) : Results.BadRequest(new { error = res.Error });
        }).WithName("CommercialPricing_AuthorizeSalesQuotationLegacy");

        group.MapPost("/sales-quotations/legacy/{id:int}/convert-to-agreement", async (
            int id, [FromQuery] int? companyId, [FromHeader(Name = "X-Company-Id")] int? companyIdHeader,
            ITenantContext tenantContext, ICommercialAgreementsPricingService service, CancellationToken ct) =>
        {
            var cid = ResolveStrictPricingCompanyId(companyId, companyIdHeader, null, tenantContext);
            if (cid <= 0) return Results.BadRequest(new { error = "Empresa requerida." });
            var res = await service.ConvertSalesQuotationToAgreementLegacyAsync(cid, id, tenantContext.CurrentUser ?? "SYSTEM", ct);
            return res.IsSuccess ? Results.Ok(res.Value) : Results.BadRequest(new { error = res.Error });
        }).WithName("CommercialPricing_ConvertSalesQuotationToAgreementLegacy");

        group.MapGet("/sales-quotations/legacy/{id:int}/amounts", async (
            int id, [FromQuery] int? companyId, [FromHeader(Name = "X-Company-Id")] int? companyIdHeader,
            ITenantContext tenantContext, ICommercialAgreementsPricingService service, CancellationToken ct) =>
        {
            var cid = ResolveStrictPricingCompanyId(companyId, companyIdHeader, null, tenantContext);
            if (cid <= 0) return Results.BadRequest(new { error = "Empresa requerida." });
            var res = await service.GetSalesQuotationAmountsLegacyAsync(cid, id, ct);
            return res.IsSuccess ? Results.Ok(res.Value) : Results.BadRequest(new { error = res.Error });
        }).WithName("CommercialPricing_GetSalesQuotationAmountsLegacy");

        group.MapPost("/sales-quotations/legacy/amounts", async (
            [FromQuery] int? companyId, [FromHeader(Name = "X-Company-Id")] int? companyIdHeader,
            [FromBody] SaveSalesQuotationAmountLegacyRequest request,
            ITenantContext tenantContext, ICommercialAgreementsPricingService service, CancellationToken ct) =>
        {
            var cid = ResolveStrictPricingCompanyId(companyId, companyIdHeader, null, tenantContext);
            if (cid <= 0) return Results.BadRequest(new { error = "Empresa requerida." });
            var res = await service.SaveSalesQuotationAmountLegacyAsync(cid, request, tenantContext.CurrentUser ?? request.User ?? "SYSTEM", ct);
            return res.IsSuccess ? Results.Ok(res.Value) : Results.BadRequest(new { error = res.Error });
        }).WithName("CommercialPricing_SaveSalesQuotationAmountLegacy");

        group.MapDelete("/sales-quotations/legacy/amounts/{amountId:int}", async (
            int amountId, [FromQuery] int? companyId, [FromHeader(Name = "X-Company-Id")] int? companyIdHeader,
            ITenantContext tenantContext, ICommercialAgreementsPricingService service, CancellationToken ct) =>
        {
            var cid = ResolveStrictPricingCompanyId(companyId, companyIdHeader, null, tenantContext);
            if (cid <= 0) return Results.BadRequest(new { error = "Empresa requerida." });
            var res = await service.DeleteSalesQuotationAmountLegacyAsync(cid, amountId, tenantContext.CurrentUser ?? "SYSTEM", ct);
            return res.IsSuccess ? Results.Ok(new { message = res.Value }) : Results.BadRequest(new { error = res.Error });
        }).WithName("CommercialPricing_DeleteSalesQuotationAmountLegacy");

        group.MapGet("/sales-quotations/legacy/{id:int}/routes", async (
            int id, [FromQuery] int? companyId, [FromHeader(Name = "X-Company-Id")] int? companyIdHeader,
            ITenantContext tenantContext, ICommercialAgreementsPricingService service, CancellationToken ct) =>
        {
            var cid = ResolveStrictPricingCompanyId(companyId, companyIdHeader, null, tenantContext);
            if (cid <= 0) return Results.BadRequest(new { error = "Empresa requerida." });
            var res = await service.GetSalesQuotationRoutesLegacyAsync(cid, id, ct);
            return res.IsSuccess ? Results.Ok(res.Value) : Results.BadRequest(new { error = res.Error });
        }).WithName("CommercialPricing_GetSalesQuotationRoutesLegacy");

        group.MapPost("/sales-quotations/legacy/routes", async (
            [FromQuery] int? companyId, [FromHeader(Name = "X-Company-Id")] int? companyIdHeader,
            [FromBody] SaveSalesQuotationRouteLegacyRequest request,
            ITenantContext tenantContext, ICommercialAgreementsPricingService service, CancellationToken ct) =>
        {
            var cid = ResolveStrictPricingCompanyId(companyId, companyIdHeader, null, tenantContext);
            if (cid <= 0) return Results.BadRequest(new { error = "Empresa requerida." });
            var res = await service.SaveSalesQuotationRouteLegacyAsync(cid, request, tenantContext.CurrentUser ?? request.User ?? "SYSTEM", ct);
            return res.IsSuccess ? Results.Ok(res.Value) : Results.BadRequest(new { error = res.Error });
        }).WithName("CommercialPricing_SaveSalesQuotationRouteLegacy");

        group.MapDelete("/sales-quotations/legacy/routes/{routeId:int}", async (
            int routeId, [FromQuery] int? companyId, [FromHeader(Name = "X-Company-Id")] int? companyIdHeader,
            ITenantContext tenantContext, ICommercialAgreementsPricingService service, CancellationToken ct) =>
        {
            var cid = ResolveStrictPricingCompanyId(companyId, companyIdHeader, null, tenantContext);
            if (cid <= 0) return Results.BadRequest(new { error = "Empresa requerida." });
            var res = await service.DeleteSalesQuotationRouteLegacyAsync(cid, routeId, tenantContext.CurrentUser ?? "SYSTEM", ct);
            return res.IsSuccess ? Results.Ok(new { message = res.Value }) : Results.BadRequest(new { error = res.Error });
        }).WithName("CommercialPricing_DeleteSalesQuotationRouteLegacy");
    }

    private static int ResolveStrictPricingCompanyId(
        int? queryCompanyId, int? headerCompanyId, int? bodyCompanyId, ITenantContext ctx)
    {
        if (queryCompanyId.HasValue && queryCompanyId.Value > 0) return queryCompanyId.Value;
        if (headerCompanyId.HasValue && headerCompanyId.Value > 0) return headerCompanyId.Value;
        if (bodyCompanyId.HasValue && bodyCompanyId.Value > 0) return bodyCompanyId.Value;
        return ctx.CurrentCompanyId > 0 ? ctx.CurrentCompanyId : 0;
    }
}
