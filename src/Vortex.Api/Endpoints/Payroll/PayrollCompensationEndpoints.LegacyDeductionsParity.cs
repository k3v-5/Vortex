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
    public static RouteGroupBuilder MapPayrollCompensationLegacyDeductionsParity(this RouteGroupBuilder group)
    {
        // Deductions Catalog (abcDeducciones.aspx)
        group.MapGet("/legacy/deductions", async (
            [FromQuery] int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? companyIdHeader,
            [FromQuery] int? page,
            [FromQuery] int? pageSize,
            [FromQuery] string? filter,
            ITenantContext tenantContext,
            IPayrollCompensationService service,
            CancellationToken ct) =>
        {
            var cid = ResolveCompanyId(companyId, companyIdHeader, tenantContext);
            var result = await service.GetLegacyDeductionsPagedAsync(cid, page ?? 1, pageSize ?? 20, filter, ct);
            return Results.Ok(result);
        }).WithName("PayrollCompensation_GetLegacyDeductionsPaged");

        group.MapGet("/legacy/deductions/{id:int}", async (
            int id,
            [FromQuery] int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? companyIdHeader,
            ITenantContext tenantContext,
            IPayrollCompensationService service,
            CancellationToken ct) =>
        {
            var cid = ResolveCompanyId(companyId, companyIdHeader, tenantContext);
            var result = await service.GetLegacyDeductionByIdAsync(id, cid, ct);
            return result.IsSuccess
                ? Results.Ok(result.Value)
                : Results.NotFound(new { error = result.Error });
        }).WithName("PayrollCompensation_GetLegacyDeductionById");

        group.MapPost("/legacy/deductions", async (
            [FromBody] SaveLegacyDeductionRequest request,
            IPayrollCompensationService service,
            CancellationToken ct) =>
        {
            var result = await service.SaveLegacyDeductionAsync(request, ct);
            return result.IsSuccess
                ? Results.Ok(result.Value)
                : Results.BadRequest(new { error = result.Error });
        }).WithName("PayrollCompensation_SaveLegacyDeduction");

        group.MapDelete("/legacy/deductions/{id:int}", async (
            int id,
            [FromQuery] int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? companyIdHeader,
            [FromQuery] string? user,
            ITenantContext tenantContext,
            IPayrollCompensationService service,
            CancellationToken ct) =>
        {
            var cid = ResolveCompanyId(companyId, companyIdHeader, tenantContext);
            var result = await service.DeleteLegacyDeductionAsync(id, cid, user ?? "SYSTEM", ct);
            return result.IsSuccess
                ? Results.Ok(new { message = result.Value })
                : Results.BadRequest(new { error = result.Error });
        }).WithName("PayrollCompensation_DeleteLegacyDeduction");

        group.MapGet("/legacy/deductions/pick", async (
            [FromQuery] string? filter,
            [FromQuery] int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? companyIdHeader,
            [FromQuery] int? page,
            [FromQuery] int? pageSize,
            ITenantContext tenantContext,
            IPayrollCompensationService service,
            CancellationToken ct) =>
        {
            var cid = ResolveCompanyId(companyId, companyIdHeader, tenantContext);
            var result = await service.PickLegacyDeductionsAsync(filter, cid, page ?? 1, pageSize ?? 20, ct);
            return Results.Ok(result);
        }).WithName("PayrollCompensation_PickLegacyDeductions");

        // Deduction Groups (abcDeduccionesGrupo.aspx)
        group.MapGet("/legacy/deduction-groups", async (
            [FromQuery] int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? companyIdHeader,
            [FromQuery] int? page,
            [FromQuery] int? pageSize,
            [FromQuery] string? filter,
            ITenantContext tenantContext,
            IPayrollCompensationService service,
            CancellationToken ct) =>
        {
            var cid = ResolveCompanyId(companyId, companyIdHeader, tenantContext);
            var result = await service.GetDeductionGroupsPagedAsync(cid, page ?? 1, pageSize ?? 20, filter, ct);
            return Results.Ok(result);
        }).WithName("PayrollCompensation_GetDeductionGroupsPaged");

        group.MapPost("/legacy/deduction-groups", async (
            [FromBody] SaveDeductionGroupRequest request,
            IPayrollCompensationService service,
            CancellationToken ct) =>
        {
            var result = await service.SaveDeductionGroupAsync(request, ct);
            return result.IsSuccess
                ? Results.Ok(result.Value)
                : Results.BadRequest(new { error = result.Error });
        }).WithName("PayrollCompensation_SaveDeductionGroup");

        group.MapDelete("/legacy/deduction-groups/{id:int}", async (
            int id,
            [FromQuery] int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? companyIdHeader,
            [FromQuery] string? user,
            ITenantContext tenantContext,
            IPayrollCompensationService service,
            CancellationToken ct) =>
        {
            var cid = ResolveCompanyId(companyId, companyIdHeader, tenantContext);
            var result = await service.DeleteDeductionGroupAsync(id, cid, user ?? "SYSTEM", ct);
            return result.IsSuccess
                ? Results.Ok(new { message = result.Value })
                : Results.BadRequest(new { error = result.Error });
        }).WithName("PayrollCompensation_DeleteDeductionGroup");

        group.MapGet("/legacy/deduction-groups/pick", async (
            [FromQuery] string? filter,
            [FromQuery] int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? companyIdHeader,
            [FromQuery] int? page,
            [FromQuery] int? pageSize,
            ITenantContext tenantContext,
            IPayrollCompensationService service,
            CancellationToken ct) =>
        {
            var cid = ResolveCompanyId(companyId, companyIdHeader, tenantContext);
            var result = await service.PickDeductionGroupsAsync(filter, cid, page ?? 1, pageSize ?? 20, ct);
            return Results.Ok(result);
        }).WithName("PayrollCompensation_PickDeductionGroups");

        group.MapGet("/legacy/deduction-groups/catalog", async (
            [FromQuery] int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? companyIdHeader,
            ITenantContext tenantContext,
            IPayrollCompensationService service,
            CancellationToken ct) =>
        {
            var cid = ResolveCompanyId(companyId, companyIdHeader, tenantContext);
            var list = await service.GetDeductionGroupsCatalogAsync(cid, ct);
            return Results.Ok(list);
        }).WithName("PayrollCompensation_GetDeductionGroupsCatalog");

        // Group Percentages (abcDeduccionesPorcentajeGrupo.aspx)
        group.MapGet("/legacy/group-percentages", async (
            [FromQuery] int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? companyIdHeader,
            [FromQuery] int? groupId,
            ITenantContext tenantContext,
            IPayrollCompensationService service,
            CancellationToken ct) =>
        {
            var cid = ResolveCompanyId(companyId, companyIdHeader, tenantContext);
            var list = await service.GetGroupPercentagesAsync(cid, groupId, ct);
            return Results.Ok(list);
        }).WithName("PayrollCompensation_GetGroupPercentages");

        group.MapPost("/legacy/group-percentages", async (
            [FromBody] SaveGroupPercentageRequest request,
            IPayrollCompensationService service,
            CancellationToken ct) =>
        {
            var result = await service.SaveGroupPercentageAsync(request, ct);
            return result.IsSuccess
                ? Results.Ok(result.Value)
                : Results.BadRequest(new { error = result.Error });
        }).WithName("PayrollCompensation_SaveGroupPercentage");

        group.MapDelete("/legacy/group-percentages/{id:int}", async (
            int id,
            [FromQuery] int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? companyIdHeader,
            [FromQuery] string? user,
            ITenantContext tenantContext,
            IPayrollCompensationService service,
            CancellationToken ct) =>
        {
            var cid = ResolveCompanyId(companyId, companyIdHeader, tenantContext);
            var result = await service.DeleteGroupPercentageAsync(id, cid, user ?? "SYSTEM", ct);
            return result.IsSuccess
                ? Results.Ok(new { message = result.Value })
                : Results.BadRequest(new { error = result.Error });
        }).WithName("PayrollCompensation_DeleteGroupPercentage");

        // Operator Group Percentages (abcDeduccionesPorcentajeGrupoOper.aspx)
        group.MapGet("/legacy/operator-group-percentages", async (
            [FromQuery] int operatorEmployeeId,
            [FromQuery] int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? companyIdHeader,
            ITenantContext tenantContext,
            IPayrollCompensationService service,
            CancellationToken ct) =>
        {
            var cid = ResolveCompanyId(companyId, companyIdHeader, tenantContext);
            var list = await service.GetOperatorGroupPercentagesAsync(cid, operatorEmployeeId, ct);
            return Results.Ok(list);
        }).WithName("PayrollCompensation_GetOperatorGroupPercentages");

        group.MapPost("/legacy/operator-group-percentages", async (
            [FromBody] SaveOperatorGroupPercentageRequest request,
            IPayrollCompensationService service,
            CancellationToken ct) =>
        {
            var result = await service.SaveOperatorGroupPercentageAsync(request, ct);
            return result.IsSuccess
                ? Results.Ok(result.Value)
                : Results.BadRequest(new { error = result.Error });
        }).WithName("PayrollCompensation_SaveOperatorGroupPercentage");

        group.MapDelete("/legacy/operator-group-percentages/{id:int}", async (
            int id,
            [FromQuery] int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? companyIdHeader,
            [FromQuery] string? user,
            ITenantContext tenantContext,
            IPayrollCompensationService service,
            CancellationToken ct) =>
        {
            var cid = ResolveCompanyId(companyId, companyIdHeader, tenantContext);
            var result = await service.DeleteOperatorGroupPercentageAsync(id, cid, user ?? "SYSTEM", ct);
            return result.IsSuccess
                ? Results.Ok(new { message = result.Value })
                : Results.BadRequest(new { error = result.Error });
        }).WithName("PayrollCompensation_DeleteOperatorGroupPercentage");

        return group;
    }
}
