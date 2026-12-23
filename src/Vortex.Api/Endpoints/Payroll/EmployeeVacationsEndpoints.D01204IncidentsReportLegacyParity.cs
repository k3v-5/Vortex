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
    private static void MapD01204IncidentsReportLegacyParity(RouteGroupBuilder group)
    {
        // L1107 brwReporteIncidencias.aspx (stp_reporteVacaciones_list)
        group.MapGet("/legacy/vacation-incidents-report", async (
            [FromQuery] DateTime? startDateUtc,
            [FromQuery] DateTime? endDateUtc,
            [FromQuery] string? employeeName,
            [FromQuery] string? recordKind,
            [FromQuery] int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? headerCompanyId,
            ITenantContext tenantContext,
            IEmployeeVacationIncidentService service,
            CancellationToken ct) =>
        {
            var cid = EndpointTenantResolver.ResolveStrictCompanyId(companyId, headerCompanyId, null, tenantContext);
            var res = await service.QueryVacationIncidentsReportLegacyAsync(
                cid,
                startDateUtc,
                endDateUtc,
                employeeName,
                recordKind,
                ct);
            return res.IsSuccess ? Results.Ok(res.Value) : EndpointTenantResolver.MapFailure(res);
        }).RequireAuthorization().WithName("Vacation_IncidentsReportD01204");
    }
}
