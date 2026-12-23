using System.Threading;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Routing;
using Vortex.Application.Features.Governance.Dtos;
using Vortex.Application.Features.Governance.Services;
using Vortex.Application.Tenancy;

namespace Vortex.Api.Endpoints.Security;

public static partial class CorporateGovernanceEndpoints
{
    public static RouteGroupBuilder MapDepartmentsLegacyParity(this RouteGroupBuilder group)
    {
        group.MapGet("/legacy/departments/{id:int}", async (
            int id,
            [FromQuery] int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? companyIdHeader,
            ITenantContext tenantContext,
            ICorporateGovernanceService service,
            CancellationToken ct) =>
        {
            int cid = companyId ?? companyIdHeader ?? (tenantContext.CurrentCompanyId > 0 ? tenantContext.CurrentCompanyId : 0);
            if (cid <= 0)
            {
                return Results.BadRequest(new { error = "La empresa es requerida." });
            }

            var result = await service.GetDepartmentLegacyByIdAsync(id, cid, ct);
            return result.IsSuccess
                ? Results.Ok(result.Value)
                : Results.NotFound(new { error = result.Error });
        }).WithName("CorporateGovernance_GetDepartmentLegacyById");

        group.MapPost("/legacy/departments", async (
            [FromBody] SaveCorporateDepartmentLegacyRequest request,
            ICorporateGovernanceService service,
            CancellationToken ct) =>
        {
            var result = await service.SaveDepartmentLegacyAsync(request, ct);
            return result.IsSuccess
                ? Results.Ok(result.Value)
                : Results.BadRequest(new { error = result.Error });
        }).WithName("CorporateGovernance_SaveDepartmentLegacy");

        group.MapDelete("/legacy/departments/{id:int}", async (
            int id,
            [FromQuery] int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? companyIdHeader,
            [FromQuery] string? user,
            ITenantContext tenantContext,
            ICorporateGovernanceService service,
            CancellationToken ct) =>
        {
            int cid = companyId ?? companyIdHeader ?? (tenantContext.CurrentCompanyId > 0 ? tenantContext.CurrentCompanyId : 0);
            if (cid <= 0)
            {
                return Results.BadRequest(new { error = "La empresa es requerida." });
            }

            var result = await service.DeleteDepartmentLegacyAsync(id, cid, user ?? "SYSTEM", ct);
            return result.IsSuccess
                ? Results.Ok(new { message = result.Value })
                : Results.BadRequest(new { error = result.Error });
        }).WithName("CorporateGovernance_DeleteDepartmentLegacy");

        group.MapGet("/legacy/departments/pick", async (
            [FromQuery] string? filter,
            [FromQuery] int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? companyIdHeader,
            [FromQuery] int? page,
            [FromQuery] int? pageSize,
            ITenantContext tenantContext,
            ICorporateGovernanceService service,
            CancellationToken ct) =>
        {
            int cid = companyId ?? companyIdHeader ?? (tenantContext.CurrentCompanyId > 0 ? tenantContext.CurrentCompanyId : 0);
            if (cid <= 0)
            {
                return Results.BadRequest(new { error = "La empresa es requerida." });
            }

            var result = await service.PickDepartmentsLegacyAsync(filter, cid, page ?? 1, pageSize ?? 20, ct);
            return Results.Ok(result);
        }).WithName("CorporateGovernance_PickDepartmentsLegacy");

        return group;
    }
}
