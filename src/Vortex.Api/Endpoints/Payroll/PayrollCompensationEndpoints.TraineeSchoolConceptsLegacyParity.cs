using System.Threading;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Routing;
using Vortex.Application.Dtos;
using Vortex.Application.Features.PayrollCompensation.Services;
using Vortex.Application.Tenancy;

namespace Vortex.Api.Endpoints.Payroll;

public static class PayrollCompensationEndpointsTraineeSchoolConceptsLegacyParity
{
    public static RouteGroupBuilder MapPayrollTraineeSchoolConceptsLegacyEndpoints(this RouteGroupBuilder group)
    {
        group.MapPost("/trainee-school-concepts/legacy", async (
            [FromBody] SaveTraineeSchoolPayrollConceptLegacyRequest request,
            IPayrollCompensationService service,
            CancellationToken ct) =>
        {
            var result = await service.SaveTraineeSchoolPayrollConceptLegacyAsync(request, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(new { error = result.Error });
        }).WithName("Payroll_SaveTraineeSchoolPayrollConceptLegacy");

        group.MapDelete("/trainee-school-concepts/{id:int}/legacy", async (
            int id,
            [FromQuery] int? companyId,
            [FromQuery] string? user,
            ITenantContext tenantContext,
            IPayrollCompensationService service,
            CancellationToken ct) =>
        {
            var cid = companyId ?? (tenantContext.CurrentCompanyId > 0 ? tenantContext.CurrentCompanyId : 1);
            var result = await service.DeleteTraineeSchoolPayrollConceptLegacyAsync(cid, id, user ?? "SYSTEM", ct);
            return result.IsSuccess ? Results.Ok(new { message = result.Value }) : Results.BadRequest(new { error = result.Error });
        }).WithName("Payroll_DeleteTraineeSchoolPayrollConceptLegacy");

        group.MapGet("/trainee-school-concepts/{id:int}/legacy", async (
            int id,
            [FromQuery] int? companyId,
            ITenantContext tenantContext,
            IPayrollCompensationService service,
            CancellationToken ct) =>
        {
            var cid = companyId ?? (tenantContext.CurrentCompanyId > 0 ? tenantContext.CurrentCompanyId : 1);
            var result = await service.GetTraineeSchoolPayrollConceptByIdLegacyAsync(cid, id, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(new { error = result.Error });
        }).WithName("Payroll_GetTraineeSchoolPayrollConceptByIdLegacy");

        group.MapGet("/trainee-school-concepts/legacy", async (
            [FromQuery] int? companyId,
            ITenantContext tenantContext,
            IPayrollCompensationService service,
            CancellationToken ct) =>
        {
            var cid = companyId ?? (tenantContext.CurrentCompanyId > 0 ? tenantContext.CurrentCompanyId : 1);
            var result = await service.GetTraineeSchoolPayrollConceptsLegacyAsync(cid, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(new { error = result.Error });
        }).WithName("Payroll_GetTraineeSchoolPayrollConceptsLegacy");

        return group;
    }
}
