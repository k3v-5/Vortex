using System;
using System.Threading;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Routing;
using Vortex.Application.Dtos;
using Vortex.Application.Features.PayrollCompensation.Services;
using Vortex.Application.Tenancy;
using Vortex.Common.Results;

namespace Vortex.Api.Endpoints.Payroll;

public static class PayrollCompensationEndpointsCatalogAndDeductionsLegacyParity
{
    public static RouteGroupBuilder MapPayrollCatalogAndDeductionsLegacyParity(this RouteGroupBuilder group)
    {
        // ─── abcNominaCatalogo.aspx (L336) ───

        group.MapGet("/legacy/payroll-catalogs", async (
            [FromQuery] int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? companyIdHeader,
            ITenantContext tenantContext,
            IPayrollCompensationService service,
            CancellationToken ct) =>
        {
            var cid = ResolveStrictCid(0, companyId, companyIdHeader, tenantContext);
            if (cid <= 0) return Results.BadRequest(new { error = "Empresa requerida." });
            return ToResult(await service.ListPayrollCatalogsLegacyAsync(cid, ct));
        }).WithName("PayrollCompensation_Legacy_PayrollCatalogs_List");

        group.MapGet("/legacy/payroll-catalogs/{id:int}", async (
            int id,
            [FromQuery] int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? companyIdHeader,
            ITenantContext tenantContext,
            IPayrollCompensationService service,
            CancellationToken ct) =>
        {
            var cid = ResolveStrictCid(0, companyId, companyIdHeader, tenantContext);
            if (cid <= 0) return Results.BadRequest(new { error = "Empresa requerida." });
            return ToResult(await service.GetPayrollCatalogByIdLegacyAsync(cid, id, ct));
        }).WithName("PayrollCompensation_Legacy_PayrollCatalogs_GetById");

        group.MapPost("/legacy/payroll-catalogs", async (
            [FromBody] SavePayrollCatalogLegacyRequest request,
            [FromQuery] int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? companyIdHeader,
            ITenantContext tenantContext,
            IPayrollCompensationService service,
            CancellationToken ct) =>
        {
            var cid = ResolveStrictCid(request.CompanyId, companyId, companyIdHeader, tenantContext);
            if (cid <= 0) return Results.BadRequest(new { error = "Empresa requerida." });
            var actor = ResolveActor(request.User, tenantContext);
            return ToResult(await service.SavePayrollCatalogLegacyAsync(request with { CompanyId = cid, User = actor }, ct));
        }).WithName("PayrollCompensation_Legacy_PayrollCatalogs_Save");

        group.MapDelete("/legacy/payroll-catalogs/{id:int}", async (
            int id,
            [FromQuery] string? user,
            [FromQuery] int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? companyIdHeader,
            ITenantContext tenantContext,
            IPayrollCompensationService service,
            CancellationToken ct) =>
        {
            var cid = ResolveStrictCid(0, companyId, companyIdHeader, tenantContext);
            if (cid <= 0) return Results.BadRequest(new { error = "Empresa requerida." });
            return ToResult(await service.DeletePayrollCatalogLegacyAsync(cid, id, ResolveActor(user, tenantContext), ct));
        }).WithName("PayrollCompensation_Legacy_PayrollCatalogs_Delete");

        // ─── abcNominaDeduccionGlobal.aspx (L339) ───

        group.MapGet("/legacy/global-concepts/next-code", async (
            [FromQuery] int? tipoConcepto,
            [FromQuery] int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? companyIdHeader,
            ITenantContext tenantContext,
            IPayrollCompensationService service,
            CancellationToken ct) =>
        {
            var cid = ResolveStrictCid(0, companyId, companyIdHeader, tenantContext);
            if (cid <= 0) return Results.BadRequest(new { error = "Empresa requerida." });
            return ToResult(await service.GetNextGlobalDeductionCodeLegacyAsync(cid, tipoConcepto ?? 1, ct));
        }).WithName("PayrollCompensation_Legacy_GlobalConcepts_NextCode");

        group.MapGet("/legacy/global-concepts", async (
            [FromQuery] int? tipoConcepto,
            [FromQuery] int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? companyIdHeader,
            ITenantContext tenantContext,
            IPayrollCompensationService service,
            CancellationToken ct) =>
        {
            var cid = ResolveStrictCid(0, companyId, companyIdHeader, tenantContext);
            if (cid <= 0) return Results.BadRequest(new { error = "Empresa requerida." });
            return ToResult(await service.ListGlobalDeductionConceptsLegacyAsync(cid, tipoConcepto ?? 0, ct));
        }).WithName("PayrollCompensation_Legacy_GlobalConcepts_List");

        group.MapGet("/legacy/global-concepts/{id:int}", async (
            int id,
            [FromQuery] int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? companyIdHeader,
            ITenantContext tenantContext,
            IPayrollCompensationService service,
            CancellationToken ct) =>
        {
            var cid = ResolveStrictCid(0, companyId, companyIdHeader, tenantContext);
            if (cid <= 0) return Results.BadRequest(new { error = "Empresa requerida." });
            return ToResult(await service.GetGlobalDeductionConceptByIdLegacyAsync(cid, id, ct));
        }).WithName("PayrollCompensation_Legacy_GlobalConcepts_GetById");

        group.MapPost("/legacy/global-concepts", async (
            [FromBody] SavePayrollGlobalConceptLegacyRequest request,
            [FromQuery] int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? companyIdHeader,
            ITenantContext tenantContext,
            IPayrollCompensationService service,
            CancellationToken ct) =>
        {
            var cid = ResolveStrictCid(request.CompanyId, companyId, companyIdHeader, tenantContext);
            if (cid <= 0) return Results.BadRequest(new { error = "Empresa requerida." });
            var actor = ResolveActor(request.User, tenantContext);
            return ToResult(await service.SaveGlobalDeductionConceptLegacyAsync(request with { CompanyId = cid, User = actor }, ct));
        }).WithName("PayrollCompensation_Legacy_GlobalConcepts_Save");

        group.MapDelete("/legacy/global-concepts/{id:int}", async (
            int id,
            [FromQuery] string? user,
            [FromQuery] int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? companyIdHeader,
            ITenantContext tenantContext,
            IPayrollCompensationService service,
            CancellationToken ct) =>
        {
            var cid = ResolveStrictCid(0, companyId, companyIdHeader, tenantContext);
            if (cid <= 0) return Results.BadRequest(new { error = "Empresa requerida." });
            return ToResult(await service.DeleteGlobalDeductionConceptLegacyAsync(cid, id, ResolveActor(user, tenantContext), ct));
        }).WithName("PayrollCompensation_Legacy_GlobalConcepts_Delete");

        // ─── abcNominaDeduccionEmpresa.aspx (L338) ───

        group.MapGet("/legacy/company-concepts/available-global", async (
            [FromQuery] int? tipo,
            [FromQuery] int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? companyIdHeader,
            ITenantContext tenantContext,
            IPayrollCompensationService service,
            CancellationToken ct) =>
        {
            var cid = ResolveStrictCid(0, companyId, companyIdHeader, tenantContext);
            if (cid <= 0) return Results.BadRequest(new { error = "Empresa requerida." });
            return ToResult(await service.ListAvailableGlobalConceptsForCompanyLegacyAsync(cid, tipo ?? 1, ct));
        }).WithName("PayrollCompensation_Legacy_CompanyConcepts_AvailableGlobal");

        group.MapGet("/legacy/company-concepts", async (
            [FromQuery] int? tipo,
            [FromQuery] int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? companyIdHeader,
            ITenantContext tenantContext,
            IPayrollCompensationService service,
            CancellationToken ct) =>
        {
            var cid = ResolveStrictCid(0, companyId, companyIdHeader, tenantContext);
            if (cid <= 0) return Results.BadRequest(new { error = "Empresa requerida." });
            return ToResult(await service.ListCompanyConceptAssignmentsLegacyAsync(cid, tipo ?? 1, ct));
        }).WithName("PayrollCompensation_Legacy_CompanyConcepts_List");

        group.MapPost("/legacy/company-concepts/assign", async (
            [FromBody] AssignPayrollCompanyConceptsLegacyRequest request,
            [FromQuery] int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? companyIdHeader,
            ITenantContext tenantContext,
            IPayrollCompensationService service,
            CancellationToken ct) =>
        {
            var cid = ResolveStrictCid(request.CompanyId, companyId, companyIdHeader, tenantContext);
            if (cid <= 0) return Results.BadRequest(new { error = "Empresa requerida." });
            var actor = ResolveActor(request.User, tenantContext);
            return ToResult(await service.AssignCompanyConceptsLegacyAsync(request with { CompanyId = cid, User = actor }, ct));
        }).WithName("PayrollCompensation_Legacy_CompanyConcepts_Assign");

        group.MapPut("/legacy/company-concepts/account", async (
            [FromBody] UpdateCompanyConceptAccountLegacyRequest request,
            [FromQuery] int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? companyIdHeader,
            ITenantContext tenantContext,
            IPayrollCompensationService service,
            CancellationToken ct) =>
        {
            var cid = ResolveStrictCid(request.CompanyId, companyId, companyIdHeader, tenantContext);
            if (cid <= 0) return Results.BadRequest(new { error = "Empresa requerida." });
            var actor = ResolveActor(request.User, tenantContext);
            return ToResult(await service.UpdateCompanyConceptAccountLegacyAsync(request with { CompanyId = cid, User = actor }, ct));
        }).WithName("PayrollCompensation_Legacy_CompanyConcepts_UpdateAccount");

        group.MapDelete("/legacy/company-concepts/{assignmentId:int}", async (
            int assignmentId,
            [FromQuery] int? tipo,
            [FromQuery] string? user,
            [FromQuery] int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? companyIdHeader,
            ITenantContext tenantContext,
            IPayrollCompensationService service,
            CancellationToken ct) =>
        {
            var cid = ResolveStrictCid(0, companyId, companyIdHeader, tenantContext);
            if (cid <= 0) return Results.BadRequest(new { error = "Empresa requerida." });
            return ToResult(await service.DeleteCompanyConceptAssignmentLegacyAsync(cid, assignmentId, tipo ?? 1, ResolveActor(user, tenantContext), ct));
        }).WithName("PayrollCompensation_Legacy_CompanyConcepts_Delete");

        return group;
    }

    private static int ResolveStrictCid(int bodyCompanyId, int? queryCompanyId, int? headerCompanyId, ITenantContext ctx)
    {
        if (bodyCompanyId > 0) return bodyCompanyId;
        if (queryCompanyId.HasValue && queryCompanyId.Value > 0) return queryCompanyId.Value;
        if (headerCompanyId.HasValue && headerCompanyId.Value > 0) return headerCompanyId.Value;
        return ctx.CurrentCompanyId > 0 ? ctx.CurrentCompanyId : 0;
    }

    private static string ResolveActor(string? user, ITenantContext ctx)
        => !string.IsNullOrWhiteSpace(user) ? user.Trim() : (!string.IsNullOrWhiteSpace(ctx.CurrentUser) ? ctx.CurrentUser.Trim() : "SYSTEM");

    private static IResult ToResult<T>(Result<T> result)
    {
        if (result.IsSuccess) return Results.Ok(result.Value);
        if (string.Equals(result.ErrorCode, "NOT_FOUND", StringComparison.OrdinalIgnoreCase))
            return Results.NotFound(new { error = result.Error, code = result.ErrorCode });
        return Results.BadRequest(new { error = result.Error, code = result.ErrorCode });
    }
}
