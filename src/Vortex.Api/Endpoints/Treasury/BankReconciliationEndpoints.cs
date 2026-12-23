using System.Threading;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Routing;
using Vortex.Application.Features.BankReconciliation.DTOs;
using Vortex.Application.Features.BankReconciliation.Services;
using Vortex.Application.Tenancy;

namespace Vortex.Api.Endpoints.Treasury;

public static class BankReconciliationEndpoints
{
    public static IEndpointRouteBuilder MapBankReconciliationEndpoints(this IEndpointRouteBuilder app)
    {
        var bankReconciliationGroup = app.MapGroup("/api/v1/bank-reconciliation").WithTags("Bank Reconciliation & Cash Flow");

        bankReconciliationGroup.MapGet("/statements", async (
            int? companyId,
            int? bankAccountId,
            string? status,
            ITenantContext tenantContext, IBankReconciliationService service,
            CancellationToken ct) =>
        {
            var cid = ResolveCompanyId(companyId, tenantContext);
            var result = await service.GetStatementItemsAsync(cid, bankAccountId, status, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(result);
        }).WithName("GetBankStatementItems");

        bankReconciliationGroup.MapPost("/statements", async (
            CreateBankStatementItemRequest request,
            int? companyId,
            ITenantContext tenantContext, IBankReconciliationService service,
            CancellationToken ct) =>
        {
            var cid = ResolveCompanyId(companyId, tenantContext);
            var result = await service.CreateStatementItemAsync(cid, request, ct);
            return result.IsSuccess ? Results.Created($"/api/v1/bank-reconciliation/statements/{result.Value.Id}", result.Value) : Results.BadRequest(result);
        }).WithName("CreateBankStatementItem");

        bankReconciliationGroup.MapGet("/records", async (
            int? companyId,
            int? year,
            ITenantContext tenantContext, IBankReconciliationService service,
            CancellationToken ct) =>
        {
            var cid = ResolveCompanyId(companyId, tenantContext);
            var result = await service.GetReconciliationRecordsAsync(cid, year, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(result);
        }).WithName("GetBankReconciliationRecords");

        bankReconciliationGroup.MapGet("/records/{id:int}", async (
            int id,
            int? companyId,
            ITenantContext tenantContext, IBankReconciliationService service,
            CancellationToken ct) =>
        {
            var cid = ResolveCompanyId(companyId, tenantContext);
            var result = await service.GetReconciliationRecordByIdAsync(cid, id, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.NotFound(result);
        }).WithName("GetBankReconciliationRecordById");

        bankReconciliationGroup.MapPost("/records", async (
            CreateBankReconciliationRecordRequest request,
            int? companyId,
            ITenantContext tenantContext, IBankReconciliationService service,
            CancellationToken ct) =>
        {
            var cid = ResolveCompanyId(companyId, tenantContext);
            var result = await service.CreateReconciliationRecordAsync(cid, request, ct);
            return result.IsSuccess ? Results.Created($"/api/v1/bank-reconciliation/records/{result.Value.Id}", result.Value) : Results.BadRequest(result);
        }).WithName("CreateBankReconciliationRecord");

        bankReconciliationGroup.MapPost("/records/{id:int}/auto-match", async (
            int id,
            int? companyId,
            ITenantContext tenantContext, IBankReconciliationService service,
            CancellationToken ct) =>
        {
            var cid = ResolveCompanyId(companyId, tenantContext);
            var result = await service.ProcessAutoMatchingAsync(cid, id, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(result);
        }).WithName("ExecuteAutoMatch");

        bankReconciliationGroup.MapPost("/records/{id:int}/manual-match", async (
            int id,
            ManualMatchReconciliationRequest request,
            int? companyId,
            ITenantContext tenantContext, IBankReconciliationService service,
            CancellationToken ct) =>
        {
            var cid = ResolveCompanyId(companyId, tenantContext);
            var result = await service.ProcessManualMatchAsync(cid, id, request, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(result);
        }).WithName("ExecuteManualMatch");

        bankReconciliationGroup.MapPost("/records/{id:int}/close", async (
            int id,
            CloseBankReconciliationRequest request,
            int? companyId,
            ITenantContext tenantContext, IBankReconciliationService service,
            CancellationToken ct) =>
        {
            var cid = ResolveCompanyId(companyId, tenantContext);
            var result = await service.CloseReconciliationRecordAsync(cid, id, request, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(result);
        }).WithName("CloseReconciliation");

        bankReconciliationGroup.MapGet("/cash-flow/forecast", async (
            int? companyId,
            ITenantContext tenantContext, IBankReconciliationService service,
            CancellationToken ct) =>
        {
            var cid = ResolveCompanyId(companyId, tenantContext);
            var result = await service.GetCashFlowProjectionAsync(cid, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(result);
        }).WithName("GetCashFlowForecast");

        bankReconciliationGroup.MapPost("/cash-flow/forecast", async (
            CreateCashFlowForecastItemRequest request,
            int? companyId,
            ITenantContext tenantContext, IBankReconciliationService service,
            CancellationToken ct) =>
        {
            var cid = ResolveCompanyId(companyId, tenantContext);
            var result = await service.CreateCashFlowForecastItemAsync(cid, request, ct);
            return result.IsSuccess ? Results.Created($"/api/v1/bank-reconciliation/cash-flow/forecast/{result.Value.Id}", result.Value) : Results.BadRequest(result);
        }).WithName("CreateCashFlowForecastItem");

        bankReconciliationGroup.MapGet("/dashboard-summary", async (
            int? companyId,
            ITenantContext tenantContext, IBankReconciliationService service,
            CancellationToken ct) =>
        {
            var cid = ResolveCompanyId(companyId, tenantContext);
            var result = await service.GetDashboardSummaryAsync(cid, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(result);
        }).WithName("GetBankReconciliationDashboardSummary");

        return app;
    }

    private static int ResolveCompanyId(int? companyId, ITenantContext ctx) =>
        companyId.HasValue && companyId.Value > 0 ? companyId.Value : (ctx.CurrentCompanyId > 0 ? ctx.CurrentCompanyId : 1);
}
