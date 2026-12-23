using System.Threading;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Routing;
using Vortex.Application.Dtos;
using Vortex.Application.Features.SystemAdministration.Services;
using Vortex.Application.Tenancy;

namespace Vortex.Api.Endpoints.Security;

public static class SystemAdministrationEndpointsStatusColorsParity
{
    public static void MapStatusColorsParity(RouteGroupBuilder systemAdminGroup)
    {
        systemAdminGroup.MapPost("/status-colors/legacy", async (
            [FromBody] LegacyStatusColorSaveRequest request,
            [FromHeader(Name = "X-Company-Id")] int? companyIdHeader,
            ITenantContext tenantContext,
            ISystemAdministrationService service,
            CancellationToken ct) =>
        {
            var cid = request.CompanyId > 0 ? request.CompanyId : (companyIdHeader ?? (tenantContext.CurrentCompanyId > 0 ? tenantContext.CurrentCompanyId : 1));
            var adjustedRequest = request with { CompanyId = cid };
            var result = await service.SaveLegacyStatusColorAsync(adjustedRequest, ct);
            return result.IsSuccess
                ? Results.Ok(result.Value)
                : Results.BadRequest(new { error = result.Error });
        }).WithName("SystemAdministration_SaveLegacyStatusColor");

        systemAdminGroup.MapDelete("/status-colors/legacy/{id:int}", async (
            int id,
            [FromQuery] int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? companyIdHeader,
            [FromQuery] string? user,
            ITenantContext tenantContext,
            ISystemAdministrationService service,
            CancellationToken ct) =>
        {
            var cid = companyId ?? companyIdHeader ?? (tenantContext.CurrentCompanyId > 0 ? tenantContext.CurrentCompanyId : 1);
            var result = await service.DeleteLegacyStatusColorAsync(id, cid, user ?? "LEGACY_USER", ct);
            return result.IsSuccess
                ? Results.Ok(result.Value)
                : Results.BadRequest(new { error = result.Error });
        }).WithName("SystemAdministration_DeleteLegacyStatusColor");

        systemAdminGroup.MapGet("/status-colors/legacy/{id:int}", async (
            int id,
            [FromQuery] int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? companyIdHeader,
            ITenantContext tenantContext,
            ISystemAdministrationService service,
            CancellationToken ct) =>
        {
            var cid = companyId ?? companyIdHeader ?? (tenantContext.CurrentCompanyId > 0 ? tenantContext.CurrentCompanyId : 1);
            var result = await service.GetLegacyStatusColorByIdAsync(id, cid, ct);
            return result.IsSuccess
                ? Results.Ok(result.Value)
                : Results.BadRequest(new { error = result.Error });
        }).WithName("SystemAdministration_GetLegacyStatusColorById");
    }
}
