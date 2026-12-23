using Vortex.Application.Features.OperationalExpenseVerification.Dtos;
using Vortex.Common.Results;

namespace Vortex.Application.Features.OperationalExpenseVerification.Services;

public interface IOperationalExpenseVerificationService
{
    Task<Result<OperationalExpenseVerificationSummaryDto>> GetSummaryAsync(
        int companyId,
        CancellationToken cancellationToken = default);

    Task<Result<IReadOnlyList<ExpenseToVerifyVoucherDto>>> GetVouchersAsync(
        int companyId,
        string? categoryFilter = null,
        string? statusFilter = null,
        CancellationToken cancellationToken = default);

    Task<Result<ExpenseToVerifyVoucherDto>> CreateVoucherAsync(
        CreateExpenseToVerifyVoucherRequest request,
        CancellationToken cancellationToken = default);

    Task<Result<IReadOnlyList<ExpenseToVerifyVoucherDto>>> BatchGenerateVouchersAsync(
        BatchGenerateExpenseVouchersRequest request,
        CancellationToken cancellationToken = default);

    Task<Result<IReadOnlyList<VerifiedExpenseReceiptDto>>> GetVerifiedReceiptsAsync(
        int companyId,
        Guid? voucherId = null,
        CancellationToken cancellationToken = default);

    Task<Result<VerifiedExpenseReceiptDto>> CreateVerifiedReceiptAsync(
        RegisterVerifiedExpenseReceiptRequest request,
        CancellationToken cancellationToken = default);

    Task<Result<VerifiedExpenseReceiptDto>> AuthorizeVerifiedReceiptAsync(
        Guid receiptId,
        AuthorizeVerifiedExpenseReceiptRequest request,
        CancellationToken cancellationToken = default);

    Task<Result<IReadOnlyList<CfdiAutoKeywordRuleDto>>> GetKeywordRulesAsync(
        int companyId,
        CancellationToken cancellationToken = default);

    Task<Result<CfdiAutoKeywordRuleDto>> UpdateKeywordRuleAsync(
        UpsertCfdiAutoKeywordRuleRequest request,
        CancellationToken cancellationToken = default);

    Task<Result<IReadOnlyList<YardMovementExpenseTypeDto>>> GetYardExpenseTypesAsync(
        int companyId,
        CancellationToken cancellationToken = default);

    Task<Result<YardMovementExpenseTypeDto>> CreateYardExpenseTypeAsync(
        CreateYardMovementExpenseTypeRequest request,
        CancellationToken cancellationToken = default);

    Task<Result<IReadOnlyList<EmployeeExpenseBalanceAgreementDto>>> GetBalanceAgreementsAsync(
        int companyId,
        CancellationToken cancellationToken = default);

    Task<Result<EmployeeExpenseBalanceAgreementDto>> ConvertPendingBalanceToAgreementAsync(
        ConvertPendingBalanceToAgreementRequest request,
        CancellationToken cancellationToken = default);

    Task<Result<EmployeeExpenseBalanceAgreementDto>> CreateAgreementInstallmentPaymentAsync(
        Guid agreementId,
        int companyId,
        string processedByUser,
        CancellationToken cancellationToken = default);

    Task<Result<Vortex.Application.Dtos.ExpenseConceptB1PolicyDto>> SaveExpenseConceptB1PolicyLegacyAsync(
        Vortex.Application.Dtos.SaveExpenseConceptB1PolicyRequest request,
        CancellationToken cancellationToken = default);

    Task<Result<IReadOnlyList<Vortex.Application.Dtos.ExpenseConceptB1PolicyDto>>> GetExpenseConceptB1PoliciesLegacyAsync(
        int companyId,
        CancellationToken cancellationToken = default);

    Task<Result<Vortex.Application.Dtos.ExpenseComplementB1SummaryLegacyDto>> GetExpenseComplementsB1SummaryLegacyAsync(
        int companyId,
        int? operatorId = null,
        decimal totalSueldo = 0m,
        decimal totalDeducciones = 0m,
        CancellationToken cancellationToken = default);

    Task<Result<(string Message, Vortex.Application.Dtos.ExpenseComplementB1LegacyDto Data)>> SaveExpenseComplementB1LegacyAsync(
        Vortex.Application.Dtos.SaveExpenseComplementB1LegacyRequest request,
        CancellationToken cancellationToken = default);

    Task<Result<string>> DeleteExpenseComplementB1LegacyAsync(
        int companyId,
        int id,
        string user,
        CancellationToken cancellationToken = default);

    Task<Result<Vortex.Application.Dtos.UploadExpenseComplementsMassLegacyResultDto>> UploadExpenseComplementsMassLegacyAsync(
        Vortex.Application.Dtos.UploadExpenseComplementsMassLegacyRequest request,
        CancellationToken cancellationToken = default);

    Task<Result<IReadOnlyList<Vortex.Application.Dtos.ExpenseComplementMassUploadItemDto>>> GetExpenseComplementsMassBatchLegacyAsync(
        int companyId,
        string? batchToken = null,
        CancellationToken cancellationToken = default);

    Task<Result<string>> CancelExpenseComplementsMassBatchLegacyAsync(
        int companyId,
        string batchToken,
        string user,
        CancellationToken cancellationToken = default);

    Task<Result<string>> CancelExpenseComplementMassItemLegacyAsync(
        int companyId,
        int id,
        string user,
        CancellationToken cancellationToken = default);

    Task<Result<IReadOnlyList<Vortex.Application.Dtos.AutoKeywordRuleLegacyDto>>> ListAutoKeywordRulesLegacyAsync(
        int companyId,
        string? tipo = null,
        string? search = null,
        CancellationToken cancellationToken = default);

    Task<Result<Vortex.Application.Dtos.AutoKeywordRuleLegacyDto>> GetAutoKeywordRuleLegacyByIdAsync(
        int companyId,
        Guid id,
        CancellationToken cancellationToken = default);

    Task<Result<(string Message, Vortex.Application.Dtos.AutoKeywordRuleLegacyDto Data)>> SaveAutoKeywordRuleLegacyAsync(
        Vortex.Application.Dtos.SaveAutoKeywordRuleLegacyRequest request,
        CancellationToken cancellationToken = default);

    Task<Result<string>> DeleteAutoKeywordRuleLegacyAsync(
        int companyId,
        Guid id,
        string user,
        CancellationToken cancellationToken = default);
}
