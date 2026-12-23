using System;
using System.Threading;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Routing;
using Vortex.Application.Features.CostAccountingAndBudget.DTOs;
using Vortex.Application.Features.CostAccountingAndBudget.Services;
using Vortex.Application.Tenancy;

namespace Vortex.Api.Endpoints.Accounting;

public static partial class CostAccountingBudgetEndpoints
{
    public static IEndpointRouteBuilder MapCostAccountingBudgetEndpoints(this IEndpointRouteBuilder app)
    {
        var costAccountingGroup = app.MapGroup("/api/v1/cost-accounting")
            .WithTags("CostAccountingAndBudget - Contabilidad de Costos, Presupuesto y Metas");

        costAccountingGroup.MapGet("/kpis", async (
            [FromQuery] int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? companyIdHeader,
            ITenantContext tenantContext, ICostAccountingAndBudgetService service,
            CancellationToken ct) =>
        {
            var cid = ResolveCompanyId(companyId, companyIdHeader, tenantContext);
            var result = await service.GetKpisAsync(cid, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(new { error = result.Error });
        }).WithName("CostAccounting_GetKpis");

        costAccountingGroup.MapGet("/cost-centers", async (
            [FromQuery] int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? companyIdHeader,
            [FromQuery] int? pageNumber,
            [FromQuery] int? pageSize,
            [FromQuery] string? status,
            ITenantContext tenantContext, ICostAccountingAndBudgetService service,
            CancellationToken ct) =>
        {
            var cid = ResolveCompanyId(companyId, companyIdHeader, tenantContext);
            var pNum = !pageNumber.HasValue || pageNumber.Value <= 0 ? 1 : pageNumber.Value;
            var pSize = !pageSize.HasValue || pageSize.Value <= 0 ? 20 : pageSize.Value;
            var result = await service.GetCostCentersAsync(cid, pNum, pSize, status, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(new { error = result.Error });
        }).WithName("CostAccounting_GetCostCenters");

        costAccountingGroup.MapGet("/cost-centers/{id:int}", async (
            int id,
            [FromQuery] int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? companyIdHeader,
            ITenantContext tenantContext, ICostAccountingAndBudgetService service,
            CancellationToken ct) =>
        {
            var cid = ResolveCompanyId(companyId, companyIdHeader, tenantContext);
            var result = await service.GetCostCenterByIdAsync(id, cid, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.NotFound(new { error = result.Error });
        }).WithName("CostAccounting_GetCostCenterById");

        costAccountingGroup.MapPost("/cost-centers", async (
            [FromQuery] int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? companyIdHeader,
            [FromBody] CreateCostCenterRequest request,
            ITenantContext tenantContext, ICostAccountingAndBudgetService service,
            CancellationToken ct) =>
        {
            var cid = companyId ?? companyIdHeader ?? request.CompanyId;
            var req = request with { CompanyId = cid };
            var result = await service.CreateCostCenterAsync(req, "ContadorGeneral", ct);
            return result.IsSuccess ? Results.Created($"/api/v1/cost-accounting/cost-centers/{result.Value.Id}", result.Value) : Results.BadRequest(new { error = result.Error });
        }).WithName("CostAccounting_CreateCostCenter");

        costAccountingGroup.MapPut("/cost-centers/{id:int}", async (
            int id,
            [FromQuery] int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? companyIdHeader,
            [FromBody] UpdateCostCenterRequest request,
            ITenantContext tenantContext, ICostAccountingAndBudgetService service,
            CancellationToken ct) =>
        {
            var cid = companyId ?? companyIdHeader ?? request.CompanyId;
            var req = request with { Id = id, CompanyId = cid };
            var result = await service.UpdateCostCenterAsync(req, "ContadorGeneral", ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(new { error = result.Error });
        }).WithName("CostAccounting_UpdateCostCenter");

        costAccountingGroup.MapGet("/annual-budgets", async (
            [FromQuery] int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? companyIdHeader,
            [FromQuery] int? fiscalYear,
            [FromQuery] int? pageNumber,
            [FromQuery] int? pageSize,
            ITenantContext tenantContext, ICostAccountingAndBudgetService service,
            CancellationToken ct) =>
        {
            var cid = ResolveCompanyId(companyId, companyIdHeader, tenantContext);
            var pNum = !pageNumber.HasValue || pageNumber.Value <= 0 ? 1 : pageNumber.Value;
            var pSize = !pageSize.HasValue || pageSize.Value <= 0 ? 20 : pageSize.Value;
            var result = await service.GetAnnualBudgetsAsync(cid, fiscalYear, pNum, pSize, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(new { error = result.Error });
        }).WithName("CostAccounting_GetAnnualBudgets");

        costAccountingGroup.MapPost("/annual-budgets", async (
            [FromQuery] int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? companyIdHeader,
            [FromBody] CreateAnnualBudgetRequest request,
            ITenantContext tenantContext, ICostAccountingAndBudgetService service,
            CancellationToken ct) =>
        {
            var cid = companyId ?? companyIdHeader ?? request.CompanyId;
            var req = request with { CompanyId = cid };
            var result = await service.CreateAnnualBudgetAsync(req, "DirectorFinanzas", ct);
            return result.IsSuccess ? Results.Created($"/api/v1/cost-accounting/annual-budgets/{result.Value.Id}", result.Value) : Results.BadRequest(new { error = result.Error });
        }).WithName("CostAccounting_CreateAnnualBudget");

        costAccountingGroup.MapPost("/annual-budgets/{id:int}/execution", async (
            int id,
            [FromQuery] int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? companyIdHeader,
            [FromBody] decimal executedAmount,
            ITenantContext tenantContext, ICostAccountingAndBudgetService service,
            CancellationToken ct) =>
        {
            var cid = ResolveCompanyId(companyId, companyIdHeader, tenantContext);
            var result = await service.CreateBudgetExecutionAsync(id, executedAmount, cid, "Tesorero", ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(new { error = result.Error });
        }).WithName("CostAccounting_RecordBudgetExecution");

        costAccountingGroup.MapGet("/budget-goals", async (
            [FromQuery] int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? companyIdHeader,
            [FromQuery] int? fiscalYear,
            [FromQuery] int? pageNumber,
            [FromQuery] int? pageSize,
            ITenantContext tenantContext, ICostAccountingAndBudgetService service,
            CancellationToken ct) =>
        {
            var cid = ResolveCompanyId(companyId, companyIdHeader, tenantContext);
            var pNum = !pageNumber.HasValue || pageNumber.Value <= 0 ? 1 : pageNumber.Value;
            var pSize = !pageSize.HasValue || pageSize.Value <= 0 ? 20 : pageSize.Value;
            var result = await service.GetBudgetGoalsAsync(cid, fiscalYear, pNum, pSize, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(new { error = result.Error });
        }).WithName("CostAccounting_GetBudgetGoals");

        costAccountingGroup.MapPost("/budget-goals", async (
            [FromQuery] int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? companyIdHeader,
            [FromBody] CreateBudgetGoalRequest request,
            ITenantContext tenantContext, ICostAccountingAndBudgetService service,
            CancellationToken ct) =>
        {
            var cid = companyId ?? companyIdHeader ?? request.CompanyId;
            var req = request with { CompanyId = cid };
            var result = await service.CreateBudgetGoalAsync(req, "DirectorOperaciones", ct);
            return result.IsSuccess ? Results.Created($"/api/v1/cost-accounting/budget-goals/{result.Value.Id}", result.Value) : Results.BadRequest(new { error = result.Error });
        }).WithName("CostAccounting_CreateBudgetGoal");

        costAccountingGroup.MapGet("/financial-ratios", async (
            [FromQuery] int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? companyIdHeader,
            [FromQuery] string? fiscalPeriod,
            [FromQuery] int? pageNumber,
            [FromQuery] int? pageSize,
            ITenantContext tenantContext, ICostAccountingAndBudgetService service,
            CancellationToken ct) =>
        {
            var cid = ResolveCompanyId(companyId, companyIdHeader, tenantContext);
            var pNum = !pageNumber.HasValue || pageNumber.Value <= 0 ? 1 : pageNumber.Value;
            var pSize = !pageSize.HasValue || pageSize.Value <= 0 ? 20 : pageSize.Value;
            var result = await service.GetFinancialRatiosAsync(cid, fiscalPeriod, pNum, pSize, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(new { error = result.Error });
        }).WithName("CostAccounting_GetFinancialRatios");

        costAccountingGroup.MapPost("/financial-ratios/calculate", async (
            [FromQuery] int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? companyIdHeader,
            [FromBody] CalculateFinancialRatiosRequest request,
            ITenantContext tenantContext, ICostAccountingAndBudgetService service,
            CancellationToken ct) =>
        {
            var cid = companyId ?? companyIdHeader ?? request.CompanyId;
            var req = request with { CompanyId = cid };
            var result = await service.CalculateFinancialRatiosAsync(req, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(new { error = result.Error });
        }).WithName("CostAccounting_CalculateFinancialRatios");

        costAccountingGroup.MapGet("/cash-flow-forecasts", async (
            [FromQuery] int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? companyIdHeader,
            [FromQuery] string? forecastType,
            [FromQuery] int? pageNumber,
            [FromQuery] int? pageSize,
            ITenantContext tenantContext, ICostAccountingAndBudgetService service,
            CancellationToken ct) =>
        {
            var cid = ResolveCompanyId(companyId, companyIdHeader, tenantContext);
            var pNum = !pageNumber.HasValue || pageNumber.Value <= 0 ? 1 : pageNumber.Value;
            var pSize = !pageSize.HasValue || pageSize.Value <= 0 ? 20 : pageSize.Value;
            var result = await service.GetCashFlowForecastsAsync(cid, forecastType, pNum, pSize, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(new { error = result.Error });
        }).WithName("CostAccounting_GetCashFlowForecasts");

        costAccountingGroup.MapPost("/cash-flow-forecasts", async (
            [FromQuery] int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? companyIdHeader,
            [FromBody] CreateCashFlowForecastRequest request,
            ITenantContext tenantContext, ICostAccountingAndBudgetService service,
            CancellationToken ct) =>
        {
            var cid = companyId ?? companyIdHeader ?? request.CompanyId;
            var req = request with { CompanyId = cid };
            var result = await service.CreateCashFlowForecastAsync(req, "CoordinadorTesoreria", ct);
            return result.IsSuccess ? Results.Created($"/api/v1/cost-accounting/cash-flow-forecasts/{result.Value.Id}", result.Value) : Results.BadRequest(new { error = result.Error });
        }).WithName("CostAccounting_CreateCashFlowForecast");

        costAccountingGroup.MapPost("/cash-flow-forecasts/{id:int}/reconcile", async (
            int id,
            [FromQuery] int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? companyIdHeader,
            [FromBody] ReconcileCashFlowForecastRequest request,
            ITenantContext tenantContext, ICostAccountingAndBudgetService service,
            CancellationToken ct) =>
        {
            var cid = companyId ?? companyIdHeader ?? request.CompanyId;
            var req = request with { ForecastId = id, CompanyId = cid };
            var result = await service.ReconcileCashFlowForecastAsync(req, "AuditorFinanciero", ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(new { error = result.Error });
        }).WithName("CostAccounting_ReconcileCashFlowForecast");

        costAccountingGroup.MapGet("/tax-fuel-ieps", async (
            [FromQuery] int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? companyIdHeader,
            [FromQuery] int? pageNumber,
            [FromQuery] int? pageSize,
            ITenantContext tenantContext, ICostAccountingAndBudgetService service,
            CancellationToken ct) =>
        {
            var cid = ResolveCompanyId(companyId, companyIdHeader, tenantContext);
            var pNum = !pageNumber.HasValue || pageNumber.Value <= 0 ? 1 : pageNumber.Value;
            var pSize = !pageSize.HasValue || pageSize.Value <= 0 ? 20 : pageSize.Value;
            var result = await service.GetTaxFuelIepsParametersAsync(cid, pNum, pSize, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(new { error = result.Error });
        }).WithName("CostAccounting_GetTaxFuelIeps");

        costAccountingGroup.MapPost("/tax-fuel-ieps", async (
            [FromQuery] int? companyId,
            [FromHeader(Name = "X-Company-Id")] int? companyIdHeader,
            [FromBody] CreateTaxFuelIepsCostParameterRequest request,
            ITenantContext tenantContext, ICostAccountingAndBudgetService service,
            CancellationToken ct) =>
        {
            var cid = companyId ?? companyIdHeader ?? request.CompanyId;
            var req = request with { CompanyId = cid };
            var result = await service.CreateTaxFuelIepsParameterAsync(req, "EspecialistaFiscal", ct);
            return result.IsSuccess ? Results.Created($"/api/v1/cost-accounting/tax-fuel-ieps/{result.Value.Id}", result.Value) : Results.BadRequest(new { error = result.Error });
        }).WithName("CostAccounting_CreateTaxFuelIeps");

        MapCostCentersLegacyParity(costAccountingGroup);
        MapTaxFuelIepsParityEndpoints(costAccountingGroup);
        MapAnnualBudgetsAndGoalsLegacyParity(costAccountingGroup);

        return app;
    }

    private static int ResolveCompanyId(int? companyId, int? companyIdHeader, ITenantContext ctx) =>
        companyId ?? companyIdHeader ?? (ctx.CurrentCompanyId > 0 ? ctx.CurrentCompanyId : 1);
}
