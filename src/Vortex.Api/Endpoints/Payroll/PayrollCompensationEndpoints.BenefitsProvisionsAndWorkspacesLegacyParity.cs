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

public static class PayrollCompensationEndpointsBenefitsAndReceiptsLegacyParity
{
    public static RouteGroupBuilder MapPayrollBenefitsProvisionsAndWorkspacesLegacyParity(this RouteGroupBuilder group)
    {
        // ─── abcNominaPrestaciones.aspx (L350) ───

        group.MapGet("/legacy/benefits", async (
            [FromQuery] string? trabajador,
            [FromQuery] string? concepto,
            [FromQuery] int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? companyIdHeader,
            ITenantContext tenantContext,
            IPayrollCompensationService service,
            CancellationToken ct) =>
        {
            var cid = ResolveStrictCid(0, companyId, companyIdHeader, tenantContext);
            if (cid <= 0) return Results.BadRequest(new { error = "Empresa requerida." });
            return ToResult(await service.ListBenefitsLegacyAsync(cid, trabajador, concepto, ct));
        }).WithName("PayrollCompensation_Legacy_Benefits_List");

        group.MapPost("/legacy/benefits", async (
            [FromBody] AppendPayrollBenefitLegacyRequest request,
            [FromQuery] int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? companyIdHeader,
            ITenantContext tenantContext,
            IPayrollCompensationService service,
            CancellationToken ct) =>
        {
            var cid = ResolveStrictCid(request.CompanyId, companyId, companyIdHeader, tenantContext);
            if (cid <= 0) return Results.BadRequest(new { error = "Empresa requerida." });
            return ToResult(await service.AppendBenefitLegacyAsync(request with { CompanyId = cid, User = ResolveActor(request.User, tenantContext) }, ct));
        }).WithName("PayrollCompensation_Legacy_Benefits_Append");

        group.MapDelete("/legacy/benefits/{id:int}", async (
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
            return ToResult(await service.DeleteBenefitLegacyAsync(cid, id, ResolveActor(user, tenantContext), ct));
        }).WithName("PayrollCompensation_Legacy_Benefits_Delete");

        // ─── abcNominaProvisiones.aspx (L351) ───

        group.MapGet("/legacy/provisions", async (
            [FromQuery] int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? companyIdHeader,
            ITenantContext tenantContext,
            IPayrollCompensationService service,
            CancellationToken ct) =>
        {
            var cid = ResolveStrictCid(0, companyId, companyIdHeader, tenantContext);
            if (cid <= 0) return Results.BadRequest(new { error = "Empresa requerida." });
            return ToResult(await service.ListProvisionsLegacyAsync(cid, ct));
        }).WithName("PayrollCompensation_Legacy_Provisions_List");

        group.MapGet("/legacy/provisions/{id:int}", async (
            int id,
            [FromQuery] int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? companyIdHeader,
            ITenantContext tenantContext,
            IPayrollCompensationService service,
            CancellationToken ct) =>
        {
            var cid = ResolveStrictCid(0, companyId, companyIdHeader, tenantContext);
            if (cid <= 0) return Results.BadRequest(new { error = "Empresa requerida." });
            return ToResult(await service.GetProvisionByIdLegacyAsync(cid, id, ct));
        }).WithName("PayrollCompensation_Legacy_Provisions_GetById");

        group.MapPost("/legacy/provisions", async (
            [FromBody] SavePayrollProvisionLegacyRequest request,
            [FromQuery] int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? companyIdHeader,
            ITenantContext tenantContext,
            IPayrollCompensationService service,
            CancellationToken ct) =>
        {
            var cid = ResolveStrictCid(request.CompanyId, companyId, companyIdHeader, tenantContext);
            if (cid <= 0) return Results.BadRequest(new { error = "Empresa requerida." });
            return ToResult(await service.SaveProvisionLegacyAsync(request with { CompanyId = cid, User = ResolveActor(request.User, tenantContext) }, ct));
        }).WithName("PayrollCompensation_Legacy_Provisions_Save");

        group.MapPost("/legacy/provisions/{id:int}/activate", async (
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
            return ToResult(await service.ActivateProvisionLegacyAsync(cid, id, ResolveActor(user, tenantContext), ct));
        }).WithName("PayrollCompensation_Legacy_Provisions_Activate");

        group.MapPost("/legacy/provisions/{id:int}/suspend", async (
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
            return ToResult(await service.SuspendProvisionLegacyAsync(cid, id, ResolveActor(user, tenantContext), ct));
        }).WithName("PayrollCompensation_Legacy_Provisions_Suspend");

        group.MapDelete("/legacy/provisions/{id:int}/account", async (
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
            return ToResult(await service.RemoveProvisionAccountLegacyAsync(cid, id, ResolveActor(user, tenantContext), ct));
        }).WithName("PayrollCompensation_Legacy_Provisions_RemoveAccount");

        // ─── abcNominaReciboAdministrativo.aspx (L352) & abcNominaReciboAguinaldo.aspx (L353) ───

        group.MapGet("/legacy/receipt-workspaces/default-period", async (
            [FromQuery] string? moduleKey,
            [FromQuery] int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? companyIdHeader,
            ITenantContext tenantContext,
            IPayrollCompensationService service,
            CancellationToken ct) =>
        {
            var cid = ResolveStrictCid(0, companyId, companyIdHeader, tenantContext);
            if (cid <= 0) return Results.BadRequest(new { error = "Empresa requerida." });
            return ToResult(await service.GetDefaultPeriodLegacyAsync(cid, moduleKey ?? "ADMINISTRATIVO", ct));
        }).WithName("PayrollCompensation_Legacy_ReceiptWorkspaces_GetDefaultPeriod");

        group.MapPost("/legacy/receipt-workspaces/default-period", async (
            [FromQuery] int idPeriodo,
            [FromQuery] string? moduleKey,
            [FromQuery] string? user,
            [FromQuery] int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? companyIdHeader,
            ITenantContext tenantContext,
            IPayrollCompensationService service,
            CancellationToken ct) =>
        {
            var cid = ResolveStrictCid(0, companyId, companyIdHeader, tenantContext);
            if (cid <= 0) return Results.BadRequest(new { error = "Empresa requerida." });
            return ToResult(await service.SetDefaultPeriodLegacyAsync(cid, idPeriodo, ResolveActor(user, tenantContext), moduleKey ?? "ADMINISTRATIVO", ct));
        }).WithName("PayrollCompensation_Legacy_ReceiptWorkspaces_SetDefaultPeriod");

        group.MapGet("/legacy/receipt-workspaces/can-generate", async (
            [FromQuery] int idPeriodo,
            [FromQuery] string? kind,
            [FromQuery] int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? companyIdHeader,
            ITenantContext tenantContext,
            IPayrollCompensationService service,
            CancellationToken ct) =>
        {
            var cid = ResolveStrictCid(0, companyId, companyIdHeader, tenantContext);
            if (cid <= 0) return Results.BadRequest(new { error = "Empresa requerida." });
            return ToResult(await service.CanShowGenerateReceiptButtonLegacyAsync(cid, idPeriodo, kind ?? "ADMINISTRATIVO", ct));
        }).WithName("PayrollCompensation_Legacy_ReceiptWorkspaces_CanGenerate");

        group.MapGet("/legacy/receipt-workspaces/categories", async (
            [FromQuery] int? idNomina,
            [FromQuery] int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? companyIdHeader,
            ITenantContext tenantContext,
            IPayrollCompensationService service,
            CancellationToken ct) =>
        {
            var cid = ResolveStrictCid(0, companyId, companyIdHeader, tenantContext);
            if (cid <= 0) return Results.BadRequest(new { error = "Empresa requerida." });
            return ToResult(await service.ListCategoriesByPayrollLegacyAsync(cid, idNomina, ct));
        }).WithName("PayrollCompensation_Legacy_ReceiptWorkspaces_Categories");

        group.MapPost("/legacy/receipt-workspaces/{kind:alpha}/generate", async (
            string kind,
            [FromBody] GenerateLegacyReceiptsRequest request,
            [FromQuery] int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? companyIdHeader,
            ITenantContext tenantContext,
            IPayrollCompensationService service,
            CancellationToken ct) =>
        {
            var cid = ResolveStrictCid(request.CompanyId, companyId, companyIdHeader, tenantContext);
            if (cid <= 0) return Results.BadRequest(new { error = "Empresa requerida." });
            return ToResult(await service.GenerateReceiptsLegacyAsync(kind, request with { CompanyId = cid, User = ResolveActor(request.User, tenantContext) }, ct));
        }).WithName("PayrollCompensation_Legacy_ReceiptWorkspaces_Generate");

        group.MapGet("/legacy/receipt-workspaces/{kind:alpha}", async (
            string kind,
            [FromQuery] int idPeriodo,
            [FromQuery] string? noNomina,
            [FromQuery] string? operador,
            [FromQuery] string? rfc,
            [FromQuery] int idNomina,
            [FromQuery] int idCategoria,
            [FromQuery] int idBase,
            [FromQuery] int idDepartamento,
            [FromQuery] int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? companyIdHeader,
            ITenantContext tenantContext,
            IPayrollCompensationService service,
            CancellationToken ct) =>
        {
            var cid = ResolveStrictCid(0, companyId, companyIdHeader, tenantContext);
            if (cid <= 0) return Results.BadRequest(new { error = "Empresa requerida." });
            return ToResult(await service.ListReceiptsLegacyAsync(kind, cid, idPeriodo, noNomina, operador, rfc, idNomina, idCategoria, idBase, idDepartamento, ct));
        }).WithName("PayrollCompensation_Legacy_ReceiptWorkspaces_List");

        group.MapPost("/legacy/receipt-workspaces/admin-layouts/{layoutKind:alpha}/upload", async (
            string layoutKind,
            [FromBody] UploadAdminPeriodLayoutLegacyRequest request,
            [FromQuery] int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? companyIdHeader,
            ITenantContext tenantContext,
            IPayrollCompensationService service,
            CancellationToken ct) =>
        {
            var cid = ResolveStrictCid(request.CompanyId, companyId, companyIdHeader, tenantContext);
            if (cid <= 0) return Results.BadRequest(new { error = "Empresa requerida." });
            return ToResult(await service.UploadAdminPeriodLayoutLegacyAsync(layoutKind, request with { CompanyId = cid, User = ResolveActor(request.User, tenantContext) }, ct));
        }).WithName("PayrollCompensation_Legacy_ReceiptWorkspaces_UploadLayout");

        group.MapGet("/legacy/receipt-workspaces/admin-layouts/{layoutKind:alpha}", async (
            string layoutKind,
            [FromQuery] int idPeriodo,
            [FromQuery] string? user,
            [FromQuery] int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? companyIdHeader,
            ITenantContext tenantContext,
            IPayrollCompensationService service,
            CancellationToken ct) =>
        {
            var cid = ResolveStrictCid(0, companyId, companyIdHeader, tenantContext);
            if (cid <= 0) return Results.BadRequest(new { error = "Empresa requerida." });
            return ToResult(await service.ListAdminPeriodLayoutsLegacyAsync(layoutKind, cid, idPeriodo, user, ct));
        }).WithName("PayrollCompensation_Legacy_ReceiptWorkspaces_ListLayouts");

        group.MapDelete("/legacy/receipt-workspaces/admin-layouts/{layoutKind:alpha}/{layoutId:int}", async (
            string layoutKind,
            int layoutId,
            [FromQuery] int idPeriodo,
            [FromQuery] string? user,
            [FromQuery] int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? companyIdHeader,
            ITenantContext tenantContext,
            IPayrollCompensationService service,
            CancellationToken ct) =>
        {
            var cid = ResolveStrictCid(0, companyId, companyIdHeader, tenantContext);
            if (cid <= 0) return Results.BadRequest(new { error = "Empresa requerida." });
            return ToResult(await service.DeleteAdminPeriodLayoutLegacyAsync(layoutKind, cid, idPeriodo, layoutId, ResolveActor(user, tenantContext), ct));
        }).WithName("PayrollCompensation_Legacy_ReceiptWorkspaces_DeleteLayout");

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
