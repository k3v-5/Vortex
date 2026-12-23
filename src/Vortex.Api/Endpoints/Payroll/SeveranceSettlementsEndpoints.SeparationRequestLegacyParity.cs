using System.Threading;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Routing;
using Vortex.Application.Dtos;
using Vortex.Application.Interfaces;
using Vortex.Application.Tenancy;

namespace Vortex.Api.Endpoints.Payroll;

public static partial class SeveranceSettlementsEndpoints
{
    private static void MapSeparationRequestLegacyParity(RouteGroupBuilder group)
    {
        group.MapGet("/legacy/solicitud-baja", async (
            [FromQuery] int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? companyIdHeader,
            [FromQuery] string? filter,
            ITenantContext tenantContext,
            ISeveranceSettlementService service,
            CancellationToken ct) =>
        {
            var cid = ResolveStrictSeparationCompanyId(companyId, companyIdHeader, null, tenantContext);
            if (cid <= 0) return Results.BadRequest(new { error = "Empresa requerida." });
            var res = await service.ListSeparationRequestsLegacyAsync(cid, filter, ct);
            return res.IsSuccess ? Results.Ok(res.Value) : Results.BadRequest(new { error = res.Error });
        }).WithName("SeveranceSettlements_ListSeparationRequestsLegacy");

        group.MapGet("/legacy/solicitud-baja/{id:int}", async (
            int id,
            [FromQuery] int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? companyIdHeader,
            ITenantContext tenantContext,
            ISeveranceSettlementService service,
            CancellationToken ct) =>
        {
            var cid = ResolveStrictSeparationCompanyId(companyId, companyIdHeader, null, tenantContext);
            if (cid <= 0) return Results.BadRequest(new { error = "Empresa requerida." });
            var res = await service.GetSeparationRequestLegacyByIdAsync(cid, id, ct);
            return res.IsSuccess ? Results.Ok(res.Value) : Results.NotFound(new { error = res.Error });
        }).WithName("SeveranceSettlements_GetSeparationRequestLegacyById");

        group.MapPost("/legacy/solicitud-baja", async (
            [FromBody] SaveEmployeeSeparationRequestLegacyRequest request,
            [FromQuery] int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? companyIdHeader,
            ITenantContext tenantContext,
            ISeveranceSettlementService service,
            CancellationToken ct) =>
        {
            var cid = ResolveStrictSeparationCompanyId(companyId, companyIdHeader, request.CompanyId, tenantContext);
            if (cid <= 0) return Results.BadRequest(new { error = "Empresa requerida." });
            var actor = !string.IsNullOrWhiteSpace(request.User) ? request.User : tenantContext.CurrentUser;
            var res = await service.SaveSeparationRequestLegacyAsync(request with { CompanyId = cid, User = actor }, ct);
            return res.IsSuccess ? Results.Ok(res.Value) : Results.BadRequest(new { error = res.Error });
        }).WithName("SeveranceSettlements_SaveSeparationRequestLegacy");

        group.MapDelete("/legacy/solicitud-baja/{id:int}", async (
            int id,
            [FromQuery] int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? companyIdHeader,
            ITenantContext tenantContext,
            ISeveranceSettlementService service,
            CancellationToken ct) =>
        {
            var cid = ResolveStrictSeparationCompanyId(companyId, companyIdHeader, null, tenantContext);
            if (cid <= 0) return Results.BadRequest(new { error = "Empresa requerida." });
            var actor = string.IsNullOrWhiteSpace(tenantContext.CurrentUser) ? "SYSTEM" : tenantContext.CurrentUser;
            var res = await service.DeleteSeparationRequestLegacyAsync(cid, id, actor, ct);
            return res.IsSuccess ? Results.Ok(new { message = res.Value }) : Results.BadRequest(new { error = res.Error });
        }).WithName("SeveranceSettlements_DeleteSeparationRequestLegacy");
    }

    private static int ResolveStrictSeparationCompanyId(
        int? queryCompanyId,
        int? headerCompanyId,
        int? bodyCompanyId,
        ITenantContext ctx)
    {
        if (queryCompanyId is > 0) return queryCompanyId.Value;
        if (headerCompanyId is > 0) return headerCompanyId.Value;
        if (bodyCompanyId is > 0) return bodyCompanyId.Value;
        return ctx.CurrentCompanyId > 0 ? ctx.CurrentCompanyId : 0;
    }
}
