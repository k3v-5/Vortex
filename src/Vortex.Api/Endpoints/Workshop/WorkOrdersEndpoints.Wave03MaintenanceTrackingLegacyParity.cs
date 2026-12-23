using System;
using System.Threading;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Routing;
using Vortex.Api.Extensions;
using Vortex.Application.Features.Workshop.Services;
using Vortex.Application.Tenancy;

namespace Vortex.Api.Endpoints.Workshop;

public static partial class WorkOrdersEndpoints
{
    private static void MapWave03MaintenanceTrackingLegacyParity(RouteGroupBuilder group)
    {
        group.MapGet("/legacy/maintenance-incidents-tracking", async (
            [FromQuery] string? unitCode,
            [FromQuery] string? status,
            [FromQuery] DateTime? startDateUtc,
            [FromQuery] DateTime? endDateUtc,
            [FromQuery] int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? headerCompanyId,
            ITenantContext tenantContext,
            IWorkOrderService service,
            CancellationToken ct) =>
        {
            var cid = EndpointTenantResolver.ResolveStrictCompanyId(companyId, headerCompanyId, null, tenantContext);
            var res = await service.QueryMaintenanceIncidentsTrackingWave03Async(cid, unitCode, status, startDateUtc, endDateUtc, ct);
            return res.IsSuccess ? Results.Ok(res.Value) : EndpointTenantResolver.MapFailure(res);
        }).RequireAuthorization().WithName("WorkOrders_MaintenanceIncidentsTrackingWave03");

        group.MapGet("/legacy/external-maintenance-tracking", async (
            [FromQuery] string? workshopName,
            [FromQuery] string? unitCode,
            [FromQuery] string? status,
            [FromQuery] int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? headerCompanyId,
            ITenantContext tenantContext,
            IWorkOrderService service,
            CancellationToken ct) =>
        {
            var cid = EndpointTenantResolver.ResolveStrictCompanyId(companyId, headerCompanyId, null, tenantContext);
            var res = await service.QueryExternalMaintenanceTrackingWave03Async(cid, workshopName, unitCode, status, ct);
            return res.IsSuccess ? Results.Ok(res.Value) : EndpointTenantResolver.MapFailure(res);
        }).RequireAuthorization().WithName("WorkOrders_ExternalMaintenanceTrackingWave03");
    }
}
