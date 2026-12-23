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
    private static int ResolveStrictTelecomCompanyId(
        int? queryCompanyId,
        int? headerCompanyId,
        int? bodyCompanyId,
        ITenantContext ctx) =>
        queryCompanyId is > 0 ? queryCompanyId.Value
        : headerCompanyId is > 0 ? headerCompanyId.Value
        : bodyCompanyId is > 0 ? bodyCompanyId.Value
        : ctx.CurrentCompanyId > 0 ? ctx.CurrentCompanyId : 0;

    private static void MapBusinessLinesLegacyParityEndpoints(RouteGroupBuilder group)
    {
        group.MapGet("/business-lines/legacy/owners", async (
            [FromQuery] int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? companyIdHeader,
            ITenantContext tenantContext,
            ITelecomMobileDeviceService service,
            CancellationToken ct) =>
        {
            var cid = ResolveStrictTelecomCompanyId(companyId, companyIdHeader, null, tenantContext);
            if (cid <= 0) return Results.BadRequest(new { error = "Empresa requerida." });
            var res = await service.GetBusinessLineOwnersLegacyAsync(cid, ct);
            return res.IsSuccess ? Results.Ok(res.Value) : Results.BadRequest(new { error = res.Error });
        }).WithName("Telecom_GetLegacyBusinessLineOwners");

        group.MapGet("/business-lines/legacy", async (
            [FromQuery] int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? companyIdHeader,
            ITenantContext tenantContext,
            ITelecomMobileDeviceService service,
            CancellationToken ct) =>
        {
            var cid = ResolveStrictTelecomCompanyId(companyId, companyIdHeader, null, tenantContext);
            if (cid <= 0) return Results.BadRequest(new { error = "Empresa requerida." });
            var res = await service.ListBusinessLinesLegacyAsync(cid, ct);
            return res.IsSuccess ? Results.Ok(res.Value) : Results.BadRequest(new { error = res.Error });
        }).WithName("Telecom_ListLegacyBusinessLines");

        group.MapGet("/business-lines/legacy/{id:int}", async (
            int id,
            [FromQuery] int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? companyIdHeader,
            ITenantContext tenantContext,
            ITelecomMobileDeviceService service,
            CancellationToken ct) =>
        {
            var cid = ResolveStrictTelecomCompanyId(companyId, companyIdHeader, null, tenantContext);
            if (cid <= 0) return Results.BadRequest(new { error = "Empresa requerida." });
            var res = await service.GetBusinessLineByIdLegacyAsync(cid, id, ct);
            return res.IsSuccess ? Results.Ok(res.Value) : Results.BadRequest(new { error = res.Error });
        }).WithName("Telecom_GetLegacyBusinessLineById");

        group.MapPost("/business-lines/legacy", async (
            [FromQuery] int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? companyIdHeader,
            [FromBody] SaveBusinessLineLegacyRequest request,
            ITenantContext tenantContext,
            ITelecomMobileDeviceService service,
            CancellationToken ct) =>
        {
            var cid = ResolveStrictTelecomCompanyId(companyId, companyIdHeader, request.CompanyId, tenantContext);
            if (cid <= 0) return Results.BadRequest(new { error = "Empresa requerida." });
            var res = await service.SaveBusinessLineLegacyAsync(cid, request, tenantContext.CurrentUser ?? "SYSTEM", ct);
            return res.IsSuccess ? Results.Ok(res.Value) : Results.BadRequest(new { error = res.Error });
        }).WithName("Telecom_SaveLegacyBusinessLine");

        group.MapDelete("/business-lines/legacy/{id:int}", async (
            int id,
            [FromQuery] int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? companyIdHeader,
            ITenantContext tenantContext,
            ITelecomMobileDeviceService service,
            CancellationToken ct) =>
        {
            var cid = ResolveStrictTelecomCompanyId(companyId, companyIdHeader, null, tenantContext);
            if (cid <= 0) return Results.BadRequest(new { error = "Empresa requerida." });
            var res = await service.DeleteBusinessLineLegacyAsync(cid, id, tenantContext.CurrentUser ?? "SYSTEM", ct);
            return res.IsSuccess ? Results.Ok(new { message = res.Value }) : Results.BadRequest(new { error = res.Error });
        }).WithName("Telecom_DeleteLegacyBusinessLine");
    }
}
