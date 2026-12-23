using System.Threading;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Routing;
using Vortex.Api.Extensions;
using Vortex.Application.Features.Governance.Services;
using Vortex.Application.Tenancy;

namespace Vortex.Api.Endpoints.Security;

public static partial class CorporateGovernanceEndpoints
{
    private static void MapWave03RoutesCatalogLegacyParity(RouteGroupBuilder group)
    {
        group.MapGet("/legacy/master-routes-browser", async (
            [FromQuery] string? routeSearch,
            [FromQuery] bool? activeOnly,
            [FromQuery] int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? headerCompanyId,
            ITenantContext tenantContext,
            ICorporateGovernanceService service,
            CancellationToken ct) =>
        {
            var cid = EndpointTenantResolver.ResolveStrictCompanyId(companyId, headerCompanyId, null, tenantContext);
            var res = await service.QueryMasterRoutesBrowseWave03Async(cid, routeSearch, activeOnly, ct);
            return res.IsSuccess ? Results.Ok(res.Value) : EndpointTenantResolver.MapFailure(res);
        }).RequireAuthorization().WithName("CorporateGovernance_MasterRoutesBrowserWave03");

        group.MapGet("/legacy/client-routes-browser", async (
            [FromQuery] string? customerSearch,
            [FromQuery] bool? activeOnly,
            [FromQuery] int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? headerCompanyId,
            ITenantContext tenantContext,
            ICorporateGovernanceService service,
            CancellationToken ct) =>
        {
            var cid = EndpointTenantResolver.ResolveStrictCompanyId(companyId, headerCompanyId, null, tenantContext);
            var res = await service.QueryClientRoutesBrowseWave03Async(cid, customerSearch, activeOnly, ct);
            return res.IsSuccess ? Results.Ok(res.Value) : EndpointTenantResolver.MapFailure(res);
        }).RequireAuthorization().WithName("CorporateGovernance_ClientRoutesBrowserWave03");

        group.MapGet("/legacy/route-checkpoints-browser", async (
            [FromQuery] int? routeId,
            [FromQuery] string? checkpointSearch,
            [FromQuery] int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? headerCompanyId,
            ITenantContext tenantContext,
            ICorporateGovernanceService service,
            CancellationToken ct) =>
        {
            var cid = EndpointTenantResolver.ResolveStrictCompanyId(companyId, headerCompanyId, null, tenantContext);
            var res = await service.QueryRouteCheckpointsBrowseWave03Async(cid, routeId, checkpointSearch, ct);
            return res.IsSuccess ? Results.Ok(res.Value) : EndpointTenantResolver.MapFailure(res);
        }).RequireAuthorization().WithName("CorporateGovernance_RouteCheckpointsBrowserWave03");

        group.MapGet("/legacy/route-transit-times-browser", async (
            [FromQuery] int? routeId,
            [FromQuery] string? vehicleConfig,
            [FromQuery] int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? headerCompanyId,
            ITenantContext tenantContext,
            ICorporateGovernanceService service,
            CancellationToken ct) =>
        {
            var cid = EndpointTenantResolver.ResolveStrictCompanyId(companyId, headerCompanyId, null, tenantContext);
            var res = await service.QueryRouteTransitTimesBrowseWave03Async(cid, routeId, vehicleConfig, ct);
            return res.IsSuccess ? Results.Ok(res.Value) : EndpointTenantResolver.MapFailure(res);
        }).RequireAuthorization().WithName("CorporateGovernance_RouteTransitTimesBrowserWave03");
    }
}
