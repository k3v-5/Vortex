using System;
using System.Threading;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Routing;
using Vortex.Api.Extensions;
using Vortex.Application.Features.TireLifecycle.Services;
using Vortex.Application.Tenancy;

namespace Vortex.Api.Endpoints.Fleet;

public static partial class TireLifecycleEndpoints
{
    private static void MapD01204TireReportsLegacyParity(RouteGroupBuilder group)
    {
        // L1108 brwReporteInspecciones.aspx
        group.MapGet("/legacy/tire-inspections-report", async (
            [FromQuery] int? inspectionId,
            [FromQuery] string? unitCode,
            [FromQuery] string? tireEconomicNumber,
            [FromQuery] string? positionCode,
            [FromQuery] string? damageFilter,
            [FromQuery] string? inspectorName,
            [FromQuery] decimal? maxAverageDepthMm,
            [FromQuery] DateTime? startDateUtc,
            [FromQuery] DateTime? endDateUtc,
            [FromQuery] int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? headerCompanyId,
            ITenantContext tenantContext,
            ITireLifecycleService service,
            CancellationToken ct) =>
        {
            var cid = EndpointTenantResolver.ResolveStrictCompanyId(companyId, headerCompanyId, null, tenantContext);
            var res = await service.QueryTireInspectionsReportLegacyAsync(
                cid,
                inspectionId,
                unitCode,
                tireEconomicNumber,
                positionCode,
                damageFilter,
                inspectorName,
                maxAverageDepthMm,
                startDateUtc,
                endDateUtc,
                ct);
            return res.IsSuccess ? Results.Ok(res.Value) : EndpointTenantResolver.MapFailure(res);
        }).RequireAuthorization().WithName("TireLifecycle_TireInspectionsReportD01204");

        // L1113 brwReporteLlantas.aspx
        group.MapGet("/legacy/tires-master-report", async (
            [FromQuery] int? tireId,
            [FromQuery] string? warehouseName,
            [FromQuery] string? economicNumber,
            [FromQuery] string? status,
            [FromQuery] string? treadPatternType,
            [FromQuery] decimal? maxTreadDepthMm,
            [FromQuery] decimal? minCost,
            [FromQuery] DateTime? startDateUtc,
            [FromQuery] DateTime? endDateUtc,
            [FromQuery] int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? headerCompanyId,
            ITenantContext tenantContext,
            ITireLifecycleService service,
            CancellationToken ct) =>
        {
            var cid = EndpointTenantResolver.ResolveStrictCompanyId(companyId, headerCompanyId, null, tenantContext);
            var res = await service.QueryTiresMasterReportLegacyAsync(
                cid,
                tireId,
                warehouseName,
                economicNumber,
                status,
                treadPatternType,
                maxTreadDepthMm,
                minCost,
                startDateUtc,
                endDateUtc,
                ct);
            return res.IsSuccess ? Results.Ok(res.Value) : EndpointTenantResolver.MapFailure(res);
        }).RequireAuthorization().WithName("TireLifecycle_TiresMasterReportWave01");
    }
}
