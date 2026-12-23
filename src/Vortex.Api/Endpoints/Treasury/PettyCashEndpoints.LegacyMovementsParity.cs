using System.Threading;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Routing;
using Vortex.Application.Dtos;
using Vortex.Application.Interfaces;
using Vortex.Application.Tenancy;

namespace Vortex.Api.Endpoints.Treasury;

public static class PettyCashEndpointsLegacyMovementsParity
{
    public static void MapLegacyMovementsParity(RouteGroupBuilder pettyCashGroup)
    {
        pettyCashGroup.MapPost("/legacy/movements", async (
            [FromBody] SavePettyCashMovementLegacyRequest request,
            [FromHeader(Name = "X-Company-Id")] int? companyIdHeader,
            ITenantContext tenantContext,
            IPettyCashService service,
            CancellationToken ct) =>
        {
            var cid = request.CompanyId > 0 ? request.CompanyId : (companyIdHeader ?? tenantContext.CurrentCompanyId);
            if (cid <= 0)
            {
                return Results.BadRequest(new { error = "Empresa requerida." });
            }

            var actor = string.IsNullOrWhiteSpace(request.User) ? (tenantContext.CurrentUser ?? "SYSTEM") : request.User;
            var req = request with { CompanyId = cid, User = actor };
            var result = await service.SavePettyCashMovementLegacyAsync(req, ct);
            return result.IsSuccess
                ? Results.Ok(result.Value)
                : Results.BadRequest(new { error = result.Error });
        }).WithName("PettyCash_SavePettyCashMovementLegacy");

        pettyCashGroup.MapGet("/legacy/movements/{id:int}", async (
            int id,
            [FromQuery] int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? companyIdHeader,
            ITenantContext tenantContext,
            IPettyCashService service,
            CancellationToken ct) =>
        {
            var cid = companyId ?? companyIdHeader ?? tenantContext.CurrentCompanyId;
            if (cid <= 0)
            {
                return Results.BadRequest(new { error = "Empresa requerida." });
            }

            var result = await service.GetPettyCashMovementLegacyByIdAsync(cid, id, ct);
            return result.IsSuccess
                ? Results.Ok(result.Value)
                : Results.NotFound(new { error = result.Error });
        }).WithName("PettyCash_GetPettyCashMovementLegacyById");

        pettyCashGroup.MapDelete("/legacy/movements/{id:int}", async (
            int id,
            [FromQuery] int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? companyIdHeader,
            [FromQuery] string? user,
            ITenantContext tenantContext,
            IPettyCashService service,
            CancellationToken ct) =>
        {
            var cid = companyId ?? companyIdHeader ?? tenantContext.CurrentCompanyId;
            if (cid <= 0)
            {
                return Results.BadRequest(new { error = "Empresa requerida." });
            }

            var actor = string.IsNullOrWhiteSpace(user) ? (tenantContext.CurrentUser ?? "SYSTEM") : user;
            var result = await service.DeletePettyCashMovementLegacyAsync(cid, id, actor, ct);
            return result.IsSuccess
                ? Results.Ok(new { message = result.Value })
                : Results.BadRequest(new { error = result.Error });
        }).WithName("PettyCash_DeletePettyCashMovementLegacy");

        pettyCashGroup.MapPost("/legacy/movements/{id:int}/taxes", async (
            int id,
            [FromBody] SavePettyCashMovementTaxLegacyRequest request,
            ITenantContext tenantContext,
            IPettyCashService service,
            CancellationToken ct) =>
        {
            var actor = string.IsNullOrWhiteSpace(request.User) ? (tenantContext.CurrentUser ?? "SYSTEM") : request.User;
            var req = request with { IdMovimiento = id, User = actor };
            var result = await service.AddPettyCashMovementTaxLegacyAsync(req, ct);
            return result.IsSuccess
                ? Results.Ok(result.Value)
                : Results.BadRequest(new { error = result.Error });
        }).WithName("PettyCash_AddPettyCashMovementTaxLegacy");

        pettyCashGroup.MapDelete("/legacy/movements/{id:int}/taxes/{taxId:int}", async (
            int id,
            int taxId,
            [FromQuery] string? user,
            ITenantContext tenantContext,
            IPettyCashService service,
            CancellationToken ct) =>
        {
            var actor = string.IsNullOrWhiteSpace(user) ? (tenantContext.CurrentUser ?? "SYSTEM") : user;
            var result = await service.DeletePettyCashMovementTaxLegacyAsync(taxId, actor, ct);
            return result.IsSuccess
                ? Results.Ok(new { message = result.Value })
                : Results.BadRequest(new { error = result.Error });
        }).WithName("PettyCash_DeletePettyCashMovementTaxLegacy");
    }
}
