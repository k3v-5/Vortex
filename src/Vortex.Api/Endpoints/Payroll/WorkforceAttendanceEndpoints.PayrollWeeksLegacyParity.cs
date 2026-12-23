using System.Security.Claims;
using Microsoft.AspNetCore.Mvc;
using Vortex.Application.Dtos;
using Vortex.Application.Features.WorkforceAttendance.Services;
using Vortex.Application.Tenancy;

namespace Vortex.Api.Endpoints.Payroll;

public static partial class WorkforceAttendanceEndpoints
{
    private static void MapPayrollWeeksLegacyParity(RouteGroupBuilder group)
    {
        group.MapGet("/legacy/payroll-weeks/types", async (
            [FromQuery] int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? companyIdHeader,
            ITenantContext tenantContext,
            IWorkforceAttendanceService service,
            CancellationToken ct) =>
        {
            var cid = ResolveStrictCompanyIdWeeks(companyId, companyIdHeader, tenantContext);
            if (cid <= 0)
                return Results.BadRequest(new { error = "Empresa requerida." });

            var result = await service.ListPayrollWeekTypesLegacyAsync(cid, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(new { error = result.Error });
        }).WithName("WorkforceAttendance_ListPayrollWeekTypesLegacy");

        group.MapGet("/legacy/payroll-weeks", async (
            [FromQuery] int? fiscalYear,
            [FromQuery] int? weekTypeId,
            [FromQuery] int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? companyIdHeader,
            ITenantContext tenantContext,
            IWorkforceAttendanceService service,
            CancellationToken ct) =>
        {
            var cid = ResolveStrictCompanyIdWeeks(companyId, companyIdHeader, tenantContext);
            if (cid <= 0)
                return Results.BadRequest(new { error = "Empresa requerida." });

            var result = await service.ListPayrollWeeksLegacyAsync(cid, fiscalYear, weekTypeId, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(new { error = result.Error });
        }).WithName("WorkforceAttendance_ListPayrollWeeksLegacy");

        group.MapGet("/legacy/payroll-weeks/{id:int}", async (
            int id,
            [FromQuery] int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? companyIdHeader,
            ITenantContext tenantContext,
            IWorkforceAttendanceService service,
            CancellationToken ct) =>
        {
            var cid = ResolveStrictCompanyIdWeeks(companyId, companyIdHeader, tenantContext);
            if (cid <= 0)
                return Results.BadRequest(new { error = "Empresa requerida." });

            var result = await service.GetPayrollWeekByIdLegacyAsync(cid, id, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.NotFound(new { error = result.Error });
        }).WithName("WorkforceAttendance_GetPayrollWeekByIdLegacy");

        group.MapPost("/legacy/payroll-weeks", async (
            [FromBody] SavePayrollWeekLegacyRequest request,
            [FromQuery] int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? companyIdHeader,
            ITenantContext tenantContext,
            IWorkforceAttendanceService service,
            ClaimsPrincipal user,
            CancellationToken ct) =>
        {
            var cid = ResolveStrictCompanyIdWeeks(companyId, companyIdHeader, tenantContext);
            if (cid <= 0)
                return Results.BadRequest(new { error = "Empresa requerida." });

            var currentUser = user.Identity?.Name ?? "SYSTEM";
            var result = await service.SavePayrollWeekLegacyAsync(cid, request, currentUser, ct);
            return result.IsSuccess
                ? Results.Ok(new { message = result.Value.Message, data = result.Value.Data })
                : Results.BadRequest(new { error = result.Error });
        }).WithName("WorkforceAttendance_SavePayrollWeekLegacy");

        group.MapDelete("/legacy/payroll-weeks/{id:int}", async (
            int id,
            [FromQuery] int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? companyIdHeader,
            ITenantContext tenantContext,
            IWorkforceAttendanceService service,
            ClaimsPrincipal user,
            CancellationToken ct) =>
        {
            var cid = ResolveStrictCompanyIdWeeks(companyId, companyIdHeader, tenantContext);
            if (cid <= 0)
                return Results.BadRequest(new { error = "Empresa requerida." });

            var currentUser = user.Identity?.Name ?? "SYSTEM";
            var result = await service.DeletePayrollWeekLegacyAsync(cid, id, currentUser, ct);
            return result.IsSuccess ? Results.Ok(new { message = result.Value }) : Results.BadRequest(new { error = result.Error });
        }).WithName("WorkforceAttendance_DeletePayrollWeekLegacy");
    }

    private static int ResolveStrictCompanyIdWeeks(int? companyId, int? companyIdHeader, ITenantContext ctx) =>
        companyId.HasValue ? companyId.Value :
        companyIdHeader.HasValue ? companyIdHeader.Value :
        ctx.CurrentCompanyId > 0 ? ctx.CurrentCompanyId : 0;
}
