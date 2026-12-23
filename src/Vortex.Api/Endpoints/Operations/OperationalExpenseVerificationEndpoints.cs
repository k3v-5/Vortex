using System;
using System.Threading;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Routing;
using Vortex.Application.Features.OperationalExpenseVerification.Dtos;
using Vortex.Application.Features.OperationalExpenseVerification.Services;
using Vortex.Application.Tenancy;

namespace Vortex.Api.Endpoints.Operations;

public static class OperationalExpenseVerificationEndpoints
{
    public static IEndpointRouteBuilder MapOperationalExpenseVerificationEndpoints(this IEndpointRouteBuilder app)
    {
        var expenseVerificationGroup = app.MapGroup("/api/v1/operational-expense-verification")
            .WithTags("Phase 123 - Operational Expense Verification & CFDI Auto-Keywords");

        expenseVerificationGroup.MapGet("/summary", async (
            int? companyId,
            ITenantContext tenantContext,
            IOperationalExpenseVerificationService service,
            CancellationToken ct) =>
        {
            var resolvedCompanyId = companyId ?? (tenantContext.CurrentCompanyId > 0 ? tenantContext.CurrentCompanyId : 1);
            var result = await service.GetSummaryAsync(resolvedCompanyId, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(new { error = result.Error });
        }).WithName("OperationalExpenseVerification_GetSummary");

        expenseVerificationGroup.MapGet("/vouchers", async (
            int? companyId,
            string? category,
            string? status,
            ITenantContext tenantContext,
            IOperationalExpenseVerificationService service,
            CancellationToken ct) =>
        {
            var resolvedCompanyId = companyId ?? (tenantContext.CurrentCompanyId > 0 ? tenantContext.CurrentCompanyId : 1);
            var result = await service.GetVouchersAsync(resolvedCompanyId, category, status, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(new { error = result.Error });
        }).WithName("OperationalExpenseVerification_GetVouchers");

        expenseVerificationGroup.MapPost("/vouchers", async (
            CreateExpenseToVerifyVoucherRequest request,
            IOperationalExpenseVerificationService service,
            CancellationToken ct) =>
        {
            var result = await service.CreateVoucherAsync(request, ct);
            return result.IsSuccess
                ? Results.Created($"/api/v1/operational-expense-verification/vouchers/{result.Value!.Id}", result.Value)
                : Results.BadRequest(new { error = result.Error });
        }).WithName("OperationalExpenseVerification_CreateVoucher");

        expenseVerificationGroup.MapPost("/vouchers/batch", async (
            BatchGenerateExpenseVouchersRequest request,
            IOperationalExpenseVerificationService service,
            CancellationToken ct) =>
        {
            var result = await service.BatchGenerateVouchersAsync(request, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(new { error = result.Error });
        }).WithName("OperationalExpenseVerification_BatchGenerateVouchers");

        expenseVerificationGroup.MapGet("/receipts", async (
            int? companyId,
            Guid? voucherId,
            ITenantContext tenantContext,
            IOperationalExpenseVerificationService service,
            CancellationToken ct) =>
        {
            var resolvedCompanyId = companyId ?? (tenantContext.CurrentCompanyId > 0 ? tenantContext.CurrentCompanyId : 1);
            var result = await service.GetVerifiedReceiptsAsync(resolvedCompanyId, voucherId, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(new { error = result.Error });
        }).WithName("OperationalExpenseVerification_GetReceipts");

        expenseVerificationGroup.MapPost("/receipts", async (
            RegisterVerifiedExpenseReceiptRequest request,
            IOperationalExpenseVerificationService service,
            CancellationToken ct) =>
        {
            var result = await service.CreateVerifiedReceiptAsync(request, ct);
            return result.IsSuccess
                ? Results.Created($"/api/v1/operational-expense-verification/receipts/{result.Value!.Id}", result.Value)
                : Results.BadRequest(new { error = result.Error });
        }).WithName("OperationalExpenseVerification_RegisterReceipt");

        expenseVerificationGroup.MapPost("/receipts/{receiptId:guid}/authorize", async (
            Guid receiptId,
            AuthorizeVerifiedExpenseReceiptRequest request,
            IOperationalExpenseVerificationService service,
            CancellationToken ct) =>
        {
            var result = await service.AuthorizeVerifiedReceiptAsync(receiptId, request, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(new { error = result.Error });
        }).WithName("OperationalExpenseVerification_AuthorizeReceipt");

        expenseVerificationGroup.MapGet("/keywords", async (
            int? companyId,
            ITenantContext tenantContext,
            IOperationalExpenseVerificationService service,
            CancellationToken ct) =>
        {
            var resolvedCompanyId = companyId ?? (tenantContext.CurrentCompanyId > 0 ? tenantContext.CurrentCompanyId : 1);
            var result = await service.GetKeywordRulesAsync(resolvedCompanyId, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(new { error = result.Error });
        }).WithName("OperationalExpenseVerification_GetKeywordRules");

        expenseVerificationGroup.MapPost("/keywords", async (
            UpsertCfdiAutoKeywordRuleRequest request,
            IOperationalExpenseVerificationService service,
            CancellationToken ct) =>
        {
            var result = await service.UpdateKeywordRuleAsync(request, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(new { error = result.Error });
        }).WithName("OperationalExpenseVerification_UpsertKeywordRule");

        expenseVerificationGroup.MapGet("/yard-types", async (
            int? companyId,
            ITenantContext tenantContext,
            IOperationalExpenseVerificationService service,
            CancellationToken ct) =>
        {
            var resolvedCompanyId = companyId ?? (tenantContext.CurrentCompanyId > 0 ? tenantContext.CurrentCompanyId : 1);
            var result = await service.GetYardExpenseTypesAsync(resolvedCompanyId, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(new { error = result.Error });
        }).WithName("OperationalExpenseVerification_GetYardTypes");

        expenseVerificationGroup.MapPost("/yard-types", async (
            CreateYardMovementExpenseTypeRequest request,
            IOperationalExpenseVerificationService service,
            CancellationToken ct) =>
        {
            var result = await service.CreateYardExpenseTypeAsync(request, ct);
            return result.IsSuccess
                ? Results.Created($"/api/v1/operational-expense-verification/yard-types/{result.Value!.Id}", result.Value)
                : Results.BadRequest(new { error = result.Error });
        }).WithName("OperationalExpenseVerification_CreateYardType");

        expenseVerificationGroup.MapGet("/agreements", async (
            int? companyId,
            ITenantContext tenantContext,
            IOperationalExpenseVerificationService service,
            CancellationToken ct) =>
        {
            var resolvedCompanyId = companyId ?? (tenantContext.CurrentCompanyId > 0 ? tenantContext.CurrentCompanyId : 1);
            var result = await service.GetBalanceAgreementsAsync(resolvedCompanyId, ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(new { error = result.Error });
        }).WithName("OperationalExpenseVerification_GetAgreements");

        expenseVerificationGroup.MapPost("/agreements", async (
            ConvertPendingBalanceToAgreementRequest request,
            IOperationalExpenseVerificationService service,
            CancellationToken ct) =>
        {
            var result = await service.ConvertPendingBalanceToAgreementAsync(request, ct);
            return result.IsSuccess
                ? Results.Created($"/api/v1/operational-expense-verification/agreements/{result.Value!.Id}", result.Value)
                : Results.BadRequest(new { error = result.Error });
        }).WithName("OperationalExpenseVerification_ConvertBalanceToAgreement");

        expenseVerificationGroup.MapPost("/agreements/{agreementId:guid}/pay-installment", async (
            Guid agreementId,
            int? companyId,
            string? processedBy,
            ITenantContext tenantContext,
            IOperationalExpenseVerificationService service,
            CancellationToken ct) =>
        {
            var resolvedCompanyId = companyId ?? (tenantContext.CurrentCompanyId > 0 ? tenantContext.CurrentCompanyId : 1);
            var result = await service.CreateAgreementInstallmentPaymentAsync(agreementId, resolvedCompanyId, processedBy ?? "NOMINA", ct);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(new { error = result.Error });
        }).WithName("OperationalExpenseVerification_PayAgreementInstallment");

        OperationalExpenseVerificationEndpointsB1AndMassLegacyParity.MapB1AndMassLegacyParity(expenseVerificationGroup);
        OperationalExpenseVerificationEndpointsAutoKeywordsLegacyParity.MapAutoKeywordsLegacyParity(expenseVerificationGroup);

        return app;
    }
}
