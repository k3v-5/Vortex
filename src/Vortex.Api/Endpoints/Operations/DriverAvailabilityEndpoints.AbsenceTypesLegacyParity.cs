using System.Threading;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Routing;
using Vortex.Application.Dtos;
using Vortex.Application.Interfaces;
using Vortex.Application.Tenancy;

namespace Vortex.Api.Endpoints.Operations;

public static partial class DriverAvailabilityEndpoints
{
    public static void MapAbsenceTypesLegacyParity(RouteGroupBuilder driverAvailabilityGroup)
    {
        driverAvailabilityGroup.MapGet("/absence-types/legacy", async (
            [FromQuery] int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? companyIdHeader,
            [FromQuery] string? filter,
            ITenantContext tenantContext,
            IDriverShiftAndAvailabilityService service,
            CancellationToken ct) =>
        {
            var cid = ResolveCompanyId(companyId ?? companyIdHeader, tenantContext);
            var result = await service.GetAbsenceTypesLegacyAsync(cid, filter, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(new { error = result.Error });
        }).WithName("DriverAvailability_GetAbsenceTypesLegacy");

        driverAvailabilityGroup.MapGet("/absence-types/legacy/{id:int}", async (
            int id,
            [FromQuery] int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? companyIdHeader,
            ITenantContext tenantContext,
            IDriverShiftAndAvailabilityService service,
            CancellationToken ct) =>
        {
            var cid = ResolveCompanyId(companyId ?? companyIdHeader, tenantContext);
            var result = await service.GetAbsenceTypeLegacyByIdAsync(id, cid, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(new { error = result.Error });
        }).WithName("DriverAvailability_GetAbsenceTypeLegacyById");

        driverAvailabilityGroup.MapPost("/absence-types/legacy", async (
            [FromQuery] int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? companyIdHeader,
            [FromBody] SaveDriverAbsenceTypeLegacyRequest request,
            ITenantContext tenantContext,
            IDriverShiftAndAvailabilityService service,
            CancellationToken ct) =>
        {
            var cid = request.CompanyId > 0 ? request.CompanyId : ResolveCompanyId(companyId ?? companyIdHeader, tenantContext);
            var result = await service.SaveAbsenceTypeLegacyAsync(request with { CompanyId = cid }, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(new { error = result.Error });
        }).WithName("DriverAvailability_SaveAbsenceTypeLegacy");

        driverAvailabilityGroup.MapDelete("/absence-types/legacy/{id:int}", async (
            int id,
            [FromQuery] int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? companyIdHeader,
            [FromQuery] string? user,
            ITenantContext tenantContext,
            IDriverShiftAndAvailabilityService service,
            CancellationToken ct) =>
        {
            var cid = ResolveCompanyId(companyId ?? companyIdHeader, tenantContext);
            var result = await service.DeleteAbsenceTypeLegacyAsync(id, cid, user, ct);
            return result.IsSuccess ? Results.Ok(new { success = true, message = result.Value }) : Results.BadRequest(new { error = result.Error });
        }).WithName("DriverAvailability_DeleteAbsenceTypeLegacy");
    }
}
