using System.Threading;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Routing;
using Vortex.Application.Features.CostAccountingAndBudget.DTOs;
using Vortex.Application.Features.CostAccountingAndBudget.Services;
using Vortex.Application.Tenancy;

namespace Vortex.Api.Endpoints.Accounting;

public static partial class CostAccountingBudgetEndpoints
{
    private static void MapTaxFuelIepsParityEndpoints(RouteGroupBuilder costAccountingGroup)
    {
        costAccountingGroup.MapGet("/tax-fuel-ieps/fuel-types", async (
            [FromQuery] int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? companyIdHeader,
            ITenantContext tenantContext,
            ICostAccountingAndBudgetService service,
            CancellationToken ct) =>
        {
            var cid = ResolveStrictTaxFuelIepsCompanyId(companyId, companyIdHeader, null, tenantContext);
            if (cid <= 0)
            {
                return Results.BadRequest(new { error = "Empresa requerida." });
            }

            var result = await service.GetFuelTypesCatalogLegacyAsync(cid, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(new { error = result.Error });
        }).WithName("CostAccounting_GetFuelTypesCatalogLegacy");

        costAccountingGroup.MapGet("/tax-fuel-ieps/{id:int}", async (
            int id,
            [FromQuery] int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? companyIdHeader,
            ITenantContext tenantContext,
            ICostAccountingAndBudgetService service,
            CancellationToken ct) =>
        {
            var cid = ResolveStrictTaxFuelIepsCompanyId(companyId, companyIdHeader, null, tenantContext);
            if (cid <= 0)
            {
                return Results.BadRequest(new { error = "Empresa requerida." });
            }

            var result = await service.GetTaxFuelIepsByIdLegacyAsync(cid, id, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.NotFound(new { error = result.Error });
        }).WithName("CostAccounting_GetTaxFuelIepsByIdLegacy");

        costAccountingGroup.MapPut("/tax-fuel-ieps/{id:int}", async (
            int id,
            [FromQuery] int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? companyIdHeader,
            [FromBody] SaveTaxFuelIepsLegacyRequest request,
            ITenantContext tenantContext,
            ICostAccountingAndBudgetService service,
            CancellationToken ct) =>
        {
            var cid = ResolveStrictTaxFuelIepsCompanyId(companyId, companyIdHeader, request.CompanyId, tenantContext);
            if (cid <= 0)
            {
                return Results.BadRequest(new { error = "Empresa requerida." });
            }

            var actor = tenantContext.CurrentUser ?? request.User ?? "SYSTEM";
            var result = await service.UpdateTaxFuelIepsLegacyAsync(cid, id, request, actor, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(new { error = result.Error });
        }).WithName("CostAccounting_UpdateTaxFuelIepsLegacy");

        costAccountingGroup.MapDelete("/tax-fuel-ieps/{id:int}", async (
            int id,
            [FromQuery] int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? companyIdHeader,
            ITenantContext tenantContext,
            ICostAccountingAndBudgetService service,
            CancellationToken ct) =>
        {
            var cid = ResolveStrictTaxFuelIepsCompanyId(companyId, companyIdHeader, null, tenantContext);
            if (cid <= 0)
            {
                return Results.BadRequest(new { error = "Empresa requerida." });
            }

            var actor = tenantContext.CurrentUser ?? "SYSTEM";
            var result = await service.DeleteTaxFuelIepsLegacyAsync(cid, id, actor, ct);
            return result.IsSuccess ? Results.Ok(new { message = result.Value }) : Results.BadRequest(new { error = result.Error });
        }).WithName("CostAccounting_DeleteTaxFuelIepsLegacy");
    }

    private static int ResolveStrictTaxFuelIepsCompanyId(
        int? queryCompanyId, int? headerCompanyId, int? bodyCompanyId, ITenantContext ctx)
    {
        if (queryCompanyId.HasValue && queryCompanyId.Value > 0) return queryCompanyId.Value;
        if (headerCompanyId.HasValue && headerCompanyId.Value > 0) return headerCompanyId.Value;
        if (bodyCompanyId.HasValue && bodyCompanyId.Value > 0) return bodyCompanyId.Value;
        return ctx.CurrentCompanyId > 0 ? ctx.CurrentCompanyId : 0;
    }
}
