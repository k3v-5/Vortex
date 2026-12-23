using System;
using System.Threading;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Routing;
using Vortex.Api.Extensions;
using Vortex.Application.Interfaces;
using Vortex.Application.Tenancy;

namespace Vortex.Api.Endpoints.Security;

public static partial class CargoInsuranceEndpoints
{
    private static void MapWave03RoadAccidentsLegacyParity(RouteGroupBuilder group)
    {
        group.MapGet("/legacy/road-accidents-browser", async (
            [FromQuery] string? folio,
            [FromQuery] string? unitCode,
            [FromQuery] string? severity,
            [FromQuery] DateTime? startDateUtc,
            [FromQuery] DateTime? endDateUtc,
            [FromQuery] int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? headerCompanyId,
            ITenantContext tenantContext,
            ICargoInsuranceService service,
            CancellationToken ct) =>
        {
            var cid = EndpointTenantResolver.ResolveStrictCompanyId(companyId, headerCompanyId, null, tenantContext);
            var res = await service.QueryRoadAccidentsBrowserWave03Async(cid, folio, unitCode, severity, startDateUtc, endDateUtc, ct);
            return res.IsSuccess ? Results.Ok(res.Value) : EndpointTenantResolver.MapFailure(res);
        }).RequireAuthorization().WithName("CargoInsurance_RoadAccidentsBrowserWave03");

        group.MapGet("/legacy/road-accidents-browser/{siniestroId:int}", async (
            int siniestroId,
            [FromQuery] int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? headerCompanyId,
            ITenantContext tenantContext,
            ICargoInsuranceService service,
            CancellationToken ct) =>
        {
            var cid = EndpointTenantResolver.ResolveStrictCompanyId(companyId, headerCompanyId, null, tenantContext);
            var res = await service.GetRoadAccidentDetailWave03Async(cid, siniestroId, ct);
            return res.IsSuccess ? Results.Ok(res.Value) : EndpointTenantResolver.MapFailure(res);
        }).RequireAuthorization().WithName("CargoInsurance_RoadAccidentDetailWave03");
    }
}
