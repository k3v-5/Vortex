using System.Threading;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Routing;
using Vortex.Api.Extensions;
using Vortex.Application.Dtos;
using Vortex.Application.Features.TrafficControlAndTripTracking.Services;
using Vortex.Application.Tenancy;

namespace Vortex.Api.Endpoints.Operations;

public static partial class TrafficControlTripTrackingEndpoints
{
    private static void MapAlertaEmpresaLegacyParity(RouteGroupBuilder group)
    {
        group.MapGet("/legacy/company-alert-banner", async (
            [FromQuery] int? companyId,
            [FromQuery] string? titleOverride,
            [FromQuery] string? redAlertMessageOverride,
            [FromHeader(Name = "X-Company-Id")] int? companyIdHeader,
            ITenantContext tenantContext,
            ITrafficControlAndTripTrackingService service,
            CancellationToken ct) =>
        {
            var cid = EndpointTenantResolver.ResolveStrictCompanyId(companyId, companyIdHeader, null, tenantContext);
            if (cid <= 0) return Results.BadRequest(new { error = "Empresa requerida." });
            var res = await service.EvaluateCompanyAlertBannerLegacyAsync(
                new EvaluateCompanyAlertBannerLegacyRequest(cid, titleOverride, redAlertMessageOverride), ct);
            return res.IsSuccess ? Results.Ok(res.Value) : EndpointTenantResolver.MapFailure(res);
        }).RequireAuthorization().WithName("TrafficControl_D01117_GetCompanyAlertBanner");

        group.MapPost("/legacy/company-alert-banner/evaluate", async (
            [FromBody] EvaluateCompanyAlertBannerLegacyRequest request,
            [FromQuery] int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? companyIdHeader,
            ITenantContext tenantContext,
            ITrafficControlAndTripTrackingService service,
            CancellationToken ct) =>
        {
            var cid = EndpointTenantResolver.ResolveStrictCompanyId(companyId, companyIdHeader, request.CompanyId, tenantContext);
            if (cid <= 0) return Results.BadRequest(new { error = "Empresa requerida." });
            var res = await service.EvaluateCompanyAlertBannerLegacyAsync(request with { CompanyId = cid }, ct);
            return res.IsSuccess ? Results.Ok(res.Value) : EndpointTenantResolver.MapFailure(res);
        }).RequireAuthorization().WithName("TrafficControl_D01117_EvaluateCompanyAlertBanner");
    }
}
