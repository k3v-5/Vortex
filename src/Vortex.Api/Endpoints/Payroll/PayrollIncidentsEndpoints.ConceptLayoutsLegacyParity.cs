using System;
using System.Threading;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Routing;
using Vortex.Application.Dtos;
using Vortex.Application.Interfaces;
using Vortex.Application.Tenancy;

namespace Vortex.Api.Endpoints.Payroll;

public static partial class PayrollIncidentsEndpoints
{
    private static void MapConceptLayoutsLegacyParity(RouteGroupBuilder group)
    {
        group.MapPost("/legacy/concept-layouts/{category}/upload", async (
            string category,
            [FromBody] UploadPayrollConceptLayoutLegacyRequest request,
            int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? companyIdHeader,
            ITenantContext tenantContext,
            IPayrollIncidentsService service,
            CancellationToken ct) =>
        {
            var mappedCategory = ResolveConceptLayoutCategory(category);
            if (mappedCategory == null)
                return Results.BadRequest(new { error = "Categoría de layout inválida." });

            var cid = ResolveStrictIncidentsCompanyId(request.CompanyId, companyId, companyIdHeader, tenantContext);
            if (cid <= 0)
                return Results.BadRequest(new { error = "Empresa requerida." });

            var actor = ResolveLegacyActor(request.User, tenantContext);
            var result = await service.UploadPayrollConceptLayoutLegacyAsync(
                mappedCategory,
                request with { CompanyId = cid, User = actor },
                ct);
            return ToLegacyIncidentsResult(result);
        }).WithName("PayrollIncidents_Legacy_ConceptLayouts_Upload");

        group.MapGet("/legacy/concept-layouts/{category}", async (
            string category,
            string? user,
            int? noNomina,
            int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? companyIdHeader,
            ITenantContext tenantContext,
            IPayrollIncidentsService service,
            CancellationToken ct) =>
        {
            var mappedCategory = ResolveConceptLayoutCategory(category);
            if (mappedCategory == null)
                return Results.BadRequest(new { error = "Categoría de layout inválida." });

            var cid = ResolveStrictIncidentsCompanyId(0, companyId, companyIdHeader, tenantContext);
            if (cid <= 0)
                return Results.BadRequest(new { error = "Empresa requerida." });

            var result = await service.ListPayrollLayoutHeadersLegacyAsync(
                mappedCategory, cid, user, noNomina, ct);
            return ToLegacyIncidentsResult(result);
        }).WithName("PayrollIncidents_Legacy_ConceptLayouts_ListHeaders");

        group.MapGet("/legacy/concept-layouts/{category}/{layoutId:int}/details", async (
            string category,
            int layoutId,
            string? trabajador,
            int? noNomina,
            string? concepto,
            int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? companyIdHeader,
            ITenantContext tenantContext,
            IPayrollIncidentsService service,
            CancellationToken ct) =>
        {
            var mappedCategory = ResolveConceptLayoutCategory(category);
            if (mappedCategory == null)
                return Results.BadRequest(new { error = "Categoría de layout inválida." });

            var cid = ResolveStrictIncidentsCompanyId(0, companyId, companyIdHeader, tenantContext);
            if (cid <= 0)
                return Results.BadRequest(new { error = "Empresa requerida." });

            var result = await service.ListPayrollLayoutDetailsLegacyAsync(
                mappedCategory, cid, layoutId, trabajador, noNomina, concepto, ct);
            return ToLegacyIncidentsResult(result);
        }).WithName("PayrollIncidents_Legacy_ConceptLayouts_ListDetails");

        group.MapPost("/legacy/concept-layouts/details/{detailId:int}/toggle", async (
            int detailId,
            bool enabled,
            string? user,
            int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? companyIdHeader,
            ITenantContext tenantContext,
            IPayrollIncidentsService service,
            CancellationToken ct) =>
        {
            var cid = ResolveStrictIncidentsCompanyId(0, companyId, companyIdHeader, tenantContext);
            if (cid <= 0)
                return Results.BadRequest(new { error = "Empresa requerida." });

            var actor = ResolveLegacyActor(user, tenantContext);
            var result = await service.TogglePayrollLayoutDetailEnabledLegacyAsync(
                cid, detailId, enabled, actor, ct);
            return ToLegacyIncidentsResult(result);
        }).WithName("PayrollIncidents_Legacy_ConceptLayouts_ToggleDetail");

        group.MapDelete("/legacy/concept-layouts/{category}/details/{detailId:int}", async (
            string category,
            int detailId,
            string? user,
            int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? companyIdHeader,
            ITenantContext tenantContext,
            IPayrollIncidentsService service,
            CancellationToken ct) =>
        {
            var mappedCategory = ResolveConceptLayoutCategory(category);
            if (mappedCategory == null)
                return Results.BadRequest(new { error = "Categoría de layout inválida." });

            var cid = ResolveStrictIncidentsCompanyId(0, companyId, companyIdHeader, tenantContext);
            if (cid <= 0)
                return Results.BadRequest(new { error = "Empresa requerida." });

            var actor = ResolveLegacyActor(user, tenantContext);
            var result = await service.DeletePayrollLayoutDetailLegacyAsync(
                mappedCategory, cid, detailId, actor, ct);
            return ToLegacyIncidentsResult(result);
        }).WithName("PayrollIncidents_Legacy_ConceptLayouts_DeleteDetail");

        group.MapDelete("/legacy/concept-layouts/{category}/{layoutId:int}", async (
            string category,
            int layoutId,
            string? user,
            int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? companyIdHeader,
            ITenantContext tenantContext,
            IPayrollIncidentsService service,
            CancellationToken ct) =>
        {
            var mappedCategory = ResolveConceptLayoutCategory(category);
            if (mappedCategory == null)
                return Results.BadRequest(new { error = "Categoría de layout inválida." });

            var cid = ResolveStrictIncidentsCompanyId(0, companyId, companyIdHeader, tenantContext);
            if (cid <= 0)
                return Results.BadRequest(new { error = "Empresa requerida." });

            var actor = ResolveLegacyActor(user, tenantContext);
            var result = await service.DeletePayrollLayoutHeaderLegacyAsync(
                mappedCategory, cid, layoutId, actor, ct);
            return ToLegacyIncidentsResult(result);
        }).WithName("PayrollIncidents_Legacy_ConceptLayouts_DeleteHeader");
    }

    private static string? ResolveConceptLayoutCategory(string? category)
    {
        if (string.IsNullOrWhiteSpace(category)) return null;
        return category.Trim().ToUpperInvariant() switch
        {
            "ORDINARY" or "CONCEPTOS" => "ORDINARY",
            "EXTRAORDINARY" or "EXTRAORDINARIO" => "EXTRAORDINARY",
            "FONACOT" => "FONACOT",
            "USA" => "USA",
            _ => null
        };
    }
}
