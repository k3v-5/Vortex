using System;
using System.Threading;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Routing;
using Vortex.Api.Extensions;
using Vortex.Application.Interfaces;
using Vortex.Application.Tenancy;

namespace Vortex.Api.Endpoints.Credit;

public static partial class CollectionsAndAgingEndpoints
{
    private static void MapD01187ForecastsLegacyParity(RouteGroupBuilder group)
    {
        group.MapGet("/legacy/dynamic-forecast", async (
            [FromQuery] DateTime? cutoffDateUtc,
            [FromQuery] int? intervalDays,
            [FromQuery] int? customerId,
            [FromQuery] bool? showDetail,
            [FromQuery] int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? companyIdHeader,
            ITenantContext tenantContext,
            ICollectionsAndAgingService service,
            CancellationToken ct) =>
        {
            var cid = EndpointTenantResolver.ResolveStrictCompanyId(companyId, companyIdHeader, null, tenantContext);
            if (cid <= 0) return Results.BadRequest(new { error = "Empresa requerida." });
            var res = await service.QueryDynamicCollectionForecastLegacyAsync(
                cid, cutoffDateUtc, intervalDays ?? 7, customerId, showDetail ?? false, ct);
            return res.IsSuccess ? Results.Ok(res.Value) : EndpointTenantResolver.MapFailure(res, false);
        }).RequireAuthorization().WithName("Collections_D01187DynamicForecast");

        group.MapGet("/legacy/scheduled-projection", async (
            [FromQuery] DateTime? startDateUtc,
            [FromQuery] DateTime? endDateUtc,
            [FromQuery] string? timeInterval,
            [FromQuery] string? includeCustomers,
            [FromQuery] string? excludeCustomers,
            [FromQuery] int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? companyIdHeader,
            ITenantContext tenantContext,
            ICollectionsAndAgingService service,
            CancellationToken ct) =>
        {
            var cid = EndpointTenantResolver.ResolveStrictCompanyId(companyId, companyIdHeader, null, tenantContext);
            if (cid <= 0) return Results.BadRequest(new { error = "Empresa requerida." });
            var res = await service.QueryScheduledCollectionsProjectionLegacyAsync(
                cid, startDateUtc, endDateUtc, timeInterval, includeCustomers, excludeCustomers, ct);
            return res.IsSuccess ? Results.Ok(res.Value) : EndpointTenantResolver.MapFailure(res, false);
        }).RequireAuthorization().WithName("Collections_D01187ScheduledProjection");
    }
}
