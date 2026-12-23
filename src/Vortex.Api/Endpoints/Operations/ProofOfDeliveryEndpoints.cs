using System.Threading;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Routing;
using Vortex.Application.Dtos;
using Vortex.Application.Interfaces;
using Vortex.Domain.Entities;

namespace Vortex.Api.Endpoints.Operations;

public static class ProofOfDeliveryEndpoints
{
    public static IEndpointRouteBuilder MapProofOfDeliveryEndpoints(this IEndpointRouteBuilder app)
    {
        var podGroup = app.MapGroup("/api/v1/pod").WithTags("ProofOfDelivery");

        podGroup.MapGet("/dossiers", async (int? pageNumber, int? pageSize, PodAuditStatus? status, int? customerId, IPodControlService service, CancellationToken ct) =>
        {
            var result = await service.GetDossiersPagedAsync(pageNumber ?? 1, pageSize ?? 20, status, customerId, ct);
            return Results.Ok(result);
        }).WithName("Pod_GetDossiers");

        podGroup.MapGet("/dossiers/{id:int}", async (int id, IPodControlService service, CancellationToken ct) =>
        {
            var result = await service.GetByIdAsync(id, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.NotFound(result.Error);
        }).WithName("Pod_GetById");

        podGroup.MapGet("/dossiers/folio/{folio}", async (string folio, IPodControlService service, CancellationToken ct) =>
        {
            var result = await service.GetByFolioAsync(folio, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.NotFound(result.Error);
        }).WithName("Pod_GetByFolio");

        podGroup.MapGet("/dossiers/assignment/{assignmentOrderFolio}", async (string assignmentOrderFolio, IPodControlService service, CancellationToken ct) =>
        {
            var result = await service.GetByAssignmentOrderFolioAsync(assignmentOrderFolio, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.NotFound(result.Error);
        }).WithName("Pod_GetByAssignmentOrderFolio");

        podGroup.MapPost("/dossiers", async (CreatePodTripMasterRequest request, IPodControlService service, CancellationToken ct) =>
        {
            var result = await service.CreatePodDossierAsync(request, ct);
            return result.IsSuccess ? Results.Created($"/api/v1/pod/dossiers/{result.Value.Id}", result.Value) : Results.BadRequest(result.Error);
        }).WithName("Pod_CreateDossier");

        podGroup.MapPost("/documents/upload", async (UploadPodDocumentFileRequest request, IPodControlService service, CancellationToken ct) =>
        {
            var result = await service.UploadDocumentAsync(request, ct);
            return result.IsSuccess ? Results.Created($"/api/v1/pod/documents/{result.Value.Id}", result.Value) : Results.BadRequest(result.Error);
        }).WithName("Pod_UploadDocument");

        podGroup.MapPost("/documents/audit", async (AuditPodDocumentFileRequest request, IPodControlService service, CancellationToken ct) =>
        {
            var result = await service.AuditDocumentAsync(request, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(result.Error);
        }).WithName("Pod_AuditDocument");

        podGroup.MapPost("/discrepancies", async (RegisterPodDiscrepancyRequest request, IPodControlService service, CancellationToken ct) =>
        {
            var result = await service.CreateDiscrepancyAsync(request, ct);
            return result.IsSuccess ? Results.Created($"/api/v1/pod/discrepancies/{result.Value.Id}", result.Value) : Results.BadRequest(result.Error);
        }).WithName("Pod_RegisterDiscrepancy");

        podGroup.MapPost("/discrepancies/resolve", async (ResolvePodDiscrepancyRequest request, IPodControlService service, CancellationToken ct) =>
        {
            var result = await service.ResolveDiscrepancyAsync(request, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(result.Error);
        }).WithName("Pod_ResolveDiscrepancy");

        podGroup.MapPost("/liberate-for-billing", async (LiberatePodForBillingRequest request, IPodControlService service, CancellationToken ct) =>
        {
            var result = await service.LiberateForBillingAsync(request, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(result.Error);
        }).WithName("Pod_LiberateForBilling");

        podGroup.MapGet("/dashboard-summary", async (IPodControlService service, CancellationToken ct) =>
        {
            var result = await service.GetDashboardSummaryAsync(ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(result.Error);
        }).WithName("Pod_GetDashboardSummary");

        return app;
    }
}
