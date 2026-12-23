using System.Threading;
using FluentValidation;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Routing;
using Vortex.Application.Dtos;
using Vortex.Application.Services;

namespace Vortex.Api.Endpoints.Operations;

public static class IsoQualityDocumentsEndpoints
{
    public static IEndpointRouteBuilder MapIsoQualityDocumentsEndpoints(this IEndpointRouteBuilder app)
    {
        var isoQualityGroup = app.MapGroup("/api/v1/quality-documents").WithTags("ISO Quality Documents & Digital Expediting");

        isoQualityGroup.MapGet("/kpis", async (int? companyId, IIsoQualityDocumentService service) =>
        {
            var res = await service.GetKpisAsync(companyId);
            return res.IsSuccess ? Results.Ok(res.Value) : Results.BadRequest(new { error = res.Error });
        }).WithName("IsoQuality_GetKpis");

        isoQualityGroup.MapGet("/documents", async (int? companyId, string? status, string? search, IIsoQualityDocumentService service) =>
        {
            var res = await service.GetDocumentsAsync(companyId, status, search);
            return res.IsSuccess ? Results.Ok(res.Value) : Results.BadRequest(new { error = res.Error });
        }).WithName("IsoQuality_GetDocuments");

        isoQualityGroup.MapGet("/documents/{id:int}", async (int id, IIsoQualityDocumentService service) =>
        {
            var res = await service.GetDocumentByIdAsync(id);
            return res.IsSuccess ? Results.Ok(res.Value) : Results.NotFound(new { error = res.Error });
        }).WithName("IsoQuality_GetDocumentById");

        isoQualityGroup.MapPost("/documents", async (CreateIsoQualityDocumentRequest request, int companyId, string? user, IIsoQualityDocumentService service, IValidator<CreateIsoQualityDocumentRequest> validator) =>
        {
            var val = await validator.ValidateAsync(request);
            if (!val.IsValid) return Results.BadRequest(val.ToDictionary());

            var res = await service.CreateDocumentAsync(request, companyId, user ?? "OPERADOR_SGC");
            return res.IsSuccess ? Results.Created($"/api/v1/quality-documents/documents/{res.Value!.Id}", res.Value) : Results.BadRequest(new { error = res.Error });
        }).WithName("IsoQuality_CreateDocument");

        isoQualityGroup.MapPost("/documents/{id:int}/revise", async (int id, int newRevision, string? user, IIsoQualityDocumentService service) =>
        {
            var res = await service.ReviseDocumentAsync(id, newRevision, user ?? "AUDITOR_SGC");
            return res.IsSuccess ? Results.Ok(res.Value) : Results.BadRequest(new { error = res.Error });
        }).WithName("IsoQuality_ReviseDocument");

        isoQualityGroup.MapGet("/retention-policies", async (int? companyId, IIsoQualityDocumentService service) =>
        {
            var res = await service.GetRetentionPoliciesAsync(companyId);
            return res.IsSuccess ? Results.Ok(res.Value) : Results.BadRequest(new { error = res.Error });
        }).WithName("IsoQuality_GetRetentionPolicies");

        isoQualityGroup.MapPost("/retention-policies", async (CreateRetentionPolicyRequest request, int companyId, string? user, IIsoQualityDocumentService service, IValidator<CreateRetentionPolicyRequest> validator) =>
        {
            var val = await validator.ValidateAsync(request);
            if (!val.IsValid) return Results.BadRequest(val.ToDictionary());

            var res = await service.CreateRetentionPolicyAsync(request, companyId, user ?? "SGC_ADMIN");
            return res.IsSuccess ? Results.Created($"/api/v1/quality-documents/retention-policies/{res.Value!.Id}", res.Value) : Results.BadRequest(new { error = res.Error });
        }).WithName("IsoQuality_CreateRetentionPolicy");

        isoQualityGroup.MapGet("/document-types", async (int? companyId, IIsoQualityDocumentService service) =>
        {
            var res = await service.GetDocumentTypesAsync(companyId);
            return res.IsSuccess ? Results.Ok(res.Value) : Results.BadRequest(new { error = res.Error });
        }).WithName("IsoQuality_GetDocumentTypes");

        isoQualityGroup.MapPost("/document-types", async (CreateIsoDocumentTypeRequest request, int companyId, string? user, IIsoQualityDocumentService service) =>
        {
            var res = await service.CreateDocumentTypeAsync(request, companyId, user ?? "SGC_ADMIN");
            return res.IsSuccess ? Results.Created($"/api/v1/quality-documents/document-types/{res.Value!.Id}", res.Value) : Results.BadRequest(new { error = res.Error });
        }).WithName("IsoQuality_CreateDocumentType");

        isoQualityGroup.MapGet("/hierarchies", async (int? companyId, IIsoQualityDocumentService service) =>
        {
            var res = await service.GetHierarchiesAsync(companyId);
            return res.IsSuccess ? Results.Ok(res.Value) : Results.BadRequest(new { error = res.Error });
        }).WithName("IsoQuality_GetHierarchies");

        isoQualityGroup.MapPost("/hierarchies", async (CreateHierarchyRequest request, int companyId, string? user, IIsoQualityDocumentService service) =>
        {
            var res = await service.CreateHierarchyAsync(request, companyId, user ?? "SGC_ADMIN");
            return res.IsSuccess ? Results.Created($"/api/v1/quality-documents/hierarchies/{res.Value!.Id}", res.Value) : Results.BadRequest(new { error = res.Error });
        }).WithName("IsoQuality_CreateHierarchy");

        isoQualityGroup.MapGet("/uncontrolled-copies", async (int? companyId, int? isoDocumentId, IIsoQualityDocumentService service) =>
        {
            var res = await service.GetUncontrolledCopiesAsync(companyId, isoDocumentId);
            return res.IsSuccess ? Results.Ok(res.Value) : Results.BadRequest(new { error = res.Error });
        }).WithName("IsoQuality_GetUncontrolledCopies");

        isoQualityGroup.MapPost("/uncontrolled-copies", async (IssueUncontrolledCopyRequest request, int companyId, string? user, IIsoQualityDocumentService service, IValidator<IssueUncontrolledCopyRequest> validator) =>
        {
            var val = await validator.ValidateAsync(request);
            if (!val.IsValid) return Results.BadRequest(val.ToDictionary());

            var res = await service.IssueUncontrolledCopyAsync(request, companyId, user ?? "SGC_EMISOR");
            return res.IsSuccess ? Results.Created($"/api/v1/quality-documents/uncontrolled-copies/{res.Value!.Id}", res.Value) : Results.BadRequest(new { error = res.Error });
        }).WithName("IsoQuality_IssueUncontrolledCopy");

        isoQualityGroup.MapGet("/checklists", async (int? companyId, IIsoQualityDocumentService service) =>
        {
            var res = await service.GetPersonnelChecklistsAsync(companyId);
            return res.IsSuccess ? Results.Ok(res.Value) : Results.BadRequest(new { error = res.Error });
        }).WithName("IsoQuality_GetPersonnelChecklists");

        isoQualityGroup.MapPost("/checklists", async (CreatePersonnelChecklistRequest request, int companyId, string? user, IIsoQualityDocumentService service) =>
        {
            var res = await service.CreatePersonnelChecklistAsync(request, companyId, user ?? "RH_CALIDAD");
            return res.IsSuccess ? Results.Created($"/api/v1/quality-documents/checklists/{res.Value!.Id}", res.Value) : Results.BadRequest(new { error = res.Error });
        }).WithName("IsoQuality_CreatePersonnelChecklist");

        isoQualityGroup.MapGet("/checklist-items", async (int? companyId, int? sectionId, IIsoQualityDocumentService service) =>
        {
            var res = await service.GetPersonnelChecklistItemsAsync(companyId, sectionId);
            return res.IsSuccess ? Results.Ok(res.Value) : Results.BadRequest(new { error = res.Error });
        }).WithName("IsoQuality_GetPersonnelChecklistItems");

        isoQualityGroup.MapPost("/checklist-items", async (CreatePersonnelItemRequest request, int companyId, string? user, IIsoQualityDocumentService service) =>
        {
            var res = await service.CreatePersonnelItemAsync(request, companyId, user ?? "RH_CALIDAD");
            return res.IsSuccess ? Results.Created($"/api/v1/quality-documents/checklist-items/{res.Value!.Id}", res.Value) : Results.BadRequest(new { error = res.Error });
        }).WithName("IsoQuality_CreatePersonnelItem");

        isoQualityGroup.MapGet("/attachments", async (string? entityType, string? entityId, int? companyId, IIsoQualityDocumentService service) =>
        {
            var res = await service.GetAttachmentsAsync(entityType, entityId, companyId);
            return res.IsSuccess ? Results.Ok(res.Value) : Results.BadRequest(new { error = res.Error });
        }).WithName("IsoQuality_GetAttachments");

        isoQualityGroup.MapPost("/attachments", async (CreateDigitalAttachmentRequest request, int companyId, string? user, IIsoQualityDocumentService service, IValidator<CreateDigitalAttachmentRequest> validator) =>
        {
            var val = await validator.ValidateAsync(request);
            if (!val.IsValid) return Results.BadRequest(val.ToDictionary());

            var res = await service.CreateAttachmentAsync(request, companyId, user ?? "EXPEDIENTES_USER");
            return res.IsSuccess ? Results.Created($"/api/v1/quality-documents/attachments/{res.Value!.Id}", res.Value) : Results.BadRequest(new { error = res.Error });
        }).WithName("IsoQuality_CreateAttachment");

        isoQualityGroup.MapGet("/trip-documents", async (int? tripId, int? companyId, IIsoQualityDocumentService service) =>
        {
            var res = await service.GetTripDocumentsAsync(tripId, companyId);
            return res.IsSuccess ? Results.Ok(res.Value) : Results.BadRequest(new { error = res.Error });
        }).WithName("IsoQuality_GetTripDocuments");

        isoQualityGroup.MapPost("/trip-documents", async (CreateTripDocumentRequest request, int companyId, string? user, IIsoQualityDocumentService service) =>
        {
            var res = await service.CreateTripDocumentAsync(request, companyId, user ?? "DESPACHO_TRAFICO");
            return res.IsSuccess ? Results.Created($"/api/v1/quality-documents/trip-documents/{res.Value!.Id}", res.Value) : Results.BadRequest(new { error = res.Error });
        }).WithName("IsoQuality_CreateTripDocument");

        isoQualityGroup.MapPost("/trip-documents/validate", async (ValidateTripDocumentRequest request, int companyId, string? user, IIsoQualityDocumentService service) =>
        {
            var res = await service.ValidateTripDocumentAsync(request, companyId, user ?? "AUDITOR_DESPACHO");
            return res.IsSuccess ? Results.Ok(res.Value) : Results.BadRequest(new { error = res.Error });
        }).WithName("IsoQuality_ValidateTripDocument");

        isoQualityGroup.MapGet("/dispatch-compliance", async (int tripId, bool isInternational, int companyId, IIsoQualityDocumentService service) =>
        {
            var res = await service.EvaluateDispatchComplianceAsync(tripId, isInternational, companyId);
            return res.IsSuccess ? Results.Ok(res.Value) : Results.BadRequest(new { error = res.Error });
        }).WithName("IsoQuality_EvaluateDispatchCompliance");

        IsoQualityDocumentsEndpointsIsoDocumentsParity.MapIsoDocumentsParity(isoQualityGroup);
        IsoQualityDocumentsEndpointsIsoCatalogsParity.MapIsoCatalogsParity(isoQualityGroup);
        IsoQualityDocumentsEndpointsTripDocumentsCatalogParity.MapTripDocumentsCatalogParity(isoQualityGroup);

        return app;
    }
}
