using System;
using System.Threading;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Routing;
using Vortex.Application.Features.FinancialStatements.Dtos;
using Vortex.Application.Features.FinancialStatements.Services;
using Vortex.Application.Tenancy;

namespace Vortex.Api.Endpoints.Accounting;

public static class FinancialStatementsEndpoints
{
    public static IEndpointRouteBuilder MapFinancialStatementsEndpoints(this IEndpointRouteBuilder app)
    {
        var financialStatementsGroup = app.MapGroup("/api/v1/financial-statements").WithTags("FinancialStatements");

        financialStatementsGroup.MapGet("/kpis", async (
            int? year,
            int? month,
            int? companyId,
            ITenantContext tenantContext,
            IFinancialStatementService service,
            CancellationToken ct) =>
        {
            var resolvedCompanyId = companyId ?? (tenantContext.CurrentCompanyId > 0 ? tenantContext.CurrentCompanyId : 1);
            var resolvedYear = year ?? DateTime.UtcNow.Year;
            var resolvedMonth = month ?? DateTime.UtcNow.Month;
            var result = await service.GetFinancialKpisAsync(resolvedCompanyId, resolvedYear, resolvedMonth, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(new { error = result.Error });
        }).WithName("FinancialStatements_GetKpis");

        financialStatementsGroup.MapGet("/configurations", async (
            string? statementType,
            int? companyId,
            ITenantContext tenantContext,
            IFinancialStatementService service,
            CancellationToken ct) =>
        {
            var resolvedCompanyId = companyId ?? (tenantContext.CurrentCompanyId > 0 ? tenantContext.CurrentCompanyId : 1);
            var result = await service.GetConfigurationsAsync(resolvedCompanyId, statementType, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(new { error = result.Error });
        }).WithName("FinancialStatements_GetConfigurations");

        financialStatementsGroup.MapGet("/configurations/{id:int}", async (
            int id,
            IFinancialStatementService service,
            CancellationToken ct) =>
        {
            var result = await service.GetConfigurationByIdAsync(id, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.NotFound(new { error = result.Error });
        }).WithName("FinancialStatements_GetConfigurationById");

        financialStatementsGroup.MapPost("/configurations", async (
            CreateFinancialStatementConfigurationCommand cmd,
            int? companyId,
            string? user,
            ITenantContext tenantContext,
            IFinancialStatementService service,
            CancellationToken ct) =>
        {
            var resolvedCompanyId = companyId ?? (tenantContext.CurrentCompanyId > 0 ? tenantContext.CurrentCompanyId : 1);
            var result = await service.CreateConfigurationAsync(resolvedCompanyId, cmd, user ?? "Contador", ct);
            return result.IsSuccess
                ? Results.Created($"/api/v1/financial-statements/configurations/{result.Value!.Id}", result.Value)
                : Results.BadRequest(new { error = result.Error });
        }).WithName("FinancialStatements_CreateConfiguration");

        financialStatementsGroup.MapPut("/configurations/{id:int}", async (
            int id,
            UpdateFinancialStatementConfigurationCommand cmd,
            string? user,
            IFinancialStatementService service,
            CancellationToken ct) =>
        {
            var result = await service.UpdateConfigurationAsync(id, cmd, user ?? "Contador", ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(new { error = result.Error });
        }).WithName("FinancialStatements_UpdateConfiguration");

        financialStatementsGroup.MapDelete("/configurations/{id:int}", async (
            int id,
            string? user,
            IFinancialStatementService service,
            CancellationToken ct) =>
        {
            var result = await service.DeleteConfigurationAsync(id, user ?? "Contador", ct);
            return result.IsSuccess ? Results.Ok(new { success = true }) : Results.BadRequest(new { error = result.Error });
        }).WithName("FinancialStatements_DeleteConfiguration");

        financialStatementsGroup.MapPost("/sections", async (
            CreateFinancialStatementSectionCommand cmd,
            int? companyId,
            string? user,
            ITenantContext tenantContext,
            IFinancialStatementService service,
            CancellationToken ct) =>
        {
            var resolvedCompanyId = companyId ?? (tenantContext.CurrentCompanyId > 0 ? tenantContext.CurrentCompanyId : 1);
            var result = await service.CreateSectionAsync(resolvedCompanyId, cmd, user ?? "Contador", ct);
            return result.IsSuccess
                ? Results.Created($"/api/v1/financial-statements/sections/{result.Value!.Id}", result.Value)
                : Results.BadRequest(new { error = result.Error });
        }).WithName("FinancialStatements_AddSection");

        financialStatementsGroup.MapPost("/account-mappings", async (
            MapAccountToSectionCommand cmd,
            int? companyId,
            string? user,
            ITenantContext tenantContext,
            IFinancialStatementService service,
            CancellationToken ct) =>
        {
            var resolvedCompanyId = companyId ?? (tenantContext.CurrentCompanyId > 0 ? tenantContext.CurrentCompanyId : 1);
            var result = await service.MapAccountAsync(resolvedCompanyId, cmd, user ?? "Contador", ct);
            return result.IsSuccess
                ? Results.Created($"/api/v1/financial-statements/account-mappings/{result.Value!.Id}", result.Value)
                : Results.BadRequest(new { error = result.Error });
        }).WithName("FinancialStatements_MapAccount");

        financialStatementsGroup.MapDelete("/account-mappings/{mappingId:int}", async (
            int mappingId,
            string? user,
            IFinancialStatementService service,
            CancellationToken ct) =>
        {
            var result = await service.DeleteAccountMappingAsync(mappingId, user ?? "Contador", ct);
            return result.IsSuccess ? Results.Ok(new { success = true }) : Results.BadRequest(new { error = result.Error });
        }).WithName("FinancialStatements_RemoveAccountMapping");

        financialStatementsGroup.MapGet("/general-balance-items", async (
            string? group1,
            int? companyId,
            ITenantContext tenantContext,
            IFinancialStatementService service,
            CancellationToken ct) =>
        {
            var resolvedCompanyId = companyId ?? (tenantContext.CurrentCompanyId > 0 ? tenantContext.CurrentCompanyId : 1);
            var result = await service.GetGeneralBalanceItemsAsync(resolvedCompanyId, group1, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(new { error = result.Error });
        }).WithName("FinancialStatements_GetGeneralBalanceItems");

        financialStatementsGroup.MapGet("/general-balance-items/{id:int}", async (
            int id,
            IFinancialStatementService service,
            CancellationToken ct) =>
        {
            var result = await service.GetGeneralBalanceItemByIdAsync(id, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.NotFound(new { error = result.Error });
        }).WithName("FinancialStatements_GetGeneralBalanceItemById");

        financialStatementsGroup.MapPost("/general-balance-items", async (
            SaveGeneralBalanceItemCommand cmd,
            int? companyId,
            string? user,
            ITenantContext tenantContext,
            IFinancialStatementService service,
            CancellationToken ct) =>
        {
            var resolvedCompanyId = companyId ?? (tenantContext.CurrentCompanyId > 0 ? tenantContext.CurrentCompanyId : 1);
            var result = await service.SaveGeneralBalanceItemAsync(resolvedCompanyId, cmd, user ?? "Contador", ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(new { error = result.Error });
        }).WithName("FinancialStatements_SaveGeneralBalanceItem");

        financialStatementsGroup.MapDelete("/general-balance-items/{id:int}", async (
            int id,
            string? user,
            IFinancialStatementService service,
            CancellationToken ct) =>
        {
            var result = await service.DeleteGeneralBalanceItemAsync(id, user ?? "Contador", ct);
            return result.IsSuccess ? Results.Ok(new { success = true }) : Results.BadRequest(new { error = result.Error });
        }).WithName("FinancialStatements_DeleteGeneralBalanceItem");

        financialStatementsGroup.MapPost("/income-statement/report", async (
            GenerateFinancialStatementReportQuery query,
            int? companyId,
            ITenantContext tenantContext,
            IFinancialStatementService service,
            CancellationToken ct) =>
        {
            var resolvedCompanyId = companyId ?? (tenantContext.CurrentCompanyId > 0 ? tenantContext.CurrentCompanyId : 1);
            var result = await service.GenerateIncomeStatementReportAsync(resolvedCompanyId, query, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(new { error = result.Error, errorCode = result.ErrorCode });
        }).WithName("FinancialStatements_GenerateIncomeStatementReport");

        financialStatementsGroup.MapPost("/balance-sheet/report", async (
            GenerateFinancialStatementReportQuery query,
            int? companyId,
            ITenantContext tenantContext,
            IFinancialStatementService service,
            CancellationToken ct) =>
        {
            var resolvedCompanyId = companyId ?? (tenantContext.CurrentCompanyId > 0 ? tenantContext.CurrentCompanyId : 1);
            var result = await service.GenerateBalanceSheetReportAsync(resolvedCompanyId, query, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(new { error = result.Error, errorCode = result.ErrorCode });
        }).WithName("FinancialStatements_GenerateBalanceSheetReport");

        financialStatementsGroup.MapPost("/trial-balance/report", async (
            GenerateTrialBalanceReportQuery query,
            int? companyId,
            ITenantContext tenantContext,
            IFinancialStatementService service,
            CancellationToken ct) =>
        {
            var resolvedCompanyId = companyId ?? (tenantContext.CurrentCompanyId > 0 ? tenantContext.CurrentCompanyId : 1);
            var result = await service.GenerateFiscalTrialBalanceReportAsync(resolvedCompanyId, query, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(new { error = result.Error });
        }).WithName("FinancialStatements_GenerateFiscalTrialBalanceReport");

        financialStatementsGroup.MapGet("/periods", async (
            int? fiscalYear,
            int? companyId,
            ITenantContext tenantContext,
            IFinancialStatementService service,
            CancellationToken ct) =>
        {
            var resolvedCompanyId = companyId ?? (tenantContext.CurrentCompanyId > 0 ? tenantContext.CurrentCompanyId : 1);
            var resolvedYear = fiscalYear ?? DateTime.UtcNow.Year;
            var result = await service.GetAccountingPeriodsAsync(resolvedCompanyId, resolvedYear, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(new { error = result.Error });
        }).WithName("FinancialStatements_GetPeriods");

        financialStatementsGroup.MapPost("/periods/close", async (
            CloseAccountingPeriodCommand cmd,
            int? companyId,
            string? user,
            ITenantContext tenantContext,
            IFinancialStatementService service,
            CancellationToken ct) =>
        {
            var resolvedCompanyId = companyId ?? (tenantContext.CurrentCompanyId > 0 ? tenantContext.CurrentCompanyId : 1);
            var result = await service.ClosePeriodAsync(resolvedCompanyId, cmd, user ?? "ContadorGeneral", ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(new { error = result.Error, errorCode = result.ErrorCode });
        }).WithName("FinancialStatements_ClosePeriod");

        financialStatementsGroup.MapGet("/parameters", async (
            string? grouping,
            int? companyId,
            ITenantContext tenantContext,
            IFinancialStatementService service,
            CancellationToken ct) =>
        {
            var resolvedCompanyId = companyId ?? (tenantContext.CurrentCompanyId > 0 ? tenantContext.CurrentCompanyId : 1);
            var result = await service.GetAccountingParametersAsync(resolvedCompanyId, grouping, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(new { error = result.Error });
        }).WithName("FinancialStatements_GetParameters");

        financialStatementsGroup.MapPut("/parameters/{id:int}", async (
            int id,
            UpdateCompanyAccountingParameterCommand cmd,
            string? user,
            IFinancialStatementService service,
            CancellationToken ct) =>
        {
            var result = await service.UpdateAccountingParameterAsync(id, cmd, user ?? "AdminContable", ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(new { error = result.Error });
        }).WithName("FinancialStatements_UpdateParameter");

        financialStatementsGroup.MapPost("/auxiliary-ledger", async (
            AccountingAuxiliaryLedgerQuery query,
            int? companyId,
            ITenantContext tenantContext,
            IFinancialStatementService service,
            CancellationToken ct) =>
        {
            var resolvedCompanyId = companyId ?? (tenantContext.CurrentCompanyId > 0 ? tenantContext.CurrentCompanyId : 1);
            var result = await service.GetAuxiliaryLedgerAsync(resolvedCompanyId, query, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(new { error = result.Error });
        }).WithName("FinancialStatements_GetAuxiliaryLedger");

        financialStatementsGroup.MapPost("/auxiliary-ledger/transfer", async (
            TransferPolicyDetailMovementCommand cmd,
            int? companyId,
            string? user,
            ITenantContext tenantContext,
            IFinancialStatementService service,
            CancellationToken ct) =>
        {
            var resolvedCompanyId = companyId ?? (tenantContext.CurrentCompanyId > 0 ? tenantContext.CurrentCompanyId : 1);
            var result = await service.TransferJournalDetailMovementAsync(resolvedCompanyId, cmd, user ?? "Reclasificador", ct);
            return result.IsSuccess ? Results.Ok(new { success = true }) : Results.BadRequest(new { error = result.Error, errorCode = result.ErrorCode });
        }).WithName("FinancialStatements_TransferMovement");

        FinancialStatementsEndpointsAccountingParamsLegacyParity.MapAccountingParamsLegacyParity(financialStatementsGroup);

        return app;
    }
}
