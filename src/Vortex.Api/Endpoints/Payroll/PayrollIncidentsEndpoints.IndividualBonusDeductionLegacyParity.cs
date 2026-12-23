using System;
using System.Threading;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Routing;
using Vortex.Application.Dtos;
using Vortex.Application.Interfaces;
using Vortex.Application.Tenancy;
using Vortex.Common.Results;

namespace Vortex.Api.Endpoints.Payroll;

public static partial class PayrollIncidentsEndpoints
{
    private static void MapIndividualBonusDeductionLegacyParity(RouteGroupBuilder group)
    {
        group.MapGet("/legacy/individual-bonuses-deductions/{id:int}", async (
            int id,
            int? tipo,
            int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? companyIdHeader,
            ITenantContext tenantContext,
            IPayrollIncidentsService service,
            CancellationToken ct) =>
        {
            var cid = ResolveStrictIncidentsCompanyId(0, companyId, companyIdHeader, tenantContext);
            if (cid <= 0)
                return Results.BadRequest(new { error = "Empresa requerida." });

            var result = await service.GetIndividualBonusDeductionByIdLegacyAsync(cid, id, tipo ?? 0, ct);
            return ToLegacyIncidentsResult(result);
        }).WithName("PayrollIncidents_Legacy_IndividualBonus_GetById");

        group.MapPost("/legacy/individual-bonuses-deductions/validate-amount", async (
            [FromBody] ValidateIndividualBonusAmountRequest request,
            int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? companyIdHeader,
            ITenantContext tenantContext,
            IPayrollIncidentsService service,
            CancellationToken ct) =>
        {
            var cid = ResolveStrictIncidentsCompanyId(0, companyId, companyIdHeader, tenantContext);
            if (cid <= 0)
                return Results.BadRequest(new { error = "Empresa requerida." });

            var result = await service.ValidateIndividualDateAmountAsync(request, ct);
            return ToLegacyIncidentsResult(result);
        }).WithName("PayrollIncidents_Legacy_IndividualBonus_ValidateAmount");

        group.MapPost("/legacy/individual-bonuses-deductions", async (
            [FromBody] SaveIndividualBonusDeductionLegacyRequest request,
            int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? companyIdHeader,
            ITenantContext tenantContext,
            IPayrollIncidentsService service,
            CancellationToken ct) =>
        {
            var cid = ResolveStrictIncidentsCompanyId(request.CompanyId, companyId, companyIdHeader, tenantContext);
            if (cid <= 0)
                return Results.BadRequest(new { error = "Empresa requerida." });

            var actor = ResolveLegacyActor(request.User, tenantContext);
            var result = await service.SaveIndividualBonusDeductionLegacyAsync(
                request with { CompanyId = cid, User = actor },
                ct);
            return ToLegacyIncidentsResult(result);
        }).WithName("PayrollIncidents_Legacy_IndividualBonus_Save");

        group.MapPost("/legacy/individual-bonuses-deductions/{id:int}/suspend-toggle", async (
            int id,
            int? employeeId,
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
            var result = await service.SuspendOrReactivateIndividualBonusDeductionLegacyAsync(
                cid, id, employeeId ?? 0, actor, ct);
            return ToLegacyIncidentsResult(result);
        }).WithName("PayrollIncidents_Legacy_IndividualBonus_SuspendToggle");

        group.MapPut("/legacy/individual-bonuses-deductions/{id:int}/account", async (
            int id,
            [FromBody] UpdateIndividualBonusAccountRequest request,
            int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? companyIdHeader,
            ITenantContext tenantContext,
            IPayrollIncidentsService service,
            CancellationToken ct) =>
        {
            var cid = ResolveStrictIncidentsCompanyId(request.CompanyId, companyId, companyIdHeader, tenantContext);
            if (cid <= 0)
                return Results.BadRequest(new { error = "Empresa requerida." });

            var actor = ResolveLegacyActor(request.User, tenantContext);
            var result = await service.UpdateIndividualBonusAccountLegacyAsync(
                request with { Id = id > 0 ? id : request.Id, CompanyId = cid, User = actor },
                ct);
            return ToLegacyIncidentsResult(result);
        }).WithName("PayrollIncidents_Legacy_IndividualBonus_UpdateAccount");

        group.MapDelete("/legacy/individual-bonuses-deductions/{id:int}", async (
            int id,
            int? tipo,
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
            var result = await service.DeleteIndividualBonusDeductionLegacyAsync(
                cid, id, tipo ?? 0, actor, ct);
            return ToLegacyIncidentsResult(result);
        }).WithName("PayrollIncidents_Legacy_IndividualBonus_Delete");
    }

    private static int ResolveStrictIncidentsCompanyId(
        int bodyCompanyId,
        int? queryCompanyId,
        int? headerCompanyId,
        ITenantContext tenantContext)
    {
        if (bodyCompanyId > 0) return bodyCompanyId;
        if (queryCompanyId.HasValue && queryCompanyId.Value > 0) return queryCompanyId.Value;
        if (headerCompanyId.HasValue && headerCompanyId.Value > 0) return headerCompanyId.Value;
        return tenantContext.CurrentCompanyId > 0 ? tenantContext.CurrentCompanyId : 0;
    }

    private static string ResolveLegacyActor(string? user, ITenantContext tenantContext)
        => !string.IsNullOrWhiteSpace(user)
            ? user.Trim()
            : (!string.IsNullOrWhiteSpace(tenantContext.CurrentUser) ? tenantContext.CurrentUser.Trim() : "SYSTEM");

    private static IResult ToLegacyIncidentsResult<T>(Result<T> result)
    {
        if (result.IsSuccess)
            return Results.Ok(result.Value);
        if (string.Equals(result.ErrorCode, "NOT_FOUND", StringComparison.OrdinalIgnoreCase))
            return Results.NotFound(new { error = result.Error, code = result.ErrorCode });
        return Results.BadRequest(new { error = result.Error, code = result.ErrorCode });
    }
}
