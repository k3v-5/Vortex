using System;
using System.Collections.Generic;
using System.Threading;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Routing;
using Vortex.Application.Features.OperatorCompensation.Dtos;
using Vortex.Application.Features.OperatorCompensation.Services;
using Vortex.Application.Tenancy;

namespace Vortex.Api.Endpoints.Payroll;

public static partial class OperatorCompensationEndpoints
{
    public static IEndpointRouteBuilder MapOperatorCompensationEndpoints(this IEndpointRouteBuilder app)
    {
        var opCompGroup = app.MapGroup("/api/v1/operator-compensation").WithTags("OperatorCompensation");

        opCompGroup.MapGet("/kpis", async (
            int? companyId,
            IOperatorCompensationService service,
            ITenantContext tenantContext,
            CancellationToken ct) =>
        {
            int effectiveCompanyId = ResolveCompanyId(companyId, tenantContext);
            var kpis = await service.GetDashboardKpisAsync(effectiveCompanyId, ct);
            return Results.Ok(kpis);
        }).WithName("OperatorCompensation_GetKpis");

        opCompGroup.MapGet("/categories", async (
            int? companyId,
            IOperatorCompensationService service,
            ITenantContext tenantContext,
            CancellationToken ct) =>
        {
            int effectiveCompanyId = ResolveCompanyId(companyId, tenantContext);
            var data = await service.GetWageCategoriesAsync(effectiveCompanyId, ct);
            return Results.Ok(data);
        }).WithName("OperatorCompensation_GetCategories");

        opCompGroup.MapPost("/categories", async (
            CreateWageCategoryRequest request,
            IOperatorCompensationService service,
            CancellationToken ct) =>
        {
            var created = await service.CreateWageCategoryAsync(request, ct);
            return Results.Created($"/api/v1/operator-compensation/categories/{created.Id}", created);
        }).WithName("OperatorCompensation_CreateCategory");

        opCompGroup.MapGet("/wage-scales", async (
            int? companyId,
            IOperatorCompensationService service,
            ITenantContext tenantContext,
            CancellationToken ct) =>
        {
            int effectiveCompanyId = ResolveCompanyId(companyId, tenantContext);
            var data = await service.GetWageScalesAsync(effectiveCompanyId, ct);
            return Results.Ok(data);
        }).WithName("OperatorCompensation_GetWageScales");

        opCompGroup.MapPost("/wage-scales", async (
            CreateWageScaleRequest request,
            IOperatorCompensationService service,
            CancellationToken ct) =>
        {
            var created = await service.CreateWageScaleAsync(request, ct);
            return Results.Created($"/api/v1/operator-compensation/wage-scales/{created.Id}", created);
        }).WithName("OperatorCompensation_CreateWageScale");

        opCompGroup.MapGet("/matrix-rules", async (
            int? companyId,
            int? wageScaleId,
            IOperatorCompensationService service,
            ITenantContext tenantContext,
            CancellationToken ct) =>
        {
            int effectiveCompanyId = ResolveCompanyId(companyId, tenantContext);
            var data = await service.GetMatrixRulesAsync(effectiveCompanyId, wageScaleId, ct);
            return Results.Ok(data);
        }).WithName("OperatorCompensation_GetMatrixRules");

        opCompGroup.MapPost("/matrix-rules", async (
            CreateMatrixRuleRequest request,
            IOperatorCompensationService service,
            CancellationToken ct) =>
        {
            var created = await service.CreateMatrixRuleAsync(request, ct);
            return Results.Created($"/api/v1/operator-compensation/matrix-rules/{created.Id}", created);
        }).WithName("OperatorCompensation_CreateMatrixRule");

        opCompGroup.MapGet("/agreements", async (
            int? companyId,
            IOperatorCompensationService service,
            ITenantContext tenantContext,
            CancellationToken ct) =>
        {
            int effectiveCompanyId = ResolveCompanyId(companyId, tenantContext);
            var data = await service.GetAgreementCompensationRulesAsync(effectiveCompanyId, ct);
            return Results.Ok(data);
        }).WithName("OperatorCompensation_GetAgreements");

        opCompGroup.MapPost("/agreements", async (
            CreateAgreementCompensationRuleRequest request,
            IOperatorCompensationService service,
            CancellationToken ct) =>
        {
            var created = await service.CreateAgreementCompensationRuleAsync(request, ct);
            return Results.Created($"/api/v1/operator-compensation/agreements/{created.Id}", created);
        }).WithName("OperatorCompensation_CreateAgreement");

        opCompGroup.MapGet("/base-configs", async (
            int? companyId,
            IOperatorCompensationService service,
            ITenantContext tenantContext,
            CancellationToken ct) =>
        {
            int effectiveCompanyId = ResolveCompanyId(companyId, tenantContext);
            var data = await service.GetBaseSalaryConfigurationsAsync(effectiveCompanyId, ct);
            return Results.Ok(data);
        }).WithName("OperatorCompensation_GetBaseConfigs");

        opCompGroup.MapPut("/base-configs", async (
            UpdateBaseSalaryConfigRequest request,
            IOperatorCompensationService service,
            CancellationToken ct) =>
        {
            var updated = await service.UpdateBaseSalaryConfigurationAsync(request, ct);
            return Results.Ok(updated);
        }).WithName("OperatorCompensation_UpdateBaseConfig");

        opCompGroup.MapGet("/sua-movements", async (
            int? companyId,
            string? status,
            IOperatorCompensationService service,
            ITenantContext tenantContext,
            CancellationToken ct) =>
        {
            int effectiveCompanyId = ResolveCompanyId(companyId, tenantContext);
            var data = await service.GetSuaMovementsAsync(effectiveCompanyId, status, ct);
            return Results.Ok(data);
        }).WithName("OperatorCompensation_GetSuaMovements");

        opCompGroup.MapPost("/sua-movements", async (
            RegisterSuaMovementRequest request,
            IOperatorCompensationService service,
            CancellationToken ct) =>
        {
            var created = await service.RegisterSuaMovementAsync(request, ct);
            return Results.Created($"/api/v1/operator-compensation/sua-movements/{created.Id}", created);
        }).WithName("OperatorCompensation_RegisterSuaMovement");

        opCompGroup.MapPost("/sua-movements/export-batch", async (
            int companyId,
            List<int> movementIds,
            IOperatorCompensationService service,
            CancellationToken ct) =>
        {
            var fileContent = await service.ExportSuaBatchFileAsync(companyId, movementIds, ct);
            return Results.Text(fileContent, "text/plain");
        }).WithName("OperatorCompensation_ExportSuaBatch");

        opCompGroup.MapGet("/debts", async (
            int? companyId,
            int? employeeId,
            string? status,
            IOperatorCompensationService service,
            ITenantContext tenantContext,
            CancellationToken ct) =>
        {
            int effectiveCompanyId = ResolveCompanyId(companyId, tenantContext);
            var data = await service.GetOperatorDebtsAsync(effectiveCompanyId, employeeId, status, ct);
            return Results.Ok(data);
        }).WithName("OperatorCompensation_GetDebts");

        opCompGroup.MapPost("/debts", async (
            RegisterOperatorDebtRequest request,
            IOperatorCompensationService service,
            CancellationToken ct) =>
        {
            var created = await service.RegisterOperatorDebtAsync(request, ct);
            return Results.Created($"/api/v1/operator-compensation/debts/{created.Id}", created);
        }).WithName("OperatorCompensation_RegisterDebt");

        opCompGroup.MapPost("/debts/payment", async (
            ApplyDebtPaymentRequest request,
            IOperatorCompensationService service,
            CancellationToken ct) =>
        {
            var updated = await service.ApplyDebtPaymentAsync(request, ct);
            return Results.Ok(updated);
        }).WithName("OperatorCompensation_ApplyDebtPayment");

        opCompGroup.MapPost("/calculate-trip-pay", async (
            CalculateOperatorTripPayRequest request,
            IOperatorCompensationService service,
            CancellationToken ct) =>
        {
            var result = await service.CalculateOperatorTripPayAsync(request, ct);
            return Results.Ok(result);
        }).WithName("OperatorCompensation_CalculateTripPay");

        MapLegacyTabulatorParityEndpoints(opCompGroup);

        return app;
    }

    private static int ResolveCompanyId(int? companyId, ITenantContext ctx) =>
        companyId.HasValue && companyId.Value > 0 ? companyId.Value : (ctx.CurrentCompanyId > 0 ? ctx.CurrentCompanyId : 1);
}
