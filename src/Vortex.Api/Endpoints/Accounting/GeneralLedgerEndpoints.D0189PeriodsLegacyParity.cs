using System;
using System.Threading;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Routing;
using Vortex.Application.Dtos;
using Vortex.Application.Features.GeneralLedger;
using Vortex.Application.Tenancy;
using Vortex.Common.Results;

namespace Vortex.Api.Endpoints.Accounting;

public static partial class GeneralLedgerEndpoints
{
    private static void MapD0189PeriodsLegacyParity(RouteGroupBuilder group)
    {
        group.MapGet("/legacy/electronic-accounting-periods", async (
            [FromQuery] int? fiscalYear,
            [FromQuery] int? periodNumber,
            [FromQuery] int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? companyIdHeader,
            ITenantContext tenantContext,
            IGeneralLedgerService service,
            CancellationToken ct) =>
        {
            var cid = ResolveD0189Cid(0, companyId, companyIdHeader, tenantContext);
            if (cid <= 0) return Results.BadRequest(new { error = "Empresa requerida." });
            return ToD0189Result(await service.GetElectronicAccountingPeriodsLegacyAsync(cid, fiscalYear, periodNumber, ct));
        }).WithName("GeneralLedger_D0189_ListElectronicAccountingPeriodsLegacy");

        group.MapGet("/legacy/accounting-periods", async (
            [FromQuery] int? fiscalYear,
            [FromQuery] int? periodNumber,
            [FromQuery] int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? companyIdHeader,
            ITenantContext tenantContext,
            IGeneralLedgerService service,
            CancellationToken ct) =>
        {
            var cid = ResolveD0189Cid(0, companyId, companyIdHeader, tenantContext);
            if (cid <= 0) return Results.BadRequest(new { error = "Empresa requerida." });
            return ToD0189Result(await service.GetAccountingPeriodsControlLegacyAsync(cid, fiscalYear, periodNumber, ct));
        }).WithName("GeneralLedger_D0189_ListAccountingPeriodsControlLegacy");

        group.MapGet("/legacy/accounting-periods/{id:int}", async (
            int id,
            [FromQuery] int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? companyIdHeader,
            ITenantContext tenantContext,
            IGeneralLedgerService service,
            CancellationToken ct) =>
        {
            var cid = ResolveD0189Cid(0, companyId, companyIdHeader, tenantContext);
            if (cid <= 0) return Results.BadRequest(new { error = "Empresa requerida." });
            return ToD0189Result(await service.GetAccountingPeriodControlLegacyByIdAsync(cid, id, ct));
        }).WithName("GeneralLedger_D0189_GetAccountingPeriodControlByIdLegacy");

        group.MapPost("/legacy/accounting-periods", async (
            [FromBody] SaveAccountingPeriodControlLegacyRequest request,
            [FromQuery] int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? companyIdHeader,
            ITenantContext tenantContext,
            IGeneralLedgerService service,
            CancellationToken ct) =>
        {
            var cid = ResolveD0189Cid(request.CompanyId, companyId, companyIdHeader, tenantContext);
            if (cid <= 0) return Results.BadRequest(new { error = "Empresa requerida." });
            return ToD0189Result(await service.SaveAccountingPeriodControlLegacyAsync(
                request with { CompanyId = cid, User = ResolveD0189Actor(request.User, tenantContext) }, ct));
        }).WithName("GeneralLedger_D0189_SaveAccountingPeriodControlLegacy");

        group.MapDelete("/legacy/accounting-periods/{id:int}", async (
            int id,
            [FromQuery] string? user,
            [FromQuery] int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? companyIdHeader,
            ITenantContext tenantContext,
            IGeneralLedgerService service,
            CancellationToken ct) =>
        {
            var cid = ResolveD0189Cid(0, companyId, companyIdHeader, tenantContext);
            if (cid <= 0) return Results.BadRequest(new { error = "Empresa requerida." });
            return ToD0189Result(await service.DeleteAccountingPeriodControlLegacyAsync(cid, id, ResolveD0189Actor(user, tenantContext), ct));
        }).WithName("GeneralLedger_D0189_DeleteAccountingPeriodControlLegacy");
    }

    private static int ResolveD0189Cid(int bodyCompanyId, int? queryCompanyId, int? headerCompanyId, ITenantContext ctx)
    {
        if (bodyCompanyId > 0) return bodyCompanyId;
        if (queryCompanyId.HasValue && queryCompanyId.Value > 0) return queryCompanyId.Value;
        if (headerCompanyId.HasValue && headerCompanyId.Value > 0) return headerCompanyId.Value;
        return ctx.CurrentCompanyId > 0 ? ctx.CurrentCompanyId : 0;
    }

    private static string ResolveD0189Actor(string? user, ITenantContext ctx) =>
        !string.IsNullOrWhiteSpace(user) ? user.Trim() : (!string.IsNullOrWhiteSpace(ctx.CurrentUser) ? ctx.CurrentUser.Trim() : "SYSTEM");

    private static IResult ToD0189Result<T>(Result<T> result)
    {
        if (result.IsSuccess) return Results.Ok(result.Value);
        return string.Equals(result.ErrorCode, "NOT_FOUND", StringComparison.OrdinalIgnoreCase)
            ? Results.NotFound(new { error = result.Error, code = result.ErrorCode })
            : Results.BadRequest(new { error = result.Error, code = result.ErrorCode });
    }
}
