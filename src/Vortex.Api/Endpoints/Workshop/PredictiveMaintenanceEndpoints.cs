using System.Linq;
using System.Threading;
using FluentValidation;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Routing;
using Vortex.Application.Dtos;
using Vortex.Application.Interfaces;
using Vortex.Common.Results;

namespace Vortex.Api.Endpoints.Workshop;

public static class PredictiveMaintenanceEndpoints
{
    public static IEndpointRouteBuilder MapPredictiveMaintenanceEndpoints(this IEndpointRouteBuilder app)
    {
        var predictiveGroup = app.MapGroup("/api/v1/predictive-maintenance").WithTags("Predictive Maintenance & J1939 Telematics");

        predictiveGroup.MapGet("/summary", async (
            IPredictiveMaintenanceService service,
            CancellationToken ct) =>
        {
            var result = await service.GetSummaryAsync(ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(result);
        }).WithName("GetPredictiveMaintenanceSummary");

        predictiveGroup.MapGet("/workshops", async (
            IPredictiveMaintenanceService service,
            CancellationToken ct) =>
        {
            var result = await service.GetWorkshopsAsync(ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(result);
        }).WithName("GetMaintenanceWorkshops");

        predictiveGroup.MapGet("/workshops/{id:int}", async (
            int id,
            IPredictiveMaintenanceService service,
            CancellationToken ct) =>
        {
            var result = await service.GetWorkshopByIdAsync(id, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.NotFound(result);
        }).WithName("GetMaintenanceWorkshopById");

        predictiveGroup.MapPost("/workshops", async (
            CreateMaintenanceWorkshopRequest request,
            IValidator<CreateMaintenanceWorkshopRequest> validator,
            IPredictiveMaintenanceService service,
            CancellationToken ct) =>
        {
            var validationResult = await validator.ValidateAsync(request, ct);
            if (!validationResult.IsValid)
            {
                return Results.BadRequest(Result<MaintenanceWorkshopDto>.Failure(
                    string.Join("; ", validationResult.Errors.Select(e => e.ErrorMessage)), "VALIDATION_ERROR"));
            }

            var result = await service.CreateWorkshopAsync(request, ct);
            return result.IsSuccess ? Results.Created($"/api/v1/predictive-maintenance/workshops/{result.Value.Id}", result.Value) : Results.BadRequest(result);
        }).WithName("CreateMaintenanceWorkshop");

        predictiveGroup.MapGet("/dtcs", async (
            string? systemCategory,
            IPredictiveMaintenanceService service,
            CancellationToken ct) =>
        {
            var result = await service.GetDiagnosticTroubleCodesAsync(systemCategory, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(result);
        }).WithName("GetDiagnosticTroubleCodes");

        predictiveGroup.MapPost("/dtcs", async (
            CreateDiagnosticTroubleCodeRequest request,
            IValidator<CreateDiagnosticTroubleCodeRequest> validator,
            IPredictiveMaintenanceService service,
            CancellationToken ct) =>
        {
            var validationResult = await validator.ValidateAsync(request, ct);
            if (!validationResult.IsValid)
            {
                return Results.BadRequest(Result<DiagnosticTroubleCodeDto>.Failure(
                    string.Join("; ", validationResult.Errors.Select(e => e.ErrorMessage)), "VALIDATION_ERROR"));
            }

            var result = await service.CreateDiagnosticTroubleCodeAsync(request, ct);
            return result.IsSuccess ? Results.Created($"/api/v1/predictive-maintenance/dtcs/{result.Value.Id}", result.Value) : Results.BadRequest(result);
        }).WithName("CreateDiagnosticTroubleCode");

        predictiveGroup.MapPost("/telematics", async (
            RecordEcmTelematicsRequest request,
            IValidator<RecordEcmTelematicsRequest> validator,
            IPredictiveMaintenanceService service,
            CancellationToken ct) =>
        {
            var validationResult = await validator.ValidateAsync(request, ct);
            if (!validationResult.IsValid)
            {
                return Results.BadRequest(Result<EcmTelematicsIngestionDto>.Failure(
                    string.Join("; ", validationResult.Errors.Select(e => e.ErrorMessage)), "VALIDATION_ERROR"));
            }

            var result = await service.CreateEcmTelematicsAsync(request, ct);
            return result.IsSuccess ? Results.Created($"/api/v1/predictive-maintenance/telematics/{result.Value.Id}", result.Value) : Results.BadRequest(result);
        }).WithName("RecordEcmTelematics");

        predictiveGroup.MapGet("/telematics", async (
            int? unitId,
            IPredictiveMaintenanceService service,
            CancellationToken ct) =>
        {
            var result = await service.GetLatestEcmTelematicsAsync(unitId, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(result);
        }).WithName("GetLatestEcmTelematics");

        predictiveGroup.MapGet("/incidents", async (
            string? status,
            bool? onlyBlocked,
            IPredictiveMaintenanceService service,
            CancellationToken ct) =>
        {
            var result = await service.GetIncidentsAsync(status, onlyBlocked, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(result);
        }).WithName("GetWorkshopIncidents");

        predictiveGroup.MapPost("/incidents", async (
            ReportWorkshopIncidentRequest request,
            IValidator<ReportWorkshopIncidentRequest> validator,
            IPredictiveMaintenanceService service,
            CancellationToken ct) =>
        {
            var validationResult = await validator.ValidateAsync(request, ct);
            if (!validationResult.IsValid)
            {
                return Results.BadRequest(Result<WorkshopMaintenanceIncidentDto>.Failure(
                    string.Join("; ", validationResult.Errors.Select(e => e.ErrorMessage)), "VALIDATION_ERROR"));
            }

            var result = await service.ReportIncidentAsync(request, ct);
            return result.IsSuccess ? Results.Created($"/api/v1/predictive-maintenance/incidents/{result.Value.Id}", result.Value) : Results.BadRequest(result);
        }).WithName("ReportWorkshopIncident");

        predictiveGroup.MapPost("/incidents/{id:int}/resolve", async (
            int id,
            ResolveWorkshopIncidentRequest request,
            IPredictiveMaintenanceService service,
            CancellationToken ct) =>
        {
            var result = await service.ResolveIncidentAsync(id, request, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(result);
        }).WithName("ResolveWorkshopIncident");

        predictiveGroup.MapGet("/plans", async (
            IPredictiveMaintenanceService service,
            CancellationToken ct) =>
        {
            var result = await service.GetPlansAsync(ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(result);
        }).WithName("GetPredictiveMaintenancePlans");

        predictiveGroup.MapPost("/plans", async (
            CreatePredictiveMaintenancePlanRequest request,
            IValidator<CreatePredictiveMaintenancePlanRequest> validator,
            IPredictiveMaintenanceService service,
            CancellationToken ct) =>
        {
            var validationResult = await validator.ValidateAsync(request, ct);
            if (!validationResult.IsValid)
            {
                return Results.BadRequest(Result<PredictiveMaintenancePlanDto>.Failure(
                    string.Join("; ", validationResult.Errors.Select(e => e.ErrorMessage)), "VALIDATION_ERROR"));
            }

            var result = await service.CreatePlanAsync(request, ct);
            return result.IsSuccess ? Results.Created($"/api/v1/predictive-maintenance/plans/{result.Value.Id}", result.Value) : Results.BadRequest(result);
        }).WithName("CreatePredictiveMaintenancePlan");

        predictiveGroup.MapGet("/service-projections", async (
            IPredictiveMaintenanceService service,
            CancellationToken ct) =>
        {
            var result = await service.GetUnitServiceProjectionsAsync(ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(result);
        }).WithName("GetUnitServiceProjections");

        return app;
    }
}
