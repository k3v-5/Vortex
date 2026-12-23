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

public static class PayrollCompensationEndpointsSpecialReceiptsLegacyParity
{
    public static RouteGroupBuilder MapPayrollSpecialReceiptsLegacyParity(this RouteGroupBuilder group)
    {
        // ─── abcNominaReciboEditarPTU.aspx (L356) & abcNominaReciboPtu.aspx (L361) ───

        group.MapGet("/legacy/receipt-editor/ptu/absence-types", async (
            [FromQuery] int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? companyIdHeader,
            ITenantContext tenantContext,
            IPayrollCompensationService service,
            CancellationToken ct) =>
        {
            var cid = ResolveStrictCid(0, companyId, companyIdHeader, tenantContext);
            if (cid <= 0) return Results.BadRequest(new { error = "Empresa requerida." });
            return ToResult(await service.ListAbsenceTypesLegacyAsync(cid, ct));
        }).WithName("PayrollCompensation_Legacy_PtuEditor_AbsenceTypes");

        group.MapGet("/legacy/receipt-workspaces/operating-bases", async (
            [FromQuery] int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? companyIdHeader,
            ITenantContext tenantContext,
            IPayrollCompensationService service,
            CancellationToken ct) =>
        {
            var cid = ResolveStrictCid(0, companyId, companyIdHeader, tenantContext);
            if (cid <= 0) return Results.BadRequest(new { error = "Empresa requerida." });
            return ToResult(await service.ListOperatingBasesLegacyAsync(cid, ct));
        }).WithName("PayrollCompensation_Legacy_OperatingBases_List");

        group.MapGet("/legacy/receipt-workspaces/ptu/information", async (
            [FromQuery] int idPeriodo,
            [FromQuery] int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? companyIdHeader,
            ITenantContext tenantContext,
            IPayrollCompensationService service,
            CancellationToken ct) =>
        {
            var cid = ResolveStrictCid(0, companyId, companyIdHeader, tenantContext);
            if (cid <= 0) return Results.BadRequest(new { error = "Empresa requerida." });
            return ToResult(await service.GetPtuInformationLegacyAsync(cid, idPeriodo, ct));
        }).WithName("PayrollCompensation_Legacy_PtuInfo_Get");

        group.MapPost("/legacy/receipt-workspaces/ptu/information", async (
            [FromBody] SavePayrollPtuPeriodSummaryLegacyRequest request,
            [FromQuery] int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? companyIdHeader,
            ITenantContext tenantContext,
            IPayrollCompensationService service,
            CancellationToken ct) =>
        {
            var cid = ResolveStrictCid(request.CompanyId, companyId, companyIdHeader, tenantContext);
            if (cid <= 0) return Results.BadRequest(new { error = "Empresa requerida." });
            var actor = ResolveActor(request.User, tenantContext);
            return ToResult(await service.UpsertPtuInformationLegacyAsync(request with { CompanyId = cid, User = actor }, ct));
        }).WithName("PayrollCompensation_Legacy_PtuInfo_Save");

        group.MapPost("/legacy/receipt-workspaces/ptu/generate-ptu", async (
            [FromBody] GeneratePayrollPtuReceiptsLegacyRequest request,
            [FromQuery] int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? companyIdHeader,
            ITenantContext tenantContext,
            IPayrollCompensationService service,
            CancellationToken ct) =>
        {
            var cid = ResolveStrictCid(request.CompanyId, companyId, companyIdHeader, tenantContext);
            if (cid <= 0) return Results.BadRequest(new { error = "Empresa requerida." });
            var actor = ResolveActor(request.User, tenantContext);
            return ToResult(await service.GeneratePtuReceiptsLegacyAsync(request with { CompanyId = cid, User = actor }, ct));
        }).WithName("PayrollCompensation_Legacy_Ptu_Generate");

        // ─── abcNominaReciboExtraordinario.aspx (L357) ───

        group.MapPost("/legacy/receipt-workspaces/extraordinario/regenerate", async (
            [FromBody] RegenerateExtraordinaryReceiptsLegacyRequest request,
            [FromQuery] int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? companyIdHeader,
            ITenantContext tenantContext,
            IPayrollCompensationService service,
            CancellationToken ct) =>
        {
            var cid = ResolveStrictCid(request.CompanyId, companyId, companyIdHeader, tenantContext);
            if (cid <= 0) return Results.BadRequest(new { error = "Empresa requerida." });
            var actor = ResolveActor(request.User, tenantContext);
            return ToResult(await service.RegenerateExtraordinaryReceiptsLegacyAsync(request with { CompanyId = cid, User = actor }, ct));
        }).WithName("PayrollCompensation_Legacy_Extraordinary_Regenerate");

        // ─── abcNominaReciboOpeBitacora.aspx (L358) ───

        group.MapGet("/legacy/receipt-workspaces/opebitacora/sources", async (
            [FromQuery] int idPeriodo,
            [FromQuery] string? noNomina,
            [FromQuery] int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? companyIdHeader,
            ITenantContext tenantContext,
            IPayrollCompensationService service,
            CancellationToken ct) =>
        {
            var cid = ResolveStrictCid(0, companyId, companyIdHeader, tenantContext);
            if (cid <= 0) return Results.BadRequest(new { error = "Empresa requerida." });
            return ToResult(await service.ListOperativeLogbookSourcesLegacyAsync(cid, idPeriodo, noNomina, ct));
        }).WithName("PayrollCompensation_Legacy_OpeBitacoraSources_List");

        group.MapPost("/legacy/receipt-workspaces/opebitacora/sources", async (
            [FromBody] SavePayrollOperativeLogbookSourceRequest request,
            [FromQuery] int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? companyIdHeader,
            ITenantContext tenantContext,
            IPayrollCompensationService service,
            CancellationToken ct) =>
        {
            var cid = ResolveStrictCid(request.CompanyId, companyId, companyIdHeader, tenantContext);
            if (cid <= 0) return Results.BadRequest(new { error = "Empresa requerida." });
            var actor = ResolveActor(request.User, tenantContext);
            return ToResult(await service.SaveOperativeLogbookSourceLegacyAsync(request with { CompanyId = cid, User = actor }, ct));
        }).WithName("PayrollCompensation_Legacy_OpeBitacoraSources_Save");

        group.MapPost("/legacy/receipt-workspaces/opebitacora/integrate", async (
            [FromBody] IntegrateOperativePayrollLegacyRequest request,
            [FromQuery] int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? companyIdHeader,
            ITenantContext tenantContext,
            IPayrollCompensationService service,
            CancellationToken ct) =>
        {
            var cid = ResolveStrictCid(request.CompanyId, companyId, companyIdHeader, tenantContext);
            if (cid <= 0) return Results.BadRequest(new { error = "Empresa requerida." });
            var actor = ResolveActor(request.User, tenantContext);
            return ToResult(await service.IntegrateOperativeLogbooksLegacyAsync(request with { CompanyId = cid, User = actor }, ct));
        }).WithName("PayrollCompensation_Legacy_OpeBitacora_Integrate");

        // ─── abcNominaReciboOpeLiq.aspx (L359) ───

        group.MapGet("/legacy/receipt-workspaces/opeliq/sources", async (
            [FromQuery] int idPeriodo,
            [FromQuery] string? noNomina,
            [FromQuery] int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? companyIdHeader,
            ITenantContext tenantContext,
            IPayrollCompensationService service,
            CancellationToken ct) =>
        {
            var cid = ResolveStrictCid(0, companyId, companyIdHeader, tenantContext);
            if (cid <= 0) return Results.BadRequest(new { error = "Empresa requerida." });
            return ToResult(await service.ListOperativeLiquidationSourcesLegacyAsync(cid, idPeriodo, noNomina, ct));
        }).WithName("PayrollCompensation_Legacy_OpeLiqSources_List");

        group.MapPost("/legacy/receipt-workspaces/opeliq/sources", async (
            [FromBody] SavePayrollOperativeLiquidationSourceRequest request,
            [FromQuery] int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? companyIdHeader,
            ITenantContext tenantContext,
            IPayrollCompensationService service,
            CancellationToken ct) =>
        {
            var cid = ResolveStrictCid(request.CompanyId, companyId, companyIdHeader, tenantContext);
            if (cid <= 0) return Results.BadRequest(new { error = "Empresa requerida." });
            var actor = ResolveActor(request.User, tenantContext);
            return ToResult(await service.SaveOperativeLiquidationSourceLegacyAsync(request with { CompanyId = cid, User = actor }, ct));
        }).WithName("PayrollCompensation_Legacy_OpeLiqSources_Save");

        group.MapPost("/legacy/receipt-workspaces/opeliq/integrate", async (
            [FromBody] IntegrateOperativePayrollLegacyRequest request,
            [FromQuery] int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? companyIdHeader,
            ITenantContext tenantContext,
            IPayrollCompensationService service,
            CancellationToken ct) =>
        {
            var cid = ResolveStrictCid(request.CompanyId, companyId, companyIdHeader, tenantContext);
            if (cid <= 0) return Results.BadRequest(new { error = "Empresa requerida." });
            var actor = ResolveActor(request.User, tenantContext);
            return ToResult(await service.IntegrateOperativeLiquidationsLegacyAsync(request with { CompanyId = cid, User = actor }, ct));
        }).WithName("PayrollCompensation_Legacy_OpeLiq_Integrate");

        // ─── abcNominaReciboPensionAlimenticia.aspx (L360) ───

        group.MapPost("/legacy/receipt-workspaces/pensionalimenticia/generate-alimony", async (
            [FromBody] GenerateAlimonyReceiptsLegacyRequest request,
            [FromQuery] int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? companyIdHeader,
            ITenantContext tenantContext,
            IPayrollCompensationService service,
            CancellationToken ct) =>
        {
            var cid = ResolveStrictCid(request.CompanyId, companyId, companyIdHeader, tenantContext);
            if (cid <= 0) return Results.BadRequest(new { error = "Empresa requerida." });
            var actor = ResolveActor(request.User, tenantContext);
            return ToResult(await service.GenerateAlimonyReceiptsLegacyAsync(request with { CompanyId = cid, User = actor }, ct));
        }).WithName("PayrollCompensation_Legacy_Alimony_Generate");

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
