using System.Threading;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Routing;
using Vortex.Api.Extensions;
using Vortex.Application.Dtos;
using Vortex.Application.Features.FleetMaster.Services;
using Vortex.Application.Tenancy;

namespace Vortex.Api.Endpoints.Fleet;

public static partial class FleetUnitsEndpoints
{
    private static void MapD01178MonitoringPanelV3LegacyParity(RouteGroupBuilder fleetUnitsGroup)
    {
        fleetUnitsGroup.MapGet("/monitoring-panel-v3", async (
            [FromQuery] int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? headerCompanyId,
            ITenantContext tenantContext,
            IFleetMasterService service,
            CancellationToken ct) =>
        {
            var cid = EndpointTenantResolver.ResolveStrictCompanyId(companyId, headerCompanyId, null, tenantContext);
            if (cid <= 0) return Results.BadRequest(new { error = "Empresa requerida." });
            var res = await service.QueryMonitoringPanelV3DashboardLegacyAsync(cid, ct);
            return res.IsSuccess ? Results.Ok(res.Value) : EndpointTenantResolver.MapFailure(res);
        }).RequireAuthorization().WithName("Fleet_D01178_QueryMonitoringPanelV3");

        fleetUnitsGroup.MapPost("/monitoring-panel-v3", async (
            [FromBody] SaveMonitoringPanelV3IndicatorLegacyRequest request,
            [FromHeader(Name = "X-Company-Id")] int? headerCompanyId,
            ITenantContext tenantContext,
            IFleetMasterService service,
            CancellationToken ct) =>
        {
            var cid = EndpointTenantResolver.ResolveStrictCompanyId(request.CompanyId, headerCompanyId, null, tenantContext);
            if (cid <= 0) return Results.BadRequest(new { error = "Empresa requerida." });
            var res = await service.SaveMonitoringPanelV3IndicatorLegacyAsync(request with { CompanyId = cid }, ct);
            return res.IsSuccess ? Results.Ok(res.Value) : EndpointTenantResolver.MapFailure(res);
        }).RequireAuthorization().WithName("Fleet_D01178_SaveMonitoringPanelV3Indicator");
    }
}
