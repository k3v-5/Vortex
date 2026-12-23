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

public static class SpecializedOperationsPayrollEndpointsD0189LegacyPeriodsParity
{
    public static void MapD0189LegacyPeriodsParity(RouteGroupBuilder group)
    {
        group.MapGet("/legacy/amarradores/periods", async (
            [FromQuery] int? fiscalYear,
            [FromQuery] int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? companyIdHeader,
            ITenantContext tenantContext,
            ISpecializedOperationsPayrollService service,
            CancellationToken ct) =>
        {
            var cid = ResolveStrictCid(0, companyId, companyIdHeader, tenantContext);
            if (cid <= 0) return Results.BadRequest(new { error = "Empresa requerida." });
            return ToResult(await service.GetCargoLashingPeriodsLegacyAsync(cid, fiscalYear, ct));
        }).WithName("SpecializedOps_D0189_ListCargoLashingPeriodsLegacy");

        group.MapGet("/legacy/amarradores/periods/{id:int}", async (
            int id,
            [FromQuery] int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? companyIdHeader,
            ITenantContext tenantContext,
            ISpecializedOperationsPayrollService service,
            CancellationToken ct) =>
        {
            var cid = ResolveStrictCid(0, companyId, companyIdHeader, tenantContext);
            if (cid <= 0) return Results.BadRequest(new { error = "Empresa requerida." });
            return ToResult(await service.GetCargoLashingPeriodLegacyByIdAsync(cid, id, ct));
        }).WithName("SpecializedOps_D0189_GetCargoLashingPeriodByIdLegacy");

        group.MapPost("/legacy/amarradores/periods", async (
            [FromBody] SaveSpecializedPayrollPeriodLegacyRequest request,
            [FromQuery] int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? companyIdHeader,
            ITenantContext tenantContext,
            ISpecializedOperationsPayrollService service,
            CancellationToken ct) =>
        {
            var cid = ResolveStrictCid(request.CompanyId, companyId, companyIdHeader, tenantContext);
            if (cid <= 0) return Results.BadRequest(new { error = "Empresa requerida." });
            return ToResult(await service.SaveCargoLashingPeriodLegacyAsync(
                request with { CompanyId = cid, User = ResolveActor(request.User, tenantContext) }, ct));
        }).WithName("SpecializedOps_D0189_SaveCargoLashingPeriodLegacy");

        group.MapDelete("/legacy/amarradores/periods/{id:int}", async (
            int id,
            [FromQuery] string? user,
            [FromQuery] int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? companyIdHeader,
            ITenantContext tenantContext,
            ISpecializedOperationsPayrollService service,
            CancellationToken ct) =>
        {
            var cid = ResolveStrictCid(0, companyId, companyIdHeader, tenantContext);
            if (cid <= 0) return Results.BadRequest(new { error = "Empresa requerida." });
            return ToResult(await service.DeleteCargoLashingPeriodLegacyAsync(cid, id, ResolveActor(user, tenantContext), ct));
        }).WithName("SpecializedOps_D0189_DeleteCargoLashingPeriodLegacy");

        group.MapGet("/legacy/escuelita/periods", async (
            [FromQuery] int? fiscalYear,
            [FromQuery] int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? companyIdHeader,
            ITenantContext tenantContext,
            ISpecializedOperationsPayrollService service,
            CancellationToken ct) =>
        {
            var cid = ResolveStrictCid(0, companyId, companyIdHeader, tenantContext);
            if (cid <= 0) return Results.BadRequest(new { error = "Empresa requerida." });
            return ToResult(await service.GetOperatorSchoolPeriodsLegacyAsync(cid, fiscalYear, ct));
        }).WithName("SpecializedOps_D0189_ListOperatorSchoolPeriodsLegacy");

        group.MapGet("/legacy/escuelita/periods/{id:int}", async (
            int id,
            [FromQuery] int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? companyIdHeader,
            ITenantContext tenantContext,
            ISpecializedOperationsPayrollService service,
            CancellationToken ct) =>
        {
            var cid = ResolveStrictCid(0, companyId, companyIdHeader, tenantContext);
            if (cid <= 0) return Results.BadRequest(new { error = "Empresa requerida." });
            return ToResult(await service.GetOperatorSchoolPeriodLegacyByIdAsync(cid, id, ct));
        }).WithName("SpecializedOps_D0189_GetOperatorSchoolPeriodByIdLegacy");

        group.MapPost("/legacy/escuelita/periods", async (
            [FromBody] SaveSpecializedPayrollPeriodLegacyRequest request,
            [FromQuery] int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? companyIdHeader,
            ITenantContext tenantContext,
            ISpecializedOperationsPayrollService service,
            CancellationToken ct) =>
        {
            var cid = ResolveStrictCid(request.CompanyId, companyId, companyIdHeader, tenantContext);
            if (cid <= 0) return Results.BadRequest(new { error = "Empresa requerida." });
            return ToResult(await service.SaveOperatorSchoolPeriodLegacyAsync(
                request with { CompanyId = cid, User = ResolveActor(request.User, tenantContext) }, ct));
        }).WithName("SpecializedOps_D0189_SaveOperatorSchoolPeriodLegacy");

        group.MapDelete("/legacy/escuelita/periods/{id:int}", async (
            int id,
            [FromQuery] string? user,
            [FromQuery] int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? companyIdHeader,
            ITenantContext tenantContext,
            ISpecializedOperationsPayrollService service,
            CancellationToken ct) =>
        {
            var cid = ResolveStrictCid(0, companyId, companyIdHeader, tenantContext);
            if (cid <= 0) return Results.BadRequest(new { error = "Empresa requerida." });
            return ToResult(await service.DeleteOperatorSchoolPeriodLegacyAsync(cid, id, ResolveActor(user, tenantContext), ct));
        }).WithName("SpecializedOps_D0189_DeleteOperatorSchoolPeriodLegacy");
    }

    private static int ResolveStrictCid(int bodyCompanyId, int? queryCompanyId, int? headerCompanyId, ITenantContext ctx)
    {
        if (bodyCompanyId > 0) return bodyCompanyId;
        if (queryCompanyId.HasValue && queryCompanyId.Value > 0) return queryCompanyId.Value;
        if (headerCompanyId.HasValue && headerCompanyId.Value > 0) return headerCompanyId.Value;
        return ctx.CurrentCompanyId > 0 ? ctx.CurrentCompanyId : 0;
    }

    private static string ResolveActor(string? user, ITenantContext ctx) =>
        !string.IsNullOrWhiteSpace(user) ? user.Trim() : (!string.IsNullOrWhiteSpace(ctx.CurrentUser) ? ctx.CurrentUser.Trim() : "SYSTEM");

    private static IResult ToResult<T>(Result<T> result)
    {
        if (result.IsSuccess) return Results.Ok(result.Value);
        return string.Equals(result.ErrorCode, "NOT_FOUND", StringComparison.OrdinalIgnoreCase)
            ? Results.NotFound(new { error = result.Error, code = result.ErrorCode })
            : Results.BadRequest(new { error = result.Error, code = result.ErrorCode });
    }
}
