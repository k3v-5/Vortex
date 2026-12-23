using System.Threading;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Routing;
using Vortex.Application.Dtos;
using Vortex.Application.Interfaces;
using Vortex.Application.Tenancy;

namespace Vortex.Api.Endpoints.Settlement;

public static class DriverSettlementPayrollEndpointsGastosLiquidacionesParity
{
    public static void MapGastosLiquidacionesLegacyParity(RouteGroupBuilder driverSettlementPayrollGroup)
    {
        driverSettlementPayrollGroup.MapGet("/expense-concepts/legacy", async (
            [FromQuery] int? companyId,
            [FromQuery] string? filter,
            [FromHeader(Name = "X-Company-Id")] int? companyIdHeader,
            ITenantContext tenantContext,
            IDriverSettlementPayrollService service,
            CancellationToken ct) =>
        {
            var cid = ResolveCompanyId(companyId, companyIdHeader, tenantContext);
            if (cid <= 0) return Results.BadRequest(new { error = "Empresa requerida." });
            var result = await service.GetSettlementExpenseConceptsLegacyAsync(cid, filter, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(new { error = result.Error });
        }).WithName("DriverSettlement_GetExpenseConceptsLegacy");

        driverSettlementPayrollGroup.MapPost("/expense-concepts/legacy", async (
            [FromBody] SaveSettlementExpenseConceptLegacyRequest request,
            [FromHeader(Name = "X-Company-Id")] int? companyIdHeader,
            ITenantContext tenantContext,
            IDriverSettlementPayrollService service,
            CancellationToken ct) =>
        {
            var cid = request.CompanyId > 0 ? request.CompanyId : ResolveCompanyId(null, companyIdHeader, tenantContext);
            if (cid <= 0) return Results.BadRequest(new { error = "Empresa requerida." });
            var result = await service.SaveSettlementExpenseConceptLegacyAsync(request with { CompanyId = cid }, ct);
            return result.IsSuccess
                ? Results.Ok(new { message = result.Value.Message, data = result.Value.Data })
                : Results.BadRequest(new { error = result.Error });
        }).WithName("DriverSettlement_SaveExpenseConceptLegacy");

        driverSettlementPayrollGroup.MapDelete("/expense-concepts/legacy/{id:int}", async (
            int id,
            [FromQuery] int? companyId,
            [FromQuery] string? user,
            [FromHeader(Name = "X-Company-Id")] int? companyIdHeader,
            ITenantContext tenantContext,
            IDriverSettlementPayrollService service,
            CancellationToken ct) =>
        {
            var cid = ResolveCompanyId(companyId, companyIdHeader, tenantContext);
            if (cid <= 0) return Results.BadRequest(new { error = "Empresa requerida." });
            var result = await service.DeleteSettlementExpenseConceptLegacyAsync(cid, id, user ?? "SYSTEM", ct);
            return result.IsSuccess ? Results.Ok(new { message = result.Value }) : Results.BadRequest(new { error = result.Error });
        }).WithName("DriverSettlement_DeleteExpenseConceptLegacy");

        driverSettlementPayrollGroup.MapGet("/expense-concepts/legacy/v9", async (
            [FromQuery] int? companyId,
            [FromQuery] string? filter,
            [FromHeader(Name = "X-Company-Id")] int? companyIdHeader,
            ITenantContext tenantContext,
            IDriverSettlementPayrollService service,
            CancellationToken ct) =>
        {
            var cid = ResolveCompanyId(companyId, companyIdHeader, tenantContext);
            if (cid <= 0) return Results.BadRequest(new { error = "Empresa requerida." });
            var result = await service.GetSettlementExpenseConceptsV9LegacyAsync(cid, filter, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(new { error = result.Error });
        }).WithName("DriverSettlement_GetExpenseConceptsV9Legacy");

        driverSettlementPayrollGroup.MapPost("/expense-concepts/legacy/v9", async (
            [FromBody] SaveSettlementExpenseConceptV9LegacyRequest request,
            [FromHeader(Name = "X-Company-Id")] int? companyIdHeader,
            ITenantContext tenantContext,
            IDriverSettlementPayrollService service,
            CancellationToken ct) =>
        {
            var cid = request.CompanyId > 0 ? request.CompanyId : ResolveCompanyId(null, companyIdHeader, tenantContext);
            if (cid <= 0) return Results.BadRequest(new { error = "Empresa requerida." });
            var result = await service.SaveSettlementExpenseConceptV9LegacyAsync(request with { CompanyId = cid }, ct);
            return result.IsSuccess
                ? Results.Ok(new { message = result.Value.Message, data = result.Value.Data })
                : Results.BadRequest(new { error = result.Error });
        }).WithName("DriverSettlement_SaveExpenseConceptV9Legacy");

        driverSettlementPayrollGroup.MapDelete("/expense-concepts/legacy/v9/{id:int}", async (
            int id,
            [FromQuery] int? companyId,
            [FromQuery] string? user,
            [FromHeader(Name = "X-Company-Id")] int? companyIdHeader,
            ITenantContext tenantContext,
            IDriverSettlementPayrollService service,
            CancellationToken ct) =>
        {
            var cid = ResolveCompanyId(companyId, companyIdHeader, tenantContext);
            if (cid <= 0) return Results.BadRequest(new { error = "Empresa requerida." });
            var result = await service.DeleteSettlementExpenseConceptWithLockLegacyAsync(cid, id, user ?? "SYSTEM", ct);
            return result.IsSuccess ? Results.Ok(new { message = result.Value }) : Results.BadRequest(new { error = result.Error });
        }).WithName("DriverSettlement_DeleteExpenseConceptV9Legacy");

        driverSettlementPayrollGroup.MapGet("/expense-concepts/legacy/{id:int}/rules", async (
            int id,
            [FromQuery] int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? companyIdHeader,
            ITenantContext tenantContext,
            IDriverSettlementPayrollService service,
            CancellationToken ct) =>
        {
            var cid = ResolveCompanyId(companyId, companyIdHeader, tenantContext);
            if (cid <= 0) return Results.BadRequest(new { error = "Empresa requerida." });
            var result = await service.GetSettlementConceptRulesLegacyAsync(cid, id, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(new { error = result.Error });
        }).WithName("DriverSettlement_GetExpenseConceptRulesLegacy");

        driverSettlementPayrollGroup.MapPost("/expense-concepts/legacy/rules", async (
            [FromBody] SaveSettlementConceptRuleLegacyRequest request,
            [FromHeader(Name = "X-Company-Id")] int? companyIdHeader,
            ITenantContext tenantContext,
            IDriverSettlementPayrollService service,
            CancellationToken ct) =>
        {
            var cid = request.CompanyId > 0 ? request.CompanyId : ResolveCompanyId(null, companyIdHeader, tenantContext);
            if (cid <= 0) return Results.BadRequest(new { error = "Empresa requerida." });
            var result = await service.SaveSettlementConceptRuleLegacyAsync(request with { CompanyId = cid }, ct);
            return result.IsSuccess ? Results.Ok(new { message = result.Value }) : Results.BadRequest(new { error = result.Error });
        }).WithName("DriverSettlement_SaveExpenseConceptRuleLegacy");

        driverSettlementPayrollGroup.MapGet("/bonus-benefit-rules/legacy", async (
            [FromQuery] int? companyId,
            [FromQuery] int? workerEmployeeId,
            [FromQuery] int? salaryTabulatorCatalogId,
            [FromHeader(Name = "X-Company-Id")] int? companyIdHeader,
            ITenantContext tenantContext,
            IDriverSettlementPayrollService service,
            CancellationToken ct) =>
        {
            var cid = ResolveCompanyId(companyId, companyIdHeader, tenantContext);
            if (cid <= 0) return Results.BadRequest(new { error = "Empresa requerida." });
            var result = await service.ListSettlementBonusBenefitRulesLegacyAsync(cid, workerEmployeeId, salaryTabulatorCatalogId, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(new { error = result.Error });
        }).WithName("DriverSettlement_ListBonusBenefitRulesLegacy");

        driverSettlementPayrollGroup.MapPost("/bonus-benefit-rules/legacy", async (
            [FromBody] SaveSettlementBonusBenefitRuleLegacyRequest request,
            [FromHeader(Name = "X-Company-Id")] int? companyIdHeader,
            ITenantContext tenantContext,
            IDriverSettlementPayrollService service,
            CancellationToken ct) =>
        {
            var cid = request.CompanyId > 0 ? request.CompanyId : ResolveCompanyId(null, companyIdHeader, tenantContext);
            if (cid <= 0) return Results.BadRequest(new { error = "Empresa requerida." });
            var result = await service.SaveSettlementBonusBenefitRuleLegacyAsync(request with { CompanyId = cid }, ct);
            return result.IsSuccess ? Results.Ok(new { message = result.Value }) : Results.BadRequest(new { error = result.Error });
        }).WithName("DriverSettlement_SaveBonusBenefitRuleLegacy");

        driverSettlementPayrollGroup.MapDelete("/bonus-benefit-rules/legacy/{id:int}", async (
            int id,
            [FromQuery] int? companyId,
            [FromQuery] string? user,
            [FromHeader(Name = "X-Company-Id")] int? companyIdHeader,
            ITenantContext tenantContext,
            IDriverSettlementPayrollService service,
            CancellationToken ct) =>
        {
            var cid = ResolveCompanyId(companyId, companyIdHeader, tenantContext);
            if (cid <= 0) return Results.BadRequest(new { error = "Empresa requerida." });
            var result = await service.DeleteSettlementBonusBenefitRuleLegacyAsync(cid, id, user ?? "SYSTEM", ct);
            return result.IsSuccess ? Results.Ok(new { message = result.Value }) : Results.BadRequest(new { error = result.Error });
        }).WithName("DriverSettlement_DeleteBonusBenefitRuleLegacy");
    }

    private static int ResolveCompanyId(int? companyId, int? companyIdHeader, ITenantContext ctx) =>
        companyId is > 0 ? companyId.Value
        : companyIdHeader is > 0 ? companyIdHeader.Value
        : ctx.CurrentCompanyId > 0 ? ctx.CurrentCompanyId : 0;
}
