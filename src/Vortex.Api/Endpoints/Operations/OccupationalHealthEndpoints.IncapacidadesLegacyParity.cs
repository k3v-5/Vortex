using System.Threading;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Routing;
using Vortex.Application.Dtos;
using Vortex.Application.Interfaces;
using Vortex.Application.Tenancy;

namespace Vortex.Api.Endpoints.Operations;

public static partial class OccupationalHealthEndpoints
{
    public static void MapIncapacidadesLegacyParity(RouteGroupBuilder occupationalHealthGroup)
    {
        occupationalHealthGroup.MapGet("/disabilities/legacy", async (
            [FromQuery] int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? companyIdHeader,
            [FromQuery] int? employeeId,
            [FromQuery] string? category,
            [FromQuery] string? filter,
            ITenantContext tenantContext,
            IOccupationalHealthService service,
            CancellationToken ct) =>
        {
            var cid = ResolveCompanyId(companyId ?? companyIdHeader, tenantContext);
            var result = await service.GetDisabilitiesLegacyAsync(cid, employeeId, category, filter, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(new { error = result.Error });
        }).WithName("OccupationalHealth_GetDisabilitiesLegacy");

        occupationalHealthGroup.MapGet("/disabilities/legacy/{id:int}", async (
            int id,
            [FromQuery] int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? companyIdHeader,
            ITenantContext tenantContext,
            IOccupationalHealthService service,
            CancellationToken ct) =>
        {
            var cid = ResolveCompanyId(companyId ?? companyIdHeader, tenantContext);
            var result = await service.GetDisabilityLegacyByIdAsync(id, cid, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(new { error = result.Error });
        }).WithName("OccupationalHealth_GetDisabilityLegacyById");

        occupationalHealthGroup.MapPost("/disabilities/legacy", async (
            [FromBody] SaveOccupationalDisabilityLegacyRequest request,
            [FromHeader(Name = "X-Company-Id")] int? companyIdHeader,
            ITenantContext tenantContext,
            IOccupationalHealthService service,
            CancellationToken ct) =>
        {
            var cid = request.CompanyId > 0 ? request.CompanyId : ResolveCompanyId(companyIdHeader, tenantContext);
            var result = await service.SaveDisabilityLegacyAsync(request with { CompanyId = cid }, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(new { error = result.Error });
        }).WithName("OccupationalHealth_SaveDisabilityLegacy");

        occupationalHealthGroup.MapDelete("/disabilities/legacy/{id:int}", async (
            int id,
            [FromQuery] int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? companyIdHeader,
            [FromQuery] string? user,
            ITenantContext tenantContext,
            IOccupationalHealthService service,
            CancellationToken ct) =>
        {
            var cid = ResolveCompanyId(companyId ?? companyIdHeader, tenantContext);
            var result = await service.DeleteDisabilityLegacyAsync(id, cid, user, ct);
            return result.IsSuccess
                ? Results.Ok(new { success = true, message = result.Value })
                : Results.BadRequest(new { error = result.Error });
        }).WithName("OccupationalHealth_DeleteDisabilityLegacy");
    }
}
