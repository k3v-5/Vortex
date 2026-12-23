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
    private static void MapWave19InvoicesOtherEndpoints(RouteGroupBuilder group)
    {
        group.MapPost("/wave19/client-stamping-requirement", async (
            [FromBody] ClientStampingRequirementWave19Request request,
            [FromQuery] int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? headerCompanyId,
            ITenantContext tenantContext,
            IValidator<ClientStampingRequirementWave19Request> validator,
            IInvoiceService service,
            CancellationToken ct) =>
        {
            var cid = EndpointTenantResolver.ResolveStrictCompanyId(companyId, headerCompanyId, request.CompanyId, tenantContext);
            var normalized = request with { CompanyId = cid };
            if (await EndpointTenantResolver.ValidateRequestAsync(validator, normalized, ct) is { } validationError)
                return validationError;

            var res = await service.SaveClientStampingRequirementWave19Async(normalized, ct);
            return res.IsSuccess ? Results.Ok(new { requirementId = res.Value }) : EndpointTenantResolver.MapFailure(res);
        }).RequireAuthorization().WithName("Invoices_Wave19ClientStampingRequirement");

        group.MapGet("/wave19/forecast-and-client-balances", async (
            [FromQuery] int? customerId,
            [FromQuery] int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? headerCompanyId,
            ITenantContext tenantContext,
            IInvoiceService service,
            CancellationToken ct) =>
        {
            var cid = EndpointTenantResolver.ResolveStrictCompanyId(companyId, headerCompanyId, null, tenantContext);
            var res = await service.GetBillingForecastAndClientBalancesWave19Async(cid, customerId, ct);
            return res.IsSuccess ? Results.Ok(res.Value) : EndpointTenantResolver.MapFailure(res);
        }).RequireAuthorization().WithName("Invoices_Wave19ForecastAndClientBalances");
    }
}
