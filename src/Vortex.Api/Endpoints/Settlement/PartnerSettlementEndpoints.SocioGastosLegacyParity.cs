using System.Threading;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Routing;
using Vortex.Application.Dtos;
using Vortex.Application.Interfaces;
using Vortex.Application.Tenancy;

namespace Vortex.Api.Endpoints.Settlement;

public static partial class PartnerSettlementEndpoints
{
    private static int ResolveStrictPartnerCompanyId(
        int? queryCompanyId,
        int? headerCompanyId,
        int? bodyCompanyId,
        ITenantContext ctx) =>
        queryCompanyId is > 0 ? queryCompanyId.Value
        : headerCompanyId is > 0 ? headerCompanyId.Value
        : bodyCompanyId is > 0 ? bodyCompanyId.Value
        : ctx.CurrentCompanyId > 0 ? ctx.CurrentCompanyId : 0;

    public static void MapSocioGastosLegacyParityEndpoints(RouteGroupBuilder group)
    {
        group.MapGet("/expense-concepts/legacy", async (
            [FromQuery] int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? companyIdHeader,
            ITenantContext tenantContext,
            IPartnerSettlementService service,
            CancellationToken ct) =>
        {
            var cid = ResolveStrictPartnerCompanyId(companyId, companyIdHeader, null, tenantContext);
            if (cid <= 0) return Results.BadRequest(new { error = "Empresa requerida." });
            var res = await service.ListPartnerSettlementExpenseConceptsLegacyAsync(cid, ct);
            return res.IsSuccess ? Results.Ok(res.Value) : Results.BadRequest(new { error = res.Error });
        }).WithName("PartnerSettlement_ListExpenseConceptsLegacy");

        group.MapGet("/expense-concepts/legacy/{id:int}", async (
            int id,
            [FromQuery] int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? companyIdHeader,
            ITenantContext tenantContext,
            IPartnerSettlementService service,
            CancellationToken ct) =>
        {
            var cid = ResolveStrictPartnerCompanyId(companyId, companyIdHeader, null, tenantContext);
            if (cid <= 0) return Results.BadRequest(new { error = "Empresa requerida." });
            var res = await service.GetPartnerSettlementExpenseConceptByIdLegacyAsync(cid, id, ct);
            return res.IsSuccess ? Results.Ok(res.Value) : Results.NotFound(new { error = res.Error });
        }).WithName("PartnerSettlement_GetExpenseConceptByIdLegacy");

        group.MapPost("/expense-concepts/legacy", async (
            [FromQuery] int? companyId,
            [FromBody] SavePartnerSettlementExpenseConceptRequest request,
            [FromHeader(Name = "X-Company-Id")] int? companyIdHeader,
            ITenantContext tenantContext,
            IPartnerSettlementService service,
            CancellationToken ct) =>
        {
            var cid = ResolveStrictPartnerCompanyId(companyId, companyIdHeader, null, tenantContext);
            if (cid <= 0) return Results.BadRequest(new { error = "Empresa requerida." });
            var user = tenantContext.CurrentUser ?? "SYSTEM";
            var res = await service.SavePartnerSettlementExpenseConceptLegacyAsync(cid, request, user, ct);
            return res.IsSuccess
                ? Results.Created($"/api/v1/partner-settlement/expense-concepts/legacy/{res.Value!.Id}", res.Value)
                : Results.BadRequest(new { error = res.Error });
        }).WithName("PartnerSettlement_SaveExpenseConceptLegacy");

        group.MapDelete("/expense-concepts/legacy/{id:int}", async (
            int id,
            [FromQuery] int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? companyIdHeader,
            ITenantContext tenantContext,
            IPartnerSettlementService service,
            CancellationToken ct) =>
        {
            var cid = ResolveStrictPartnerCompanyId(companyId, companyIdHeader, null, tenantContext);
            if (cid <= 0) return Results.BadRequest(new { error = "Empresa requerida." });
            var user = tenantContext.CurrentUser ?? "SYSTEM";
            var res = await service.DeletePartnerSettlementExpenseConceptLegacyAsync(cid, id, user, ct);
            return res.IsSuccess
                ? Results.Ok(new { message = "Concepto de liquidación socio eliminado correctamente." })
                : Results.BadRequest(new { error = res.Error });
        }).WithName("PartnerSettlement_DeleteExpenseConceptLegacy");
    }
}
