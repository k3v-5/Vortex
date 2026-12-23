using System;
using System.Threading;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Routing;
using Vortex.Application.Dtos;
using Vortex.Application.Features.CommercialChannels.Services;
using Vortex.Application.Tenancy;

namespace Vortex.Api.Endpoints.Commercial;

public static partial class CommercialChannelsEndpoints
{
    private static void MapWeeklyKilometersLegacyParity(RouteGroupBuilder group)
    {
        group.MapGet("/weekly-kilometers/legacy/weeks", async (
            [FromQuery] int? year,
            [FromQuery] int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? companyIdHeader,
            ITenantContext tenantContext,
            ICommercialChannelsExecutiveService service,
            CancellationToken ct) =>
        {
            var cid = ResolveStrictCommercialCid(companyId, companyIdHeader, null, tenantContext);
            if (cid <= 0) return Results.BadRequest(new { error = "Empresa requerida." });
            var res = await service.GetWeeklyKilometerWeeksLegacyAsync(cid, year, ct);
            return res.IsSuccess ? Results.Ok(res.Value) : Results.BadRequest(new { error = res.Error });
        }).WithName("CommercialChannels_GetLegacyWeeklyWeeks");

        group.MapGet("/weekly-kilometers/legacy", async (
            [FromQuery] DateTime? startDate,
            [FromQuery] DateTime? endDate,
            [FromQuery] int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? companyIdHeader,
            ITenantContext tenantContext,
            ICommercialChannelsExecutiveService service,
            CancellationToken ct) =>
        {
            var cid = ResolveStrictCommercialCid(companyId, companyIdHeader, null, tenantContext);
            if (cid <= 0) return Results.BadRequest(new { error = "Empresa requerida." });
            var res = await service.ListWeeklyKilometersLegacyAsync(cid, startDate, endDate, ct);
            return res.IsSuccess ? Results.Ok(res.Value) : Results.BadRequest(new { error = res.Error });
        }).WithName("CommercialChannels_ListLegacyWeeklyKilometers");

        group.MapPost("/weekly-kilometers/legacy", async (
            [FromBody] SaveWeeklyKilometerLegacyRequest request,
            [FromQuery] int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? companyIdHeader,
            ITenantContext tenantContext,
            ICommercialChannelsExecutiveService service,
            CancellationToken ct) =>
        {
            var cid = ResolveStrictCommercialCid(companyId, companyIdHeader, request.CompanyId, tenantContext);
            if (cid <= 0) return Results.BadRequest(new { error = "Empresa requerida." });
            var actor = !string.IsNullOrWhiteSpace(request.User) ? request.User : (tenantContext.CurrentUser ?? "SYSTEM");
            var res = await service.SaveWeeklyKilometerLegacyAsync(cid, request, actor, ct);
            return res.IsSuccess ? Results.Ok(res.Value) : Results.BadRequest(new { error = res.Error });
        }).WithName("CommercialChannels_SaveLegacyWeeklyKilometers");

        group.MapDelete("/weekly-kilometers/legacy/{id:int}", async (
            int id,
            [FromQuery] int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? companyIdHeader,
            [FromQuery] string? user,
            ITenantContext tenantContext,
            ICommercialChannelsExecutiveService service,
            CancellationToken ct) =>
        {
            var cid = ResolveStrictCommercialCid(companyId, companyIdHeader, null, tenantContext);
            if (cid <= 0) return Results.BadRequest(new { error = "Empresa requerida." });
            var actor = !string.IsNullOrWhiteSpace(user) ? user : (tenantContext.CurrentUser ?? "SYSTEM");
            var res = await service.DeleteWeeklyKilometerLegacyAsync(cid, id, actor, ct);
            return res.IsSuccess ? Results.Ok(new { message = res.Value }) : Results.BadRequest(new { error = res.Error });
        }).WithName("CommercialChannels_DeleteLegacyWeeklyKilometers");
    }

    private static int ResolveStrictCommercialCid(int? q, int? h, int? b, ITenantContext ctx) =>
        q is > 0 ? q.Value : (h is > 0 ? h.Value : (b is > 0 ? b.Value : (ctx.CurrentCompanyId > 0 ? ctx.CurrentCompanyId : 0)));
}
