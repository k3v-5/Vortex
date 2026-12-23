using System.Threading;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Routing;
using Vortex.Api.Extensions;
using Vortex.Application.Features.AssignmentOrders.Services;
using Vortex.Application.Tenancy;

namespace Vortex.Api.Endpoints.Fleet;

public static partial class AssignmentOrdersEndpoints
{
    private static void MapD01176DispatchBrowseLegacyParity(RouteGroupBuilder assignmentOrdersGroup)
    {
        assignmentOrdersGroup.MapGet("/legacy-dispatch-browse", async (
            [FromQuery] int? companyId,
            [FromQuery] string? folio,
            [FromQuery] string? status,
            [FromQuery] string? origin,
            [FromQuery] string? destination,
            [FromQuery] string? driverName,
            [FromQuery] string? unitEconomic,
            [FromHeader(Name = "X-Company-Id")] int? headerCompanyId,
            ITenantContext tenantContext,
            IAssignmentOrderService service,
            CancellationToken ct) =>
        {
            var cid = EndpointTenantResolver.ResolveStrictCompanyId(companyId, headerCompanyId, null, tenantContext);
            if (cid <= 0) return Results.BadRequest(new { error = "Empresa requerida." });
            var res = await service.QueryAssignmentOrdersLegacyBrowseAsync(
                cid, folio, status, origin, destination, driverName, unitEconomic, ct);
            return res.IsSuccess ? Results.Ok(res.Value) : EndpointTenantResolver.MapFailure(res);
        }).RequireAuthorization().WithName("AssignmentOrders_D01176_LegacyDispatchBrowse");
    }
}
