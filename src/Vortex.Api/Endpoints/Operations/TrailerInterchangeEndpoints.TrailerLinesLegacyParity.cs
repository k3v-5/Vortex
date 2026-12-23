using System.Threading;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Routing;
using Vortex.Application.Dtos;
using Vortex.Application.Interfaces;
using Vortex.Application.Tenancy;

namespace Vortex.Api.Endpoints.Operations;

public static partial class TrailerInterchangeEndpoints
{
    private static void MapTrailerLinesLegacyParityEndpoints(RouteGroupBuilder group)
    {
        group.MapGet("/legacy/lines", async (
            [FromQuery] string? filter,
            [FromQuery] int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? companyIdHeader,
            ITenantContext tenantContext,
            ITrailerInterchangeService service,
            CancellationToken ct) =>
        {
            var cid = ResolveStrictInterchangeCompanyId(companyId, companyIdHeader, null, tenantContext);
            if (cid <= 0) return Results.BadRequest(new { error = "Empresa requerida." });
            var res = await service.ListTrailerLinesLegacyAsync(cid, filter, ct);
            return res.IsSuccess ? Results.Ok(res.Value) : Results.BadRequest(new { error = res.Error });
        }).WithName("TrailerInterchange_ListLegacyLines");

        group.MapGet("/legacy/lines/{id:int}", async (
            int id,
            [FromQuery] int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? companyIdHeader,
            ITenantContext tenantContext,
            ITrailerInterchangeService service,
            CancellationToken ct) =>
        {
            var cid = ResolveStrictInterchangeCompanyId(companyId, companyIdHeader, null, tenantContext);
            if (cid <= 0) return Results.BadRequest(new { error = "Empresa requerida." });
            var res = await service.GetTrailerLineByIdLegacyAsync(cid, id, ct);
            return res.IsSuccess ? Results.Ok(res.Value) : Results.BadRequest(new { error = res.Error });
        }).WithName("TrailerInterchange_GetLegacyLineById");

        group.MapPost("/legacy/lines", async (
            [FromQuery] int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? companyIdHeader,
            [FromBody] SaveTrailerLineLegacyRequest request,
            ITenantContext tenantContext,
            ITrailerInterchangeService service,
            CancellationToken ct) =>
        {
            var cid = ResolveStrictInterchangeCompanyId(companyId, companyIdHeader, request.CompanyId, tenantContext);
            if (cid <= 0) return Results.BadRequest(new { error = "Empresa requerida." });
            var res = await service.SaveTrailerLineLegacyAsync(cid, request, tenantContext.CurrentUser ?? "SYSTEM", ct);
            return res.IsSuccess ? Results.Ok(res.Value) : Results.BadRequest(new { error = res.Error });
        }).WithName("TrailerInterchange_SaveLegacyLine");

        group.MapDelete("/legacy/lines/{id:int}", async (
            int id,
            [FromQuery] int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? companyIdHeader,
            ITenantContext tenantContext,
            ITrailerInterchangeService service,
            CancellationToken ct) =>
        {
            var cid = ResolveStrictInterchangeCompanyId(companyId, companyIdHeader, null, tenantContext);
            if (cid <= 0) return Results.BadRequest(new { error = "Empresa requerida." });
            var res = await service.DeleteTrailerLineLegacyAsync(cid, id, tenantContext.CurrentUser ?? "SYSTEM", ct);
            return res.IsSuccess ? Results.Ok(new { message = res.Value }) : Results.BadRequest(new { error = res.Error });
        }).WithName("TrailerInterchange_DeleteLegacyLine");
    }
}
