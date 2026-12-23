using System.Threading;
using FluentValidation;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Routing;
using Vortex.Api.Extensions;
using Vortex.Application.Dtos;
using Vortex.Application.Features.AccountsPayable.Services;
using Vortex.Application.Tenancy;

namespace Vortex.Api.Endpoints.Procurement;

public static partial class AccountsPayableEndpoints
{
    private static void MapD01186PaymentSchedulingLegacyParity(RouteGroupBuilder group)
    {
        group.MapGet("/legacy/payment-scheduling", async (
            [FromQuery] string? purchaseOrderFolio,
            [FromQuery] int? vendorId,
            [FromQuery] string? series,
            [FromQuery] string? folio,
            [FromQuery] string? uuid,
            [FromQuery] bool? onlyPending,
            [FromQuery] string? vigency,
            [FromQuery] int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? companyIdHeader,
            ITenantContext tenantContext,
            IAccountsPayableService service,
            CancellationToken ct) =>
        {
            var cid = EndpointTenantResolver.ResolveStrictCompanyId(companyId, companyIdHeader, null, tenantContext);
            if (cid <= 0) return Results.BadRequest(new { error = "Empresa requerida." });
            var actor = EndpointTenantResolver.ResolveActor(null, tenantContext);
            var res = await service.QueryPaymentSchedulingLegacyAsync(
                cid, purchaseOrderFolio, vendorId, series, folio, uuid, onlyPending ?? true, vigency, actor, ct);
            return res.IsSuccess ? Results.Ok(res.Value) : EndpointTenantResolver.MapFailure(res, false);
        }).RequireAuthorization().WithName("AccountsPayable_D01186QueryPaymentScheduling");

        group.MapGet("/legacy/payment-scheduling/vendor-aging", async (
            [FromQuery] int vendorId,
            [FromQuery] string? agingBucket,
            [FromQuery] bool? withContraRecibo,
            [FromQuery] int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? companyIdHeader,
            ITenantContext tenantContext,
            IAccountsPayableService service,
            CancellationToken ct) =>
        {
            var cid = EndpointTenantResolver.ResolveStrictCompanyId(companyId, companyIdHeader, null, tenantContext);
            if (cid <= 0) return Results.BadRequest(new { error = "Empresa requerida." });
            var res = await service.QueryVendorAgingDetailLegacyAsync(cid, vendorId, agingBucket, withContraRecibo ?? false, ct);
            return res.IsSuccess ? Results.Ok(res.Value) : EndpointTenantResolver.MapFailure(res, false);
        }).RequireAuthorization().WithName("AccountsPayable_D01186QueryVendorAging");

        group.MapPost("/legacy/payment-scheduling/batch", async (
            [FromBody] ExecutePaymentScheduleBatchLegacyRequest request,
            [FromQuery] int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? companyIdHeader,
            ITenantContext tenantContext,
            IValidator<ExecutePaymentScheduleBatchLegacyRequest> validator,
            IAccountsPayableService service,
            CancellationToken ct) =>
        {
            var cid = EndpointTenantResolver.ResolveStrictCompanyId(companyId, companyIdHeader, request.CompanyId, tenantContext);
            if (cid <= 0) return Results.BadRequest(new { error = "Empresa requerida." });
            var actor = EndpointTenantResolver.ResolveActor(request.User, tenantContext);
            var normalized = request with { CompanyId = cid, User = actor };
            var validationError = await EndpointTenantResolver.ValidateRequestAsync(validator, normalized, ct);
            if (validationError != null) return validationError;
            var res = await service.ExecutePaymentScheduleBatchLegacyAsync(normalized, ct);
            return res.IsSuccess ? Results.Ok(res.Value) : EndpointTenantResolver.MapFailure(res);
        }).RequireAuthorization().WithName("AccountsPayable_D01186ExecutePaymentBatch");
    }
}
