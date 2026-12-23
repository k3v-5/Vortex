using System;
using System.Threading;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Routing;
using Vortex.Application.Dtos;
using Vortex.Application.Interfaces;
using Vortex.Application.Tenancy;

namespace Vortex.Api.Endpoints.Treasury;

public static partial class PettyCashEndpoints
{
    public static IEndpointRouteBuilder MapPettyCashEndpoints(this IEndpointRouteBuilder app)
    {
        var pettyCashGroup = app.MapGroup("/api/v1/petty-cash")
            .WithTags("Petty Cash & Operating Funds");

        pettyCashGroup.MapGet("/summary", async (
            int? companyId,
            ITenantContext tenantContext, IPettyCashService service,
            CancellationToken ct) =>
        {
            var effectiveCompanyId = ResolveCompanyId(companyId, tenantContext);
            var result = await service.GetDashboardSummaryAsync(effectiveCompanyId, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(result.Error);
        }).WithName("PettyCash_GetSummary");

        pettyCashGroup.MapGet("/funds", async (
            int? companyId,
            int? page,
            int? pageSize,
            ITenantContext tenantContext, IPettyCashService service,
            CancellationToken ct) =>
        {
            var effectiveCompanyId = ResolveCompanyId(companyId, tenantContext);
            var result = await service.GetFundsAsync(effectiveCompanyId, page ?? 1, pageSize ?? 20, ct);
            return Results.Ok(result);
        }).WithName("PettyCash_GetFunds");

        pettyCashGroup.MapGet("/funds/{id:int}", async (
            int id,
            int? companyId,
            ITenantContext tenantContext, IPettyCashService service,
            CancellationToken ct) =>
        {
            var effectiveCompanyId = ResolveCompanyId(companyId, tenantContext);
            var result = await service.GetFundByIdAsync(id, effectiveCompanyId, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.NotFound(result.Error);
        }).WithName("PettyCash_GetFundById");

        pettyCashGroup.MapPost("/funds", async (
            CreatePettyCashFundDto dto,
            ITenantContext tenantContext, IPettyCashService service,
            CancellationToken ct) =>
        {
            var result = await service.CreateFundAsync(dto, ct);
            return result.IsSuccess ? Results.Created($"/api/v1/petty-cash/funds/{result.Value.Id}", result.Value) : Results.BadRequest(result.Error);
        }).WithName("PettyCash_CreateFund");

        pettyCashGroup.MapPut("/funds/{id:int}", async (
            int id,
            int? companyId,
            UpdatePettyCashFundDto dto,
            ITenantContext tenantContext, IPettyCashService service,
            CancellationToken ct) =>
        {
            var effectiveCompanyId = ResolveCompanyId(companyId, tenantContext);
            var updateDto = dto with { Id = id };
            var result = await service.UpdateFundAsync(updateDto, effectiveCompanyId, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(result.Error);
        }).WithName("PettyCash_UpdateFund");

        pettyCashGroup.MapGet("/transactions", async (
            int? companyId,
            int? fundId,
            string? status,
            string? transactionType,
            string? searchTerm,
            DateTime? startDate,
            DateTime? endDate,
            int? page,
            int? pageSize,
            ITenantContext tenantContext, IPettyCashService service,
            CancellationToken ct) =>
        {
            var filter = new PettyCashTransactionFilterDto(
                CompanyId: ResolveCompanyId(companyId, tenantContext),
                PettyCashFundId: fundId,
                Status: status,
                TransactionType: transactionType,
                SearchTerm: searchTerm,
                StartDate: startDate,
                EndDate: endDate,
                Page: page ?? 1,
                PageSize: pageSize ?? 20
            );
            var result = await service.GetTransactionsAsync(filter, ct);
            return Results.Ok(result);
        }).WithName("PettyCash_GetTransactions");

        pettyCashGroup.MapGet("/transactions/{id:int}", async (
            int id,
            int? companyId,
            ITenantContext tenantContext, IPettyCashService service,
            CancellationToken ct) =>
        {
            var effectiveCompanyId = ResolveCompanyId(companyId, tenantContext);
            var result = await service.GetTransactionByIdAsync(id, effectiveCompanyId, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.NotFound(result.Error);
        }).WithName("PettyCash_GetTransactionById");

        pettyCashGroup.MapPost("/transactions", async (
            RegisterPettyCashTransactionDto dto,
            ITenantContext tenantContext, IPettyCashService service,
            CancellationToken ct) =>
        {
            var result = await service.CreateTransactionAsync(dto, ct);
            return result.IsSuccess ? Results.Created($"/api/v1/petty-cash/transactions/{result.Value.Id}", result.Value) : Results.BadRequest(result.Error);
        }).WithName("PettyCash_RegisterTransaction");

        pettyCashGroup.MapPost("/transactions/{id:int}/authorize", async (
            int id,
            int? companyId,
            AuthorizePettyCashTransactionDto dto,
            ITenantContext tenantContext, IPettyCashService service,
            CancellationToken ct) =>
        {
            var effectiveCompanyId = ResolveCompanyId(companyId, tenantContext);
            var authDto = dto with { TransactionId = id };
            var result = await service.AuthorizeTransactionAsync(authDto, effectiveCompanyId, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(result.Error);
        }).WithName("PettyCash_AuthorizeTransaction");

        pettyCashGroup.MapGet("/replenishments", async (
            int? companyId,
            int? page,
            int? pageSize,
            ITenantContext tenantContext, IPettyCashService service,
            CancellationToken ct) =>
        {
            var effectiveCompanyId = ResolveCompanyId(companyId, tenantContext);
            var result = await service.GetReplenishmentsAsync(effectiveCompanyId, page ?? 1, pageSize ?? 20, ct);
            return Results.Ok(result);
        }).WithName("PettyCash_GetReplenishments");

        pettyCashGroup.MapPost("/replenishments", async (
            RequestPettyCashReplenishmentDto dto,
            ITenantContext tenantContext, IPettyCashService service,
            CancellationToken ct) =>
        {
            var result = await service.RequestReplenishmentAsync(dto, ct);
            return result.IsSuccess ? Results.Created($"/api/v1/petty-cash/replenishments/{result.Value.Id}", result.Value) : Results.BadRequest(result.Error);
        }).WithName("PettyCash_RequestReplenishment");

        pettyCashGroup.MapPost("/replenishments/{id:int}/disburse", async (
            int id,
            int? companyId,
            DisbursePettyCashReplenishmentDto dto,
            ITenantContext tenantContext, IPettyCashService service,
            CancellationToken ct) =>
        {
            var effectiveCompanyId = ResolveCompanyId(companyId, tenantContext);
            var disburseDto = dto with { ReplenishmentId = id };
            var result = await service.DisburseReplenishmentAsync(disburseDto, effectiveCompanyId, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(result.Error);
        }).WithName("PettyCash_DisburseReplenishment");

        pettyCashGroup.MapGet("/expense-categories", async (
            int? companyId,
            ITenantContext tenantContext, IPettyCashService service,
            CancellationToken ct) =>
        {
            var effectiveCompanyId = ResolveCompanyId(companyId, tenantContext);
            var result = await service.GetExpenseCategoriesAsync(effectiveCompanyId, ct);
            return Results.Ok(result);
        }).WithName("PettyCash_GetExpenseCategories");

        pettyCashGroup.MapPost("/expense-categories", async (
            CreatePettyCashExpenseCategoryDto dto,
            ITenantContext tenantContext, IPettyCashService service,
            CancellationToken ct) =>
        {
            var result = await service.CreateExpenseCategoryAsync(dto, ct);
            return result.IsSuccess ? Results.Created($"/api/v1/petty-cash/expense-categories/{result.Value.Id}", result.Value) : Results.BadRequest(result.Error);
        }).WithName("PettyCash_CreateExpenseCategory");

        pettyCashGroup.MapGet("/audits", async (
            int? companyId,
            int? page,
            int? pageSize,
            ITenantContext tenantContext, IPettyCashService service,
            CancellationToken ct) =>
        {
            var effectiveCompanyId = ResolveCompanyId(companyId, tenantContext);
            var result = await service.GetAuditCountsAsync(effectiveCompanyId, page ?? 1, pageSize ?? 20, ct);
            return Results.Ok(result);
        }).WithName("PettyCash_GetAudits");

        pettyCashGroup.MapPost("/audits", async (
            ExecutePettyCashAuditCountDto dto,
            ITenantContext tenantContext, IPettyCashService service,
            CancellationToken ct) =>
        {
            var result = await service.ProcessAuditCountAsync(dto, ct);
            return result.IsSuccess ? Results.Created($"/api/v1/petty-cash/audits/{result.Value.Id}", result.Value) : Results.BadRequest(result.Error);
        }).WithName("PettyCash_ExecuteAudit");

        pettyCashGroup.MapPost("/transactions/{id:int}/verify", async (
            int id,
            VerifyExpenseProofDto dto,
            ITenantContext tenantContext, IPettyCashService service,
            CancellationToken ct) =>
        {
            var effectiveDto = dto with { TransactionId = id };
            var result = await service.VerifyExpenseProofAsync(effectiveDto, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(result.Error);
        }).WithName("PettyCash_VerifyExpenseProof");

        pettyCashGroup.MapPost("/transactions/{id:int}/review", async (
            int id,
            ReviewComprobacionDto dto,
            ITenantContext tenantContext, IPettyCashService service,
            CancellationToken ct) =>
        {
            var effectiveDto = dto with { TransactionId = id };
            var result = await service.ReviewComprobacionAsync(effectiveDto, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(result.Error);
        }).WithName("PettyCash_ReviewComprobacion");

        pettyCashGroup.MapPost("/replenishments/{id:int}/generate-layout", async (
            int id,
            GeneratePettyCashBankLayoutDto dto,
            ITenantContext tenantContext, IPettyCashService service,
            CancellationToken ct) =>
        {
            var effectiveDto = dto with { ReplenishmentId = id };
            var result = await service.GenerateBankReplenishmentLayoutAsync(effectiveDto, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(result.Error);
        }).WithName("PettyCash_GenerateBankLayout");

        pettyCashGroup.MapGet("/funds/{id:int}/statement", async (
            int id,
            int? companyId,
            ITenantContext tenantContext, IPettyCashService service,
            CancellationToken ct) =>
        {
            var effectiveCompanyId = ResolveCompanyId(companyId, tenantContext);
            var result = await service.GetAccountStatementAsync(id, effectiveCompanyId, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(result.Error);
        }).WithName("PettyCash_GetAccountStatement");

        pettyCashGroup.MapPost("/transactions/{id:int}/evidences", async (
            int id,
            UploadPettyCashEvidenceDto dto,
            ITenantContext tenantContext, IPettyCashService service,
            CancellationToken ct) =>
        {
            var effectiveDto = dto with { PettyCashTransactionId = id };
            var result = await service.UploadEvidenceAttachmentAsync(effectiveDto, ct);
            return result.IsSuccess ? Results.Created($"/api/v1/petty-cash/transactions/{id}/evidences/{result.Value.Id}", result.Value) : Results.BadRequest(result.Error);
        }).WithName("PettyCash_UploadEvidence");

        pettyCashGroup.MapGet("/transactions/{id:int}/evidences", async (
            int id,
            int? companyId,
            ITenantContext tenantContext, IPettyCashService service,
            CancellationToken ct) =>
        {
            var effectiveCompanyId = ResolveCompanyId(companyId, tenantContext);
            var result = await service.GetEvidenceAttachmentsAsync(id, effectiveCompanyId, ct);
            return Results.Ok(result);
        }).WithName("PettyCash_GetEvidences");

        pettyCashGroup.MapGet("/replenishments/pending-authorization", async (
            int? companyId,
            ITenantContext tenantContext, IPettyCashService service,
            CancellationToken ct) =>
        {
            var effectiveCompanyId = ResolveCompanyId(companyId, tenantContext);
            var result = await service.GetPendingReplenishmentAuthorizationsAsync(effectiveCompanyId, ct);
            return Results.Ok(result);
        }).WithName("PettyCash_GetPendingReplenishments");

        pettyCashGroup.MapPost("/funds/save-responsible", async (
            SavePettyCashFundLegacyRequest dto,
            ITenantContext tenantContext, IPettyCashService service,
            CancellationToken ct) =>
        {
            var effectiveDto = dto with
            {
                CompanyId = ResolveCompanyId(dto.CompanyId, tenantContext),
                PerformedBy = tenantContext.CurrentUser ?? dto.PerformedBy
            };
            var result = await service.SaveFundWithResponsibleAsync(effectiveDto, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(new { error = result.Error });
        }).WithName("PettyCash_SaveFundWithResponsible");

        pettyCashGroup.MapPost("/funds/{id:int}/increase-amount", async (
            int id,
            IncreasePettyCashFundAmountRequest dto,
            ITenantContext tenantContext, IPettyCashService service,
            CancellationToken ct) =>
        {
            var effectiveDto = dto with
            {
                FundId = id,
                CompanyId = ResolveCompanyId(dto.CompanyId, tenantContext),
                PerformedBy = tenantContext.CurrentUser ?? dto.PerformedBy
            };
            var result = await service.IncreaseFundAmountFromBankAsync(effectiveDto, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(new { error = result.Error });
        }).WithName("PettyCash_IncreaseFundAmount");

        pettyCashGroup.MapPost("/replenishments/undo-layout", async (
            UndoPettyCashLayoutByTokenRequest dto,
            ITenantContext tenantContext, IPettyCashService service,
            CancellationToken ct) =>
        {
            var effectiveDto = dto with
            {
                CompanyId = ResolveCompanyId(dto.CompanyId, tenantContext),
                PerformedBy = tenantContext.CurrentUser ?? dto.PerformedBy
            };
            var result = await service.UndoBankLayoutByTokenAsync(effectiveDto, ct);
            return result.IsSuccess ? Results.Ok(new { message = result.Value }) : Results.BadRequest(new { error = result.Error });
        }).WithName("PettyCash_UndoBankLayoutByToken");

        pettyCashGroup.MapPost("/replenishments/{id:int}/cancel-reference", async (
            int id,
            CancelPettyCashDisbursementReferenceRequest dto,
            ITenantContext tenantContext, IPettyCashService service,
            CancellationToken ct) =>
        {
            var effectiveDto = dto with
            {
                ReplenishmentId = id,
                CompanyId = ResolveCompanyId(dto.CompanyId, tenantContext),
                PerformedBy = tenantContext.CurrentUser ?? dto.PerformedBy
            };
            var result = await service.CancelDisbursementReferenceAsync(effectiveDto, ct);
            return result.IsSuccess ? Results.Ok(new { message = result.Value }) : Results.BadRequest(new { error = result.Error });
        }).WithName("PettyCash_CancelDisbursementReference");

        PettyCashEndpointsLegacyCategoriesParity.MapLegacyExpenseCategoriesParity(pettyCashGroup);
        PettyCashEndpointsLegacyMovementsParity.MapLegacyMovementsParity(pettyCashGroup);
        PettyCashEndpointsDetailsAndCashMovementsLegacyParity.MapLegacyDetailsAndCashMovementsParity(pettyCashGroup);
        PettyCashEndpointsD01108MovementTypesLegacyParity.MapD01108MovementTypesLegacyParity(pettyCashGroup);
        PettyCashEndpointsWave08LegacyParity.MapWave08PettyCashPickEndpoints(pettyCashGroup);
        PettyCashEndpointsWave09LegacyParity.MapWave09PettyCashPickEndpoints(pettyCashGroup);
        PettyCashEndpointsWave10LegacyParity.MapWave10PettyCashPickEndpoints(pettyCashGroup);
        MapWave15PettyCashOtherEndpoints(pettyCashGroup);
        MapWave16PettyCashOtherEndpoints(pettyCashGroup);
        MapWave19PettyCashOtherEndpoints(pettyCashGroup);
        MapWave20PettyCashOtherEndpoints(pettyCashGroup);
        MapWave22PettyCashOtherEndpoints(pettyCashGroup);
        MapWave23PettyCashOtherEndpoints(pettyCashGroup);
        MapWave25PettyCashOtherEndpoints(pettyCashGroup);

        return app;
    }

    private static int ResolveCompanyId(int? companyId, ITenantContext ctx) =>
        companyId.HasValue && companyId.Value > 0 ? companyId.Value : (ctx.CurrentCompanyId > 0 ? ctx.CurrentCompanyId : 1);
}
