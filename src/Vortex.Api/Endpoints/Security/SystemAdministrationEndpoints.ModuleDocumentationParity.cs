using System.Threading;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Routing;
using Vortex.Application.Dtos;
using Vortex.Application.Features.SystemAdministration.Services;
using Vortex.Application.Tenancy;

namespace Vortex.Api.Endpoints.Security;

public static class SystemAdministrationEndpointsModuleDocumentationParity
{
    public static void MapModuleDocumentationParity(RouteGroupBuilder systemAdminGroup)
    {
        systemAdminGroup.MapPost("/module-documentation/legacy-save", async (
            [FromBody] SaveTechnicalModuleDocLegacyRequest request,
            [FromHeader(Name = "X-Company-Id")] int? companyIdHeader,
            ITenantContext tenantContext,
            ISystemAdministrationService service,
            CancellationToken ct) =>
        {
            var cid = request.CompanyId > 0 ? request.CompanyId : (companyIdHeader ?? (tenantContext.CurrentCompanyId > 0 ? tenantContext.CurrentCompanyId : 1));
            var req = request with { CompanyId = cid };
            var result = await service.SaveModuleDocumentationLegacyAsync(req, ct);
            return result.IsSuccess
                ? Results.Ok(new { message = "¡Sección guardada correctamente", data = result.Value })
                : Results.BadRequest(new { error = result.Error });
        }).WithName("SystemAdministration_SaveModuleDocumentationLegacy");

        systemAdminGroup.MapDelete("/module-documentation/legacy/{id:int}", async (
            int id,
            [FromQuery] int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? companyIdHeader,
            [FromQuery] string? user,
            ITenantContext tenantContext,
            ISystemAdministrationService service,
            CancellationToken ct) =>
        {
            var cid = companyId ?? companyIdHeader ?? (tenantContext.CurrentCompanyId > 0 ? tenantContext.CurrentCompanyId : 1);
            var result = await service.DeleteModuleDocumentationLegacyAsync(cid, id, user ?? "SYSTEM", ct);
            return result.IsSuccess
                ? Results.Ok(new { message = result.Value })
                : Results.BadRequest(new { error = result.Error });
        }).WithName("SystemAdministration_DeleteModuleDocumentationLegacy");

        systemAdminGroup.MapGet("/module-documentation/legacy", async (
            [FromQuery] int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? companyIdHeader,
            [FromQuery] string? referencia,
            ITenantContext tenantContext,
            ISystemAdministrationService service,
            CancellationToken ct) =>
        {
            var cid = companyId ?? companyIdHeader ?? (tenantContext.CurrentCompanyId > 0 ? tenantContext.CurrentCompanyId : 1);
            var result = await service.GetModuleDocumentationsLegacyAsync(cid, referencia, ct);
            return result.IsSuccess
                ? Results.Ok(result.Value)
                : Results.BadRequest(new { error = result.Error });
        }).WithName("SystemAdministration_GetModuleDocumentationsLegacy");
    }
}
