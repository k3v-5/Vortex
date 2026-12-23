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
    public static void MapHistorialMedicoLegacyParity(RouteGroupBuilder occupationalHealthGroup)
    {
        occupationalHealthGroup.MapGet("/medical-history/legacy", async (
            [FromQuery] int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? companyIdHeader,
            [FromQuery] int? employeeId,
            [FromQuery] string? filter,
            ITenantContext tenantContext,
            IOccupationalHealthService service,
            CancellationToken ct) =>
        {
            var cid = ResolveCompanyId(companyId ?? companyIdHeader, tenantContext);
            var result = await service.GetMedicalHistoriesLegacyAsync(cid, employeeId, filter, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(new { error = result.Error });
        }).WithName("OccupationalHealth_GetMedicalHistoriesLegacy");

        occupationalHealthGroup.MapGet("/medical-history/legacy/{id:int}", async (
            int id,
            [FromQuery] int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? companyIdHeader,
            ITenantContext tenantContext,
            IOccupationalHealthService service,
            CancellationToken ct) =>
        {
            var cid = ResolveCompanyId(companyId ?? companyIdHeader, tenantContext);
            var result = await service.GetMedicalHistoryLegacyByIdAsync(id, cid, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(new { error = result.Error });
        }).WithName("OccupationalHealth_GetMedicalHistoryLegacyById");

        occupationalHealthGroup.MapPost("/medical-history/legacy", async (
            [FromBody] SaveEmployeeMedicalHistoryLegacyRequest request,
            [FromHeader(Name = "X-Company-Id")] int? companyIdHeader,
            ITenantContext tenantContext,
            IOccupationalHealthService service,
            CancellationToken ct) =>
        {
            var cid = request.CompanyId > 0 ? request.CompanyId : ResolveCompanyId(companyIdHeader, tenantContext);
            var result = await service.SaveMedicalHistoryLegacyAsync(request with { CompanyId = cid }, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(new { error = result.Error });
        }).WithName("OccupationalHealth_SaveMedicalHistoryLegacy");

        occupationalHealthGroup.MapDelete("/medical-history/legacy/{id:int}", async (
            int id,
            [FromQuery] int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? companyIdHeader,
            [FromQuery] string? user,
            ITenantContext tenantContext,
            IOccupationalHealthService service,
            CancellationToken ct) =>
        {
            var cid = ResolveCompanyId(companyId ?? companyIdHeader, tenantContext);
            var result = await service.DeleteMedicalHistoryLegacyAsync(id, cid, user, ct);
            return result.IsSuccess
                ? Results.Ok(new { success = true, message = result.Value })
                : Results.BadRequest(new { error = result.Error });
        }).WithName("OccupationalHealth_DeleteMedicalHistoryLegacy");
    }
}
