using System.Security.Claims;
using Microsoft.AspNetCore.Mvc;
using Vortex.Application.Dtos;
using Vortex.Application.Features.PayrollCompensation.Services;
using Vortex.Application.Tenancy;

namespace Vortex.Api.Endpoints.Payroll;

public static partial class PayrollCompensationEndpoints
{
    private static void MapMinimumWageV2LegacyParity(RouteGroupBuilder group)
    {
        group.MapGet("/legacy/minimum-wages-v2/risk-classes", async (
            [FromQuery] int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? companyIdHeader,
            ITenantContext tenantContext,
            IPayrollCompensationService service,
            CancellationToken ct) =>
        {
            var cid = ResolveStrictCompanyIdMinWageV2(companyId, companyIdHeader, tenantContext);
            if (cid <= 0)
                return Results.BadRequest(new { error = "Empresa requerida." });

            var result = await service.ListWorkRiskClassesLegacyAsync(cid, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(new { error = result.Error });
        }).WithName("PayrollCompensation_ListWorkRiskClassesLegacy");

        group.MapGet("/legacy/minimum-wages-v2", async (
            [FromQuery] int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? companyIdHeader,
            ITenantContext tenantContext,
            IPayrollCompensationService service,
            CancellationToken ct) =>
        {
            var cid = ResolveStrictCompanyIdMinWageV2(companyId, companyIdHeader, tenantContext);
            if (cid <= 0)
                return Results.BadRequest(new { error = "Empresa requerida." });

            var result = await service.ListMinimumWagesV2LegacyAsync(cid, null, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(new { error = result.Error });
        }).WithName("PayrollCompensation_ListMinimumWagesV2Legacy");

        group.MapGet("/legacy/minimum-wages-v2/{id:int}", async (
            int id,
            [FromQuery] int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? companyIdHeader,
            ITenantContext tenantContext,
            IPayrollCompensationService service,
            CancellationToken ct) =>
        {
            var cid = ResolveStrictCompanyIdMinWageV2(companyId, companyIdHeader, tenantContext);
            if (cid <= 0)
                return Results.BadRequest(new { error = "Empresa requerida." });

            var result = await service.ListMinimumWagesV2LegacyAsync(cid, id, ct);
            if (!result.IsSuccess)
                return Results.BadRequest(new { error = result.Error });

            var item = result.Value?.FirstOrDefault();
            return item is not null ? Results.Ok(item) : Results.NotFound(new { error = $"Salario minimo V2 #{id} no encontrado." });
        }).WithName("PayrollCompensation_GetMinimumWageV2ByIdLegacy");

        group.MapPost("/legacy/minimum-wages-v2", async (
            [FromBody] SaveMinimumWageV2LegacyRequest request,
            [FromQuery] int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? companyIdHeader,
            ITenantContext tenantContext,
            IPayrollCompensationService service,
            ClaimsPrincipal user,
            CancellationToken ct) =>
        {
            var cid = ResolveStrictCompanyIdMinWageV2(companyId, companyIdHeader, tenantContext);
            if (cid <= 0)
                return Results.BadRequest(new { error = "Empresa requerida." });

            var currentUser = user.Identity?.Name ?? "SYSTEM";
            var result = await service.SaveMinimumWageV2LegacyAsync(cid, request, currentUser, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(new { error = result.Error });
        }).WithName("PayrollCompensation_SaveMinimumWageV2Legacy");

        group.MapDelete("/legacy/minimum-wages-v2/{id:int}", async (
            int id,
            [FromQuery] int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? companyIdHeader,
            ITenantContext tenantContext,
            IPayrollCompensationService service,
            ClaimsPrincipal user,
            CancellationToken ct) =>
        {
            var cid = ResolveStrictCompanyIdMinWageV2(companyId, companyIdHeader, tenantContext);
            if (cid <= 0)
                return Results.BadRequest(new { error = "Empresa requerida." });

            var currentUser = user.Identity?.Name ?? "SYSTEM";
            var result = await service.DeleteMinimumWageV2LegacyAsync(cid, id, currentUser, ct);
            return result.IsSuccess ? Results.Ok(new { message = result.Value }) : Results.BadRequest(new { error = result.Error });
        }).WithName("PayrollCompensation_DeleteMinimumWageV2Legacy");
    }

    private static int ResolveStrictCompanyIdMinWageV2(int? companyId, int? companyIdHeader, ITenantContext ctx) =>
        companyId.HasValue ? companyId.Value :
        companyIdHeader.HasValue ? companyIdHeader.Value :
        ctx.CurrentCompanyId > 0 ? ctx.CurrentCompanyId : 0;
}
