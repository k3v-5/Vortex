using System.Threading;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Routing;
using Vortex.Api.Extensions;
using Vortex.Application.Dtos;
using Vortex.Application.Interfaces;
using Vortex.Application.Tenancy;

namespace Vortex.Api.Endpoints.Operations;

public static partial class TripTransitAuditEndpoints
{
    private static void MapD01118BitacoraViajesImpresionLegacyParity(RouteGroupBuilder group)
    {
        group.MapGet("/legacy/printable-bitacora/{assignmentOrderId:int}", async (
            int assignmentOrderId,
            [FromQuery] int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? companyIdHeader,
            ITenantContext tenantContext,
            ITripInTransitAuditService service,
            CancellationToken ct) =>
        {
            var cid = EndpointTenantResolver.ResolveStrictCompanyId(companyId, companyIdHeader, null, tenantContext);
            if (cid <= 0) return Results.BadRequest(new { error = "Empresa requerida." });
            var res = await service.GetPrintableTripBitacoraLegacyAsync(cid, assignmentOrderId, ct);
            return res.IsSuccess ? Results.Ok(res.Value) : EndpointTenantResolver.MapFailure(res);
        }).RequireAuthorization().WithName("TripTransitAudit_D01118_GetPrintableBitacora");

        group.MapPost("/legacy/printable-bitacora", async (
            [FromBody] SavePrintableTripBitacoraLegacyRequest request,
            [FromQuery] int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? companyIdHeader,
            ITenantContext tenantContext,
            ITripInTransitAuditService service,
            CancellationToken ct) =>
        {
            var cid = EndpointTenantResolver.ResolveStrictCompanyId(companyId, companyIdHeader, request.CompanyId, tenantContext);
            if (cid <= 0) return Results.BadRequest(new { error = "Empresa requerida." });
            var payload = request with
            {
                CompanyId = cid,
                User = EndpointTenantResolver.ResolveActor(request.User, tenantContext)
            };
            var res = await service.UpsertPrintableTripBitacoraDataLegacyAsync(payload, ct);
            return res.IsSuccess ? Results.Ok(res.Value) : EndpointTenantResolver.MapFailure(res);
        }).RequireAuthorization().WithName("TripTransitAudit_D01118_UpsertPrintableBitacora");
    }
}
