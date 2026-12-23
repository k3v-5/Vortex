using System.Threading;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Routing;
using Vortex.Application.Dtos;
using Vortex.Application.Interfaces;
using Vortex.Application.Tenancy;

namespace Vortex.Api.Endpoints.Security;

public static partial class CargoInsuranceEndpoints
{
    private static void MapReclamacionesLegacyParity(RouteGroupBuilder group)
    {
        group.MapGet("/legacy/reclamaciones", async (
            [FromQuery] int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? companyIdHeader,
            [FromQuery] string? status,
            ITenantContext tenantContext,
            ICargoInsuranceService service,
            CancellationToken ct) =>
        {
            var cid = ResolveStrictReclamationCompanyId(companyId, companyIdHeader, null, tenantContext);
            if (cid <= 0) return Results.BadRequest(new { error = "Empresa requerida." });
            var res = await service.ListReclamationsLegacyAsync(cid, status, ct);
            return res.IsSuccess ? Results.Ok(res.Value) : Results.BadRequest(new { error = res.Error });
        }).WithName("CargoInsurance_ListReclamationsLegacy");

        group.MapGet("/legacy/reclamaciones/{id:int}", async (
            int id,
            [FromQuery] int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? companyIdHeader,
            ITenantContext tenantContext,
            ICargoInsuranceService service,
            CancellationToken ct) =>
        {
            var cid = ResolveStrictReclamationCompanyId(companyId, companyIdHeader, null, tenantContext);
            if (cid <= 0) return Results.BadRequest(new { error = "Empresa requerida." });
            var res = await service.GetReclamationLegacyByIdAsync(cid, id, ct);
            return res.IsSuccess ? Results.Ok(res.Value) : Results.NotFound(new { error = res.Error });
        }).WithName("CargoInsurance_GetReclamationLegacyById");

        group.MapPost("/legacy/reclamaciones", async (
            [FromBody] SaveCargoInsuranceReclamationLegacyRequest request,
            [FromQuery] int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? companyIdHeader,
            ITenantContext tenantContext,
            ICargoInsuranceService service,
            CancellationToken ct) =>
        {
            var cid = ResolveStrictReclamationCompanyId(companyId, companyIdHeader, request.CompanyId, tenantContext);
            if (cid <= 0) return Results.BadRequest(new { error = "Empresa requerida." });
            var actor = !string.IsNullOrWhiteSpace(request.User) ? request.User : tenantContext.CurrentUser;
            var res = await service.SaveReclamationLegacyAsync(request with { CompanyId = cid, User = actor }, ct);
            return res.IsSuccess ? Results.Ok(res.Value) : Results.BadRequest(new { error = res.Error });
        }).WithName("CargoInsurance_SaveReclamationLegacy");

        group.MapDelete("/legacy/reclamaciones/{id:int}", async (
            int id,
            [FromQuery] int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? companyIdHeader,
            ITenantContext tenantContext,
            ICargoInsuranceService service,
            CancellationToken ct) =>
        {
            var cid = ResolveStrictReclamationCompanyId(companyId, companyIdHeader, null, tenantContext);
            if (cid <= 0) return Results.BadRequest(new { error = "Empresa requerida." });
            var actor = string.IsNullOrWhiteSpace(tenantContext.CurrentUser) ? "SYSTEM" : tenantContext.CurrentUser;
            var res = await service.DeleteReclamationLegacyAsync(cid, id, actor, ct);
            return res.IsSuccess ? Results.Ok(new { message = res.Value }) : Results.BadRequest(new { error = res.Error });
        }).WithName("CargoInsurance_DeleteReclamationLegacy");
    }

    private static int ResolveStrictReclamationCompanyId(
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
