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
    private static void MapPaymentMethodsLegacyParity(RouteGroupBuilder billingSatGroup)
    {
        billingSatGroup.MapGet("/payment-methods/legacy/{id:int}", async (
            int id,
            [FromQuery] int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? companyIdHeader,
            ITenantContext tenantContext,
            IBillingAndSatPaymentService service,
            CancellationToken ct) =>
        {
            var cid = ResolveRequiredCompanyId(companyId, companyIdHeader, tenantContext);
            var result = await service.GetPaymentMethodLegacyByIdAsync(cid, id, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.NotFound(new { error = result.Error });
        }).WithName("BillingSat_GetPaymentMethodLegacyById");

        billingSatGroup.MapPost("/payment-methods/legacy", async (
            [FromQuery] int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? companyIdHeader,
            ITenantContext tenantContext,
            [FromBody] SavePaymentMethodLegacyRequest request,
            IBillingAndSatPaymentService service,
            CancellationToken ct) =>
        {
            var effectiveRequest = request.CompanyId > 0
                ? request
                : request with { CompanyId = ResolveRequiredCompanyId(companyId, companyIdHeader, tenantContext) };
            var result = await service.SavePaymentMethodLegacyAsync(effectiveRequest, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(new { error = result.Error });
        }).WithName("BillingSat_SavePaymentMethodLegacy");

        billingSatGroup.MapDelete("/payment-methods/legacy/{id:int}", async (
            int id,
            [FromQuery] int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? companyIdHeader,
            [FromQuery] string? user,
            ITenantContext tenantContext,
            IBillingAndSatPaymentService service,
            CancellationToken ct) =>
        {
            var cid = ResolveRequiredCompanyId(companyId, companyIdHeader, tenantContext);
            var result = await service.DeletePaymentMethodLegacyAsync(cid, id, user, ct);
            return result.IsSuccess ? Results.Ok(new { message = result.Value }) : Results.BadRequest(new { error = result.Error });
        }).WithName("BillingSat_DeletePaymentMethodLegacy");
    }
}
