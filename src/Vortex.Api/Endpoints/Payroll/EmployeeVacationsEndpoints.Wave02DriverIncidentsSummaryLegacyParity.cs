using System;
using System.Threading;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Routing;
using Vortex.Api.Extensions;
using Vortex.Application.Interfaces;
using Vortex.Application.Tenancy;

namespace Vortex.Api.Endpoints.Payroll;

public static partial class EmployeeVacationsEndpoints
{
    private static void MapWave02DriverIncidentsSummaryLegacyParity(RouteGroupBuilder group)
    {
        group.MapGet("/legacy/driver-incidents-summary-report", async (
            [FromQuery] DateTime? startDateUtc,
            [FromQuery] DateTime? endDateUtc,
            [FromQuery] string? employeeSearch,
            [FromQuery] string? incidentTypeCode,
            [FromQuery] int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? headerCompanyId,
            ITenantContext tenantContext,
            IEmployeeVacationIncidentService service,
            CancellationToken ct) =>
        {
            var cid = EndpointTenantResolver.ResolveStrictCompanyId(companyId, headerCompanyId, null, tenantContext);
            var res = await service.QueryDriverIncidentsSummaryWave02Async(cid, startDateUtc, endDateUtc, employeeSearch, incidentTypeCode, ct);
            return res.IsSuccess ? Results.Ok(res.Value) : EndpointTenantResolver.MapFailure(res);
        }).RequireAuthorization().WithName("EmployeeVacations_DriverIncidentsSummaryReportWave02");
    }
}
