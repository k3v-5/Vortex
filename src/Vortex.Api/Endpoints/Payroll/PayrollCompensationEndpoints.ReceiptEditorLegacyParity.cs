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

public static class PayrollCompensationEndpointsReceiptEditorLegacyParity
{
    public static RouteGroupBuilder MapPayrollReceiptEditorLegacyParity(this RouteGroupBuilder group)
    {
        // ─── abcNominaReciboEditar.aspx (L354) & abcNominaReciboEditarAguinaldo.aspx (L355) ───

        group.MapGet("/legacy/receipt-editor/{kind:alpha}/{idRecibo:int}", async (
            string kind,
            int idRecibo,
            [FromQuery] int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? companyIdHeader,
            ITenantContext tenantContext,
            IPayrollCompensationService service,
            CancellationToken ct) =>
        {
            var cid = ResolveStrictCid(0, companyId, companyIdHeader, tenantContext);
            if (cid <= 0) return Results.BadRequest(new { error = "Empresa requerida." });
            return ToResult(await service.GetReceiptEditorHeaderLegacyAsync(cid, idRecibo, kind, ct));
        }).WithName("PayrollCompensation_Legacy_ReceiptEditor_GetHeader");

        group.MapGet("/legacy/receipt-editor/{idRecibo:int}/lines", async (
            int idRecibo,
            [FromQuery] string tipo,
            [FromQuery] int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? companyIdHeader,
            ITenantContext tenantContext,
            IPayrollCompensationService service,
            CancellationToken ct) =>
        {
            var cid = ResolveStrictCid(0, companyId, companyIdHeader, tenantContext);
            if (cid <= 0) return Results.BadRequest(new { error = "Empresa requerida." });
            return ToResult(await service.ListReceiptConceptLinesLegacyAsync(cid, idRecibo, tipo, ct));
        }).WithName("PayrollCompensation_Legacy_ReceiptEditor_ListLines");

        group.MapPost("/legacy/receipt-editor/{idRecibo:int}/lines", async (
            int idRecibo,
            [FromBody] AddReceiptConceptLineLegacyRequest request,
            [FromQuery] int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? companyIdHeader,
            ITenantContext tenantContext,
            IPayrollCompensationService service,
            CancellationToken ct) =>
        {
            var cid = ResolveStrictCid(request.CompanyId, companyId, companyIdHeader, tenantContext);
            if (cid <= 0) return Results.BadRequest(new { error = "Empresa requerida." });
            return ToResult(await service.AddReceiptConceptLineLegacyAsync(
                request with { CompanyId = cid, IdRecibo = idRecibo, User = ResolveActor(request.User, tenantContext) }, ct));
        }).WithName("PayrollCompensation_Legacy_ReceiptEditor_AddLine");

        group.MapPut("/legacy/receipt-editor/{idRecibo:int}/lines/{lineId:int}/amount", async (
            int idRecibo,
            int lineId,
            [FromBody] ModifyReceiptConceptAmountLegacyRequest request,
            [FromQuery] int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? companyIdHeader,
            ITenantContext tenantContext,
            IPayrollCompensationService service,
            CancellationToken ct) =>
        {
            var cid = ResolveStrictCid(request.CompanyId, companyId, companyIdHeader, tenantContext);
            if (cid <= 0) return Results.BadRequest(new { error = "Empresa requerida." });
            return ToResult(await service.ModifyReceiptConceptAmountLegacyAsync(
                request with { CompanyId = cid, IdRecibo = idRecibo, IdConceptoLinea = lineId, User = ResolveActor(request.User, tenantContext) }, ct));
        }).WithName("PayrollCompensation_Legacy_ReceiptEditor_ModifyAmount");

        group.MapDelete("/legacy/receipt-editor/{idRecibo:int}/lines/{lineId:int}", async (
            int idRecibo,
            int lineId,
            [FromQuery] string tipo,
            [FromQuery] string? user,
            [FromQuery] int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? companyIdHeader,
            ITenantContext tenantContext,
            IPayrollCompensationService service,
            CancellationToken ct) =>
        {
            var cid = ResolveStrictCid(0, companyId, companyIdHeader, tenantContext);
            if (cid <= 0) return Results.BadRequest(new { error = "Empresa requerida." });
            return ToResult(await service.DeleteReceiptConceptLineLegacyAsync(cid, idRecibo, lineId, tipo, ResolveActor(user, tenantContext), ct));
        }).WithName("PayrollCompensation_Legacy_ReceiptEditor_DeleteLine");

        group.MapGet("/legacy/receipt-editor/fixed-daily-bonuses", async (
            [FromQuery] int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? companyIdHeader,
            ITenantContext tenantContext,
            IPayrollCompensationService service,
            CancellationToken ct) =>
        {
            var cid = ResolveStrictCid(0, companyId, companyIdHeader, tenantContext);
            if (cid <= 0) return Results.BadRequest(new { error = "Empresa requerida." });
            return ToResult(await service.ListFixedDailyBonusesCatalogLegacyAsync(cid, ct));
        }).WithName("PayrollCompensation_Legacy_ReceiptEditor_FixedDailyBonusesCatalog");

        group.MapGet("/legacy/receipt-editor/{idRecibo:int}/day-entries/{entryKind:alpha}", async (
            int idRecibo,
            string entryKind,
            [FromQuery] int idTrabajador,
            [FromQuery] int idPeriodo,
            [FromQuery] string? from,
            [FromQuery] int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? companyIdHeader,
            ITenantContext tenantContext,
            IPayrollCompensationService service,
            CancellationToken ct) =>
        {
            var cid = ResolveStrictCid(0, companyId, companyIdHeader, tenantContext);
            if (cid <= 0) return Results.BadRequest(new { error = "Empresa requerida." });
            return ToResult(await service.ListReceiptDayEntriesLegacyAsync(cid, idTrabajador, idPeriodo, entryKind, from, ct));
        }).WithName("PayrollCompensation_Legacy_ReceiptEditor_ListDayEntries");

        group.MapPost("/legacy/receipt-editor/{idRecibo:int}/day-entries/{entryKind:alpha}", async (
            int idRecibo,
            string entryKind,
            [FromBody] SaveReceiptDayEntryLegacyRequest request,
            [FromQuery] int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? companyIdHeader,
            ITenantContext tenantContext,
            IPayrollCompensationService service,
            CancellationToken ct) =>
        {
            var cid = ResolveStrictCid(request.CompanyId, companyId, companyIdHeader, tenantContext);
            if (cid <= 0) return Results.BadRequest(new { error = "Empresa requerida." });
            return ToResult(await service.SaveReceiptDayEntryLegacyAsync(
                entryKind, request with { CompanyId = cid, IdRecibo = idRecibo, User = ResolveActor(request.User, tenantContext) }, ct));
        }).WithName("PayrollCompensation_Legacy_ReceiptEditor_SaveDayEntry");

        group.MapDelete("/legacy/receipt-editor/{idRecibo:int}/day-entries/{entryKind:alpha}", async (
            int idRecibo,
            string entryKind,
            [FromQuery] int idTrabajador,
            [FromQuery] int idPeriodo,
            [FromQuery] DateTime fecha,
            [FromQuery] string codigo,
            [FromQuery] string? user,
            [FromQuery] int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? companyIdHeader,
            ITenantContext tenantContext,
            IPayrollCompensationService service,
            CancellationToken ct) =>
        {
            var cid = ResolveStrictCid(0, companyId, companyIdHeader, tenantContext);
            if (cid <= 0) return Results.BadRequest(new { error = "Empresa requerida." });
            return ToResult(await service.DeleteReceiptDayEntryLegacyAsync(
                entryKind, cid, idRecibo, idTrabajador, idPeriodo, fecha, codigo, ResolveActor(user, tenantContext), ct));
        }).WithName("PayrollCompensation_Legacy_ReceiptEditor_DeleteDayEntry");

        group.MapPost("/legacy/receipt-editor/{idRecibo:int}/delete-with-reason", async (
            int idRecibo,
            [FromBody] DeleteReceiptWithReasonLegacyRequest request,
            [FromQuery] int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? companyIdHeader,
            ITenantContext tenantContext,
            IPayrollCompensationService service,
            CancellationToken ct) =>
        {
            var cid = ResolveStrictCid(request.CompanyId, companyId, companyIdHeader, tenantContext);
            if (cid <= 0) return Results.BadRequest(new { error = "Empresa requerida." });
            return ToResult(await service.DeleteReceiptWithReasonLegacyAsync(
                request with { CompanyId = cid, IdRecibo = idRecibo, User = ResolveActor(request.User, tenantContext) }, ct));
        }).WithName("PayrollCompensation_Legacy_ReceiptEditor_DeleteReceiptWithReason");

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
