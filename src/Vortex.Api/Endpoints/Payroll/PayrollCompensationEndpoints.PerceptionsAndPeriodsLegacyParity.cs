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

public static class PayrollCompensationEndpointsPerceptionsAndPeriodsLegacyParity
{
    public static RouteGroupBuilder MapPayrollPerceptionsAndPeriodsLegacyParity(this RouteGroupBuilder group)
    {
        // ─── abcNominaPercepcionGlobal.aspx (L345) ───

        group.MapGet("/legacy/global-perceptions/next-code", async (
            [FromQuery] int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? companyIdHeader,
            ITenantContext tenantContext,
            IPayrollCompensationService service,
            CancellationToken ct) =>
        {
            var cid = ResolveStrictCid(0, companyId, companyIdHeader, tenantContext);
            if (cid <= 0) return Results.BadRequest(new { error = "Empresa requerida." });
            return ToResult(await service.GetNextGlobalDeductionCodeLegacyAsync(cid, 2, ct));
        }).WithName("PayrollCompensation_Legacy_GlobalPerceptions_NextCode");

        group.MapGet("/legacy/global-perceptions/calculate-top", async (
            [FromQuery] decimal monto,
            [FromQuery] string? tipo,
            [FromQuery] int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? companyIdHeader,
            ITenantContext tenantContext,
            IPayrollCompensationService service,
            CancellationToken ct) =>
        {
            var cid = ResolveStrictCid(0, companyId, companyIdHeader, tenantContext);
            if (cid <= 0) return Results.BadRequest(new { error = "Empresa requerida." });
            return ToResult(await service.CalculatePerceptionTopLegacyAsync(cid, monto, tipo ?? "UMA", ct));
        }).WithName("PayrollCompensation_Legacy_GlobalPerceptions_CalculateTop");

        group.MapGet("/legacy/global-perceptions", async (
            [FromQuery] int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? companyIdHeader,
            ITenantContext tenantContext,
            IPayrollCompensationService service,
            CancellationToken ct) =>
        {
            var cid = ResolveStrictCid(0, companyId, companyIdHeader, tenantContext);
            if (cid <= 0) return Results.BadRequest(new { error = "Empresa requerida." });
            return ToResult(await service.ListGlobalPerceptionsLegacyAsync(cid, ct));
        }).WithName("PayrollCompensation_Legacy_GlobalPerceptions_List");

        group.MapGet("/legacy/global-perceptions/{id:int}", async (
            int id,
            [FromQuery] int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? companyIdHeader,
            ITenantContext tenantContext,
            IPayrollCompensationService service,
            CancellationToken ct) =>
        {
            var cid = ResolveStrictCid(0, companyId, companyIdHeader, tenantContext);
            if (cid <= 0) return Results.BadRequest(new { error = "Empresa requerida." });
            return ToResult(await service.GetGlobalPerceptionByIdLegacyAsync(cid, id, ct));
        }).WithName("PayrollCompensation_Legacy_GlobalPerceptions_GetById");

        group.MapPost("/legacy/global-perceptions", async (
            [FromBody] SavePayrollGlobalPerceptionLegacyRequest request,
            [FromQuery] int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? companyIdHeader,
            ITenantContext tenantContext,
            IPayrollCompensationService service,
            CancellationToken ct) =>
        {
            var cid = ResolveStrictCid(request.CompanyId, companyId, companyIdHeader, tenantContext);
            if (cid <= 0) return Results.BadRequest(new { error = "Empresa requerida." });
            return ToResult(await service.SaveGlobalPerceptionLegacyAsync(request with { CompanyId = cid, User = ResolveActor(request.User, tenantContext) }, ct));
        }).WithName("PayrollCompensation_Legacy_GlobalPerceptions_Save");

        group.MapDelete("/legacy/global-perceptions/{id:int}", async (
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
            return ToResult(await service.DeleteGlobalPerceptionLegacyAsync(cid, id, ResolveActor(user, tenantContext), ct));
        }).WithName("PayrollCompensation_Legacy_GlobalPerceptions_Delete");

        // ─── abcNominaPeriodicidad.aspx (L346) ───

        group.MapGet("/legacy/periodicities", async (
            [FromQuery] int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? companyIdHeader,
            ITenantContext tenantContext,
            IPayrollCompensationService service,
            CancellationToken ct) =>
        {
            var cid = ResolveStrictCid(0, companyId, companyIdHeader, tenantContext);
            if (cid <= 0) return Results.BadRequest(new { error = "Empresa requerida." });
            return ToResult(await service.ListPeriodicitiesLegacyAsync(cid, ct));
        }).WithName("PayrollCompensation_Legacy_Periodicities_List");

        group.MapGet("/legacy/periodicities/{id:int}", async (
            int id,
            [FromQuery] int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? companyIdHeader,
            ITenantContext tenantContext,
            IPayrollCompensationService service,
            CancellationToken ct) =>
        {
            var cid = ResolveStrictCid(0, companyId, companyIdHeader, tenantContext);
            if (cid <= 0) return Results.BadRequest(new { error = "Empresa requerida." });
            return ToResult(await service.GetPeriodicityByIdLegacyAsync(cid, id, ct));
        }).WithName("PayrollCompensation_Legacy_Periodicities_GetById");

        group.MapPost("/legacy/periodicities", async (
            [FromBody] SavePayrollPeriodicityLegacyRequest request,
            [FromQuery] int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? companyIdHeader,
            ITenantContext tenantContext,
            IPayrollCompensationService service,
            CancellationToken ct) =>
        {
            var cid = ResolveStrictCid(request.CompanyId, companyId, companyIdHeader, tenantContext);
            if (cid <= 0) return Results.BadRequest(new { error = "Empresa requerida." });
            return ToResult(await service.SavePeriodicityLegacyAsync(request with { CompanyId = cid, User = ResolveActor(request.User, tenantContext) }, ct));
        }).WithName("PayrollCompensation_Legacy_Periodicities_Save");

        group.MapDelete("/legacy/periodicities/{id:int}", async (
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
            return ToResult(await service.DeletePeriodicityLegacyAsync(cid, id, ResolveActor(user, tenantContext), ct));
        }).WithName("PayrollCompensation_Legacy_Periodicities_Delete");

        // ─── abcNominaPeriodosEmpresa.aspx (L348) & abcNominaPeriodosEmpresaMasivo.aspx (L349) ───

        group.MapGet("/legacy/company-periods/independent-catalogs", async (
            [FromQuery] int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? companyIdHeader,
            ITenantContext tenantContext,
            IPayrollCompensationService service,
            CancellationToken ct) =>
        {
            var cid = ResolveStrictCid(0, companyId, companyIdHeader, tenantContext);
            if (cid <= 0) return Results.BadRequest(new { error = "Empresa requerida." });
            return ToResult(await service.ListIndependentPeriodCatalogsLegacyAsync(cid, ct));
        }).WithName("PayrollCompensation_Legacy_CompanyPeriods_IndependentCatalogs");

        group.MapGet("/legacy/company-periods", async (
            [FromQuery] int? idNominaTipoPeriodo,
            [FromQuery] int? ejercicio,
            [FromQuery] string? batchToken,
            [FromQuery] int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? companyIdHeader,
            ITenantContext tenantContext,
            IPayrollCompensationService service,
            CancellationToken ct) =>
        {
            var cid = ResolveStrictCid(0, companyId, companyIdHeader, tenantContext);
            if (cid <= 0) return Results.BadRequest(new { error = "Empresa requerida." });
            return ToResult(await service.ListCompanyPeriodsLegacyAsync(cid, idNominaTipoPeriodo, ejercicio, batchToken, ct));
        }).WithName("PayrollCompensation_Legacy_CompanyPeriods_List");

        group.MapGet("/legacy/company-periods/{id:int}", async (
            int id,
            [FromQuery] int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? companyIdHeader,
            ITenantContext tenantContext,
            IPayrollCompensationService service,
            CancellationToken ct) =>
        {
            var cid = ResolveStrictCid(0, companyId, companyIdHeader, tenantContext);
            if (cid <= 0) return Results.BadRequest(new { error = "Empresa requerida." });
            return ToResult(await service.GetCompanyPeriodByIdLegacyAsync(cid, id, ct));
        }).WithName("PayrollCompensation_Legacy_CompanyPeriods_GetById");

        group.MapPost("/legacy/company-periods", async (
            [FromBody] SavePayrollCompanyPeriodLegacyRequest request,
            [FromQuery] int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? companyIdHeader,
            ITenantContext tenantContext,
            IPayrollCompensationService service,
            CancellationToken ct) =>
        {
            var cid = ResolveStrictCid(request.CompanyId, companyId, companyIdHeader, tenantContext);
            if (cid <= 0) return Results.BadRequest(new { error = "Empresa requerida." });
            return ToResult(await service.SaveCompanyPeriodLegacyAsync(request with { CompanyId = cid, User = ResolveActor(request.User, tenantContext) }, ct));
        }).WithName("PayrollCompensation_Legacy_CompanyPeriods_Save");

        group.MapDelete("/legacy/company-periods/{id:int}", async (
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
            return ToResult(await service.DeleteCompanyPeriodLegacyAsync(cid, id, ResolveActor(user, tenantContext), ct));
        }).WithName("PayrollCompensation_Legacy_CompanyPeriods_Delete");

        group.MapDelete("/legacy/company-periods/{id:int}/receipts", async (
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
            return ToResult(await service.DeleteCompanyPeriodReceiptsLegacyAsync(cid, id, ResolveActor(user, tenantContext), ct));
        }).WithName("PayrollCompensation_Legacy_CompanyPeriods_DeleteReceipts");

        group.MapGet("/legacy/company-periods/massive/tokens", async (
            [FromQuery] int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? companyIdHeader,
            ITenantContext tenantContext,
            IPayrollCompensationService service,
            CancellationToken ct) =>
        {
            var cid = ResolveStrictCid(0, companyId, companyIdHeader, tenantContext);
            if (cid <= 0) return Results.BadRequest(new { error = "Empresa requerida." });
            return ToResult(await service.ListMassivePeriodTokensLegacyAsync(cid, ct));
        }).WithName("PayrollCompensation_Legacy_CompanyPeriods_MassiveTokens");

        group.MapPost("/legacy/company-periods/massive", async (
            [FromBody] GenerateMassiveCompanyPeriodsLegacyRequest request,
            [FromQuery] int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? companyIdHeader,
            ITenantContext tenantContext,
            IPayrollCompensationService service,
            CancellationToken ct) =>
        {
            var cid = ResolveStrictCid(request.CompanyId, companyId, companyIdHeader, tenantContext);
            if (cid <= 0) return Results.BadRequest(new { error = "Empresa requerida." });
            return ToResult(await service.GenerateMassiveCompanyPeriodsLegacyAsync(request with { CompanyId = cid, User = ResolveActor(request.User, tenantContext) }, ct));
        }).WithName("PayrollCompensation_Legacy_CompanyPeriods_MassiveGenerate");

        group.MapDelete("/legacy/company-periods/massive/{token}", async (
            string token,
            [FromQuery] string? user,
            [FromQuery] int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? companyIdHeader,
            ITenantContext tenantContext,
            IPayrollCompensationService service,
            CancellationToken ct) =>
        {
            var cid = ResolveStrictCid(0, companyId, companyIdHeader, tenantContext);
            if (cid <= 0) return Results.BadRequest(new { error = "Empresa requerida." });
            return ToResult(await service.DeleteCompanyPeriodsByTokenLegacyAsync(cid, token, ResolveActor(user, tenantContext), ct));
        }).WithName("PayrollCompensation_Legacy_CompanyPeriods_MassiveDeleteByToken");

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
