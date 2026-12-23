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

public static class PayrollCompensationEndpointsUsaAndStatutoryTablesLegacyParity
{
    public static RouteGroupBuilder MapPayrollUsaAndStatutoryTablesLegacyParity(this RouteGroupBuilder group)
    {
        // ─── abcNominaReciboUSA.aspx (L362) ───

        group.MapPost("/legacy/receipt-workspaces/usa/generate", async (
            [FromBody] GenerateUsaReceiptsLegacyRequest request,
            [FromQuery] int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? companyIdHeader,
            ITenantContext tenantContext,
            IPayrollCompensationService service,
            CancellationToken ct) =>
        {
            var cid = ResolveStrictCid(request.CompanyId, companyId, companyIdHeader, tenantContext);
            if (cid <= 0) return Results.BadRequest(new { error = "Empresa requerida." });
            var actor = ResolveActor(request.User, tenantContext);
            return ToResult(await service.GenerateUsaReceiptsLegacyAsync(request with { CompanyId = cid, User = actor }, ct));
        }).WithName("PayrollCompensation_Legacy_UsaReceipts_Generate");

        group.MapGet("/legacy/receipt-workspaces/usa", async (
            [FromQuery] DateTime? fechaFin,
            [FromQuery] string? noNomina,
            [FromQuery] string? operador,
            [FromQuery] string? rfc,
            [FromQuery] int? idCategoria,
            [FromQuery] int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? companyIdHeader,
            ITenantContext tenantContext,
            IPayrollCompensationService service,
            CancellationToken ct) =>
        {
            var cid = ResolveStrictCid(0, companyId, companyIdHeader, tenantContext);
            if (cid <= 0) return Results.BadRequest(new { error = "Empresa requerida." });
            return ToResult(await service.ListUsaReceiptsLegacyAsync(cid, fechaFin, noNomina, operador, rfc, idCategoria ?? 0, ct));
        }).WithName("PayrollCompensation_Legacy_UsaReceipts_List");

        // ─── abcNominaSalarioMinimo.aspx (L363) ───

        group.MapGet("/legacy/minimum-wages", async (
            [FromQuery] int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? companyIdHeader,
            ITenantContext tenantContext,
            IPayrollCompensationService service,
            CancellationToken ct) =>
        {
            var cid = ResolveStrictCid(0, companyId, companyIdHeader, tenantContext);
            if (cid <= 0) return Results.BadRequest(new { error = "Empresa requerida." });
            return ToResult(await service.ListMinimumWageZonesLegacyAsync(cid, ct));
        }).WithName("PayrollCompensation_Legacy_MinWageZones_List");

        group.MapGet("/legacy/minimum-wages/{id:int}", async (
            int id,
            [FromQuery] int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? companyIdHeader,
            ITenantContext tenantContext,
            IPayrollCompensationService service,
            CancellationToken ct) =>
        {
            var cid = ResolveStrictCid(0, companyId, companyIdHeader, tenantContext);
            if (cid <= 0) return Results.BadRequest(new { error = "Empresa requerida." });
            return ToResult(await service.GetMinimumWageZoneByIdLegacyAsync(cid, id, ct));
        }).WithName("PayrollCompensation_Legacy_MinWageZones_GetById");

        group.MapPost("/legacy/minimum-wages", async (
            [FromBody] SavePayrollMinimumWageZoneLegacyRequest request,
            [FromQuery] int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? companyIdHeader,
            ITenantContext tenantContext,
            IPayrollCompensationService service,
            CancellationToken ct) =>
        {
            var cid = ResolveStrictCid(request.CompanyId, companyId, companyIdHeader, tenantContext);
            if (cid <= 0) return Results.BadRequest(new { error = "Empresa requerida." });
            var actor = ResolveActor(request.User, tenantContext);
            return ToResult(await service.SaveMinimumWageZoneLegacyAsync(request with { CompanyId = cid, User = actor }, ct));
        }).WithName("PayrollCompensation_Legacy_MinWageZones_Save");

        group.MapDelete("/legacy/minimum-wages/{id:int}", async (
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
            var actor = ResolveActor(user, tenantContext);
            return ToResult(await service.DeleteMinimumWageZoneLegacyAsync(cid, id, actor, ct));
        }).WithName("PayrollCompensation_Legacy_MinWageZones_Delete");

        // ─── abcNominaSBCIMSSCANACAR.aspx (L364) ───

        group.MapGet("/legacy/canacar-sbc", async (
            [FromQuery] int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? companyIdHeader,
            ITenantContext tenantContext,
            IPayrollCompensationService service,
            CancellationToken ct) =>
        {
            var cid = ResolveStrictCid(0, companyId, companyIdHeader, tenantContext);
            if (cid <= 0) return Results.BadRequest(new { error = "Empresa requerida." });
            return ToResult(await service.ListCanacarImssFactorsLegacyAsync(cid, ct));
        }).WithName("PayrollCompensation_Legacy_CanacarSbc_List");

        group.MapPost("/legacy/canacar-sbc", async (
            [FromBody] SavePayrollCanacarImssFactorLegacyRequest request,
            [FromQuery] int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? companyIdHeader,
            ITenantContext tenantContext,
            IPayrollCompensationService service,
            CancellationToken ct) =>
        {
            var cid = ResolveStrictCid(request.CompanyId, companyId, companyIdHeader, tenantContext);
            if (cid <= 0) return Results.BadRequest(new { error = "Empresa requerida." });
            var actor = ResolveActor(request.User, tenantContext);
            return ToResult(await service.SaveCanacarImssFactorLegacyAsync(request with { CompanyId = cid, User = actor }, ct));
        }).WithName("PayrollCompensation_Legacy_CanacarSbc_Save");

        // ─── abcNominaTablaAntiguedad.aspx (L365) ───

        group.MapGet("/legacy/seniority-table", async (
            [FromQuery] int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? companyIdHeader,
            ITenantContext tenantContext,
            IPayrollCompensationService service,
            CancellationToken ct) =>
        {
            var cid = ResolveStrictCid(0, companyId, companyIdHeader, tenantContext);
            if (cid <= 0) return Results.BadRequest(new { error = "Empresa requerida." });
            return ToResult(await service.ListSeniorityTableLegacyAsync(cid, ct));
        }).WithName("PayrollCompensation_Legacy_SeniorityTable_List");

        group.MapGet("/legacy/seniority-table/{id:int}", async (
            int id,
            [FromQuery] int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? companyIdHeader,
            ITenantContext tenantContext,
            IPayrollCompensationService service,
            CancellationToken ct) =>
        {
            var cid = ResolveStrictCid(0, companyId, companyIdHeader, tenantContext);
            if (cid <= 0) return Results.BadRequest(new { error = "Empresa requerida." });
            return ToResult(await service.GetSeniorityTableRowByIdLegacyAsync(cid, id, ct));
        }).WithName("PayrollCompensation_Legacy_SeniorityTable_GetById");

        group.MapPost("/legacy/seniority-table", async (
            [FromBody] SavePayrollSeniorityTableRowLegacyRequest request,
            [FromQuery] int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? companyIdHeader,
            ITenantContext tenantContext,
            IPayrollCompensationService service,
            CancellationToken ct) =>
        {
            var cid = ResolveStrictCid(request.CompanyId, companyId, companyIdHeader, tenantContext);
            if (cid <= 0) return Results.BadRequest(new { error = "Empresa requerida." });
            var actor = ResolveActor(request.User, tenantContext);
            return ToResult(await service.SaveSeniorityTableRowLegacyAsync(request with { CompanyId = cid, User = actor }, ct));
        }).WithName("PayrollCompensation_Legacy_SeniorityTable_Save");

        group.MapDelete("/legacy/seniority-table/{id:int}", async (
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
            var actor = ResolveActor(user, tenantContext);
            return ToResult(await service.DeleteSeniorityTableRowLegacyAsync(cid, id, actor, ct));
        }).WithName("PayrollCompensation_Legacy_SeniorityTable_Delete");

        // ─── abcNominaTablaImssPatron.aspx (L366) & abcNominaTablaImssTrabajador.aspx (L367) ───

        group.MapGet("/legacy/imss-schedules/{role:alpha}", async (
            string role,
            [FromQuery] int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? companyIdHeader,
            ITenantContext tenantContext,
            IPayrollCompensationService service,
            CancellationToken ct) =>
        {
            var cid = ResolveStrictCid(0, companyId, companyIdHeader, tenantContext);
            if (cid <= 0) return Results.BadRequest(new { error = "Empresa requerida." });
            return ToResult(await service.ListImssFeeSchedulesLegacyAsync(cid, role, ct));
        }).WithName("PayrollCompensation_Legacy_ImssSchedules_List");

        group.MapGet("/legacy/imss-schedules/{role:alpha}/{id:int}", async (
            string role,
            int id,
            [FromQuery] int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? companyIdHeader,
            ITenantContext tenantContext,
            IPayrollCompensationService service,
            CancellationToken ct) =>
        {
            var cid = ResolveStrictCid(0, companyId, companyIdHeader, tenantContext);
            if (cid <= 0) return Results.BadRequest(new { error = "Empresa requerida." });
            return ToResult(await service.GetImssFeeScheduleByIdLegacyAsync(cid, role, id, ct));
        }).WithName("PayrollCompensation_Legacy_ImssSchedules_GetById");

        group.MapPost("/legacy/imss-schedules/{role:alpha}", async (
            string role,
            [FromBody] SavePayrollImssFeeScheduleLegacyRequest request,
            [FromQuery] int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? companyIdHeader,
            ITenantContext tenantContext,
            IPayrollCompensationService service,
            CancellationToken ct) =>
        {
            var cid = ResolveStrictCid(request.CompanyId, companyId, companyIdHeader, tenantContext);
            if (cid <= 0) return Results.BadRequest(new { error = "Empresa requerida." });
            var actor = ResolveActor(request.User, tenantContext);
            return ToResult(await service.SaveImssFeeScheduleLegacyAsync(role, request with { CompanyId = cid, User = actor }, ct));
        }).WithName("PayrollCompensation_Legacy_ImssSchedules_Save");

        group.MapDelete("/legacy/imss-schedules/{role:alpha}/{id:int}", async (
            string role,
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
            var actor = ResolveActor(user, tenantContext);
            return ToResult(await service.DeleteImssFeeScheduleLegacyAsync(cid, role, id, actor, ct));
        }).WithName("PayrollCompensation_Legacy_ImssSchedules_Delete");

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
