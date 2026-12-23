using System;
using System.Threading;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Routing;
using Vortex.Application.Dtos;
using Vortex.Application.Features.SavingsAndLoans.Services;
using Vortex.Application.Tenancy;
using Vortex.Common.Results;

namespace Vortex.Api.Endpoints.Payroll;

public static partial class SavingsAndLoansEndpoints
{
    private static void MapD0189LegacyParityEndpoints(RouteGroupBuilder group)
    {
        group.MapGet("/legacy/savings-periods", async (
            [FromQuery] int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? companyIdHeader,
            ITenantContext tenantContext,
            ISavingsAndLoansService service,
            CancellationToken ct) =>
        {
            var cid = ResolveD0189Cid(0, companyId, companyIdHeader, tenantContext);
            if (cid <= 0) return Results.BadRequest(new { error = "Empresa requerida." });
            return ToD0189Result(await service.GetSavingsPeriodsLegacyAsync(cid, ct));
        }).WithName("SavingsAndLoans_D0189_ListSavingsPeriodsLegacy");

        group.MapGet("/legacy/savings-periods/{id:int}", async (
            int id,
            [FromQuery] int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? companyIdHeader,
            ITenantContext tenantContext,
            ISavingsAndLoansService service,
            CancellationToken ct) =>
        {
            var cid = ResolveD0189Cid(0, companyId, companyIdHeader, tenantContext);
            if (cid <= 0) return Results.BadRequest(new { error = "Empresa requerida." });
            return ToD0189Result(await service.GetSavingsPeriodLegacyByIdAsync(cid, id, ct));
        }).WithName("SavingsAndLoans_D0189_GetSavingsPeriodByIdLegacy");

        group.MapPost("/legacy/savings-periods", async (
            [FromBody] SaveSavingsPeriodLegacyRequest request,
            [FromQuery] int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? companyIdHeader,
            ITenantContext tenantContext,
            ISavingsAndLoansService service,
            CancellationToken ct) =>
        {
            var cid = ResolveD0189Cid(request.CompanyId, companyId, companyIdHeader, tenantContext);
            if (cid <= 0) return Results.BadRequest(new { error = "Empresa requerida." });
            return ToD0189Result(await service.SaveSavingsPeriodLegacyAsync(
                request with { CompanyId = cid, User = ResolveD0189Actor(request.User, tenantContext) }, ct));
        }).WithName("SavingsAndLoans_D0189_SaveSavingsPeriodLegacy");

        group.MapPut("/legacy/savings-periods/{id:int}/status", async (
            int id,
            [FromBody] UpdateSavingsPeriodStatusLegacyRequest request,
            [FromQuery] int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? companyIdHeader,
            ITenantContext tenantContext,
            ISavingsAndLoansService service,
            CancellationToken ct) =>
        {
            var cid = ResolveD0189Cid(request.CompanyId, companyId, companyIdHeader, tenantContext);
            if (cid <= 0) return Results.BadRequest(new { error = "Empresa requerida." });
            return ToD0189Result(await service.UpdateSavingsPeriodStatusLegacyAsync(
                request with { PeriodId = id, CompanyId = cid, User = ResolveD0189Actor(request.User, tenantContext) }, ct));
        }).WithName("SavingsAndLoans_D0189_UpdateSavingsPeriodStatusLegacy");

        group.MapDelete("/legacy/savings-periods/{id:int}", async (
            int id,
            [FromQuery] string? user,
            [FromQuery] int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? companyIdHeader,
            ITenantContext tenantContext,
            ISavingsAndLoansService service,
            CancellationToken ct) =>
        {
            var cid = ResolveD0189Cid(0, companyId, companyIdHeader, tenantContext);
            if (cid <= 0) return Results.BadRequest(new { error = "Empresa requerida." });
            return ToD0189Result(await service.DeleteSavingsPeriodLegacyAsync(cid, id, ResolveD0189Actor(user, tenantContext), ct));
        }).WithName("SavingsAndLoans_D0189_DeleteSavingsPeriodLegacy");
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
