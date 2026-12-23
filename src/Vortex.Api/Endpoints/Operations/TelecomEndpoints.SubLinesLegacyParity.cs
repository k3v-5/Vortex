using System.Threading;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Routing;
using Vortex.Application.Dtos;
using Vortex.Application.Features.Telecom.Services;
using Vortex.Application.Tenancy;

namespace Vortex.Api.Endpoints.Operations;

public static partial class TelecomEndpoints
{
    private static void MapBusinessSubLinesLegacyParityEndpoints(RouteGroupBuilder group)
    {
        group.MapGet("/business-lines/legacy/sub-lines", async (
            [FromQuery] int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? companyIdHeader,
            ITenantContext tenantContext,
            ITelecomMobileDeviceService service,
            CancellationToken ct) =>
        {
            var cid = ResolveStrictTelecomCompanyId(companyId, companyIdHeader, null, tenantContext);
            if (cid <= 0) return Results.BadRequest(new { error = "Empresa requerida." });
            var res = await service.ListBusinessSubLinesLegacyAsync(cid, ct);
            return res.IsSuccess ? Results.Ok(res.Value) : Results.BadRequest(new { error = res.Error });
        }).WithName("Telecom_ListLegacyBusinessSubLines");

        group.MapGet("/business-lines/legacy/sub-lines/{id:int}", async (
            int id,
            [FromQuery] int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? companyIdHeader,
            ITenantContext tenantContext,
            ITelecomMobileDeviceService service,
            CancellationToken ct) =>
        {
            var cid = ResolveStrictTelecomCompanyId(companyId, companyIdHeader, null, tenantContext);
            if (cid <= 0) return Results.BadRequest(new { error = "Empresa requerida." });
            var res = await service.GetBusinessSubLineByIdLegacyAsync(cid, id, ct);
            return res.IsSuccess ? Results.Ok(res.Value) : Results.NotFound(new { error = res.Error });
        }).WithName("Telecom_GetLegacyBusinessSubLineById");

        group.MapPost("/business-lines/legacy/sub-lines", async (
            [FromBody] SaveBusinessSubLineLegacyRequest request,
            [FromQuery] int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? companyIdHeader,
            ITenantContext tenantContext,
            ITelecomMobileDeviceService service,
            CancellationToken ct) =>
        {
            var cid = ResolveStrictTelecomCompanyId(companyId, companyIdHeader, request.CompanyId, tenantContext);
            if (cid <= 0) return Results.BadRequest(new { error = "Empresa requerida." });
            var actor = string.IsNullOrWhiteSpace(request.User)
                ? (tenantContext.CurrentUser ?? "SYSTEM")
                : request.User.Trim();
            var res = await service.SaveBusinessSubLineLegacyAsync(cid, request, actor, ct);
            return res.IsSuccess ? Results.Ok(res.Value) : Results.BadRequest(new { error = res.Error });
        }).WithName("Telecom_SaveLegacyBusinessSubLine");

        group.MapDelete("/business-lines/legacy/sub-lines/{id:int}", async (
            int id,
            [FromQuery] int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? companyIdHeader,
            ITenantContext tenantContext,
            ITelecomMobileDeviceService service,
            CancellationToken ct) =>
        {
            var cid = ResolveStrictTelecomCompanyId(companyId, companyIdHeader, null, tenantContext);
            if (cid <= 0) return Results.BadRequest(new { error = "Empresa requerida." });
            var actor = tenantContext.CurrentUser ?? "SYSTEM";
            var res = await service.DeleteBusinessSubLineLegacyAsync(cid, id, actor, ct);
            return res.IsSuccess ? Results.Ok(new { message = res.Value }) : Results.BadRequest(new { error = res.Error });
        }).WithName("Telecom_DeleteLegacyBusinessSubLine");
    }
}
