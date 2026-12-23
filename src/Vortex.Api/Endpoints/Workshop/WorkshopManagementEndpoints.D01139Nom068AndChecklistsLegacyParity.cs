using System.Threading;
using FluentValidation;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Routing;
using Vortex.Application.Dtos;
using Vortex.Application.Features.Workshop;

namespace Vortex.Api.Endpoints.Workshop;

public static partial class WorkshopManagementEndpoints
{
    private static void MapD01139Nom068AndChecklistsLegacyParity(RouteGroupBuilder group)
    {
        // L716: brwcertificacionnom068remolques.aspx
        group.MapGet("/trailer-nom068-certificates", async (
            [FromQuery] int companyId,
            [FromQuery] string? trailerNumber,
            [FromQuery] bool? isApproved,
            [FromQuery] string? stickerNumber,
            IWorkshopService service,
            CancellationToken ct) =>
        {
            var result = await service.GetTrailerNom068CertificatesAsync(companyId, trailerNumber, isApproved, stickerNumber, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(new { error = result.Error });
        })
        .WithName("Workshop_GetTrailerNom068Certificates")
        .RequireAuthorization();

        group.MapPost("/trailer-nom068-certificates", async (
            [FromBody] SaveTrailerNom068InspectionCertificateLegacyRequest request,
            IValidator<SaveTrailerNom068InspectionCertificateLegacyRequest> validator,
            IWorkshopService service,
            CancellationToken ct) =>
        {
            var val = await validator.ValidateAsync(request, ct);
            if (!val.IsValid)
                return Results.ValidationProblem(val.ToDictionary());

            var result = await service.SaveTrailerNom068CertificateAsync(request, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(new { error = result.Error });
        })
        .WithName("Workshop_SaveTrailerNom068Certificate")
        .RequireAuthorization();

        group.MapPost("/trailer-nom068-certificates/{id:int}/deactivate", async (
            int id,
            [FromQuery] int companyId,
            [FromQuery] string? user,
            IWorkshopService service,
            CancellationToken ct) =>
        {
            var result = await service.DeactivateTrailerNom068CertificateAsync(companyId, id, user ?? "SYSTEM", ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(new { error = result.Error });
        })
        .WithName("Workshop_DeactivateTrailerNom068Certificate")
        .RequireAuthorization();

        // L719: brwchecklistdesigner.aspx
        group.MapGet("/checklist-designer/templates", async (
            [FromQuery] int companyId,
            [FromQuery] string? filter,
            IWorkshopService service,
            CancellationToken ct) =>
        {
            var result = await service.GetDynamicChecklistTemplatesAsync(companyId, filter, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(new { error = result.Error });
        })
        .WithName("Workshop_GetDynamicChecklistTemplates")
        .RequireAuthorization();

        group.MapGet("/checklist-designer/templates/{id:int}", async (
            int id,
            [FromQuery] int companyId,
            IWorkshopService service,
            CancellationToken ct) =>
        {
            var result = await service.GetDynamicChecklistTemplateByIdAsync(companyId, id, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.NotFound(new { error = result.Error });
        })
        .WithName("Workshop_GetDynamicChecklistTemplateById")
        .RequireAuthorization();

        group.MapPost("/checklist-designer/templates", async (
            [FromBody] SaveDynamicChecklistTemplateLegacyRequest request,
            IValidator<SaveDynamicChecklistTemplateLegacyRequest> validator,
            IWorkshopService service,
            CancellationToken ct) =>
        {
            var val = await validator.ValidateAsync(request, ct);
            if (!val.IsValid)
                return Results.ValidationProblem(val.ToDictionary());

            var result = await service.SaveDynamicChecklistTemplateAsync(request, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(new { error = result.Error });
        })
        .WithName("Workshop_SaveDynamicChecklistTemplate")
        .RequireAuthorization();

        group.MapPost("/checklist-designer/templates/delete", async (
            [FromBody] DeleteDynamicChecklistTemplateLegacyRequest request,
            IValidator<DeleteDynamicChecklistTemplateLegacyRequest> validator,
            IWorkshopService service,
            CancellationToken ct) =>
        {
            var val = await validator.ValidateAsync(request, ct);
            if (!val.IsValid)
                return Results.ValidationProblem(val.ToDictionary());

            var result = await service.DeleteDynamicChecklistTemplateAsync(request, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(new { error = result.Error });
        })
        .WithName("Workshop_DeleteDynamicChecklistTemplate")
        .RequireAuthorization();

        // L720: brwchecklistmanager.aspx
        group.MapGet("/checklist-manager/completions", async (
            [FromQuery] int companyId,
            [FromQuery] int? checklistTemplateId,
            IWorkshopService service,
            CancellationToken ct) =>
        {
            var result = await service.GetDynamicChecklistCompletionsAsync(companyId, checklistTemplateId, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(new { error = result.Error });
        })
        .WithName("Workshop_GetDynamicChecklistCompletions")
        .RequireAuthorization();

        group.MapGet("/checklist-manager/completions/{id:int}", async (
            int id,
            [FromQuery] int companyId,
            IWorkshopService service,
            CancellationToken ct) =>
        {
            var result = await service.GetDynamicChecklistCompletionByIdAsync(companyId, id, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.NotFound(new { error = result.Error });
        })
        .WithName("Workshop_GetDynamicChecklistCompletionById")
        .RequireAuthorization();

        group.MapPost("/checklist-manager/completions", async (
            [FromBody] SaveDynamicChecklistCompletionLegacyRequest request,
            IValidator<SaveDynamicChecklistCompletionLegacyRequest> validator,
            IWorkshopService service,
            CancellationToken ct) =>
        {
            var val = await validator.ValidateAsync(request, ct);
            if (!val.IsValid)
                return Results.ValidationProblem(val.ToDictionary());

            var result = await service.SaveDynamicChecklistCompletionAsync(request, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(new { error = result.Error });
        })
        .WithName("Workshop_SaveDynamicChecklistCompletion")
        .RequireAuthorization();

        group.MapPost("/checklist-manager/completions/delete", async (
            [FromBody] DeleteDynamicChecklistCompletionLegacyRequest request,
            IValidator<DeleteDynamicChecklistCompletionLegacyRequest> validator,
            IWorkshopService service,
            CancellationToken ct) =>
        {
            var val = await validator.ValidateAsync(request, ct);
            if (!val.IsValid)
                return Results.ValidationProblem(val.ToDictionary());

            var result = await service.DeleteDynamicChecklistCompletionAsync(request, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(new { error = result.Error });
        })
        .WithName("Workshop_DeleteDynamicChecklistCompletion")
        .RequireAuthorization();
    }
}
