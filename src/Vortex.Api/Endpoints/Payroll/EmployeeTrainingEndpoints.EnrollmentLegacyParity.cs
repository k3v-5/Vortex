using System.Threading;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Routing;
using Vortex.Application.Dtos;
using Vortex.Application.Interfaces;
using Vortex.Application.Tenancy;

namespace Vortex.Api.Endpoints.Payroll;

public static partial class EmployeeTrainingEndpoints
{
    private static void MapCourseEnrollmentLegacyParity(RouteGroupBuilder group)
    {
        group.MapGet("/legacy/course-enrollments/{courseId:int}", async (
            int courseId,
            [FromQuery] int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? companyIdHeader,
            ITenantContext tenantContext,
            IEmployeeTrainingService service,
            CancellationToken ct) =>
        {
            var cid = ResolveStrictTrainingCompanyId(companyId, companyIdHeader, null, tenantContext);
            if (cid <= 0) return Results.BadRequest(new { error = "Empresa requerida." });
            var res = await service.GetCourseEnrollmentLegacyAsync(cid, courseId, ct);
            return res.IsSuccess ? Results.Ok(res.Value) : Results.NotFound(new { error = res.Error });
        }).WithName("Training_GetLegacyCourseEnrollment");

        group.MapGet("/legacy/course-enrollments/{courseId:int}/eligible-workers", async (
            int courseId,
            [FromQuery] string? employeeNumber,
            [FromQuery] string? workerName,
            [FromQuery] string? rfc,
            [FromQuery] string? workerType,
            [FromQuery] int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? companyIdHeader,
            ITenantContext tenantContext,
            IEmployeeTrainingService service,
            CancellationToken ct) =>
        {
            var cid = ResolveStrictTrainingCompanyId(companyId, companyIdHeader, null, tenantContext);
            if (cid <= 0) return Results.BadRequest(new { error = "Empresa requerida." });
            var res = await service.SearchEligibleCourseAttendeesLegacyAsync(cid, courseId, employeeNumber, workerName, rfc, workerType, ct);
            return res.IsSuccess ? Results.Ok(res.Value) : Results.BadRequest(new { error = res.Error });
        }).WithName("Training_SearchEligibleCourseAttendeesLegacy");

        group.MapPost("/legacy/course-enrollments/{courseId:int}/bulk-enroll", async (
            int courseId,
            [FromBody] BulkEnrollCourseAttendeesLegacyRequest request,
            [FromQuery] int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? companyIdHeader,
            ITenantContext tenantContext,
            IEmployeeTrainingService service,
            CancellationToken ct) =>
        {
            var cid = ResolveStrictTrainingCompanyId(companyId, companyIdHeader, request.CompanyId, tenantContext);
            if (cid <= 0) return Results.BadRequest(new { error = "Empresa requerida." });
            var actor = !string.IsNullOrWhiteSpace(request.User) ? request.User : (tenantContext.CurrentUser ?? "SYSTEM");
            var res = await service.BulkEnrollCourseAttendeesLegacyAsync(cid, request with { TrainingCourseId = courseId, CompanyId = cid }, actor, ct);
            return res.IsSuccess ? Results.Ok(res.Value) : Results.BadRequest(new { error = res.Error });
        }).WithName("Training_BulkEnrollCourseAttendeesLegacy");

        group.MapDelete("/legacy/course-enrollments/attendees/{enrollmentId:int}", async (
            int enrollmentId,
            [FromQuery] int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? companyIdHeader,
            ITenantContext tenantContext,
            IEmployeeTrainingService service,
            CancellationToken ct) =>
        {
            var cid = ResolveStrictTrainingCompanyId(companyId, companyIdHeader, null, tenantContext);
            if (cid <= 0) return Results.BadRequest(new { error = "Empresa requerida." });
            var actor = tenantContext.CurrentUser ?? "SYSTEM";
            var res = await service.RemoveAttendeeFromCourseAsync(enrollmentId, cid, actor, ct);
            return res.IsSuccess ? Results.Ok(new { message = res.Value }) : Results.BadRequest(new { error = res.Error });
        }).WithName("Training_RemoveCourseAttendeeLegacy");

        group.MapGet("/legacy/course-enrollments/{courseId:int}/report", async (
            int courseId,
            [FromQuery] string? reportKind,
            [FromQuery] int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? companyIdHeader,
            ITenantContext tenantContext,
            IEmployeeTrainingService service,
            CancellationToken ct) =>
        {
            var cid = ResolveStrictTrainingCompanyId(companyId, companyIdHeader, null, tenantContext);
            if (cid <= 0) return Results.BadRequest(new { error = "Empresa requerida." });
            var res = await service.GetCourseProgramReportLegacyAsync(cid, courseId, reportKind ?? "REPORTE_CAPACITACION", ct);
            return res.IsSuccess ? Results.Ok(res.Value) : Results.BadRequest(new { error = res.Error });
        }).WithName("Training_GetCourseProgramReportLegacy");
    }
}
