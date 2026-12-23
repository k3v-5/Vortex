using System.Threading;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Routing;
using Vortex.Application.Dtos;
using Vortex.Application.Interfaces;
using Vortex.Application.Tenancy;

namespace Vortex.Api.Endpoints.Operations;

public static partial class TripIncidentsEndpoints
{
    private static void MapLegacyIncidentsParity(RouteGroupBuilder group)
    {
        group.MapGet("/legacy/catalogs", async (
            [FromQuery] int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? companyIdHeader,
            ITenantContext tenantContext, ITripOperationalIncidentService service, CancellationToken ct) =>
        {
            var cid = ResolveStrictIncidentCompanyId(companyId, companyIdHeader, null, tenantContext);
            if (cid <= 0) return Results.BadRequest(new { error = "Empresa requerida." });
            var res = await service.GetLegacyIncidentCatalogsAsync(cid, ct);
            return res.IsSuccess ? Results.Ok(res.Value) : Results.BadRequest(new { error = res.Error });
        }).WithName("TripIncidents_GetLegacyCatalogs");

        group.MapGet("/legacy/bitacora/{assignmentOrderId:int}", async (
            int assignmentOrderId,
            [FromQuery] bool? takeMonitorFollowUp,
            [FromQuery] int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? companyIdHeader,
            ITenantContext tenantContext, ITripOperationalIncidentService service, CancellationToken ct) =>
        {
            var cid = ResolveStrictIncidentCompanyId(companyId, companyIdHeader, null, tenantContext);
            if (cid <= 0) return Results.BadRequest(new { error = "Empresa requerida." });
            var actor = tenantContext.CurrentUser ?? "SYSTEM";
            var res = await service.GetBitacoraSummaryForIncidentAsync(cid, assignmentOrderId, takeMonitorFollowUp ?? false, actor, ct);
            return res.IsSuccess ? Results.Ok(res.Value) : Results.BadRequest(new { error = res.Error });
        }).WithName("TripIncidents_GetBitacoraInfoLegacy");

        group.MapGet("/legacy/{id:int}", async (
            int id,
            [FromQuery] int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? companyIdHeader,
            ITenantContext tenantContext, ITripOperationalIncidentService service, CancellationToken ct) =>
        {
            var cid = ResolveStrictIncidentCompanyId(companyId, companyIdHeader, null, tenantContext);
            if (cid <= 0) return Results.BadRequest(new { error = "Empresa requerida." });
            var res = await service.GetLegacyIncidentByIdAsync(cid, id, ct);
            return res.IsSuccess ? Results.Ok(res.Value) : Results.BadRequest(new { error = res.Error });
        }).WithName("TripIncidents_GetLegacyById");

        group.MapPost("/legacy", async (
            [FromQuery] int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? companyIdHeader,
            [FromBody] SaveLegacyTripIncidentRequest request,
            ITenantContext tenantContext, ITripOperationalIncidentService service, CancellationToken ct) =>
        {
            var cid = ResolveStrictIncidentCompanyId(companyId, companyIdHeader, request.CompanyId, tenantContext);
            if (cid <= 0) return Results.BadRequest(new { error = "Empresa requerida." });
            var actor = tenantContext.CurrentUser ?? request.User ?? "SYSTEM";
            var res = await service.SaveLegacyIncidentAsync(cid, request, actor, ct);
            return res.IsSuccess ? Results.Ok(res.Value) : Results.BadRequest(new { error = res.Error });
        }).WithName("TripIncidents_SaveLegacy");

        group.MapDelete("/legacy/{id:int}", async (
            int id,
            [FromQuery] int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? companyIdHeader,
            ITenantContext tenantContext, ITripOperationalIncidentService service, CancellationToken ct) =>
        {
            var cid = ResolveStrictIncidentCompanyId(companyId, companyIdHeader, null, tenantContext);
            if (cid <= 0) return Results.BadRequest(new { error = "Empresa requerida." });
            var actor = tenantContext.CurrentUser ?? "SYSTEM";
            var res = await service.DeleteLegacyIncidentAsync(cid, id, actor, ct);
            return res.IsSuccess ? Results.Ok(new { message = res.Value }) : Results.BadRequest(new { error = res.Error });
        }).WithName("TripIncidents_DeleteLegacy");

        group.MapGet("/legacy/{incidentId:int}/attachments", async (
            int incidentId,
            [FromQuery] int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? companyIdHeader,
            ITenantContext tenantContext, ITripOperationalIncidentService service, CancellationToken ct) =>
        {
            var cid = ResolveStrictIncidentCompanyId(companyId, companyIdHeader, null, tenantContext);
            if (cid <= 0) return Results.BadRequest(new { error = "Empresa requerida." });
            var res = await service.GetLegacyIncidentAttachmentsAsync(cid, incidentId, ct);
            return res.IsSuccess ? Results.Ok(res.Value) : Results.BadRequest(new { error = res.Error });
        }).WithName("TripIncidents_GetLegacyAttachments");

        group.MapPost("/legacy/{incidentId:int}/attachments", async (
            int incidentId,
            [FromQuery] int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? companyIdHeader,
            [FromBody] UploadIncidentDocumentAttachmentRequest request,
            ITenantContext tenantContext, ITripOperationalIncidentService service, CancellationToken ct) =>
        {
            var cid = ResolveStrictIncidentCompanyId(companyId, companyIdHeader, request.CompanyId, tenantContext);
            if (cid <= 0) return Results.BadRequest(new { error = "Empresa requerida." });
            var actor = tenantContext.CurrentUser ?? request.User ?? "SYSTEM";
            var res = await service.UploadLegacyIncidentAttachmentAsync(cid, incidentId, request, actor, ct);
            return res.IsSuccess ? Results.Ok(res.Value) : Results.BadRequest(new { error = res.Error });
        }).WithName("TripIncidents_UploadLegacyAttachment");

        group.MapDelete("/legacy/{incidentId:int}/attachments/{attachmentId:int}", async (
            int incidentId,
            int attachmentId,
            [FromQuery] int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? companyIdHeader,
            ITenantContext tenantContext, ITripOperationalIncidentService service, CancellationToken ct) =>
        {
            var cid = ResolveStrictIncidentCompanyId(companyId, companyIdHeader, null, tenantContext);
            if (cid <= 0) return Results.BadRequest(new { error = "Empresa requerida." });
            var actor = tenantContext.CurrentUser ?? "SYSTEM";
            var res = await service.DeleteLegacyIncidentAttachmentAsync(cid, incidentId, attachmentId, actor, ct);
            return res.IsSuccess ? Results.Ok(new { message = res.Value }) : Results.BadRequest(new { error = res.Error });
        }).WithName("TripIncidents_DeleteLegacyAttachment");

        group.MapGet("/legacy/{incidentId:int}/closing-comments", async (
            int incidentId,
            [FromQuery] int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? companyIdHeader,
            ITenantContext tenantContext, ITripOperationalIncidentService service, CancellationToken ct) =>
        {
            var cid = ResolveStrictIncidentCompanyId(companyId, companyIdHeader, null, tenantContext);
            if (cid <= 0) return Results.BadRequest(new { error = "Empresa requerida." });
            var res = await service.GetIncidentClosingCommentsAsync(cid, incidentId, ct);
            return res.IsSuccess ? Results.Ok(res.Value) : Results.BadRequest(new { error = res.Error });
        }).WithName("TripIncidents_GetClosingCommentsLegacy");

        group.MapPost("/legacy/{incidentId:int}/closing-comments", async (
            int incidentId,
            [FromQuery] int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? companyIdHeader,
            [FromBody] SaveIncidentClosingCommentRequest request,
            ITenantContext tenantContext, ITripOperationalIncidentService service, CancellationToken ct) =>
        {
            var cid = ResolveStrictIncidentCompanyId(companyId, companyIdHeader, request.CompanyId, tenantContext);
            if (cid <= 0) return Results.BadRequest(new { error = "Empresa requerida." });
            var actor = tenantContext.CurrentUser ?? request.User ?? "SYSTEM";
            var res = await service.SaveIncidentClosingCommentsAsync(cid, incidentId, request, actor, ct);
            return res.IsSuccess ? Results.Ok(res.Value) : Results.BadRequest(new { error = res.Error });
        }).WithName("TripIncidents_SaveClosingCommentsLegacy");

        group.MapGet("/client-reports/legacy/types", async (
            [FromQuery] int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? companyIdHeader,
            ITenantContext tenantContext, ITripOperationalIncidentService service, CancellationToken ct) =>
        {
            var cid = ResolveStrictIncidentCompanyId(companyId, companyIdHeader, null, tenantContext);
            if (cid <= 0) return Results.BadRequest(new { error = "Empresa requerida." });
            var res = await service.GetClientIncidentTypesLegacyAsync(cid, ct);
            return res.IsSuccess ? Results.Ok(res.Value) : Results.BadRequest(new { error = res.Error });
        }).WithName("TripIncidents_GetClientIncidentTypesLegacy");

        group.MapGet("/client-reports/legacy", async (
            [FromQuery] int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? companyIdHeader,
            ITenantContext tenantContext, ITripOperationalIncidentService service, CancellationToken ct) =>
        {
            var cid = ResolveStrictIncidentCompanyId(companyId, companyIdHeader, null, tenantContext);
            if (cid <= 0) return Results.BadRequest(new { error = "Empresa requerida." });
            var res = await service.ListClientIncidentReportsLegacyAsync(cid, ct);
            return res.IsSuccess ? Results.Ok(res.Value) : Results.BadRequest(new { error = res.Error });
        }).WithName("TripIncidents_ListClientReportsLegacy");

        group.MapGet("/client-reports/legacy/{id:int}", async (
            int id,
            [FromQuery] int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? companyIdHeader,
            ITenantContext tenantContext, ITripOperationalIncidentService service, CancellationToken ct) =>
        {
            var cid = ResolveStrictIncidentCompanyId(companyId, companyIdHeader, null, tenantContext);
            if (cid <= 0) return Results.BadRequest(new { error = "Empresa requerida." });
            var res = await service.GetClientIncidentReportByIdLegacyAsync(cid, id, ct);
            return res.IsSuccess ? Results.Ok(res.Value) : Results.BadRequest(new { error = res.Error });
        }).WithName("TripIncidents_GetClientReportByIdLegacy");

        group.MapPost("/client-reports/legacy", async (
            [FromQuery] int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? companyIdHeader,
            [FromBody] SaveClientIncidentReportLegacyRequest request,
            ITenantContext tenantContext, ITripOperationalIncidentService service, CancellationToken ct) =>
        {
            var cid = ResolveStrictIncidentCompanyId(companyId, companyIdHeader, request.CompanyId, tenantContext);
            if (cid <= 0) return Results.BadRequest(new { error = "Empresa requerida." });
            var actor = tenantContext.CurrentUser ?? request.User ?? "SYSTEM";
            var res = await service.SaveClientIncidentReportLegacyAsync(cid, request, actor, ct);
            return res.IsSuccess ? Results.Ok(res.Value) : Results.BadRequest(new { error = res.Error });
        }).WithName("TripIncidents_SaveClientReportLegacy");

        group.MapDelete("/client-reports/legacy/{id:int}", async (
            int id,
            [FromQuery] int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? companyIdHeader,
            ITenantContext tenantContext, ITripOperationalIncidentService service, CancellationToken ct) =>
        {
            var cid = ResolveStrictIncidentCompanyId(companyId, companyIdHeader, null, tenantContext);
            if (cid <= 0) return Results.BadRequest(new { error = "Empresa requerida." });
            var actor = tenantContext.CurrentUser ?? "SYSTEM";
            var res = await service.DeleteClientIncidentReportLegacyAsync(cid, id, actor, ct);
            return res.IsSuccess ? Results.Ok(new { message = res.Value }) : Results.BadRequest(new { error = res.Error });
        }).WithName("TripIncidents_DeleteClientReportLegacy");
    }

    private static int ResolveStrictIncidentCompanyId(
        int? queryCompanyId, int? headerCompanyId, int? bodyCompanyId, ITenantContext ctx)
    {
        if (queryCompanyId.HasValue && queryCompanyId.Value > 0) return queryCompanyId.Value;
        if (headerCompanyId.HasValue && headerCompanyId.Value > 0) return headerCompanyId.Value;
        if (bodyCompanyId.HasValue && bodyCompanyId.Value > 0) return bodyCompanyId.Value;
        return ctx.CurrentCompanyId > 0 ? ctx.CurrentCompanyId : 0;
    }
}
