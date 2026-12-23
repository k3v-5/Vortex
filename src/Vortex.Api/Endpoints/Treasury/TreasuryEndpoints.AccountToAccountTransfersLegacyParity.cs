using System.Threading;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Routing;
using Vortex.Application.Dtos;
using Vortex.Application.Features.Treasury.Services;
using Vortex.Application.Tenancy;

namespace Vortex.Api.Endpoints.Treasury;

public static partial class TreasuryEndpoints
{
    private static void MapAccountToAccountTransfersLegacyParityEndpoints(RouteGroupBuilder treasuryAccountsGroup)
    {
        treasuryAccountsGroup.MapPost("/legacy/account-to-account-transfer", async (
            [FromBody] CreateAccountToAccountTransferLegacyRequest request,
            [FromHeader(Name = "X-Company-Id")] int? companyIdHeader,
            ITenantContext tenantContext,
            ITreasuryService service,
            CancellationToken ct) =>
        {
            var cid = request.CompanyId > 0 ? request.CompanyId : (companyIdHeader ?? tenantContext.CurrentCompanyId);
            if (cid <= 0)
            {
                return Results.BadRequest(new { error = "Empresa requerida." });
            }

            var actor = string.IsNullOrWhiteSpace(request.User) ? (tenantContext.CurrentUser ?? "SYSTEM") : request.User;
            var req = request with { CompanyId = cid, User = actor };
            var result = await service.SaveAccountToAccountTransferLegacyAsync(req, ct);
            return result.IsSuccess
                ? Results.Ok(result.Value)
                : Results.BadRequest(new { error = result.Error });
        }).WithName("Treasury_CreateAccountToAccountTransferLegacy");

        treasuryAccountsGroup.MapPost("/legacy/account-to-account-transfer-v2", async (
            [FromBody] SaveAccountToAccountTransferV2LegacyRequest request,
            [FromHeader(Name = "X-Company-Id")] int? companyIdHeader,
            ITenantContext tenantContext,
            ITreasuryService service,
            CancellationToken ct) =>
        {
            var cid = request.CompanyId > 0 ? request.CompanyId : (companyIdHeader ?? tenantContext.CurrentCompanyId);
            if (cid <= 0)
            {
                return Results.BadRequest(new { error = "Empresa requerida." });
            }

            var actor = string.IsNullOrWhiteSpace(request.User) ? (tenantContext.CurrentUser ?? "SYSTEM") : request.User;
            var req = request with { CompanyId = cid, User = actor };
            var result = await service.SaveAccountToAccountTransferV2LegacyAsync(req, ct);
            return result.IsSuccess
                ? Results.Ok(result.Value)
                : Results.BadRequest(new { error = result.Error });
        }).WithName("Treasury_SaveAccountToAccountTransferV2Legacy");

        treasuryAccountsGroup.MapGet("/legacy/account-to-account-transfer-v2/{id:int}", async (
            int id,
            [FromQuery] int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? companyIdHeader,
            ITenantContext tenantContext,
            ITreasuryService service,
            CancellationToken ct) =>
        {
            var cid = companyId ?? companyIdHeader ?? tenantContext.CurrentCompanyId;
            if (cid <= 0)
            {
                return Results.BadRequest(new { error = "Empresa requerida." });
            }

            var result = await service.GetAccountToAccountTransferV2ByIdLegacyAsync(cid, id, ct);
            return result.IsSuccess
                ? Results.Ok(result.Value)
                : Results.NotFound(new { error = result.Error });
        }).WithName("Treasury_GetAccountToAccountTransferV2ByIdLegacy");

        treasuryAccountsGroup.MapDelete("/legacy/account-to-account-transfer-v2/{id:int}", async (
            int id,
            [FromQuery] int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? companyIdHeader,
            [FromQuery] string? user,
            ITenantContext tenantContext,
            ITreasuryService service,
            CancellationToken ct) =>
        {
            var cid = companyId ?? companyIdHeader ?? tenantContext.CurrentCompanyId;
            if (cid <= 0)
            {
                return Results.BadRequest(new { error = "Empresa requerida." });
            }

            var actor = string.IsNullOrWhiteSpace(user) ? (tenantContext.CurrentUser ?? "SYSTEM") : user;
            var result = await service.DeleteAccountToAccountTransferV2LegacyAsync(cid, id, actor, ct);
            return result.IsSuccess
                ? Results.Ok(new { message = result.Value })
                : Results.BadRequest(new { error = result.Error });
        }).WithName("Treasury_DeleteAccountToAccountTransferV2Legacy");
    }
}
