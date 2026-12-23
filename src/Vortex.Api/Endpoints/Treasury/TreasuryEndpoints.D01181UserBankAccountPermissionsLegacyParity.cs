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
    private static void MapD01181UserBankAccountPermissionsLegacyParity(RouteGroupBuilder treasuryAccountsGroup)
    {
        treasuryAccountsGroup.MapGet("/user-permissions", async (
            int? companyId,
            string? userLogin,
            string? filter,
            ITreasuryService service,
            ITenantContext ctx,
            CancellationToken ct) =>
        {
            int cid = companyId is > 0 ? companyId.Value : (ctx.CurrentCompanyId > 0 ? ctx.CurrentCompanyId : 1);
            var res = await service.QueryUserBankAccountPermissionsLegacyAsync(cid, userLogin, filter, ct);
            return res.IsSuccess ? Results.Ok(res.Value) : Results.BadRequest(new { error = res.Error, code = res.ErrorCode });
        }).WithName("Treasury_D01181QueryUserBankAccountPermissions").RequireAuthorization();

        treasuryAccountsGroup.MapPost("/user-permissions/assign", async (
            [FromBody] ModifyUserBankAccountPermissionsLegacyRequest request,
            ITreasuryService service,
            ITenantContext ctx,
            CancellationToken ct) =>
        {
            var req = request with
            {
                CompanyId = request.CompanyId > 0 ? request.CompanyId : (ctx.CurrentCompanyId > 0 ? ctx.CurrentCompanyId : 1),
                PerformedBy = string.IsNullOrWhiteSpace(request.PerformedBy) ? ctx.CurrentUser : request.PerformedBy
            };
            var res = await service.AssignUserBankAccountPermissionsLegacyAsync(req, ct);
            return res.IsSuccess ? Results.Ok(res.Value) : Results.BadRequest(new { error = res.Error, code = res.ErrorCode });
        }).WithName("Treasury_D01181AssignUserBankAccountPermissions").RequireAuthorization();

        treasuryAccountsGroup.MapPost("/user-permissions/remove", async (
            [FromBody] ModifyUserBankAccountPermissionsLegacyRequest request,
            ITreasuryService service,
            ITenantContext ctx,
            CancellationToken ct) =>
        {
            var req = request with
            {
                CompanyId = request.CompanyId > 0 ? request.CompanyId : (ctx.CurrentCompanyId > 0 ? ctx.CurrentCompanyId : 1),
                PerformedBy = string.IsNullOrWhiteSpace(request.PerformedBy) ? ctx.CurrentUser : request.PerformedBy
            };
            var res = await service.RemoveUserBankAccountPermissionsLegacyAsync(req, ct);
            return res.IsSuccess ? Results.Ok(res.Value) : Results.BadRequest(new { error = res.Error, code = res.ErrorCode });
        }).WithName("Treasury_D01181RemoveUserBankAccountPermissions").RequireAuthorization();
    }
}
