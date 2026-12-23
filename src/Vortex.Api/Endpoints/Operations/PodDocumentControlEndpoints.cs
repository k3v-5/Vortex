namespace Vortex.Api.Endpoints.Operations;

using Microsoft.AspNetCore.Mvc;
using Vortex.Application.Features.PodDocumentControl.Dtos;
using Vortex.Application.Features.PodDocumentControl.Services;
using Vortex.Domain.Entities;

public static class PodDocumentControlEndpoints
{
    public static IEndpointRouteBuilder MapPodDocumentControlEndpoints(this IEndpointRouteBuilder app)
    {
        var podDocControlGroup = app.MapGroup("/api/v1/pod-documents").WithTags("PodDocumentControl - Mesa de Control Documental y Evidencias POD");

        podDocControlGroup.MapPost("/packages", async (
            CreateOrUpdatePackagePayload payload,
            IPodDocumentControlService service,
            CancellationToken ct) =>
        {
            var result = await service.CreateOrUpdatePackageAsync(payload, ct);
            return result.IsSuccess ? Results.Created($"/api/v1/pod-documents/packages/{result.Value!.Id}", result.Value) : Results.BadRequest(new { error = result.Error });
        }).WithName("Pod_CreateOrUpdatePackage");

        podDocControlGroup.MapGet("/packages", async (
            [FromQuery] DocumentPackageStatus? status,
            [FromQuery] int? clientId,
            IPodDocumentControlService service,
            CancellationToken ct) =>
        {
            var result = await service.GetPackagesAsync(status, clientId, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(new { error = result.Error });
        }).WithName("Pod_GetPackages");

        podDocControlGroup.MapGet("/packages/{id:int}", async (
            int id,
            IPodDocumentControlService service,
            CancellationToken ct) =>
        {
            var result = await service.GetPackageDetailAsync(id, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(new { error = result.Error });
        }).WithName("Pod_GetPackageDetail");

        podDocControlGroup.MapPost("/packages/{id:int}/proofs", async (
            int id,
            UploadProofDocumentPayload payload,
            IPodDocumentControlService service,
            CancellationToken ct) =>
        {
            var result = await service.UploadProofDocumentAsync(id, payload, ct);
            return result.IsSuccess ? Results.Created($"/api/v1/pod-documents/proofs/{result.Value!.Id}", result.Value) : Results.BadRequest(new { error = result.Error });
        }).WithName("Pod_UploadProofDocument");

        podDocControlGroup.MapPut("/proofs/{id:int}/validate", async (
            int id,
            ValidateProofDocumentPayload payload,
            IPodDocumentControlService service,
            CancellationToken ct) =>
        {
            var result = await service.ValidateProofDocumentAsync(id, payload, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(new { error = result.Error });
        }).WithName("Pod_ValidateProofDocument");

        podDocControlGroup.MapPost("/packages/{id:int}/release-billing", async (
            int id,
            ReleasePackageForBillingPayload payload,
            IPodDocumentControlService service,
            CancellationToken ct) =>
        {
            var result = await service.ReleasePackageForBillingAsync(id, payload, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(new { error = result.Error });
        }).WithName("Pod_ReleasePackageForBilling");

        podDocControlGroup.MapGet("/client-requirements", async (
            [FromQuery] int? clientId,
            IPodDocumentControlService service,
            CancellationToken ct) =>
        {
            var result = await service.GetClientRequirementsAsync(clientId, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(new { error = result.Error });
        }).WithName("Pod_GetClientRequirements");

        podDocControlGroup.MapPost("/client-requirements", async (
            ConfigureClientRequirementPayload payload,
            IPodDocumentControlService service,
            CancellationToken ct) =>
        {
            var result = await service.ConfigureClientRequirementAsync(payload, ct);
            return result.IsSuccess ? Results.Created($"/api/v1/pod-documents/client-requirements/{result.Value!.Id}", result.Value) : Results.BadRequest(new { error = result.Error });
        }).WithName("Pod_ConfigureClientRequirement");

        podDocControlGroup.MapGet("/attachment-groups", async (
            IPodDocumentControlService service,
            CancellationToken ct) =>
        {
            var result = await service.GetAttachmentGroupsAsync(ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(new { error = result.Error });
        }).WithName("Pod_GetAttachmentGroups");

        podDocControlGroup.MapPost("/attachment-groups", async (
            ManageAttachmentGroupPayload payload,
            IPodDocumentControlService service,
            CancellationToken ct) =>
        {
            var result = await service.ManageAttachmentGroupAsync(payload, ct);
            return result.IsSuccess ? Results.Created($"/api/v1/pod-documents/attachment-groups/{result.Value!.Id}", result.Value) : Results.BadRequest(new { error = result.Error });
        }).WithName("Pod_ManageAttachmentGroup");

        podDocControlGroup.MapGet("/summary", async (
            IPodDocumentControlService service,
            CancellationToken ct) =>
        {
            var result = await service.GetSummaryAsync(ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(new { error = result.Error });
        }).WithName("Pod_GetSummary");

        return app;
    }
}
