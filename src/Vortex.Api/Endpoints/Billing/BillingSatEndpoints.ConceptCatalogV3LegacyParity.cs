using System.Threading;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Routing;
using Vortex.Application.Dtos;
using Vortex.Application.Features.BillingAndSat.Services;
using Vortex.Application.Tenancy;

namespace Vortex.Api.Endpoints.Billing;

public static partial class BillingSatEndpoints
{
    private static void MapConceptCatalogV3LegacyParity(RouteGroupBuilder billingSatGroup)
    {
        billingSatGroup.MapGet("/billing-concepts/catalog-v3/legacy", async (
            [FromQuery] int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? companyIdHeader,
            [FromQuery] int? id,
            ITenantContext tenantContext,
            IBillingAndSatPaymentService service,
            CancellationToken ct) =>
        {
            var cid = ResolveRequiredCompanyId(companyId, companyIdHeader, tenantContext);
            var result = await service.GetBillingConceptCatalogV3Async(cid, id, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(new { error = result.Error });
        }).WithName("BillingSat_GetBillingConceptCatalogV3Legacy");

        billingSatGroup.MapPost("/billing-concepts/catalog-v3/legacy", async (
            [FromQuery] int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? companyIdHeader,
            [FromBody] SaveBillingConceptCatalogV3Request request,
            ITenantContext tenantContext,
            IBillingAndSatPaymentService service,
            CancellationToken ct) =>
        {
            var cid = request.CompanyId > 0
                ? request.CompanyId
                : ResolveRequiredCompanyId(companyId, companyIdHeader, tenantContext);
            var result = await service.SaveBillingConceptCatalogV3Async(request with { CompanyId = cid }, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(new { error = result.Error });
        }).WithName("BillingSat_SaveBillingConceptCatalogV3Legacy");

        billingSatGroup.MapGet("/billing-concepts/legacy/lookup-account", async (
            [FromQuery] int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? companyIdHeader,
            [FromQuery] string accountQuery,
            ITenantContext tenantContext,
            IBillingAndSatPaymentService service,
            CancellationToken ct) =>
        {
            var cid = ResolveRequiredCompanyId(companyId, companyIdHeader, tenantContext);
            var result = await service.LookupConceptAccountingAccountLegacyAsync(cid, accountQuery, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.NotFound(new { error = result.Error });
        }).WithName("BillingSat_LookupConceptAccountingAccountLegacy");
    }
}
