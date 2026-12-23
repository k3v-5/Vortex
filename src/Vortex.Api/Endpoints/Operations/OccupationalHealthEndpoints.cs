using System.Threading;
using FluentValidation;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Routing;
using Vortex.Application.Dtos;
using Vortex.Application.Interfaces;
using Vortex.Domain.Entities;
using Vortex.Application.Tenancy;

namespace Vortex.Api.Endpoints.Operations;

public static partial class OccupationalHealthEndpoints
{
    public static IEndpointRouteBuilder MapOccupationalHealthEndpoints(this IEndpointRouteBuilder app)
    {
        var occupationalHealthGroup = app.MapGroup("/api/v1/occupational-health").WithTags("OccupationalHealth - Medicina Laboral y Salud Ocupacional");

        occupationalHealthGroup.MapGet("/summary", async (
            int? companyId,
            ITenantContext tenantContext, IOccupationalHealthService service,
            CancellationToken ct) =>
        {
            var cid = ResolveCompanyId(companyId, tenantContext);
            var summary = await service.GetSummaryAsync(cid, ct);
            return Results.Ok(summary);
        }).WithName("GetOccupationalHealthSummary");

        occupationalHealthGroup.MapGet("/medical-exams", async (
            int? companyId,
            string? filter,
            MedicalFitnessStatus? status,
            ITenantContext tenantContext, IOccupationalHealthService service,
            CancellationToken ct) =>
        {
            var cid = ResolveCompanyId(companyId, tenantContext);
            var list = await service.GetMedicalExamsAsync(cid, filter, status, ct);
            return Results.Ok(list);
        }).WithName("GetDriverMedicalExams");

        occupationalHealthGroup.MapGet("/medical-exams/{id:int}", async (
            int id,
            ITenantContext tenantContext, IOccupationalHealthService service,
            CancellationToken ct) =>
        {
            var exam = await service.GetMedicalExamByIdAsync(id, ct);
            return exam is not null ? Results.Ok(exam) : Results.NotFound(new { message = $"No se encontró el examen con ID {id}." });
        }).WithName("GetDriverMedicalExamById");

        occupationalHealthGroup.MapPost("/medical-exams", async (
            CreateDriverMedicalExamDto dto,
            IValidator<CreateDriverMedicalExamDto> validator,
            ITenantContext tenantContext, IOccupationalHealthService service,
            CancellationToken ct) =>
        {
            var validationResult = await validator.ValidateAsync(dto, ct);
            if (!validationResult.IsValid)
                return Results.ValidationProblem(validationResult.ToDictionary());

            var result = await service.CreateMedicalExamAsync(dto, ct);
            return Results.Created($"/api/v1/occupational-health/medical-exams/{result.Id}", result);
        }).WithName("CreateDriverMedicalExam");

        occupationalHealthGroup.MapPost("/medical-exams/{id:int}/criteria", async (
            int id,
            AddMedicalExamCriterionDto dto,
            IValidator<AddMedicalExamCriterionDto> validator,
            ITenantContext tenantContext, IOccupationalHealthService service,
            CancellationToken ct) =>
        {
            var validationResult = await validator.ValidateAsync(dto, ct);
            if (!validationResult.IsValid)
                return Results.ValidationProblem(validationResult.ToDictionary());

            var result = await service.AddCriterionToExamAsync(id, dto, ct);
            return Results.Ok(result);
        }).WithName("AddMedicalExamCriterion");

        occupationalHealthGroup.MapGet("/drug-alcohol-tests", async (
            int? companyId,
            string? filter,
            DrugTestResultStatus? status,
            ITenantContext tenantContext, IOccupationalHealthService service,
            CancellationToken ct) =>
        {
            var cid = ResolveCompanyId(companyId, tenantContext);
            var list = await service.GetDrugAlcoholTestsAsync(cid, filter, status, ct);
            return Results.Ok(list);
        }).WithName("GetDrugAlcoholTests");

        occupationalHealthGroup.MapPost("/drug-alcohol-tests", async (
            CreateDrugAlcoholTestDto dto,
            IValidator<CreateDrugAlcoholTestDto> validator,
            ITenantContext tenantContext, IOccupationalHealthService service,
            CancellationToken ct) =>
        {
            var validationResult = await validator.ValidateAsync(dto, ct);
            if (!validationResult.IsValid)
                return Results.ValidationProblem(validationResult.ToDictionary());

            var result = await service.CreateDrugAlcoholTestAsync(dto, ct);
            return Results.Created($"/api/v1/occupational-health/drug-alcohol-tests/{result.Id}", result);
        }).WithName("CreateDrugAlcoholTest");

        occupationalHealthGroup.MapGet("/disabilities", async (
            int? companyId,
            string? filter,
            DisabilityStatus? status,
            ITenantContext tenantContext, IOccupationalHealthService service,
            CancellationToken ct) =>
        {
            var cid = ResolveCompanyId(companyId, tenantContext);
            var list = await service.GetDisabilitiesAsync(cid, filter, status, ct);
            return Results.Ok(list);
        }).WithName("GetOccupationalDisabilities");

        occupationalHealthGroup.MapPost("/disabilities", async (
            CreateOccupationalDisabilityDto dto,
            IValidator<CreateOccupationalDisabilityDto> validator,
            ITenantContext tenantContext, IOccupationalHealthService service,
            CancellationToken ct) =>
        {
            var validationResult = await validator.ValidateAsync(dto, ct);
            if (!validationResult.IsValid)
                return Results.ValidationProblem(validationResult.ToDictionary());

            var result = await service.CreateDisabilityAsync(dto, ct);
            return Results.Created($"/api/v1/occupational-health/disabilities/{result.Id}", result);
        }).WithName("CreateOccupationalDisability");

        occupationalHealthGroup.MapPost("/disabilities/{id:int}/authorize", async (
            int id,
            AuthorizeDisabilityDto dto,
            IValidator<AuthorizeDisabilityDto> validator,
            ITenantContext tenantContext, IOccupationalHealthService service,
            CancellationToken ct) =>
        {
            var validationResult = await validator.ValidateAsync(dto, ct);
            if (!validationResult.IsValid)
                return Results.ValidationProblem(validationResult.ToDictionary());

            var result = await service.AuthorizeDisabilityAsync(id, dto, ct);
            return Results.Ok(result);
        }).WithName("AuthorizeOccupationalDisability");

        occupationalHealthGroup.MapGet("/fatigue-assessments", async (
            int? companyId,
            string? filter,
            Nom087FatigueStatus? status,
            ITenantContext tenantContext, IOccupationalHealthService service,
            CancellationToken ct) =>
        {
            var cid = ResolveCompanyId(companyId, tenantContext);
            var list = await service.GetFatigueAssessmentsAsync(cid, filter, status, ct);
            return Results.Ok(list);
        }).WithName("GetFatigueAssessments");

        occupationalHealthGroup.MapPost("/fatigue-assessments", async (
            CreateFatigueAssessmentDto dto,
            IValidator<CreateFatigueAssessmentDto> validator,
            ITenantContext tenantContext, IOccupationalHealthService service,
            CancellationToken ct) =>
        {
            var validationResult = await validator.ValidateAsync(dto, ct);
            if (!validationResult.IsValid)
                return Results.ValidationProblem(validationResult.ToDictionary());

            var result = await service.CreateFatigueAssessmentAsync(dto, ct);
            return Results.Created($"/api/v1/occupational-health/fatigue-assessments/{result.Id}", result);
        }).WithName("CreateFatigueAssessment");

        occupationalHealthGroup.MapGet("/prescriptions", async (
            int? companyId,
            string? filter,
            ITenantContext tenantContext, IOccupationalHealthService service,
            CancellationToken ct) =>
        {
            var cid = ResolveCompanyId(companyId, tenantContext);
            var list = await service.GetPrescriptionsAsync(cid, filter, ct);
            return Results.Ok(list);
        }).WithName("GetOccupationalPrescriptions");

        occupationalHealthGroup.MapPost("/prescriptions", async (
            CreateConsultationPrescriptionDto dto,
            IValidator<CreateConsultationPrescriptionDto> validator,
            ITenantContext tenantContext, IOccupationalHealthService service,
            CancellationToken ct) =>
        {
            var validationResult = await validator.ValidateAsync(dto, ct);
            if (!validationResult.IsValid)
                return Results.ValidationProblem(validationResult.ToDictionary());

            var result = await service.CreatePrescriptionAsync(dto, ct);
            return Results.Created($"/api/v1/occupational-health/prescriptions/{result.Id}", result);
        }).WithName("CreateOccupationalPrescription");

        MapHistorialMedicoLegacyParity(occupationalHealthGroup);
        MapHistorialMedicoTiposLegacyParity(occupationalHealthGroup);
        MapIncapacidadesLegacyParity(occupationalHealthGroup);
        MapD01203MedicalHistoryReportLegacyParity(occupationalHealthGroup);

        MapWave11OccupationalHealthPickEndpoints(occupationalHealthGroup);

        return app;
    }

    private static int ResolveCompanyId(int? companyId, ITenantContext ctx) =>
        companyId.HasValue && companyId.Value > 0 ? companyId.Value : (ctx.CurrentCompanyId > 0 ? ctx.CurrentCompanyId : 1);
}
