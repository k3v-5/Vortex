using System.Threading;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Routing;
using Vortex.Application.Dtos;
using Vortex.Application.Features.ElectronicAccounting.Services;
using Vortex.Application.Tenancy;

namespace Vortex.Api.Endpoints.Accounting;

public static class ElectronicAccountingEndpointsIncomeStatementLegacyParity
{
    public static RouteGroupBuilder MapElectronicAccountingIncomeStatementLegacyEndpoints(this RouteGroupBuilder group)
    {
        // Major Categories (abcEstadoDeResultadosMayor.aspx)
        group.MapPost("/income-statement/major-categories/legacy", async (
            [FromBody] SaveIncomeStatementMajorCategoryLegacyRequest request,
            IElectronicAccountingService service,
            CancellationToken ct) =>
        {
            var result = await service.SaveIncomeStatementMajorCategoryLegacyAsync(request, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(new { error = result.Error });
        }).WithName("ElectronicAccounting_SaveIncomeStatementMajorCategoryLegacy");

        group.MapDelete("/income-statement/major-categories/{id:int}/legacy", async (
            int id,
            [FromQuery] int? companyId,
            [FromQuery] string? user,
            ITenantContext tenantContext,
            IElectronicAccountingService service,
            CancellationToken ct) =>
        {
            var cid = companyId ?? (tenantContext.CurrentCompanyId > 0 ? tenantContext.CurrentCompanyId : 1);
            var result = await service.DeleteIncomeStatementMajorCategoryLegacyAsync(cid, id, user ?? "SYSTEM", ct);
            return result.IsSuccess ? Results.Ok(new { message = result.Value }) : Results.BadRequest(new { error = result.Error });
        }).WithName("ElectronicAccounting_DeleteIncomeStatementMajorCategoryLegacy");

        group.MapGet("/income-statement/major-categories/legacy", async (
            [FromQuery] int? companyId,
            ITenantContext tenantContext,
            IElectronicAccountingService service,
            CancellationToken ct) =>
        {
            var cid = companyId ?? (tenantContext.CurrentCompanyId > 0 ? tenantContext.CurrentCompanyId : 1);
            var result = await service.GetIncomeStatementMajorCategoriesLegacyAsync(cid, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(new { error = result.Error });
        }).WithName("ElectronicAccounting_GetIncomeStatementMajorCategoriesLegacy");

        // Layout Configurations (abcEstadoResultados.aspx)
        group.MapPost("/income-statement/configurations/legacy", async (
            [FromBody] SaveIncomeStatementLayoutConfigurationLegacyRequest request,
            IElectronicAccountingService service,
            CancellationToken ct) =>
        {
            var result = await service.SaveIncomeStatementLayoutConfigurationLegacyAsync(request, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(new { error = result.Error });
        }).WithName("ElectronicAccounting_SaveIncomeStatementLayoutConfigurationLegacy");

        group.MapDelete("/income-statement/configurations/{id:int}/legacy", async (
            int id,
            [FromQuery] int? companyId,
            [FromQuery] string? user,
            ITenantContext tenantContext,
            IElectronicAccountingService service,
            CancellationToken ct) =>
        {
            var cid = companyId ?? (tenantContext.CurrentCompanyId > 0 ? tenantContext.CurrentCompanyId : 1);
            var result = await service.DeleteIncomeStatementLayoutConfigurationLegacyAsync(cid, id, user ?? "SYSTEM", ct);
            return result.IsSuccess ? Results.Ok(new { message = result.Value }) : Results.BadRequest(new { error = result.Error });
        }).WithName("ElectronicAccounting_DeleteIncomeStatementLayoutConfigurationLegacy");

        group.MapGet("/income-statement/configurations/legacy", async (
            [FromQuery] int? companyId,
            ITenantContext tenantContext,
            IElectronicAccountingService service,
            CancellationToken ct) =>
        {
            var cid = companyId ?? (tenantContext.CurrentCompanyId > 0 ? tenantContext.CurrentCompanyId : 1);
            var result = await service.GetIncomeStatementLayoutConfigurationsLegacyAsync(cid, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(new { error = result.Error });
        }).WithName("ElectronicAccounting_GetIncomeStatementLayoutConfigurationsLegacy");

        group.MapElectronicAccountingIncomeStatementTreeLegacyEndpoints();

        return group;
    }
}
