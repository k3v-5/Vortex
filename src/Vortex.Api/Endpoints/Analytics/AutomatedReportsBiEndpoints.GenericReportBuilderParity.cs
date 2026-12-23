using System.Threading;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Routing;
using Vortex.Application.Dtos;
using Vortex.Application.Features.AutomatedReportsBi.Services;
using Vortex.Application.Tenancy;

namespace Vortex.Api.Endpoints.Analytics;

public static partial class AutomatedReportsBiEndpoints
{
    private static void MapGenericReportBuilderParity(RouteGroupBuilder group)
    {
        group.MapGet("/generic-reports/legacy", async (
            [FromQuery] int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? companyIdHeader,
            ITenantContext tenantContext, IAutomatedReportsBiService service, CancellationToken ct) =>
        {
            var cid = ResolveStrictBiCompanyId(companyId, companyIdHeader, null, tenantContext);
            if (cid <= 0) return Results.BadRequest(new { error = "Empresa requerida." });
            var res = await service.ListGenericReportsLegacyAsync(cid, ct);
            return res.IsSuccess ? Results.Ok(res.Value) : Results.BadRequest(new { error = res.Error });
        }).WithName("AutomatedReportsBi_ListGenericReportsLegacy");

        group.MapGet("/generic-reports/legacy/{id:int}", async (
            int id,
            [FromQuery] int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? companyIdHeader,
            ITenantContext tenantContext, IAutomatedReportsBiService service, CancellationToken ct) =>
        {
            var cid = ResolveStrictBiCompanyId(companyId, companyIdHeader, null, tenantContext);
            if (cid <= 0) return Results.BadRequest(new { error = "Empresa requerida." });
            var res = await service.GetGenericReportByIdLegacyAsync(cid, id, ct);
            return res.IsSuccess ? Results.Ok(res.Value) : Results.BadRequest(new { error = res.Error });
        }).WithName("AutomatedReportsBi_GetGenericReportByIdLegacy");

        group.MapGet("/generic-reports/legacy/procedure-metadata", async (
            [FromQuery] string procedureName,
            [FromQuery] int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? companyIdHeader,
            ITenantContext tenantContext, IAutomatedReportsBiService service, CancellationToken ct) =>
        {
            var cid = ResolveStrictBiCompanyId(companyId, companyIdHeader, null, tenantContext);
            if (cid <= 0) return Results.BadRequest(new { error = "Empresa requerida." });
            var res = await service.InspectProcedureSignatureSafeAsync(cid, procedureName, ct);
            return res.IsSuccess ? Results.Ok(res.Value) : Results.BadRequest(new { error = res.Error });
        }).WithName("AutomatedReportsBi_InspectGenericReportProcMetadata");

        group.MapPost("/generic-reports/legacy", async (
            [FromQuery] int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? companyIdHeader,
            [FromBody] SaveGenericReportLegacyRequest request,
            ITenantContext tenantContext, IAutomatedReportsBiService service, CancellationToken ct) =>
        {
            var cid = ResolveStrictBiCompanyId(companyId, companyIdHeader, request.CompanyId, tenantContext);
            if (cid <= 0) return Results.BadRequest(new { error = "Empresa requerida." });
            var actor = tenantContext.CurrentUser ?? request.User ?? "SYSTEM";
            var res = await service.SaveGenericReportLegacyAsync(cid, request, actor, ct);
            return res.IsSuccess ? Results.Ok(res.Value) : Results.BadRequest(new { error = res.Error });
        }).WithName("AutomatedReportsBi_SaveGenericReportLegacy");

        group.MapPut("/generic-reports/legacy/{id:int}/parameters", async (
            int id,
            [FromQuery] int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? companyIdHeader,
            [FromBody] UpdateGenericReportParamsRequest request,
            ITenantContext tenantContext, IAutomatedReportsBiService service, CancellationToken ct) =>
        {
            var cid = ResolveStrictBiCompanyId(companyId, companyIdHeader, request.CompanyId, tenantContext);
            if (cid <= 0) return Results.BadRequest(new { error = "Empresa requerida." });
            var actor = tenantContext.CurrentUser ?? request.User ?? "SYSTEM";
            var res = await service.UpdateGenericReportParamsLegacyAsync(cid, id, request, actor, ct);
            return res.IsSuccess ? Results.Ok(res.Value) : Results.BadRequest(new { error = res.Error });
        }).WithName("AutomatedReportsBi_UpdateGenericReportParamsLegacy");

        group.MapDelete("/generic-reports/legacy/{id:int}", async (
            int id,
            [FromQuery] int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? companyIdHeader,
            ITenantContext tenantContext, IAutomatedReportsBiService service, CancellationToken ct) =>
        {
            var cid = ResolveStrictBiCompanyId(companyId, companyIdHeader, null, tenantContext);
            if (cid <= 0) return Results.BadRequest(new { error = "Empresa requerida." });
            var actor = tenantContext.CurrentUser ?? "SYSTEM";
            var res = await service.DeleteGenericReportLegacyAsync(cid, id, actor, ct);
            return res.IsSuccess ? Results.Ok(new { message = res.Value }) : Results.BadRequest(new { error = res.Error });
        }).WithName("AutomatedReportsBi_DeleteGenericReportLegacy");
    }

    private static int ResolveStrictBiCompanyId(
        int? queryCompanyId, int? headerCompanyId, int? bodyCompanyId, ITenantContext ctx)
    {
        if (queryCompanyId.HasValue && queryCompanyId.Value > 0) return queryCompanyId.Value;
        if (headerCompanyId.HasValue && headerCompanyId.Value > 0) return headerCompanyId.Value;
        if (bodyCompanyId.HasValue && bodyCompanyId.Value > 0) return bodyCompanyId.Value;
        return ctx.CurrentCompanyId > 0 ? ctx.CurrentCompanyId : 0;
    }
}
