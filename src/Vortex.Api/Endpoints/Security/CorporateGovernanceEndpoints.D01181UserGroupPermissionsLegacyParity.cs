using System.Threading;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Routing;
using Vortex.Application.Dtos;
using Vortex.Application.Features.Governance.Services;
using Vortex.Application.Tenancy;

namespace Vortex.Api.Endpoints.Security;

public static partial class CorporateGovernanceEndpoints
{
    private static void MapD01181UserGroupPermissionsLegacyParity(RouteGroupBuilder corporateGovernanceGroup)
    {
        corporateGovernanceGroup.MapPost("/user-group-permissions/groups", async (
            [FromBody] CreateSecurityGroupDirectoryLegacyRequest request,
            ICorporateGovernanceService service,
            ITenantContext ctx,
            CancellationToken ct) =>
        {
            var req = request with
            {
                CompanyId = request.CompanyId > 0 ? request.CompanyId : (ctx.CurrentCompanyId > 0 ? ctx.CurrentCompanyId : 1),
                PerformedBy = string.IsNullOrWhiteSpace(request.PerformedBy) ? ctx.CurrentUser : request.PerformedBy
            };
            var res = await service.CreateSecurityGroupDirectoryLegacyAsync(req, ct);
            return res.IsSuccess ? Results.Ok(res.Value)
                : res.ErrorCode == "DUPLICATE_GROUP_CODE" ? Results.Conflict(new { error = res.Error, code = res.ErrorCode })
                : Results.BadRequest(new { error = res.Error, code = res.ErrorCode });
        }).WithName("CorporateGovernance_D01181CreateSecurityGroup").RequireAuthorization();

        corporateGovernanceGroup.MapGet("/user-group-permissions", async (
            int? companyId,
            string? userLogin,
            string? filter,
            ICorporateGovernanceService service,
            ITenantContext ctx,
            CancellationToken ct) =>
        {
            int cid = companyId is > 0 ? companyId.Value : (ctx.CurrentCompanyId > 0 ? ctx.CurrentCompanyId : 1);
            var res = await service.QueryUserGroupPermissionsLegacyAsync(cid, userLogin, filter, ct);
            return res.IsSuccess ? Results.Ok(res.Value) : Results.BadRequest(new { error = res.Error, code = res.ErrorCode });
        }).WithName("CorporateGovernance_D01181QueryUserGroupPermissions").RequireAuthorization();

        corporateGovernanceGroup.MapPost("/user-group-permissions/assign", async (
            [FromBody] ModifyUserGroupPermissionsLegacyRequest request,
            ICorporateGovernanceService service,
            ITenantContext ctx,
            CancellationToken ct) =>
        {
            var req = request with
            {
                CompanyId = request.CompanyId > 0 ? request.CompanyId : (ctx.CurrentCompanyId > 0 ? ctx.CurrentCompanyId : 1),
                PerformedBy = string.IsNullOrWhiteSpace(request.PerformedBy) ? ctx.CurrentUser : request.PerformedBy
            };
            var res = await service.AssignUserGroupPermissionsLegacyAsync(req, ct);
            return res.IsSuccess ? Results.Ok(res.Value)
                : res.ErrorCode == "DUPLICATE_GROUP_PERMISSION" ? Results.Conflict(new { error = res.Error, code = res.ErrorCode })
                : Results.BadRequest(new { error = res.Error, code = res.ErrorCode });
        }).WithName("CorporateGovernance_D01181AssignUserGroupPermissions").RequireAuthorization();

        corporateGovernanceGroup.MapPost("/user-group-permissions/remove", async (
            [FromBody] ModifyUserGroupPermissionsLegacyRequest request,
            ICorporateGovernanceService service,
            ITenantContext ctx,
            CancellationToken ct) =>
        {
            var req = request with
            {
                CompanyId = request.CompanyId > 0 ? request.CompanyId : (ctx.CurrentCompanyId > 0 ? ctx.CurrentCompanyId : 1),
                PerformedBy = string.IsNullOrWhiteSpace(request.PerformedBy) ? ctx.CurrentUser : request.PerformedBy
            };
            var res = await service.RemoveUserGroupPermissionsLegacyAsync(req, ct);
            return res.IsSuccess ? Results.Ok(res.Value) : Results.BadRequest(new { error = res.Error, code = res.ErrorCode });
        }).WithName("CorporateGovernance_D01181RemoveUserGroupPermissions").RequireAuthorization();

        corporateGovernanceGroup.MapPost("/user-group-permissions/clone", async (
            [FromBody] CloneUserGroupPermissionsLegacyRequest request,
            ICorporateGovernanceService service,
            ITenantContext ctx,
            CancellationToken ct) =>
        {
            var req = request with
            {
                CompanyId = request.CompanyId > 0 ? request.CompanyId : (ctx.CurrentCompanyId > 0 ? ctx.CurrentCompanyId : 1),
                PerformedBy = string.IsNullOrWhiteSpace(request.PerformedBy) ? ctx.CurrentUser : request.PerformedBy
            };
            var res = await service.CloneUserGroupPermissionsLegacyAsync(req, ct);
            return res.IsSuccess ? Results.Ok(res.Value) : Results.BadRequest(new { error = res.Error, code = res.ErrorCode });
        }).WithName("CorporateGovernance_D01181CloneUserGroupPermissions").RequireAuthorization();
    }
}
