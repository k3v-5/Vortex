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

public static partial class EmployeeVacationsEndpoints
{
    private static void MapD01113VacationsLegacyParity(RouteGroupBuilder group)
    {
        group.MapGet("/legacy/periods", async (
            [FromQuery] int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? companyIdHeader,
            ITenantContext tenantContext,
            IVacationIncidentLegacyService service,
            CancellationToken ct) =>
        {
            var cid = ResolveStrictCompanyId(0, companyId, companyIdHeader, tenantContext);
            if (cid <= 0) return Results.BadRequest(new { error = "Empresa requerida." });
            return ToLegacyResult(await service.ListVacationPeriodsAsync(cid, ct));
        }).WithName("Vacation_D01113_ListPeriods");

        group.MapPost("/legacy/periods", async (
            [FromBody] SaveVacationPeriodCatalogRequest request,
            [FromQuery] int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? companyIdHeader,
            ITenantContext tenantContext,
            IVacationIncidentLegacyService service,
            CancellationToken ct) =>
        {
            var cid = ResolveStrictCompanyId(request.CompanyId, companyId, companyIdHeader, tenantContext);
            if (cid <= 0) return Results.BadRequest(new { error = "Empresa requerida." });
            return ToLegacyResult(await service.SaveVacationPeriodAsync(request with { CompanyId = cid, ActorUser = ResolveAct(request.ActorUser, tenantContext) }, ct));
        }).WithName("Vacation_D01113_SavePeriod");

        group.MapGet("/legacy/employees/{employeeId:int}/info", async (
            int employeeId,
            [FromQuery] int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? companyIdHeader,
            ITenantContext tenantContext,
            IVacationIncidentLegacyService service,
            CancellationToken ct) =>
        {
            var cid = ResolveStrictCompanyId(0, companyId, companyIdHeader, tenantContext);
            if (cid <= 0) return Results.BadRequest(new { error = "Empresa requerida." });
            return ToLegacyResult(await service.GetEmployeeVacationInfoAsync(cid, employeeId, ct));
        }).WithName("Vacation_D01113_GetEmployeeInfo");

        group.MapPost("/legacy/employees/period-balance", async (
            [FromBody] SaveEmployeeVacationPeriodBalanceRequest request,
            [FromQuery] int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? companyIdHeader,
            ITenantContext tenantContext,
            IVacationIncidentLegacyService service,
            CancellationToken ct) =>
        {
            var cid = ResolveStrictCompanyId(request.CompanyId, companyId, companyIdHeader, tenantContext);
            if (cid <= 0) return Results.BadRequest(new { error = "Empresa requerida." });
            return ToLegacyResult(await service.SaveEmployeePeriodBalanceAsync(request with { CompanyId = cid, ActorUser = ResolveAct(request.ActorUser, tenantContext) }, ct));
        }).WithName("Vacation_D01113_SaveEmployeePeriodBalance");

        group.MapPost("/legacy/incidents/save", async (
            [FromBody] SaveEmployeeVacationIncidentRequest request,
            [FromQuery] int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? companyIdHeader,
            ITenantContext tenantContext,
            IVacationIncidentLegacyService service,
            CancellationToken ct) =>
        {
            var cid = ResolveStrictCompanyId(request.CompanyId, companyId, companyIdHeader, tenantContext);
            if (cid <= 0) return Results.BadRequest(new { error = "Empresa requerida." });
            return ToLegacyResult(await service.SaveVacationIncidentAsync(request with { CompanyId = cid, ActorUser = ResolveAct(request.ActorUser, tenantContext) }, ct));
        }).WithName("Vacation_D01113_SaveIncident");

        group.MapGet("/legacy/incidents/{vacationRequestId:int}/report", async (
            int vacationRequestId,
            [FromQuery] int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? companyIdHeader,
            ITenantContext tenantContext,
            IVacationIncidentLegacyService service,
            CancellationToken ct) =>
        {
            var cid = ResolveStrictCompanyId(0, companyId, companyIdHeader, tenantContext);
            if (cid <= 0) return Results.BadRequest(new { error = "Empresa requerida." });
            return ToLegacyResult(await service.GetVacationIncidentReportAsync(cid, vacationRequestId, ct));
        }).WithName("Vacation_D01113_GetIncidentReport");

        group.MapPost("/legacy/incidents/deauthorize", async (
            [FromBody] DeauthorizeVacationIncidentRequest request,
            [FromQuery] int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? companyIdHeader,
            ITenantContext tenantContext,
            IVacationIncidentLegacyService service,
            CancellationToken ct) =>
        {
            var cid = ResolveStrictCompanyId(request.CompanyId, companyId, companyIdHeader, tenantContext);
            if (cid <= 0) return Results.BadRequest(new { error = "Empresa requerida." });
            return ToLegacyResult(await service.DeauthorizeVacationIncidentAsync(request with { CompanyId = cid, ActorUser = ResolveAct(request.ActorUser, tenantContext) }, ct));
        }).WithName("Vacation_D01113_DeauthorizeIncident");
    }

    private static int ResolveStrictCompanyId(int b, int? q, int? h, ITenantContext ctx) =>
        b > 0 ? b : (q is > 0 ? q.Value : (h is > 0 ? h.Value : (ctx.CurrentCompanyId > 0 ? ctx.CurrentCompanyId : 0)));

    private static string ResolveAct(string? u, ITenantContext ctx) =>
        !string.IsNullOrWhiteSpace(u) ? u.Trim() : (!string.IsNullOrWhiteSpace(ctx.CurrentUser) ? ctx.CurrentUser.Trim() : "SYSTEM");

    private static IResult ToLegacyResult<T>(Result<T> result)
    {
        if (result.IsSuccess) return Results.Ok(result.Value);
        return result.ErrorCode switch
        {
            "NOT_FOUND" => Results.NotFound(new { error = result.Error, errorCode = result.ErrorCode }),
            "VACATION_DATE_OVERLAP" or "CONFLICT" => Results.Conflict(new { error = result.Error, errorCode = result.ErrorCode }),
            _ => Results.BadRequest(new { error = result.Error, errorCode = result.ErrorCode })
        };
    }
}
