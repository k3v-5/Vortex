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
    private static void MapJobPositionsLegacyParity(RouteGroupBuilder corporateGovernanceGroup)
    {
        corporateGovernanceGroup.MapGet("/legacy/job-positions", async (
            [FromQuery] int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? companyIdHeader,
            ICorporateGovernanceService service,
            ITenantContext tenant,
            CancellationToken ct) =>
        {
            int cid = companyId ?? companyIdHeader ?? (tenant.CurrentCompanyId != 0 ? tenant.CurrentCompanyId : 0);
            if (cid <= 0) return Results.BadRequest(new { error = "Empresa requerida." });
            var res = await service.ListJobPositionsLegacyAsync(cid, ct);
            return res.IsSuccess ? Results.Ok(res.Value) : Results.BadRequest(new { error = res.Error });
        }).WithName("CorporateGovernance_Legacy_ListJobPositions");

        corporateGovernanceGroup.MapGet("/legacy/job-positions/{id:int}", async (
            int id,
            [FromQuery] int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? companyIdHeader,
            ICorporateGovernanceService service,
            ITenantContext tenant,
            CancellationToken ct) =>
        {
            int cid = companyId ?? companyIdHeader ?? (tenant.CurrentCompanyId != 0 ? tenant.CurrentCompanyId : 0);
            if (cid <= 0) return Results.BadRequest(new { error = "Empresa requerida." });
            var res = await service.GetJobPositionLegacyByIdAsync(cid, id, ct);
            return res.IsSuccess ? Results.Ok(res.Value) : Results.BadRequest(new { error = res.Error });
        }).WithName("CorporateGovernance_Legacy_GetJobPositionById");

        corporateGovernanceGroup.MapPost("/legacy/job-positions", async (
            [FromBody] SaveJobPositionLegacyRequest request,
            [FromQuery] int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? companyIdHeader,
            ICorporateGovernanceService service,
            ITenantContext tenant,
            CancellationToken ct) =>
        {
            int cid = request.CompanyId > 0 ? request.CompanyId : (companyId ?? companyIdHeader ?? (tenant.CurrentCompanyId != 0 ? tenant.CurrentCompanyId : 0));
            if (cid <= 0) return Results.BadRequest(new { error = "Empresa requerida." });
            var payload = request with
            {
                CompanyId = cid,
                User = string.IsNullOrWhiteSpace(request.User) || request.User == "SYSTEM" ? tenant.CurrentUser : request.User
            };
            var res = await service.SaveJobPositionLegacyAsync(payload, ct);
            return res.IsSuccess ? Results.Ok(res.Value) : Results.BadRequest(new { error = res.Error });
        }).WithName("CorporateGovernance_Legacy_SaveJobPosition");

        corporateGovernanceGroup.MapDelete("/legacy/job-positions/{id:int}", async (
            int id,
            [FromQuery] int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? companyIdHeader,
            ICorporateGovernanceService service,
            ITenantContext tenant,
            CancellationToken ct) =>
        {
            int cid = companyId ?? companyIdHeader ?? (tenant.CurrentCompanyId != 0 ? tenant.CurrentCompanyId : 0);
            if (cid <= 0) return Results.BadRequest(new { error = "Empresa requerida." });
            var res = await service.DeleteJobPositionLegacyAsync(cid, id, tenant.CurrentUser, ct);
            return res.IsSuccess
                ? Results.Ok(new { message = res.Value })
                : Results.BadRequest(new { error = res.Error, code = res.ErrorCode });
        }).WithName("CorporateGovernance_Legacy_DeleteJobPosition");
    }
}
