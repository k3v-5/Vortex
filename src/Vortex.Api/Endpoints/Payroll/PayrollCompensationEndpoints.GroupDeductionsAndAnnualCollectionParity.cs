using System.Threading;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Routing;
using Vortex.Application.Features.PayrollCompensation.DTOs;
using Vortex.Application.Features.PayrollCompensation.Services;
using Vortex.Application.Tenancy;

namespace Vortex.Api.Endpoints.Payroll;

public static partial class PayrollCompensationEndpoints
{
    public static RouteGroupBuilder MapPayrollGroupDeductionsAndAnnualCollectionParity(this RouteGroupBuilder group)
    {
        // Deductions by Group (abcDeduccionesPorGrupo.aspx)
        group.MapGet("/legacy/group-deductions", async (
            [FromQuery] int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? companyIdHeader,
            [FromQuery] int? groupId,
            ITenantContext tenantContext,
            IPayrollCompensationService service,
            CancellationToken ct) =>
        {
            var cid = ResolveCompanyId(companyId, companyIdHeader, tenantContext);
            var list = await service.GetDeductionsByGroupAsync(cid, groupId, ct);
            return Results.Ok(list);
        }).WithName("PayrollCompensation_GetDeductionsByGroup");

        group.MapPost("/legacy/group-deductions", async (
            [FromBody] SaveDeductionByGroupRequest request,
            IPayrollCompensationService service,
            CancellationToken ct) =>
        {
            var result = await service.SaveDeductionByGroupAsync(request, ct);
            return result.IsSuccess
                ? Results.Ok(result.Value)
                : Results.BadRequest(new { error = result.Error });
        }).WithName("PayrollCompensation_SaveDeductionByGroup");

        group.MapDelete("/legacy/group-deductions/{id:int}", async (
            int id,
            [FromQuery] int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? companyIdHeader,
            [FromQuery] string? user,
            ITenantContext tenantContext,
            IPayrollCompensationService service,
            CancellationToken ct) =>
        {
            var cid = ResolveCompanyId(companyId, companyIdHeader, tenantContext);
            var result = await service.DeleteDeductionByGroupAsync(id, cid, user ?? "SYSTEM", ct);
            return result.IsSuccess
                ? Results.Ok(new { message = result.Value })
                : Results.BadRequest(new { error = result.Error });
        }).WithName("PayrollCompensation_DeleteDeductionByGroup");

        // Operator Deductions by Group (abcDeduccionesPorGrupoOper.aspx)
        group.MapGet("/legacy/operator-group-deductions", async (
            [FromQuery] int operatorEmployeeId,
            [FromQuery] int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? companyIdHeader,
            [FromQuery] int? groupId,
            ITenantContext tenantContext,
            IPayrollCompensationService service,
            CancellationToken ct) =>
        {
            var cid = ResolveCompanyId(companyId, companyIdHeader, tenantContext);
            var list = await service.GetOperatorDeductionsByGroupAsync(cid, operatorEmployeeId, groupId, ct);
            return Results.Ok(list);
        }).WithName("PayrollCompensation_GetOperatorDeductionsByGroup");

        group.MapPost("/legacy/operator-group-deductions", async (
            [FromBody] SaveOperatorDeductionByGroupRequest request,
            IPayrollCompensationService service,
            CancellationToken ct) =>
        {
            var result = await service.SaveOperatorDeductionByGroupAsync(request, ct);
            return result.IsSuccess
                ? Results.Ok(result.Value)
                : Results.BadRequest(new { error = result.Error });
        }).WithName("PayrollCompensation_SaveOperatorDeductionByGroup");

        group.MapDelete("/legacy/operator-group-deductions/{id:int}", async (
            int id,
            [FromQuery] int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? companyIdHeader,
            [FromQuery] string? user,
            ITenantContext tenantContext,
            IPayrollCompensationService service,
            CancellationToken ct) =>
        {
            var cid = ResolveCompanyId(companyId, companyIdHeader, tenantContext);
            var result = await service.DeleteOperatorDeductionByGroupAsync(id, cid, user ?? "SYSTEM", ct);
            return result.IsSuccess
                ? Results.Ok(new { message = result.Value })
                : Results.BadRequest(new { error = result.Error });
        }).WithName("PayrollCompensation_DeleteOperatorDeductionByGroup");

        // Annual Collection Global (abcDeduccionesRecaudacionAnual.aspx)
        group.MapGet("/legacy/annual-collections-global", async (
            [FromQuery] int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? companyIdHeader,
            ITenantContext tenantContext,
            IPayrollCompensationService service,
            CancellationToken ct) =>
        {
            var cid = ResolveCompanyId(companyId, companyIdHeader, tenantContext);
            var list = await service.GetAnnualCollectionsGlobalAsync(cid, ct);
            return Results.Ok(list);
        }).WithName("PayrollCompensation_GetAnnualCollectionsGlobal");

        group.MapPost("/legacy/annual-collections-global", async (
            [FromBody] SaveAnnualCollectionGlobalRequest request,
            IPayrollCompensationService service,
            CancellationToken ct) =>
        {
            var result = await service.SaveAnnualCollectionGlobalAsync(request, ct);
            return result.IsSuccess
                ? Results.Ok(result.Value)
                : Results.BadRequest(new { error = result.Error });
        }).WithName("PayrollCompensation_SaveAnnualCollectionGlobal");

        group.MapDelete("/legacy/annual-collections-global/{id:int}", async (
            int id,
            [FromQuery] int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? companyIdHeader,
            [FromQuery] string? user,
            ITenantContext tenantContext,
            IPayrollCompensationService service,
            CancellationToken ct) =>
        {
            var cid = ResolveCompanyId(companyId, companyIdHeader, tenantContext);
            var result = await service.DeleteAnnualCollectionGlobalAsync(id, cid, user ?? "SYSTEM", ct);
            return result.IsSuccess
                ? Results.Ok(new { message = result.Value })
                : Results.BadRequest(new { error = result.Error });
        }).WithName("PayrollCompensation_DeleteAnnualCollectionGlobal");

        // Annual Collection Operator (abcDeduccionesRecaudacionAnualOper.aspx)
        group.MapGet("/legacy/annual-collections-operator", async (
            [FromQuery] int operatorEmployeeId,
            [FromQuery] int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? companyIdHeader,
            ITenantContext tenantContext,
            IPayrollCompensationService service,
            CancellationToken ct) =>
        {
            var cid = ResolveCompanyId(companyId, companyIdHeader, tenantContext);
            var list = await service.GetAnnualCollectionsOperatorAsync(cid, operatorEmployeeId, ct);
            return Results.Ok(list);
        }).WithName("PayrollCompensation_GetAnnualCollectionsOperator");

        group.MapPost("/legacy/annual-collections-operator", async (
            [FromBody] SaveAnnualCollectionOperatorRequest request,
            IPayrollCompensationService service,
            CancellationToken ct) =>
        {
            var result = await service.SaveAnnualCollectionOperatorAsync(request, ct);
            return result.IsSuccess
                ? Results.Ok(result.Value)
                : Results.BadRequest(new { error = result.Error });
        }).WithName("PayrollCompensation_SaveAnnualCollectionOperator");

        group.MapDelete("/legacy/annual-collections-operator/{id:int}", async (
            int id,
            [FromQuery] int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? companyIdHeader,
            [FromQuery] string? user,
            ITenantContext tenantContext,
            IPayrollCompensationService service,
            CancellationToken ct) =>
        {
            var cid = ResolveCompanyId(companyId, companyIdHeader, tenantContext);
            var result = await service.DeleteAnnualCollectionOperatorAsync(id, cid, user ?? "SYSTEM", ct);
            return result.IsSuccess
                ? Results.Ok(new { message = result.Value })
                : Results.BadRequest(new { error = result.Error });
        }).WithName("PayrollCompensation_DeleteAnnualCollectionOperator");

        return group;
    }
}
