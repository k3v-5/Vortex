using System.Threading;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Routing;
using Vortex.Application.Dtos;
using Vortex.Application.Features.TripSettlements.Services;
using Vortex.Application.Tenancy;

namespace Vortex.Api.Endpoints.Settlement;

public static partial class TripSettlementsEndpoints
{
    private static int ResolveStrictSettlementCompanyId(
        int? queryCompanyId,
        int? headerCompanyId,
        int? bodyCompanyId,
        ITenantContext ctx) =>
        queryCompanyId is > 0 ? queryCompanyId.Value
        : headerCompanyId is > 0 ? headerCompanyId.Value
        : bodyCompanyId is > 0 ? bodyCompanyId.Value
        : ctx.CurrentCompanyId > 0 ? ctx.CurrentCompanyId : 0;

    private static void MapLasherConceptsLegacyParityEndpoints(RouteGroupBuilder group)
    {
        group.MapGet("/lasher-concepts/legacy", async (
            [FromQuery] int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? companyIdHeader,
            ITenantContext tenantContext,
            ITripSettlementService service,
            CancellationToken ct) =>
        {
            var cid = ResolveStrictSettlementCompanyId(companyId, companyIdHeader, null, tenantContext);
            if (cid <= 0) return Results.BadRequest(new { error = "Empresa requerida." });
            var res = await service.ListLasherConceptsLegacyAsync(cid, ct);
            return res.IsSuccess ? Results.Ok(res.Value) : Results.BadRequest(new { error = res.Error });
        }).WithName("Settlements_ListLegacyLasherConcepts");

        group.MapGet("/lasher-concepts/legacy/{id:int}", async (
            int id,
            [FromQuery] int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? companyIdHeader,
            ITenantContext tenantContext,
            ITripSettlementService service,
            CancellationToken ct) =>
        {
            var cid = ResolveStrictSettlementCompanyId(companyId, companyIdHeader, null, tenantContext);
            if (cid <= 0) return Results.BadRequest(new { error = "Empresa requerida." });
            var res = await service.GetLasherConceptByIdLegacyAsync(cid, id, ct);
            return res.IsSuccess ? Results.Ok(res.Value) : Results.BadRequest(new { error = res.Error });
        }).WithName("Settlements_GetLegacyLasherConceptById");

        group.MapPost("/lasher-concepts/legacy", async (
            [FromQuery] int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? companyIdHeader,
            [FromBody] SaveLasherSettlementConceptLegacyRequest request,
            ITenantContext tenantContext,
            ITripSettlementService service,
            CancellationToken ct) =>
        {
            var cid = ResolveStrictSettlementCompanyId(companyId, companyIdHeader, request.CompanyId, tenantContext);
            if (cid <= 0) return Results.BadRequest(new { error = "Empresa requerida." });
            var res = await service.SaveLasherConceptLegacyAsync(cid, request, tenantContext.CurrentUser ?? "SYSTEM", ct);
            return res.IsSuccess ? Results.Ok(res.Value) : Results.BadRequest(new { error = res.Error });
        }).WithName("Settlements_SaveLegacyLasherConcept");

        group.MapDelete("/lasher-concepts/legacy/{id:int}", async (
            int id,
            [FromQuery] int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? companyIdHeader,
            ITenantContext tenantContext,
            ITripSettlementService service,
            CancellationToken ct) =>
        {
            var cid = ResolveStrictSettlementCompanyId(companyId, companyIdHeader, null, tenantContext);
            if (cid <= 0) return Results.BadRequest(new { error = "Empresa requerida." });
            var res = await service.DeleteLasherConceptLegacyAsync(cid, id, tenantContext.CurrentUser ?? "SYSTEM", ct);
            return res.IsSuccess ? Results.Ok(new { message = res.Value }) : Results.BadRequest(new { error = res.Error });
        }).WithName("Settlements_DeleteLegacyLasherConcept");
    }
}
