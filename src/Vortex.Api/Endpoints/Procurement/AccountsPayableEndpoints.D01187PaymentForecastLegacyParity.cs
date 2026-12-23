using System.Threading;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Routing;
using Vortex.Api.Extensions;
using Vortex.Application.Features.AccountsPayable.Services;
using Vortex.Application.Tenancy;

namespace Vortex.Api.Endpoints.Procurement;

public static partial class AccountsPayableEndpoints
{
    private static void MapD01187PaymentForecastLegacyParity(RouteGroupBuilder group)
    {
        group.MapGet("/legacy/payment-forecast", async (
            [FromQuery] string? vendorSearch,
            [FromQuery] bool? onlyWithContraRecibo,
            [FromQuery] bool? includeSupplier,
            [FromQuery] bool? includeCreditor,
            [FromQuery] bool? includeDetail,
            [FromQuery] int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? companyIdHeader,
            ITenantContext tenantContext,
            IAccountsPayableService service,
            CancellationToken ct) =>
        {
            var cid = EndpointTenantResolver.ResolveStrictCompanyId(companyId, companyIdHeader, null, tenantContext);
            if (cid <= 0) return Results.BadRequest(new { error = "Empresa requerida." });
            var res = await service.QueryVendorPaymentForecastLegacyAsync(
                cid, vendorSearch, onlyWithContraRecibo, includeSupplier ?? true, includeCreditor ?? true, includeDetail ?? false, ct);
            return res.IsSuccess ? Results.Ok(res.Value) : EndpointTenantResolver.MapFailure(res, false);
        }).RequireAuthorization().WithName("AccountsPayable_D01187PaymentForecast");
    }
}
