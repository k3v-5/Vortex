using System.Threading;
using FluentValidation;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Routing;
using Vortex.Application.Features.OccupationalHealthAndQuality.DTOs;
using Vortex.Application.Features.OccupationalHealthAndQuality.Services;
using Vortex.Domain.Entities;
using Vortex.Application.Tenancy;

namespace Vortex.Api.Endpoints.Operations;

public static class OccupationalHealthQualityEndpoints
{
    public static IEndpointRouteBuilder MapOccupationalHealthQualityEndpoints(this IEndpointRouteBuilder app)
    {
        var healthQualityGroup = app.MapGroup("/api/v1/occupational-health-quality").WithTags("Salud Ocupacional y Gestión Documental ISO");

        healthQualityGroup.MapGet("/kpis", async (
            [FromQuery] int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? companyIdHeader,
            ITenantContext tenantContext, IOccupationalHealthAndQualityService service,
            CancellationToken ct) =>
        {
            var cid = ResolveCompanyId(companyId, companyIdHeader, tenantContext);
            var result = await service.GetKpiSummaryAsync(cid, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(new { error = result.Error });
        }).WithName("HealthQuality_GetKpis");

        healthQualityGroup.MapPost("/evaluations", async (
            [FromQuery] int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? companyIdHeader,
            CreateWorkerClinicalHistoryRequest request,
            ITenantContext tenantContext, IOccupationalHealthAndQualityService service,
            IValidator<CreateWorkerClinicalHistoryRequest> validator,
            CancellationToken ct) =>
        {
            var cid = companyId ?? companyIdHeader ?? request.CompanyId;
            if (request.CompanyId <= 0)
                request = request with { CompanyId = cid };

            var val = await validator.ValidateAsync(request, ct);
            if (!val.IsValid)
                return Results.BadRequest(new { errors = val.Errors.Select(e => e.ErrorMessage) });

            var result = await service.CreateClinicalEvaluationAsync(request, ct);
            return result.IsSuccess ? Results.Created($"/api/v1/occupational-health-quality/evaluations/{result.Value.Id}", result.Value) : Results.BadRequest(new { error = result.Error });
        }).WithName("HealthQuality_RegisterEvaluation");

        healthQualityGroup.MapGet("/evaluations/{id:int}", async (
            int id,
            ITenantContext tenantContext, IOccupationalHealthAndQualityService service,
            CancellationToken ct) =>
        {
            var result = await service.GetClinicalEvaluationByIdAsync(id, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.NotFound(new { error = result.Error });
        }).WithName("HealthQuality_GetEvaluationById");

        healthQualityGroup.MapGet("/evaluations", async (
            [FromQuery] int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? companyIdHeader,
            [FromQuery] int? workerId,
            [FromQuery] PsychophysicalAptitudeStatus? aptitudeStatus,
            [FromQuery] int pageNumber,
            [FromQuery] int pageSize,
            ITenantContext tenantContext, IOccupationalHealthAndQualityService service,
            CancellationToken ct) =>
        {
            var cid = companyId ?? companyIdHeader ?? 0;
            var page = pageNumber > 0 ? pageNumber : 1;
            var size = pageSize > 0 ? pageSize : 20;
            var result = await service.GetClinicalEvaluationsPagedAsync(cid, workerId, aptitudeStatus, page, size, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(new { error = result.Error });
        }).WithName("HealthQuality_GetEvaluationsPaged");

        healthQualityGroup.MapPost("/prescriptions", async (
            CreateWorkerPrescriptionRequest request,
            ITenantContext tenantContext, IOccupationalHealthAndQualityService service,
            IValidator<CreateWorkerPrescriptionRequest> validator,
            CancellationToken ct) =>
        {
            var val = await validator.ValidateAsync(request, ct);
            if (!val.IsValid)
                return Results.BadRequest(new { errors = val.Errors.Select(e => e.ErrorMessage) });

            var result = await service.IssuePrescriptionAsync(request, ct);
            return result.IsSuccess ? Results.Created($"/api/v1/occupational-health-quality/prescriptions/{result.Value.Id}", result.Value) : Results.BadRequest(new { error = result.Error });
        }).WithName("HealthQuality_IssuePrescription");

        healthQualityGroup.MapGet("/evaluations/{id:int}/prescriptions", async (
            int id,
            ITenantContext tenantContext, IOccupationalHealthAndQualityService service,
            CancellationToken ct) =>
        {
            var result = await service.GetPrescriptionsByHistoryIdAsync(id, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(new { error = result.Error });
        }).WithName("HealthQuality_GetPrescriptionsByHistoryId");

        healthQualityGroup.MapPost("/courses", async (
            [FromQuery] int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? companyIdHeader,
            CreateWorkforceTrainingCourseRequest request,
            ITenantContext tenantContext, IOccupationalHealthAndQualityService service,
            IValidator<CreateWorkforceTrainingCourseRequest> validator,
            CancellationToken ct) =>
        {
            var cid = companyId ?? companyIdHeader ?? request.CompanyId;
            if (request.CompanyId <= 0)
                request = request with { CompanyId = cid };

            var val = await validator.ValidateAsync(request, ct);
            if (!val.IsValid)
                return Results.BadRequest(new { errors = val.Errors.Select(e => e.ErrorMessage) });

            var result = await service.CreateTrainingCourseAsync(request, ct);
            return result.IsSuccess ? Results.Created($"/api/v1/occupational-health-quality/courses/{result.Value.Id}", result.Value) : Results.BadRequest(new { error = result.Error });
        }).WithName("HealthQuality_CreateCourse");

        healthQualityGroup.MapGet("/courses/{id:int}", async (
            int id,
            ITenantContext tenantContext, IOccupationalHealthAndQualityService service,
            CancellationToken ct) =>
        {
            var result = await service.GetTrainingCourseByIdAsync(id, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.NotFound(new { error = result.Error });
        }).WithName("HealthQuality_GetCourseById");

        healthQualityGroup.MapGet("/courses", async (
            [FromQuery] int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? companyIdHeader,
            [FromQuery] string? filter,
            [FromQuery] int pageNumber,
            [FromQuery] int pageSize,
            ITenantContext tenantContext, IOccupationalHealthAndQualityService service,
            CancellationToken ct) =>
        {
            var cid = companyId ?? companyIdHeader ?? 0;
            var page = pageNumber > 0 ? pageNumber : 1;
            var size = pageSize > 0 ? pageSize : 20;
            var result = await service.GetTrainingCoursesPagedAsync(cid, filter, page, size, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(new { error = result.Error });
        }).WithName("HealthQuality_GetCoursesPaged");

        healthQualityGroup.MapPost("/courses/enroll", async (
            EnrollWorkerInCourseRequest request,
            ITenantContext tenantContext, IOccupationalHealthAndQualityService service,
            IValidator<EnrollWorkerInCourseRequest> validator,
            CancellationToken ct) =>
        {
            var val = await validator.ValidateAsync(request, ct);
            if (!val.IsValid)
                return Results.BadRequest(new { errors = val.Errors.Select(e => e.ErrorMessage) });

            var result = await service.EnrollWorkerInCourseAsync(request, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(new { error = result.Error });
        }).WithName("HealthQuality_EnrollWorker");

        healthQualityGroup.MapPost("/courses/grade", async (
            GradeCourseEnrollmentRequest request,
            ITenantContext tenantContext, IOccupationalHealthAndQualityService service,
            IValidator<GradeCourseEnrollmentRequest> validator,
            CancellationToken ct) =>
        {
            var val = await validator.ValidateAsync(request, ct);
            if (!val.IsValid)
                return Results.BadRequest(new { errors = val.Errors.Select(e => e.ErrorMessage) });

            var result = await service.GradeCourseEnrollmentAsync(request, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(new { error = result.Error });
        }).WithName("HealthQuality_GradeEnrollment");

        healthQualityGroup.MapPost("/requisitions", async (
            [FromQuery] int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? companyIdHeader,
            CreateStaffingRequisitionRequest request,
            ITenantContext tenantContext, IOccupationalHealthAndQualityService service,
            IValidator<CreateStaffingRequisitionRequest> validator,
            CancellationToken ct) =>
        {
            var cid = companyId ?? companyIdHeader ?? request.CompanyId;
            if (request.CompanyId <= 0)
                request = request with { CompanyId = cid };

            var val = await validator.ValidateAsync(request, ct);
            if (!val.IsValid)
                return Results.BadRequest(new { errors = val.Errors.Select(e => e.ErrorMessage) });

            var result = await service.CreateStaffingRequisitionAsync(request, ct);
            return result.IsSuccess ? Results.Created($"/api/v1/occupational-health-quality/requisitions/{result.Value.Id}", result.Value) : Results.BadRequest(new { error = result.Error });
        }).WithName("HealthQuality_CreateRequisition");

        healthQualityGroup.MapGet("/requisitions", async (
            [FromQuery] int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? companyIdHeader,
            [FromQuery] StaffingRequisitionStatus? status,
            [FromQuery] int pageNumber,
            [FromQuery] int pageSize,
            ITenantContext tenantContext, IOccupationalHealthAndQualityService service,
            CancellationToken ct) =>
        {
            var cid = companyId ?? companyIdHeader ?? 0;
            var page = pageNumber > 0 ? pageNumber : 1;
            var size = pageSize > 0 ? pageSize : 20;
            var result = await service.GetStaffingRequisitionsPagedAsync(cid, status, page, size, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(new { error = result.Error });
        }).WithName("HealthQuality_GetRequisitionsPaged");

        healthQualityGroup.MapPost("/assignments", async (
            [FromQuery] int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? companyIdHeader,
            AssignWorkerToAreaRequest request,
            ITenantContext tenantContext, IOccupationalHealthAndQualityService service,
            IValidator<AssignWorkerToAreaRequest> validator,
            CancellationToken ct) =>
        {
            var cid = companyId ?? companyIdHeader ?? request.CompanyId;
            if (request.CompanyId <= 0)
                request = request with { CompanyId = cid };

            var val = await validator.ValidateAsync(request, ct);
            if (!val.IsValid)
                return Results.BadRequest(new { errors = val.Errors.Select(e => e.ErrorMessage) });

            var result = await service.AssignWorkerToAreaAsync(request, ct);
            return result.IsSuccess ? Results.Created($"/api/v1/occupational-health-quality/assignments/{result.Value.Id}", result.Value) : Results.BadRequest(new { error = result.Error });
        }).WithName("HealthQuality_AssignWorker");

        healthQualityGroup.MapGet("/assignments", async (
            [FromQuery] int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? companyIdHeader,
            [FromQuery] string? areaType,
            [FromQuery] int pageNumber,
            [FromQuery] int pageSize,
            ITenantContext tenantContext, IOccupationalHealthAndQualityService service,
            CancellationToken ct) =>
        {
            var cid = companyId ?? companyIdHeader ?? 0;
            var page = pageNumber > 0 ? pageNumber : 1;
            var size = pageSize > 0 ? pageSize : 20;
            var result = await service.GetWorkerAssignmentsPagedAsync(cid, areaType, page, size, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(new { error = result.Error });
        }).WithName("HealthQuality_GetAssignmentsPaged");

        healthQualityGroup.MapPost("/agreements", async (
            [FromQuery] int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? companyIdHeader,
            RegisterIncidentAgreementRequest request,
            ITenantContext tenantContext, IOccupationalHealthAndQualityService service,
            IValidator<RegisterIncidentAgreementRequest> validator,
            CancellationToken ct) =>
        {
            var cid = companyId ?? companyIdHeader ?? request.CompanyId;
            if (request.CompanyId <= 0)
                request = request with { CompanyId = cid };

            var val = await validator.ValidateAsync(request, ct);
            if (!val.IsValid)
                return Results.BadRequest(new { errors = val.Errors.Select(e => e.ErrorMessage) });

            var result = await service.CreateIncidentAgreementAsync(request, ct);
            return result.IsSuccess ? Results.Created($"/api/v1/occupational-health-quality/agreements/{result.Value.Id}", result.Value) : Results.BadRequest(new { error = result.Error });
        }).WithName("HealthQuality_RegisterAgreement");

        healthQualityGroup.MapGet("/agreements", async (
            [FromQuery] int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? companyIdHeader,
            [FromQuery] int? workerId,
            [FromQuery] int pageNumber,
            [FromQuery] int pageSize,
            ITenantContext tenantContext, IOccupationalHealthAndQualityService service,
            CancellationToken ct) =>
        {
            var cid = companyId ?? companyIdHeader ?? 0;
            var page = pageNumber > 0 ? pageNumber : 1;
            var size = pageSize > 0 ? pageSize : 20;
            var result = await service.GetIncidentAgreementsPagedAsync(cid, workerId, page, size, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(new { error = result.Error });
        }).WithName("HealthQuality_GetAgreementsPaged");

        healthQualityGroup.MapGet("/agreements/{id:int}", async (
            int id,
            ITenantContext tenantContext, IOccupationalHealthAndQualityService service,
            CancellationToken ct) =>
        {
            var result = await service.GetIncidentAgreementByIdAsync(id, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.NotFound(new { error = result.Error });
        }).WithName("HealthQuality_GetAgreementById");

        healthQualityGroup.MapDelete("/agreements/{id:int}", async (
            int id,
            ITenantContext tenantContext, IOccupationalHealthAndQualityService service,
            CancellationToken ct) =>
        {
            var result = await service.DeleteIncidentAgreementAsync(id, ct);
            return result.IsSuccess ? Results.Ok(new { success = true }) : Results.BadRequest(new { error = result.Error });
        }).WithName("HealthQuality_DeleteAgreement");

        healthQualityGroup.MapGet("/agreement-catalogs/{id:int}", async (
            int id,
            ITenantContext tenantContext, IOccupationalHealthAndQualityService service,
            CancellationToken ct) =>
        {
            var result = await service.GetIncidentAgreementCatalogByIdAsync(id, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.NotFound(new { error = result.Error });
        }).WithName("HealthQuality_GetAgreementCatalogById");

        healthQualityGroup.MapGet("/agreement-catalogs", async (
            [FromQuery] int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? companyIdHeader,
            [FromQuery] int? id,
            [FromQuery] string? name,
            [FromQuery] int pageNumber,
            [FromQuery] int pageSize,
            ITenantContext tenantContext, IOccupationalHealthAndQualityService service,
            CancellationToken ct) =>
        {
            var cid = ResolveCompanyId(companyId, companyIdHeader, tenantContext);
            var page = pageNumber > 0 ? pageNumber : 1;
            var size = pageSize > 0 ? pageSize : 20;
            var result = await service.GetIncidentAgreementCatalogPagedAsync(cid, id, name, page, size, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(new { error = result.Error });
        }).WithName("HealthQuality_GetAgreementCatalogsPaged");

        healthQualityGroup.MapPost("/agreement-catalogs", async (
            [FromQuery] int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? companyIdHeader,
            SaveIncidentAgreementCatalogRequest request,
            ITenantContext tenantContext, IOccupationalHealthAndQualityService service,
            CancellationToken ct) =>
        {
            var cid = companyId ?? companyIdHeader ?? request.CompanyId;
            if (request.CompanyId <= 0)
                request = request with { CompanyId = cid };

            var result = await service.SaveIncidentAgreementCatalogItemAsync(request, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(new { error = result.Error });
        }).WithName("HealthQuality_SaveAgreementCatalog");

        healthQualityGroup.MapDelete("/agreement-catalogs/{id:int}", async (
            int id,
            ITenantContext tenantContext, IOccupationalHealthAndQualityService service,
            CancellationToken ct) =>
        {
            var result = await service.DeleteIncidentAgreementCatalogItemAsync(id, ct);
            return result.IsSuccess ? Results.Ok(new { success = true }) : Results.BadRequest(new { error = result.Error });
        }).WithName("HealthQuality_DeleteAgreementCatalog");

        healthQualityGroup.MapGet("/lookups", async (
            [FromQuery] int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? companyIdHeader,
            [FromQuery] string categoryGroup,
            ITenantContext tenantContext, IOccupationalHealthAndQualityService service,
            CancellationToken ct) =>
        {
            var cid = ResolveCompanyId(companyId, companyIdHeader, tenantContext);
            var result = await service.GetLookupItemsAsync(cid, categoryGroup, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(new { error = result.Error });
        }).WithName("HealthQuality_GetLookups");

        healthQualityGroup.MapPost("/lookups", async (
            [FromQuery] int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? companyIdHeader,
            [FromQuery] string categoryGroup,
            [FromQuery] string code,
            [FromQuery] string name,
            [FromQuery] string? description,
            [FromQuery] int? parentId,
            [FromQuery] bool isRevisionCheck,
            ITenantContext tenantContext, IOccupationalHealthAndQualityService service,
            CancellationToken ct) =>
        {
            var cid = ResolveCompanyId(companyId, companyIdHeader, tenantContext);
            var result = await service.CreateLookupItemAsync(cid, categoryGroup, code, name, description ?? "", parentId, isRevisionCheck, ct);
            return result.IsSuccess ? Results.Created($"/api/v1/occupational-health-quality/lookups/{result.Value.Id}", result.Value) : Results.BadRequest(new { error = result.Error });
        }).WithName("HealthQuality_CreateLookup");

        return app;
    }

    private static int ResolveCompanyId(int? companyId, int? companyIdHeader, ITenantContext ctx) =>
        companyId ?? companyIdHeader ?? (ctx.CurrentCompanyId > 0 ? ctx.CurrentCompanyId : 1);
}
