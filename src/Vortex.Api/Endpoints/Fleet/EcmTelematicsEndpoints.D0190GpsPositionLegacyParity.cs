using System;
using System.Threading;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Routing;
using Vortex.Application.Dtos;
using Vortex.Application.Services;
using Vortex.Application.Tenancy;

namespace Vortex.Api.Endpoints.Fleet;

public static partial class EcmTelematicsEndpoints
{
    private static void MapD0190GpsPositionLegacyParity(RouteGroupBuilder group)
    {
        group.MapGet("/legacy/gps-position-detail/{unitId:int}", async (
            int unitId,
            [FromQuery] int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? companyIdHeader,
            ITenantContext tenantContext,
            IEcmTelematicsAndGpsService service,
            CancellationToken ct) =>
        {
            int cid = companyId ?? companyIdHeader ?? tenantContext.CurrentCompanyId;
            if (cid <= 0) return Results.BadRequest(new { error = "Empresa requerida." });
            var result = await service.GetGpsUnitPositionDetailLegacyAsync(cid, unitId, ct);
            if (!result.IsSuccess) return Results.BadRequest(new { error = result.Error });
            return result.Value != null
                ? Results.Ok(result.Value)
                : Results.NotFound(new { error = "No existe posición GPS registrada para la unidad." });
        }).WithName("EcmTelematics_GetLegacyGpsUnitPositionDetail");

        group.MapGet("/legacy/gps-position-detail/{unitId:int}/history", async (
            int unitId,
            [FromQuery] int? companyId,
            [FromQuery] DateTime? fromUtc,
            [FromQuery] DateTime? toUtc,
            [FromQuery] int? limit,
            [FromHeader(Name = "X-Company-Id")] int? companyIdHeader,
            ITenantContext tenantContext,
            IEcmTelematicsAndGpsService service,
            CancellationToken ct) =>
        {
            int cid = companyId ?? companyIdHeader ?? tenantContext.CurrentCompanyId;
            if (cid <= 0) return Results.BadRequest(new { error = "Empresa requerida." });
            var result = await service.GetGpsUnitPositionHistoryLegacyAsync(cid, unitId, fromUtc, toUtc, limit ?? 100, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(new { error = result.Error });
        }).WithName("EcmTelematics_GetLegacyGpsUnitPositionHistory");

        group.MapPost("/legacy/gps-position-detail", async (
            [FromBody] SaveGpsUnitPositionLegacyRequest request,
            [FromHeader(Name = "X-Company-Id")] int? companyIdHeader,
            ITenantContext tenantContext,
            IEcmTelematicsAndGpsService service,
            CancellationToken ct) =>
        {
            int cid = request.CompanyId > 0 ? request.CompanyId : (companyIdHeader ?? tenantContext.CurrentCompanyId);
            if (cid <= 0) return Results.BadRequest(new { error = "Empresa requerida." });
            var req = request with { CompanyId = cid, User = tenantContext.CurrentUser ?? request.User };
            var result = await service.SaveGpsUnitPositionDetailLegacyAsync(req, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(new { error = result.Error });
        }).WithName("EcmTelematics_SaveLegacyGpsUnitPositionDetail");
    }
}
