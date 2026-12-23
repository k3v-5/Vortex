using System;
using System.Threading;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Routing;
using Vortex.Api.Extensions;
using Vortex.Application.Interfaces;
using Vortex.Application.Tenancy;

namespace Vortex.Api.Endpoints.Operations;

public static partial class OccupationalHealthEndpoints
{
    public static void MapD01203MedicalHistoryReportLegacyParity(RouteGroupBuilder group)
    {
        // L1105 brwReporteHistorialMedico.aspx
        group.MapGet("/legacy/medical-history-report", async (
            [FromQuery] DateTime? startDateUtc,
            [FromQuery] DateTime? endDateUtc,
            [FromQuery] string? operatorName,
            [FromQuery] int? age,
            [FromQuery] int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? headerCompanyId,
            ITenantContext tenantContext,
            IOccupationalHealthService service,
            CancellationToken ct) =>
        {
            var cid = EndpointTenantResolver.ResolveStrictCompanyId(companyId, headerCompanyId, null, tenantContext);
            var res = await service.QueryMedicalHistoryReportLegacyAsync(
                cid,
                startDateUtc,
                endDateUtc,
                operatorName,
                age,
                ct);
            return res.IsSuccess ? Results.Ok(res.Value) : EndpointTenantResolver.MapFailure(res);
        }).RequireAuthorization().WithName("OccupationalHealth_MedicalHistoryReportD01203");
    }
}
