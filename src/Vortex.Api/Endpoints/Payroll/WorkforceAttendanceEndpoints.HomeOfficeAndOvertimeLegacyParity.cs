using System.Threading;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Routing;
using Vortex.Application.Dtos;
using Vortex.Application.Features.WorkforceAttendance.Services;
using Vortex.Application.Tenancy;

namespace Vortex.Api.Endpoints.Payroll;

public static partial class WorkforceAttendanceEndpoints
{
    public static void MapHomeOfficeAndOvertimeLegacyParity(RouteGroupBuilder wfaGroup)
    {
        wfaGroup.MapGet("/home-office/legacy", async (
            [FromQuery] int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? companyIdHeader,
            [FromQuery] int? employeeId,
            [FromQuery] int? year,
            ITenantContext tenantContext,
            IWorkforceAttendanceService service,
            CancellationToken ct) =>
        {
            var cid = ResolveCompanyId(companyId, companyIdHeader, tenantContext);
            var result = await service.GetHomeOfficeHistoryLegacyAsync(cid, employeeId, year, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(new { error = result.Error });
        }).WithName("WorkforceAttendance_GetHomeOfficeHistoryLegacy");

        wfaGroup.MapPost("/home-office/legacy", async (
            [FromQuery] int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? companyIdHeader,
            [FromBody] SaveHomeOfficeLegacyRequest request,
            ITenantContext tenantContext,
            IWorkforceAttendanceService service,
            CancellationToken ct) =>
        {
            var cid = request.CompanyId > 0 ? request.CompanyId : ResolveCompanyId(companyId, companyIdHeader, tenantContext);
            var result = await service.SaveHomeOfficeLegacyAsync(cid, request with { CompanyId = cid }, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(new { error = result.Error });
        }).WithName("WorkforceAttendance_SaveHomeOfficeLegacy");

        wfaGroup.MapDelete("/home-office/legacy/{id:int}", async (
            int id,
            [FromQuery] int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? companyIdHeader,
            [FromQuery] string? user,
            ITenantContext tenantContext,
            IWorkforceAttendanceService service,
            CancellationToken ct) =>
        {
            var cid = ResolveCompanyId(companyId, companyIdHeader, tenantContext);
            var result = await service.DeauthorizeOrDeleteHomeOfficeLegacyAsync(cid, id, user, ct);
            return result.IsSuccess
                ? Results.Ok(new { success = true, message = result.Value })
                : Results.BadRequest(new { error = result.Error });
        }).WithName("WorkforceAttendance_DeleteHomeOfficeLegacy");

        wfaGroup.MapPost("/home-office/legacy/{id:int}/send-authorization", async (
            int id,
            [FromQuery] int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? companyIdHeader,
            [FromQuery] string? user,
            ITenantContext tenantContext,
            IWorkforceAttendanceService service,
            CancellationToken ct) =>
        {
            var cid = ResolveCompanyId(companyId, companyIdHeader, tenantContext);
            var result = await service.SendHomeOfficeAuthorizationEmailLegacyAsync(cid, id, user, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(new { error = result.Error });
        }).WithName("WorkforceAttendance_SendHomeOfficeAuthEmailLegacy");

        wfaGroup.MapGet("/overtime/legacy", async (
            [FromQuery] int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? companyIdHeader,
            [FromQuery] int? employeeId,
            [FromQuery] int? year,
            ITenantContext tenantContext,
            IWorkforceAttendanceService service,
            CancellationToken ct) =>
        {
            var cid = ResolveCompanyId(companyId, companyIdHeader, tenantContext);
            var result = await service.GetOvertimeHistoryLegacyAsync(cid, employeeId, year, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(new { error = result.Error });
        }).WithName("WorkforceAttendance_GetOvertimeHistoryLegacy");

        wfaGroup.MapPost("/overtime/legacy", async (
            [FromQuery] int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? companyIdHeader,
            [FromBody] SaveOvertimeLegacyRequest request,
            ITenantContext tenantContext,
            IWorkforceAttendanceService service,
            CancellationToken ct) =>
        {
            var cid = request.CompanyId > 0 ? request.CompanyId : ResolveCompanyId(companyId, companyIdHeader, tenantContext);
            var result = await service.SaveOvertimeLegacyAsync(cid, request with { CompanyId = cid }, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(new { error = result.Error });
        }).WithName("WorkforceAttendance_SaveOvertimeLegacy");

        wfaGroup.MapDelete("/overtime/legacy/{id:int}", async (
            int id,
            [FromQuery] int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? companyIdHeader,
            [FromQuery] string? user,
            ITenantContext tenantContext,
            IWorkforceAttendanceService service,
            CancellationToken ct) =>
        {
            var cid = ResolveCompanyId(companyId, companyIdHeader, tenantContext);
            var result = await service.DeauthorizeOrDeleteOvertimeLegacyAsync(cid, id, user, ct);
            return result.IsSuccess
                ? Results.Ok(new { success = true, message = result.Value })
                : Results.BadRequest(new { error = result.Error });
        }).WithName("WorkforceAttendance_DeleteOvertimeLegacy");

        wfaGroup.MapPost("/overtime/legacy/{id:int}/send-authorization", async (
            int id,
            [FromQuery] int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? companyIdHeader,
            [FromQuery] string? user,
            ITenantContext tenantContext,
            IWorkforceAttendanceService service,
            CancellationToken ct) =>
        {
            var cid = ResolveCompanyId(companyId, companyIdHeader, tenantContext);
            var result = await service.SendOvertimeAuthorizationEmailLegacyAsync(cid, id, user, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(new { error = result.Error });
        }).WithName("WorkforceAttendance_SendOvertimeAuthEmailLegacy");
    }
}
