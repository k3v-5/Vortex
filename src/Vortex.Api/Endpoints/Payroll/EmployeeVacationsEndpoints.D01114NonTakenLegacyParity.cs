using System.Threading;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Routing;
using Vortex.Application.Dtos;
using Vortex.Application.Interfaces;
using Vortex.Application.Tenancy;

namespace Vortex.Api.Endpoints.Payroll;

public static partial class EmployeeVacationsEndpoints
{
    private static void MapD01114NonTakenLegacyParity(RouteGroupBuilder group)
    {
        group.MapGet("/legacy/non-taken/employees/{employeeId:int}", async (
            int employeeId,
            [FromQuery] int? vacationPeriodId,
            [FromQuery] int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? companyIdHeader,
            ITenantContext tenantContext,
            IVacationNonTakenLegacyService service,
            CancellationToken ct) =>
        {
            var cid = ResolveStrictCompanyId(0, companyId, companyIdHeader, tenantContext);
            if (cid <= 0) return Results.BadRequest(new { error = "Empresa requerida." });
            return ToLegacyResult(await service.GetWorkerSummaryAsync(cid, employeeId, vacationPeriodId, ct));
        }).WithName("Vacation_D01114_GetNonTakenWorkerSummary");

        group.MapPost("/legacy/non-taken/save", async (
            [FromBody] SaveVacationNonTakenPayrollRequest request,
            [FromQuery] int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? companyIdHeader,
            ITenantContext tenantContext,
            IVacationNonTakenLegacyService service,
            CancellationToken ct) =>
        {
            var cid = ResolveStrictCompanyId(request.CompanyId, companyId, companyIdHeader, tenantContext);
            if (cid <= 0) return Results.BadRequest(new { error = "Empresa requerida." });
            return ToLegacyResult(await service.SaveAsync(request with { CompanyId = cid, ActorUser = ResolveAct(request.ActorUser, tenantContext) }, ct));
        }).WithName("Vacation_D01114_SaveNonTaken");

        group.MapDelete("/legacy/non-taken/{id:int}", async (
            int id,
            [FromQuery] int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? companyIdHeader,
            ITenantContext tenantContext,
            IVacationNonTakenLegacyService service,
            CancellationToken ct) =>
        {
            var cid = ResolveStrictCompanyId(0, companyId, companyIdHeader, tenantContext);
            if (cid <= 0) return Results.BadRequest(new { error = "Empresa requerida." });
            return ToLegacyResult(await service.DeleteAsync(new DeleteVacationNonTakenPayrollRequest(cid, id, ResolveAct(null, tenantContext)), ct));
        }).WithName("Vacation_D01114_DeleteNonTaken");
    }
}
