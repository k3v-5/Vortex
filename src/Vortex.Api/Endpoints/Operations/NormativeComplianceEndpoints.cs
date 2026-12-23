using System.Linq;
using System.Threading;
using FluentValidation;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Routing;
using Vortex.Application.Dtos;
using Vortex.Application.Interfaces;
using Vortex.Common.Results;

namespace Vortex.Api.Endpoints.Operations;

public static partial class NormativeComplianceEndpoints
{
    public static IEndpointRouteBuilder MapNormativeComplianceEndpoints(this IEndpointRouteBuilder app)
    {
        var normativeGroup = app.MapGroup("/api/v1/normative-compliance").WithTags("Normative Compliance SICT");

        normativeGroup.MapGet("/summary", async (
            INormativeComplianceService service,
            CancellationToken ct) =>
        {
            var result = await service.GetNormativeComplianceSummaryAsync(ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(result);
        }).WithName("GetNormativeComplianceSummary");

        normativeGroup.MapGet("/weight-dimension-audits", async (
            string? roadClassification,
            string? complianceStatus,
            INormativeComplianceService service,
            CancellationToken ct) =>
        {
            var result = await service.GetWeightDimensionAuditsAsync(roadClassification, complianceStatus, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(result);
        }).WithName("GetWeightDimensionAudits");

        normativeGroup.MapPost("/weight-dimension-audits", async (
            CreateWeightDimensionAuditRequest request,
            IValidator<CreateWeightDimensionAuditRequest> validator,
            INormativeComplianceService service,
            CancellationToken ct) =>
        {
            var validationResult = await validator.ValidateAsync(request, ct);
            if (!validationResult.IsValid)
            {
                return Results.BadRequest(Result<VehicleWeightAndDimensionAuditDto>.Failure(
                    string.Join("; ", validationResult.Errors.Select(e => e.ErrorMessage)), "VALIDATION_ERROR"));
            }

            var result = await service.CreateWeightDimensionAuditAsync(request, ct);
            return result.IsSuccess ? Results.Created($"/api/v1/normative-compliance/weight-dimension-audits/{result.Value.Id}", result.Value) : Results.BadRequest(result);
        }).WithName("CreateWeightDimensionAudit");

        normativeGroup.MapGet("/inspections", async (
            string? inspectionType,
            string? overallResult,
            bool? isOutOfService,
            INormativeComplianceService service,
            CancellationToken ct) =>
        {
            var result = await service.GetInspectionsAsync(inspectionType, overallResult, isOutOfService, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(result);
        }).WithName("GetNormativeInspections");

        normativeGroup.MapGet("/inspections/{id:int}", async (
            int id,
            INormativeComplianceService service,
            CancellationToken ct) =>
        {
            var result = await service.GetInspectionByIdAsync(id, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.NotFound(result);
        }).WithName("GetNormativeInspectionById");

        normativeGroup.MapPost("/inspections", async (
            CreateInspectionRequest request,
            IValidator<CreateInspectionRequest> validator,
            INormativeComplianceService service,
            CancellationToken ct) =>
        {
            var validationResult = await validator.ValidateAsync(request, ct);
            if (!validationResult.IsValid)
            {
                return Results.BadRequest(Result<PhysicalMechanicalInspectionDto>.Failure(
                    string.Join("; ", validationResult.Errors.Select(e => e.ErrorMessage)), "VALIDATION_ERROR"));
            }

            var result = await service.CreateInspectionAsync(request, ct);
            return result.IsSuccess ? Results.Created($"/api/v1/normative-compliance/inspections/{result.Value.Id}", result.Value) : Results.BadRequest(result);
        }).WithName("CreateNormativeInspection");

        normativeGroup.MapGet("/electronic-logs", async (
            int? operatorId,
            bool? onlyAlerts,
            INormativeComplianceService service,
            CancellationToken ct) =>
        {
            var result = await service.GetDriverElectronicLogsAsync(operatorId, onlyAlerts, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(result);
        }).WithName("GetDriverElectronicLogs");

        normativeGroup.MapGet("/electronic-logs/operator/{operatorId:int}/current-status", async (
            int operatorId,
            INormativeComplianceService service,
            CancellationToken ct) =>
        {
            var result = await service.GetCurrentOperatorDutyStatusAsync(operatorId, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(result);
        }).WithName("GetCurrentOperatorDutyStatus");

        normativeGroup.MapPost("/electronic-logs", async (
            RegisterDriverDutyStatusRequest request,
            IValidator<RegisterDriverDutyStatusRequest> validator,
            INormativeComplianceService service,
            CancellationToken ct) =>
        {
            var validationResult = await validator.ValidateAsync(request, ct);
            if (!validationResult.IsValid)
            {
                return Results.BadRequest(Result<DriverElectronicLogRecordDto>.Failure(
                    string.Join("; ", validationResult.Errors.Select(e => e.ErrorMessage)), "VALIDATION_ERROR"));
            }

            var result = await service.CreateDriverDutyStatusAsync(request, ct);
            return result.IsSuccess ? Results.Created($"/api/v1/normative-compliance/electronic-logs/{result.Value.Id}", result.Value) : Results.BadRequest(result);
        }).WithName("RegisterDriverDutyStatus");

        normativeGroup.MapPost("/electronic-logs/{id:int}/acknowledge", async (
            int id,
            AcknowledgeDriverLogAlertRequest request,
            INormativeComplianceService service,
            CancellationToken ct) =>
        {
            var result = await service.AcknowledgeDriverLogAlertAsync(id, request, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(result);
        }).WithName("AcknowledgeDriverLogAlert");

        normativeGroup.MapGet("/permits", async (
            string? permitType,
            string? status,
            INormativeComplianceService service,
            CancellationToken ct) =>
        {
            var result = await service.GetSctPermitsAsync(permitType, status, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(result);
        }).WithName("GetSctPermits");

        normativeGroup.MapPost("/permits", async (
            RegisterSctPermitRequest request,
            IValidator<RegisterSctPermitRequest> validator,
            INormativeComplianceService service,
            CancellationToken ct) =>
        {
            var validationResult = await validator.ValidateAsync(request, ct);
            if (!validationResult.IsValid)
            {
                return Results.BadRequest(Result<SctRegulatoryPermitDto>.Failure(
                    string.Join("; ", validationResult.Errors.Select(e => e.ErrorMessage)), "VALIDATION_ERROR"));
            }

            var result = await service.CreateSctPermitAsync(request, ct);
            return result.IsSuccess ? Results.Created($"/api/v1/normative-compliance/permits/{result.Value.Id}", result.Value) : Results.BadRequest(result);
        }).WithName("RegisterSctPermit");

        MapD01181SctPermitsBrowseLegacyParity(normativeGroup);

        return app;
    }
}
