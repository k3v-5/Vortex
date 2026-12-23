using System.Threading;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Routing;
using Vortex.Application.Features.CorporateSecurityAndUserCredentials.DTOs;
using Vortex.Application.Features.CorporateSecurityAndUserCredentials.Services;
using Vortex.Application.Tenancy;

namespace Vortex.Api.Endpoints.Security;

public static partial class CorporateSecurityCredentialsEndpoints
{
    private static void MapCompanyLogosParity(RouteGroupBuilder corpSecGroup)
    {
        corpSecGroup.MapGet("/logos", async (
            [FromQuery] int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? companyIdHeader,
            [FromQuery] string? user,
            ITenantContext tenantContext,
            ICorporateSecurityAndUserCredentialsService service,
            CancellationToken ct) =>
        {
            var cid = TryResolveCompanyId(companyId, companyIdHeader, tenantContext);
            var result = await service.GetCompanyLogosLegacyAsync(cid, user ?? string.Empty, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(new { error = result.Error });
        }).WithName("CorporateSecurity_GetCompanyLogosLegacy");

        corpSecGroup.MapPost("/logos", async (
            [FromBody] UploadCompanyLogoLegacyRequest request,
            [FromQuery] int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? companyIdHeader,
            ITenantContext tenantContext,
            ICorporateSecurityAndUserCredentialsService service,
            CancellationToken ct) =>
        {
            var cid = request.CompanyId > 0 ? request.CompanyId : TryResolveCompanyId(companyId, companyIdHeader, tenantContext);
            var result = await service.UploadCompanyLogoLegacyAsync(request with { CompanyId = cid }, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(new { error = result.Error });
        }).WithName("CorporateSecurity_UploadCompanyLogoLegacy");

        corpSecGroup.MapDelete("/logos/{id:int}", async (
            int id,
            [FromQuery] int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? companyIdHeader,
            [FromQuery] string? user,
            ITenantContext tenantContext,
            ICorporateSecurityAndUserCredentialsService service,
            CancellationToken ct) =>
        {
            var cid = TryResolveCompanyId(companyId, companyIdHeader, tenantContext);
            var result = await service.DeleteCompanyLogoLegacyAsync(cid, id, user ?? string.Empty, ct);
            return result.IsSuccess ? Results.Ok(new { message = result.Value }) : Results.BadRequest(new { error = result.Error });
        }).WithName("CorporateSecurity_DeleteCompanyLogoLegacy");
    }

    private static int TryResolveCompanyId(int? companyId, int? companyIdHeader, ITenantContext ctx) =>
        companyId is > 0 ? companyId.Value
        : (companyIdHeader is > 0 ? companyIdHeader.Value
        : (ctx.CurrentCompanyId > 0 ? ctx.CurrentCompanyId : 0));
}
