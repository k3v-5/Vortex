using System.Security.Claims;
using Microsoft.AspNetCore.Mvc;
using Vortex.Application.Dtos;
using Vortex.Application.Features.WarehousePartsRequisition;
using Vortex.Application.Tenancy;

namespace Vortex.Api.Endpoints.Operations;

public static partial class WarehousePartsRequisitionEndpoints
{
    private static void MapExpressIssueLegacyParity(RouteGroupBuilder group)
    {
        group.MapGet("/legacy/express-issues", async (
            [FromQuery] int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? companyIdHeader,
            [FromQuery] int? warehouseId,
            [FromQuery] bool? pendingConfirmationOnly,
            ITenantContext tenantContext,
            IWarehousePartsRequisitionService service,
            CancellationToken ct) =>
        {
            var cid = ResolveStrictCompanyIdExpress(companyId, companyIdHeader, tenantContext);
            if (cid <= 0)
                return Results.BadRequest(new { error = "Empresa requerida." });

            var result = await service.ListExpressIssuesLegacyAsync(cid, warehouseId, pendingConfirmationOnly ?? false, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(new { error = result.Error });
        }).WithName("WarehouseParts_ListExpressIssuesLegacy");

        group.MapPost("/legacy/express-issues", async (
            [FromBody] IssueExpressPartLegacyRequest request,
            [FromQuery] int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? companyIdHeader,
            ITenantContext tenantContext,
            IWarehousePartsRequisitionService service,
            ClaimsPrincipal user,
            CancellationToken ct) =>
        {
            var cid = ResolveStrictCompanyIdExpress(companyId, companyIdHeader, tenantContext);
            if (cid <= 0)
                return Results.BadRequest(new { error = "Empresa requerida." });

            var currentUser = user.Identity?.Name ?? "SYSTEM";
            var result = await service.IssueExpressPartLegacyAsync(cid, request, currentUser, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(new { error = result.Error });
        }).WithName("WarehouseParts_IssueExpressPartLegacy");

        group.MapPost("/legacy/express-issues/confirm", async (
            [FromBody] ConfirmExpressIssuesLegacyRequest request,
            [FromQuery] int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? companyIdHeader,
            ITenantContext tenantContext,
            IWarehousePartsRequisitionService service,
            ClaimsPrincipal user,
            CancellationToken ct) =>
        {
            var cid = ResolveStrictCompanyIdExpress(companyId, companyIdHeader, tenantContext);
            if (cid <= 0)
                return Results.BadRequest(new { error = "Empresa requerida." });

            var currentUser = user.Identity?.Name ?? "SYSTEM";
            var result = await service.ConfirmExpressIssuesLegacyAsync(cid, request, currentUser, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(new { error = result.Error });
        }).WithName("WarehouseParts_ConfirmExpressIssuesLegacy");

        group.MapPost("/legacy/express-issues/auth-codes", async (
            [FromBody] RegisterExpressAuthCodeLegacyRequest request,
            [FromQuery] int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? companyIdHeader,
            ITenantContext tenantContext,
            IWarehousePartsRequisitionService service,
            ClaimsPrincipal user,
            CancellationToken ct) =>
        {
            var cid = ResolveStrictCompanyIdExpress(companyId, companyIdHeader, tenantContext);
            if (cid <= 0)
                return Results.BadRequest(new { error = "Empresa requerida." });

            var currentUser = user.Identity?.Name ?? "SYSTEM";
            var result = await service.RegisterExpressAuthCodeLegacyAsync(cid, request, currentUser, ct);
            return result.IsSuccess ? Results.Ok(new { message = result.Value }) : Results.BadRequest(new { error = result.Error });
        }).WithName("WarehouseParts_RegisterExpressAuthCodeLegacy");

        group.MapDelete("/legacy/express-issues/{id:int}", async (
            int id,
            [FromQuery] int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? companyIdHeader,
            ITenantContext tenantContext,
            IWarehousePartsRequisitionService service,
            ClaimsPrincipal user,
            CancellationToken ct) =>
        {
            var cid = ResolveStrictCompanyIdExpress(companyId, companyIdHeader, tenantContext);
            if (cid <= 0)
                return Results.BadRequest(new { error = "Empresa requerida." });

            var currentUser = user.Identity?.Name ?? "SYSTEM";
            var result = await service.CancelExpressIssueLegacyAsync(cid, id, currentUser, ct);
            return result.IsSuccess ? Results.Ok(new { message = result.Value }) : Results.BadRequest(new { error = result.Error });
        }).WithName("WarehouseParts_CancelExpressIssueLegacy");
    }

    private static int ResolveStrictCompanyIdExpress(int? companyId, int? companyIdHeader, ITenantContext ctx) =>
        companyId.HasValue ? companyId.Value :
        companyIdHeader.HasValue ? companyIdHeader.Value :
        ctx.CurrentCompanyId > 0 ? ctx.CurrentCompanyId : 0;
}
