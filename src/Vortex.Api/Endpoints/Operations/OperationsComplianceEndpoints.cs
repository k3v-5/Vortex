using System.Linq;
using System.Threading;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Routing;
using Vortex.Application.Features.FinalMonolithCompletion.Dtos;
using Vortex.Application.Features.FinalMonolithCompletion.Services;
using Vortex.Application.Features.FinalMonolithCompletion.Validators;

namespace Vortex.Api.Endpoints.Operations;

public static partial class OperationsComplianceEndpoints
{
    public static IEndpointRouteBuilder MapOperationsComplianceEndpoints(this IEndpointRouteBuilder app)
    {
        var operationsComplianceGroup = app.MapGroup("/api/v1/operations-compliance")
            .WithTags("Final Monolith Completion, Incidents, Checklists, SAT Catalogs & Evidence");

        operationsComplianceGroup.MapGet("/kpi-summary", async (
            IFinalMonolithCompletionService service,
            CancellationToken ct) =>
        {
            var result = await service.GetKpiSummaryAsync(ct);
            return Results.Ok(result);
        }).WithName("OperationsCompliance_GetKpiSummary");

        operationsComplianceGroup.MapGet("/incidents", async (
            [FromQuery] string? status,
            IFinalMonolithCompletionService service,
            CancellationToken ct) =>
        {
            var result = await service.GetIncidentsAsync(status, ct);
            return Results.Ok(result);
        }).WithName("OperationsCompliance_GetIncidents");

        operationsComplianceGroup.MapPost("/incidents", async (
            [FromBody] CreateIncidentReportRequest request,
            IFinalMonolithCompletionService service,
            CancellationToken ct) =>
        {
            var result = await service.CreateIncidentAsync(request, ct);
            return result.IsSuccess ? Results.Created($"/api/v1/operations-compliance/incidents/{result.Value.Id}", result.Value) : Results.BadRequest(new { error = result.Error });
        }).WithName("OperationsCompliance_CreateIncident");

        operationsComplianceGroup.MapGet("/checklists", async (
            [FromQuery] string? tractorNumber,
            IFinalMonolithCompletionService service,
            CancellationToken ct) =>
        {
            var result = await service.GetChecklistsAsync(tractorNumber, ct);
            return Results.Ok(result);
        }).WithName("OperationsCompliance_GetChecklists");

        operationsComplianceGroup.MapPost("/checklists", async (
            [FromBody] CreateInspectionChecklistRequest request,
            IFinalMonolithCompletionService service,
            CancellationToken ct) =>
        {
            var result = await service.CreateChecklistAsync(request, ct);
            return result.IsSuccess ? Results.Created($"/api/v1/operations-compliance/checklists/{result.Value.Id}", result.Value) : Results.BadRequest(new { error = result.Error });
        }).WithName("OperationsCompliance_CreateChecklist");

        operationsComplianceGroup.MapGet("/evidences", async (
            [FromQuery] string moduleName,
            [FromQuery] string recordFolio,
            IFinalMonolithCompletionService service,
            CancellationToken ct) =>
        {
            var result = await service.GetEvidenceAttachmentsAsync(moduleName, recordFolio, ct);
            return Results.Ok(result);
        }).WithName("OperationsCompliance_GetEvidences");

        operationsComplianceGroup.MapPost("/evidences", async (
            [FromBody] UploadEvidenceAttachmentRequest request,
            IFinalMonolithCompletionService service,
            CancellationToken ct) =>
        {
            var result = await service.UploadEvidenceAsync(request, ct);
            return result.IsSuccess ? Results.Created($"/api/v1/operations-compliance/evidences/{result.Value.Id}", result.Value) : Results.BadRequest(new { error = result.Error });
        }).WithName("OperationsCompliance_UploadEvidence");

        operationsComplianceGroup.MapGet("/sat-units", async (
            IFinalMonolithCompletionService service,
            CancellationToken ct) =>
        {
            var result = await service.GetSatUnitsOfMeasurementAsync(ct);
            return Results.Ok(result);
        }).WithName("OperationsCompliance_GetSatUnits");

        operationsComplianceGroup.MapGet("/sat-units/{id:int}", async (
            int id,
            IFinalMonolithCompletionService service,
            CancellationToken ct) =>
        {
            var result = await service.GetSatUnitOfMeasurementByIdAsync(id, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.NotFound(new { error = result.Error });
        }).WithName("OperationsCompliance_GetSatUnitById");

        operationsComplianceGroup.MapPost("/sat-units", async (
            [FromBody] SaveUnitOfMeasurementSatRequest request,
            IFinalMonolithCompletionService service,
            CancellationToken ct) =>
        {
            var validator = new SaveUnitOfMeasurementSatRequestValidator();
            var validation = await validator.ValidateAsync(request, ct);
            if (!validation.IsValid)
                return Results.BadRequest(new { errors = validation.Errors.Select(e => e.ErrorMessage) });

            var result = await service.SaveSatUnitOfMeasurementAsync(request, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(new { error = result.Error });
        }).WithName("OperationsCompliance_SaveSatUnit");

        operationsComplianceGroup.MapDelete("/sat-units/{id:int}", async (
            int id,
            [FromQuery] string? user,
            IFinalMonolithCompletionService service,
            CancellationToken ct) =>
        {
            var result = await service.DeleteSatUnitOfMeasurementAsync(id, user, ct);
            return result.IsSuccess ? Results.Ok(new { message = result.Value }) : Results.BadRequest(new { error = result.Error });
        }).WithName("OperationsCompliance_DeleteSatUnit");

        operationsComplianceGroup.MapPost("/sat-units/generate-defaults", async (
            IFinalMonolithCompletionService service,
            CancellationToken ct) =>
        {
            var result = await service.GenerateDefaultSatUnitsAsync(ct);
            return result.IsSuccess ? Results.Ok(new { createdCount = result.Value }) : Results.BadRequest(new { error = result.Error });
        }).WithName("OperationsCompliance_GenerateDefaultSatUnits");

        operationsComplianceGroup.MapGet("/hazmat-packaging", async (
            IFinalMonolithCompletionService service,
            CancellationToken ct) =>
        {
            var result = await service.GetHazmatPackagingCatalogAsync(ct);
            return Results.Ok(result);
        }).WithName("OperationsCompliance_GetHazmatPackaging");

        operationsComplianceGroup.MapGet("/savings-fund", async (
            [FromQuery] int? year,
            IFinalMonolithCompletionService service,
            CancellationToken ct) =>
        {
            var result = await service.GetSavingsFundEnrollmentsAsync(year, ct);
            return Results.Ok(result);
        }).WithName("OperationsCompliance_GetSavingsFund");

        operationsComplianceGroup.MapPost("/savings-fund", async (
            [FromBody] EnrollEmployeeSavingsFundRequest request,
            IFinalMonolithCompletionService service,
            CancellationToken ct) =>
        {
            var result = await service.EnrollEmployeeSavingsFundAsync(request, ct);
            return result.IsSuccess ? Results.Created($"/api/v1/operations-compliance/savings-fund/{result.Value.Id}", result.Value) : Results.BadRequest(new { error = result.Error });
        }).WithName("OperationsCompliance_EnrollSavingsFund");

        operationsComplianceGroup.MapGet("/travel-advances", async (
            IFinalMonolithCompletionService service,
            CancellationToken ct) =>
        {
            var result = await service.GetTravelAdvanceConsolidationsAsync(ct);
            return Results.Ok(result);
        }).WithName("OperationsCompliance_GetTravelAdvances");

        operationsComplianceGroup.MapPost("/travel-advances", async (
            [FromBody] ConsolidateTravelAdvancesRequest request,
            IFinalMonolithCompletionService service,
            CancellationToken ct) =>
        {
            var result = await service.ConsolidateTravelAdvancesAsync(request, ct);
            return result.IsSuccess ? Results.Created($"/api/v1/operations-compliance/travel-advances/{result.Value.Id}", result.Value) : Results.BadRequest(new { error = result.Error });
        }).WithName("OperationsCompliance_ConsolidateTravelAdvances");

        operationsComplianceGroup.MapGet("/supplements", async (
            [FromQuery] int? agreementId,
            IFinalMonolithCompletionService service,
            CancellationToken ct) =>
        {
            var result = await service.GetAgreementSupplementsAsync(agreementId, ct);
            return Results.Ok(result);
        }).WithName("OperationsCompliance_GetSupplements");

        operationsComplianceGroup.MapPost("/supplements", async (
            [FromBody] CreateAgreementSupplementRequest request,
            IFinalMonolithCompletionService service,
            CancellationToken ct) =>
        {
            var result = await service.CreateAgreementSupplementAsync(request, ct);
            return result.IsSuccess ? Results.Created($"/api/v1/operations-compliance/supplements/{result.Value.Id}", result.Value) : Results.BadRequest(new { error = result.Error });
        }).WithName("OperationsCompliance_CreateSupplement");

        operationsComplianceGroup.MapGet("/help-articles", async (
            [FromQuery] string? section,
            IFinalMonolithCompletionService service,
            CancellationToken ct) =>
        {
            var result = await service.GetHelpArticlesAsync(section, ct);
            return Results.Ok(result);
        }).WithName("OperationsCompliance_GetHelpArticles");

        operationsComplianceGroup.MapPost("/help-articles", async (
            [FromBody] CreateHelpArticleRequest request,
            IFinalMonolithCompletionService service,
            CancellationToken ct) =>
        {
            var result = await service.CreateHelpArticleAsync(request, ct);
            return result.IsSuccess ? Results.Created($"/api/v1/operations-compliance/help-articles/{result.Value.Id}", result.Value) : Results.BadRequest(new { error = result.Error });
        }).WithName("OperationsCompliance_CreateHelpArticle");

        MapD01111MeasurementUnitsParity(operationsComplianceGroup);

        return app;
    }
}
