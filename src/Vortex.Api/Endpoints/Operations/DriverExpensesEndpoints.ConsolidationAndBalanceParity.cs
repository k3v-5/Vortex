using System.Threading;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Routing;
using Vortex.Application.Dtos;
using Vortex.Application.Features.DriverTravelExpenses.Services;
using Vortex.Application.Tenancy;

namespace Vortex.Api.Endpoints.Operations;

public static class DriverExpensesEndpointsConsolidationParity
{
    public static RouteGroupBuilder MapViaticosConsolidationAndBalanceParity(this RouteGroupBuilder group)
    {
        group.MapGet("/legacy/allowance-schedules", async (
            [FromQuery] int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? companyIdHeader,
            ITenantContext tenantContext,
            IDriverTravelExpenseService service,
            CancellationToken ct) =>
        {
            var cid = ResolveStrictViaticosTenantId(companyId, companyIdHeader, null, tenantContext);
            if (cid <= 0) return Results.BadRequest(new { error = "Empresa requerida." });
            var res = await service.ListTravelAllowanceRateSchedulesLegacyAsync(cid, ct);
            return res.IsSuccess ? Results.Ok(res.Value) : Results.BadRequest(new { error = res.Error });
        }).WithName("DriverExpenses_ListAllowanceSchedulesLegacy");

        group.MapPost("/legacy/allowance-schedules", async (
            [FromBody] SaveTravelAllowanceRateScheduleRequest request,
            [FromQuery] int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? companyIdHeader,
            ITenantContext tenantContext,
            IDriverTravelExpenseService service,
            CancellationToken ct) =>
        {
            var cid = ResolveStrictViaticosTenantId(companyId, companyIdHeader, request.CompanyId, tenantContext);
            if (cid <= 0) return Results.BadRequest(new { error = "Empresa requerida." });
            var actor = string.IsNullOrWhiteSpace(request.User) ? tenantContext.CurrentUser : request.User;
            var res = await service.SaveTravelAllowanceRateScheduleLegacyAsync(cid, request, actor, ct);
            return res.IsSuccess ? Results.Ok(res.Value) : Results.BadRequest(new { error = res.Error });
        }).WithName("DriverExpenses_SaveAllowanceScheduleLegacy");

        group.MapPost("/legacy/viaticos/recalculate-balance", async (
            [FromBody] RecalculateViaticoBalanceRequest request,
            [FromQuery] int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? companyIdHeader,
            ITenantContext tenantContext,
            IDriverTravelExpenseService service,
            CancellationToken ct) =>
        {
            var cid = ResolveStrictViaticosTenantId(companyId, companyIdHeader, null, tenantContext);
            if (cid <= 0) return Results.BadRequest(new { error = "Empresa requerida." });
            var actor = string.IsNullOrWhiteSpace(request.User) ? tenantContext.CurrentUser : request.User;
            var res = await service.RecalculateViaticoRequestedBalanceLegacyAsync(cid, request, actor, ct);
            return res.IsSuccess ? Results.Ok(res.Value) : Results.BadRequest(new { error = res.Error });
        }).WithName("DriverExpenses_RecalculateViaticoBalanceLegacy");

        group.MapPost("/legacy/viaticos/generate-v3", async (
            [FromBody] GenerateReimbursementOrViaticoRequestV3 request,
            [FromQuery] int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? companyIdHeader,
            ITenantContext tenantContext,
            IDriverTravelExpenseService service,
            CancellationToken ct) =>
        {
            var cid = ResolveStrictViaticosTenantId(companyId, companyIdHeader, request.CompanyId, tenantContext);
            if (cid <= 0) return Results.BadRequest(new { error = "Empresa requerida." });
            var actor = string.IsNullOrWhiteSpace(request.User) ? tenantContext.CurrentUser : request.User;
            var res = await service.GenerateReimbursementOrViaticoRequestV3LegacyAsync(cid, request, actor, ct);
            return res.IsSuccess ? Results.Ok(res.Value) : Results.BadRequest(new { error = res.Error });
        }).WithName("DriverExpenses_GenerateViaticoOrReimbursementV3Legacy");

        group.MapGet("/legacy/viaticos/pending-union", async (
            [FromQuery] int? employeeId,
            [FromQuery] string? filter,
            [FromQuery] int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? companyIdHeader,
            ITenantContext tenantContext,
            IDriverTravelExpenseService service,
            CancellationToken ct) =>
        {
            var cid = ResolveStrictViaticosTenantId(companyId, companyIdHeader, null, tenantContext);
            if (cid <= 0) return Results.BadRequest(new { error = "Empresa requerida." });
            var res = await service.ListPendingViaticosForUnionLegacyAsync(cid, employeeId, filter, ct);
            return res.IsSuccess ? Results.Ok(res.Value) : Results.BadRequest(new { error = res.Error });
        }).WithName("DriverExpenses_ListPendingViaticosForUnionLegacy");

        group.MapGet("/legacy/viaticos/{masterAdvanceId:int}/union-links", async (
            int masterAdvanceId,
            [FromQuery] int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? companyIdHeader,
            ITenantContext tenantContext,
            IDriverTravelExpenseService service,
            CancellationToken ct) =>
        {
            var cid = ResolveStrictViaticosTenantId(companyId, companyIdHeader, null, tenantContext);
            if (cid <= 0) return Results.BadRequest(new { error = "Empresa requerida." });
            var res = await service.ListJoinedViaticoUnionLinksLegacyAsync(cid, masterAdvanceId, ct);
            return res.IsSuccess ? Results.Ok(res.Value) : Results.BadRequest(new { error = res.Error });
        }).WithName("DriverExpenses_ListJoinedViaticoUnionLinksLegacy");

        group.MapPost("/legacy/viaticos/union", async (
            [FromBody] SaveViaticosUnionRequest request,
            [FromQuery] int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? companyIdHeader,
            ITenantContext tenantContext,
            IDriverTravelExpenseService service,
            CancellationToken ct) =>
        {
            var cid = ResolveStrictViaticosTenantId(companyId, companyIdHeader, null, tenantContext);
            if (cid <= 0) return Results.BadRequest(new { error = "Empresa requerida." });
            var actor = string.IsNullOrWhiteSpace(request.User) ? tenantContext.CurrentUser : request.User;
            var res = await service.SaveViaticosUnionLegacyAsync(cid, request, actor, ct);
            return res.IsSuccess ? Results.Ok(res.Value) : Results.BadRequest(new { error = res.Error });
        }).WithName("DriverExpenses_SaveViaticosUnionLegacy");

        return group;
    }

    private static int ResolveStrictViaticosTenantId(
        int? queryCompanyId,
        int? headerCompanyId,
        int? bodyCompanyId,
        ITenantContext ctx)
    {
        if (queryCompanyId.HasValue && queryCompanyId.Value <= 0) return 0;
        if (headerCompanyId.HasValue && headerCompanyId.Value <= 0) return 0;
        if (bodyCompanyId.HasValue && bodyCompanyId.Value <= 0) return 0;
        if (queryCompanyId is > 0) return queryCompanyId.Value;
        if (headerCompanyId is > 0) return headerCompanyId.Value;
        if (bodyCompanyId is > 0) return bodyCompanyId.Value;
        return ctx.CurrentCompanyId > 0 ? ctx.CurrentCompanyId : 0;
    }
}
