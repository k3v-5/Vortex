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
    public static void MapHistorialMedicoTiposLegacyParity(RouteGroupBuilder occupationalHealthGroup)
    {
        occupationalHealthGroup.MapGet("/medical-history/types/legacy", async (
            [FromQuery] int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? companyIdHeader,
            [FromQuery] string? filter,
            ITenantContext tenantContext,
            IOccupationalHealthService service,
            CancellationToken ct) =>
        {
            var cid = ResolveCompanyId(companyId ?? companyIdHeader, tenantContext);
            var result = await service.GetMedicalHistoryTypesLegacyAsync(cid, filter, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(new { error = result.Error });
        }).WithName("OccupationalHealth_GetMedicalHistoryTypesLegacy");

        occupationalHealthGroup.MapGet("/medical-history/types/legacy/{id:int}", async (
            int id,
            [FromQuery] int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? companyIdHeader,
            ITenantContext tenantContext,
            IOccupationalHealthService service,
            CancellationToken ct) =>
        {
            var cid = ResolveCompanyId(companyId ?? companyIdHeader, tenantContext);
            var result = await service.GetMedicalHistoryTypeLegacyByIdAsync(id, cid, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(new { error = result.Error });
        }).WithName("OccupationalHealth_GetMedicalHistoryTypeLegacyById");

        occupationalHealthGroup.MapPost("/medical-history/types/legacy", async (
            [FromBody] SaveEmployeeMedicalHistoryTypeRequest request,
            [FromHeader(Name = "X-Company-Id")] int? companyIdHeader,
            ITenantContext tenantContext,
            IOccupationalHealthService service,
            CancellationToken ct) =>
        {
            var cid = request.CompanyId > 0 ? request.CompanyId : ResolveCompanyId(companyIdHeader, tenantContext);
            var result = await service.SaveMedicalHistoryTypeLegacyAsync(request with { CompanyId = cid }, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(new { error = result.Error });
        }).WithName("OccupationalHealth_SaveMedicalHistoryTypeLegacy");

        occupationalHealthGroup.MapDelete("/medical-history/types/legacy/{id:int}", async (
            int id,
            [FromQuery] int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? companyIdHeader,
            [FromQuery] string? user,
            ITenantContext tenantContext,
            IOccupationalHealthService service,
            CancellationToken ct) =>
        {
            var cid = ResolveCompanyId(companyId ?? companyIdHeader, tenantContext);
            var result = await service.DeleteMedicalHistoryTypeLegacyAsync(id, cid, user, ct);
            return result.IsSuccess
                ? Results.Ok(new { success = true, message = result.Value })
                : Results.BadRequest(new { error = result.Error });
        }).WithName("OccupationalHealth_DeleteMedicalHistoryTypeLegacy");

        occupationalHealthGroup.MapGet("/medical-history/subtypes/legacy", async (
            [FromQuery] int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? companyIdHeader,
            [FromQuery] int? typeId,
            [FromQuery] string? filter,
            ITenantContext tenantContext,
            IOccupationalHealthService service,
            CancellationToken ct) =>
        {
            var cid = ResolveCompanyId(companyId ?? companyIdHeader, tenantContext);
            var result = await service.GetMedicalHistorySubTypesLegacyAsync(cid, typeId, filter, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(new { error = result.Error });
        }).WithName("OccupationalHealth_GetMedicalHistorySubTypesLegacy");

        occupationalHealthGroup.MapGet("/medical-history/subtypes/legacy/{id:int}", async (
            int id,
            [FromQuery] int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? companyIdHeader,
            ITenantContext tenantContext,
            IOccupationalHealthService service,
            CancellationToken ct) =>
        {
            var cid = ResolveCompanyId(companyId ?? companyIdHeader, tenantContext);
            var result = await service.GetMedicalHistorySubTypeLegacyByIdAsync(id, cid, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(new { error = result.Error });
        }).WithName("OccupationalHealth_GetMedicalHistorySubTypeLegacyById");

        occupationalHealthGroup.MapPost("/medical-history/subtypes/legacy", async (
            [FromBody] SaveEmployeeMedicalHistorySubTypeRequest request,
            [FromHeader(Name = "X-Company-Id")] int? companyIdHeader,
            ITenantContext tenantContext,
            IOccupationalHealthService service,
            CancellationToken ct) =>
        {
            var cid = request.CompanyId > 0 ? request.CompanyId : ResolveCompanyId(companyIdHeader, tenantContext);
            var result = await service.SaveMedicalHistorySubTypeLegacyAsync(request with { CompanyId = cid }, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(new { error = result.Error });
        }).WithName("OccupationalHealth_SaveMedicalHistorySubTypeLegacy");

        occupationalHealthGroup.MapDelete("/medical-history/subtypes/legacy/{id:int}", async (
            int id,
            [FromQuery] int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? companyIdHeader,
            [FromQuery] string? user,
            ITenantContext tenantContext,
            IOccupationalHealthService service,
            CancellationToken ct) =>
        {
            var cid = ResolveCompanyId(companyId ?? companyIdHeader, tenantContext);
            var result = await service.DeleteMedicalHistorySubTypeLegacyAsync(id, cid, user, ct);
            return result.IsSuccess
                ? Results.Ok(new { success = true, message = result.Value })
                : Results.BadRequest(new { error = result.Error });
        }).WithName("OccupationalHealth_DeleteMedicalHistorySubTypeLegacy");
    }
}
