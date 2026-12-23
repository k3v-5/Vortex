using System.Threading;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Routing;
using Vortex.Application.Dtos;
using Vortex.Application.Interfaces;
using Vortex.Application.Tenancy;

namespace Vortex.Api.Endpoints.Payroll;

public static partial class EmployeeTrainingEndpoints
{
    public static IEndpointRouteBuilder MapEmployeeTrainingEndpoints(this IEndpointRouteBuilder app)
    {
        var trainingGroup = app.MapGroup("/api/v1/employee-training").WithTags("EmployeeTraining");

        trainingGroup.MapGet("/metrics", async (int? companyId, ITenantContext tenantContext, IEmployeeTrainingService service, CancellationToken ct) =>
        {
            var result = await service.GetMetricsSummaryAsync(ResolveCompanyId(companyId, tenantContext), ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(result.Error);
        }).WithName("Training_GetMetrics");

        trainingGroup.MapGet("/courses", async (int? companyId, string? status, ITenantContext tenantContext, IEmployeeTrainingService service, CancellationToken ct) =>
        {
            var result = await service.GetCoursesAsync(ResolveCompanyId(companyId, tenantContext), status, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(result.Error);
        }).WithName("Training_GetCourses");

        trainingGroup.MapGet("/courses/{id:int}", async (int id, int? companyId, ITenantContext tenantContext, IEmployeeTrainingService service, CancellationToken ct) =>
        {
            var result = await service.GetCourseByIdAsync(id, ResolveCompanyId(companyId, tenantContext), ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.NotFound(result.Error);
        }).WithName("Training_GetCourseById");

        trainingGroup.MapPost("/courses", async (CreateTrainingCourseRequest request, ITenantContext tenantContext, IEmployeeTrainingService service, CancellationToken ct) =>
        {
            var result = await service.CreateCourseAsync(request, ct);
            return result.IsSuccess ? Results.Created($"/api/v1/employee-training/courses/{result.Value.Id}", result.Value) : Results.BadRequest(result.Error);
        }).WithName("Training_CreateCourse");

        trainingGroup.MapPut("/courses/{id:int}", async (int id, UpdateTrainingCourseRequest request, int? companyId, ITenantContext tenantContext, IEmployeeTrainingService service, CancellationToken ct) =>
        {
            var updateReq = request with { Id = id };
            var result = await service.UpdateCourseAsync(id, updateReq, ResolveCompanyId(companyId, tenantContext), ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(result.Error);
        }).WithName("Training_UpdateCourse");

        trainingGroup.MapDelete("/courses/{id:int}", async (int id, int? companyId, ITenantContext tenantContext, IEmployeeTrainingService service, CancellationToken ct) =>
        {
            var result = await service.DeleteCourseAsync(id, ResolveCompanyId(companyId, tenantContext), ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(result.Error);
        }).WithName("Training_DeleteCourse");

        trainingGroup.MapGet("/courses/{courseId:int}/sessions", async (int courseId, int? companyId, ITenantContext tenantContext, IEmployeeTrainingService service, CancellationToken ct) =>
        {
            var result = await service.GetCourseSessionsAsync(courseId, ResolveCompanyId(companyId, tenantContext), ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(result.Error);
        }).WithName("Training_GetCourseSessions");

        trainingGroup.MapPost("/courses/{courseId:int}/sessions", async (int courseId, CreateTrainingModuleSessionRequest request, ITenantContext tenantContext, IEmployeeTrainingService service, CancellationToken ct) =>
        {
            var sessionReq = request with { TrainingCourseId = courseId };
            var result = await service.CreateCourseSessionAsync(sessionReq, ct);
            return result.IsSuccess ? Results.Created($"/api/v1/employee-training/courses/{courseId}/sessions/{result.Value.Id}", result.Value) : Results.BadRequest(result.Error);
        }).WithName("Training_AddCourseSession");

        trainingGroup.MapGet("/courses/{courseId:int}/enrollments", async (int courseId, int? companyId, ITenantContext tenantContext, IEmployeeTrainingService service, CancellationToken ct) =>
        {
            var result = await service.GetEnrollmentsByCourseAsync(courseId, ResolveCompanyId(companyId, tenantContext), ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(result.Error);
        }).WithName("Training_GetCourseEnrollments");

        trainingGroup.MapGet("/enrollments/employee/{employeeId:int}", async (int employeeId, int? companyId, ITenantContext tenantContext, IEmployeeTrainingService service, CancellationToken ct) =>
        {
            var result = await service.GetEnrollmentsByEmployeeAsync(employeeId, ResolveCompanyId(companyId, tenantContext), ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(result.Error);
        }).WithName("Training_GetEnrollmentsByEmployee");

        trainingGroup.MapPost("/enrollments", async (CreateCourseEnrollmentRequest request, ITenantContext tenantContext, IEmployeeTrainingService service, CancellationToken ct) =>
        {
            var result = await service.EnrollEmployeeAsync(request, ct);
            return result.IsSuccess ? Results.Created($"/api/v1/employee-training/enrollments/{result.Value.Id}", result.Value) : Results.BadRequest(result.Error);
        }).WithName("Training_EnrollEmployee");

        trainingGroup.MapPut("/enrollments/{enrollmentId:int}/attendance-score", async (int enrollmentId, RecordCourseAttendanceAndScoreRequest request, int? companyId, ITenantContext tenantContext, IEmployeeTrainingService service, CancellationToken ct) =>
        {
            var scoreReq = request with { EnrollmentId = enrollmentId };
            var result = await service.CreateAttendanceAndScoreAsync(scoreReq, ResolveCompanyId(companyId, tenantContext), ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(result.Error);
        }).WithName("Training_RecordAttendanceAndScore");

        trainingGroup.MapGet("/certificaciones", async (int? companyId, int? employeeId, ITenantContext tenantContext, IEmployeeTrainingService service, CancellationToken ct) =>
        {
            var result = await service.GetCertificationsAsync(ResolveCompanyId(companyId, tenantContext), employeeId, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(result.Error);
        }).WithName("Training_GetCertifications");

        trainingGroup.MapPost("/certificaciones/issue-dc3", async (IssueDc3CertificateRequest request, ITenantContext tenantContext, IEmployeeTrainingService service, CancellationToken ct) =>
        {
            var result = await service.IssueDc3CertificateAsync(request, ct);
            return result.IsSuccess ? Results.Created($"/api/v1/employee-training/certificaciones/{result.Value.Id}", result.Value) : Results.BadRequest(result.Error);
        }).WithName("Training_IssueDc3Certificate");

        trainingGroup.MapGet("/profiles", async (int? companyId, string? department, ITenantContext tenantContext, IEmployeeTrainingService service, CancellationToken ct) =>
        {
            var result = await service.GetTrainingProfilesAsync(ResolveCompanyId(companyId, tenantContext), department, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(result.Error);
        }).WithName("Training_GetProfiles");

        trainingGroup.MapGet("/profiles/employee/{employeeId:int}", async (int employeeId, int? companyId, ITenantContext tenantContext, IEmployeeTrainingService service, CancellationToken ct) =>
        {
            var result = await service.GetTrainingProfileByEmployeeIdAsync(employeeId, ResolveCompanyId(companyId, tenantContext), ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.NotFound(result.Error);
        }).WithName("Training_GetProfileByEmployeeId");

        trainingGroup.MapPost("/profiles", async (SaveEmployeeTrainingProfileRequest request, ITenantContext tenantContext, IEmployeeTrainingService service, CancellationToken ct) =>
        {
            var result = await service.UpdateTrainingProfileAsync(request, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(result.Error);
        }).WithName("Training_SaveProfile");

        trainingGroup.MapPost("/profiles/{profileId:int}/release-to-route", async (int profileId, ReleaseEmployeeToRouteRequest request, int? companyId, ITenantContext tenantContext, IEmployeeTrainingService service, CancellationToken ct) =>
        {
            var releaseReq = request with { EmployeeTrainingProfileId = profileId };
            var result = await service.ReleaseEmployeeToSoloRouteAsync(releaseReq, ResolveCompanyId(companyId, tenantContext), ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(result.Error);
        }).WithName("Training_ReleaseToSoloRoute");

        trainingGroup.MapGet("/attachments", async (int? courseId, int? companyId, ITenantContext tenantContext, IEmployeeTrainingService service, CancellationToken ct) =>
        {
            var result = await service.GetCourseAttachmentsAsync(courseId ?? 0, ResolveCompanyId(companyId, tenantContext), ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(result.Error);
        }).WithName("Training_GetAttachments");

        trainingGroup.MapGet("/courses/{courseId:int}/attachments", async (int courseId, int? companyId, ITenantContext tenantContext, IEmployeeTrainingService service, CancellationToken ct) =>
        {
            var result = await service.GetCourseAttachmentsAsync(courseId, ResolveCompanyId(companyId, tenantContext), ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(result.Error);
        }).WithName("Training_GetCourseAttachments");

        trainingGroup.MapPost("/courses/{courseId:int}/attachments", async (int courseId, CreateCourseAttachmentRequest request, ITenantContext tenantContext, IEmployeeTrainingService service, CancellationToken ct) =>
        {
            var attachReq = request with { TrainingCourseId = courseId };
            var result = await service.CreateCourseAttachmentAsync(attachReq, ct);
            return result.IsSuccess ? Results.Created($"/api/v1/employee-training/courses/{courseId}/attachments/{result.Value.Id}", result.Value) : Results.BadRequest(result.Error);
        }).WithName("Training_AddCourseAttachment");

        trainingGroup.MapPost("/courses/{courseId:int}/batch-grade", async (int courseId, BatchCourseGradeRequest request, ITenantContext tenantContext, IEmployeeTrainingService service, CancellationToken ct) =>
        {
            var gradeReq = request with
            {
                TrainingCourseId = courseId,
                CompanyId = ResolveCompanyId(request.CompanyId, tenantContext),
                GradedBy = tenantContext.CurrentUser ?? request.GradedBy
            };
            var result = await service.BatchGradeEnrollmentsAsync(gradeReq, ct);
            return result.IsSuccess ? Results.Ok(new { message = result.Value }) : Results.BadRequest(new { error = result.Error });
        }).WithName("Training_BatchGradeEnrollments");

        trainingGroup.MapDelete("/enrollments/{enrollmentId:int}", async (int enrollmentId, int? companyId, ITenantContext tenantContext, IEmployeeTrainingService service, CancellationToken ct) =>
        {
            var resolvedCompany = ResolveCompanyId(companyId, tenantContext);
            var user = tenantContext.CurrentUser ?? "SYSTEM";
            var result = await service.RemoveAttendeeFromCourseAsync(enrollmentId, resolvedCompany, user, ct);
            return result.IsSuccess ? Results.Ok(new { message = result.Value }) : Results.BadRequest(new { error = result.Error });
        }).WithName("Training_RemoveEnrollmentAttendee");

        trainingGroup.MapGet("/operator-assignments", async (int? companyId, int? courseId, int? employeeId, ITenantContext tenantContext, IEmployeeTrainingService service, CancellationToken ct) =>
        {
            var result = await service.GetOperatorTrainingAssignmentsAsync(ResolveCompanyId(companyId, tenantContext), courseId, employeeId, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(new { error = result.Error });
        }).WithName("Training_GetOperatorAssignments");

        trainingGroup.MapPost("/operator-assignments", async (RegisterOperatorTrainingRequest request, int? companyId, ITenantContext tenantContext, IEmployeeTrainingService service, CancellationToken ct) =>
        {
            var adjusted = request with
            {
                CompanyId = ResolveCompanyId(request.CompanyId > 0 ? request.CompanyId : companyId, tenantContext),
                RegisteredBy = tenantContext.CurrentUser ?? request.RegisteredBy
            };
            var result = await service.RegisterOperatorTrainingAsync(adjusted, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(new { error = result.Error });
        }).WithName("Training_RegisterOperatorAssignment");

        trainingGroup.MapDelete("/operator-assignments/{enrollmentId:int}", async (int enrollmentId, int? companyId, ITenantContext tenantContext, IEmployeeTrainingService service, CancellationToken ct) =>
        {
            var resolvedCompany = ResolveCompanyId(companyId, tenantContext);
            var user = tenantContext.CurrentUser ?? "SYSTEM";
            var result = await service.RemoveOperatorTrainingAssignmentAsync(enrollmentId, resolvedCompany, user, ct);
            return result.IsSuccess ? Results.Ok(new { message = result.Value }) : Results.BadRequest(new { error = result.Error });
        }).WithName("Training_RemoveOperatorAssignment");

        MapCoursesLegacyParity(trainingGroup);
        MapCourseEnrollmentLegacyParity(trainingGroup);
        MapWave07TrainingPickEndpoints(trainingGroup);

        MapWave09TrainingPickEndpoints(trainingGroup);
        MapWave11TrainingPickEndpoints(trainingGroup);

        return app;
    }

    private static int ResolveCompanyId(int? companyId, ITenantContext ctx) =>
        companyId.HasValue && companyId.Value > 0 ? companyId.Value : (ctx.CurrentCompanyId > 0 ? ctx.CurrentCompanyId : 1);
}
