using System;
using System.Threading;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Routing;
using Vortex.Api.Extensions;
using Vortex.Application.Features.FleetMaster.Services;
using Vortex.Application.Tenancy;

namespace Vortex.Api.Endpoints.Fleet;

public static partial class FleetUnitsEndpoints
{
    private static void MapD01200CustomerEvidencesReportLegacyParity(RouteGroupBuilder group)
    {
        // L1086 brwReporteEvidenciasCliente.aspx
        group.MapGet("/legacy/customer-evidences-report", async (
            [FromQuery] DateTime? startDateUtc,
            [FromQuery] DateTime? endDateUtc,
            [FromQuery] string? tripFolio,
            [FromQuery] string? tractorNumber,
            [FromQuery] string? driverName,
            [FromQuery] string? dossierFolio,
            [FromQuery] bool? isReleasedForBilling,
            [FromQuery] string? attachmentTypeCode,
            [FromQuery] string? attachmentTypeName,
            [FromQuery] string? clientName,
            [FromQuery] string? notesOrOrderRef,
            [FromQuery] int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? headerCompanyId,
            ITenantContext tenantContext,
            IFleetMasterService service,
            CancellationToken ct) =>
        {
            var cid = EndpointTenantResolver.ResolveStrictCompanyId(companyId, headerCompanyId, null, tenantContext);
            var res = await service.QueryCustomerEvidencesReportLegacyAsync(
                cid,
                startDateUtc,
                endDateUtc,
                tripFolio,
                tractorNumber,
                driverName,
                dossierFolio,
                isReleasedForBilling,
                attachmentTypeCode,
                attachmentTypeName,
                clientName,
                notesOrOrderRef,
                ct);
            return res.IsSuccess ? Results.Ok(res.Value) : EndpointTenantResolver.MapFailure(res);
        }).RequireAuthorization().WithName("FleetUnits_CustomerEvidencesReportD01200");
    }
}
