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
    private static void MapWave01MaintenanceReportsLegacyParity(RouteGroupBuilder group)
    {
        // L1116 brwReporteMtto.aspx
        group.MapGet("/legacy/weekly-maintenance-report", async (
            [FromQuery] DateTime? startDateUtc,
            [FromQuery] DateTime? endDateUtc,
            [FromQuery] string? unitCode,
            [FromQuery] int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? headerCompanyId,
            ITenantContext tenantContext,
            IWorkOrderService service,
            CancellationToken ct) =>
        {
            var cid = EndpointTenantResolver.ResolveStrictCompanyId(companyId, headerCompanyId, null, tenantContext);
            var res = await service.QueryWeeklyMaintenanceDetailReportLegacyAsync(cid, startDateUtc, endDateUtc, unitCode, ct);
            return res.IsSuccess ? Results.Ok(res.Value) : EndpointTenantResolver.MapFailure(res);
        }).RequireAuthorization().WithName("WorkOrders_WeeklyMaintenanceReportWave01");

        // L1117 brwReporteMttoPorDia.aspx
        group.MapGet("/legacy/maintenance-by-day-report", async (
            [FromQuery] DateTime? startDateUtc,
            [FromQuery] DateTime? endDateUtc,
            [FromQuery] int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? headerCompanyId,
            ITenantContext tenantContext,
            IWorkOrderService service,
            CancellationToken ct) =>
        {
            var cid = EndpointTenantResolver.ResolveStrictCompanyId(companyId, headerCompanyId, null, tenantContext);
            var res = await service.QueryMaintenanceByDayReportLegacyAsync(cid, startDateUtc, endDateUtc, ct);
            return res.IsSuccess ? Results.Ok(res.Value) : EndpointTenantResolver.MapFailure(res);
        }).RequireAuthorization().WithName("WorkOrders_MaintenanceByDayReportWave01");

        // L1118 brwReporteMttoPorUnidad.aspx
        group.MapGet("/legacy/maintenance-by-unit-report", async (
            [FromQuery] DateTime? startDateUtc,
            [FromQuery] DateTime? endDateUtc,
            [FromQuery] string? unitCode,
            [FromQuery] int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? headerCompanyId,
            ITenantContext tenantContext,
            IWorkOrderService service,
            CancellationToken ct) =>
        {
            var cid = EndpointTenantResolver.ResolveStrictCompanyId(companyId, headerCompanyId, null, tenantContext);
            var res = await service.QueryMaintenanceByUnitReportLegacyAsync(cid, startDateUtc, endDateUtc, unitCode, ct);
            return res.IsSuccess ? Results.Ok(res.Value) : EndpointTenantResolver.MapFailure(res);
        }).RequireAuthorization().WithName("WorkOrders_MaintenanceByUnitReportWave01");
    }
}
