using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using Vortex.Application.Dtos;
using Vortex.Common.Results;

namespace Vortex.Application.Interfaces;

public partial interface IPettyCashService
{
    Task<Result<PettyCashDashboardSummaryDto>> GetDashboardSummaryAsync(int companyId, CancellationToken ct = default);
    Task<PagedResult<PettyCashFundResponseDto>> GetFundsAsync(int companyId, int page = 1, int pageSize = 20, CancellationToken ct = default);
    Task<Result<PettyCashFundResponseDto>> GetFundByIdAsync(int id, int companyId, CancellationToken ct = default);
    Task<Result<PettyCashFundResponseDto>> CreateFundAsync(CreatePettyCashFundDto dto, CancellationToken ct = default);
    Task<Result<PettyCashFundResponseDto>> UpdateFundAsync(UpdatePettyCashFundDto dto, int companyId, CancellationToken ct = default);

    Task<PagedResult<PettyCashTransactionResponseDto>> GetTransactionsAsync(PettyCashTransactionFilterDto filter, CancellationToken ct = default);
    Task<Result<PettyCashTransactionResponseDto>> GetTransactionByIdAsync(int id, int companyId, CancellationToken ct = default);
    Task<Result<PettyCashTransactionResponseDto>> CreateTransactionAsync(RegisterPettyCashTransactionDto dto, CancellationToken ct = default);
    Task<Result<PettyCashTransactionResponseDto>> AuthorizeTransactionAsync(AuthorizePettyCashTransactionDto dto, int companyId, CancellationToken ct = default);

    Task<PagedResult<PettyCashReplenishmentResponseDto>> GetReplenishmentsAsync(int companyId, int page = 1, int pageSize = 20, CancellationToken ct = default);
    Task<Result<PettyCashReplenishmentResponseDto>> RequestReplenishmentAsync(RequestPettyCashReplenishmentDto dto, CancellationToken ct = default);
    Task<Result<PettyCashReplenishmentResponseDto>> DisburseReplenishmentAsync(DisbursePettyCashReplenishmentDto dto, int companyId, CancellationToken ct = default);

    Task<IReadOnlyList<PettyCashExpenseCategoryResponseDto>> GetExpenseCategoriesAsync(int companyId, CancellationToken ct = default);
    Task<Result<PettyCashExpenseCategoryResponseDto>> CreateExpenseCategoryAsync(CreatePettyCashExpenseCategoryDto dto, CancellationToken ct = default);

    Task<PagedResult<PettyCashAuditCountResponseDto>> GetAuditCountsAsync(int companyId, int page = 1, int pageSize = 20, CancellationToken ct = default);
    Task<Result<PettyCashAuditCountResponseDto>> ProcessAuditCountAsync(ExecutePettyCashAuditCountDto dto, CancellationToken ct = default);

    Task<Result<PettyCashTransactionResponseDto>> VerifyExpenseProofAsync(VerifyExpenseProofDto dto, CancellationToken ct = default);
    Task<Result<PettyCashTransactionResponseDto>> ReviewComprobacionAsync(ReviewComprobacionDto dto, CancellationToken ct = default);
    Task<Result<PettyCashBankLayoutResultDto>> GenerateBankReplenishmentLayoutAsync(GeneratePettyCashBankLayoutDto dto, CancellationToken ct = default);
    Task<Result<PettyCashAccountStatementDto>> GetAccountStatementAsync(int fundId, int companyId, CancellationToken ct = default);
    Task<Result<PettyCashEvidenceAttachmentDto>> UploadEvidenceAttachmentAsync(UploadPettyCashEvidenceDto dto, CancellationToken ct = default);
    Task<IReadOnlyList<PettyCashEvidenceAttachmentDto>> GetEvidenceAttachmentsAsync(int transactionId, int companyId, CancellationToken ct = default);
    Task<IReadOnlyList<PettyCashReplenishmentResponseDto>> GetPendingReplenishmentAuthorizationsAsync(int companyId, CancellationToken ct = default);

    Task<Result<PettyCashFundResponseDto>> SaveFundWithResponsibleAsync(SavePettyCashFundLegacyRequest dto, CancellationToken ct = default);
    Task<Result<PettyCashFundResponseDto>> IncreaseFundAmountFromBankAsync(IncreasePettyCashFundAmountRequest dto, CancellationToken ct = default);
    Task<Result<string>> UndoBankLayoutByTokenAsync(UndoPettyCashLayoutByTokenRequest dto, CancellationToken ct = default);
    Task<Result<string>> CancelDisbursementReferenceAsync(CancelPettyCashDisbursementReferenceRequest dto, CancellationToken ct = default);

    Task<Result<IReadOnlyList<LegacyPettyCashCategoryDto>>> GetLegacyExpenseCategoriesAsync(int companyId, bool includeInactive = true, CancellationToken ct = default);
    Task<Result<(string Message, LegacyPettyCashCategoryDto Data)>> SaveLegacyExpenseCategoryAsync(SaveLegacyPettyCashCategoryRequest dto, CancellationToken ct = default);
    Task<Result<string>> DeleteLegacyExpenseCategoryAsync(int id, int companyId, string user = "SYSTEM", CancellationToken ct = default);

    Task<Result<PettyCashMovementOperationResult>> SavePettyCashMovementLegacyAsync(SavePettyCashMovementLegacyRequest request, CancellationToken ct = default);
    Task<Result<PettyCashMovementLegacyDto>> GetPettyCashMovementLegacyByIdAsync(int companyId, int id, CancellationToken ct = default);
    Task<Result<string>> DeletePettyCashMovementLegacyAsync(int companyId, int id, string user, CancellationToken ct = default);
    Task<Result<PettyCashMovementTaxOperationResult>> AddPettyCashMovementTaxLegacyAsync(SavePettyCashMovementTaxLegacyRequest request, CancellationToken ct = default);
    Task<Result<string>> DeletePettyCashMovementTaxLegacyAsync(int taxId, string user, CancellationToken ct = default);

    Task<Result<PettyCashMovementDetailResponseDto>> SavePettyCashMovementDetailLegacyAsync(SavePettyCashMovementDetailDto dto, CancellationToken ct = default);
    Task<Result<PettyCashMovementDetailResponseDto>> GetPettyCashMovementDetailByIdLegacyAsync(int companyId, int id, CancellationToken ct = default);
    Task<Result<string>> DeletePettyCashMovementDetailLegacyAsync(int companyId, int id, string user, CancellationToken ct = default);
    Task<Result<PettyCashMovementTaxOperationResult>> AddPettyCashDetailTaxLegacyAsync(AddPettyCashDetailTaxDto dto, CancellationToken ct = default);
    Task<Result<string>> DeletePettyCashDetailTaxLegacyAsync(int taxId, string user, CancellationToken ct = default);

    Task<Result<PettyCashCashMovementResponseDto>> SavePettyCashCashMovementLegacyAsync(SavePettyCashCashMovementDto dto, CancellationToken ct = default);
    Task<Result<PettyCashCashMovementResponseDto>> GetPettyCashCashMovementByIdLegacyAsync(int companyId, int id, CancellationToken ct = default);
    Task<Result<string>> DeletePettyCashCashMovementLegacyAsync(int companyId, int id, string user, CancellationToken ct = default);
    Task<Result<PettyCashMovementTaxOperationResult>> AddPettyCashCashMovementTaxLegacyAsync(AddPettyCashDetailTaxDto dto, CancellationToken ct = default);
    Task<Result<string>> DeletePettyCashCashMovementTaxLegacyAsync(int taxId, string user, CancellationToken ct = default);

    // D-01.108: abcTiposDeMovimiento (e_TipoMovimientoCaja)
    Task<Result<IReadOnlyList<PettyCashMovementTypeLegacyDto>>> ListPettyCashMovementTypesLegacyAsync(int companyId, string? nombre = null, bool includeHidden = true, CancellationToken ct = default);
    Task<Result<PettyCashMovementTypeLegacyDto>> GetPettyCashMovementTypeLegacyByIdAsync(int companyId, int id, CancellationToken ct = default);
    Task<Result<PettyCashMovementTypeLegacyDto>> SavePettyCashMovementTypeLegacyAsync(int companyId, SavePettyCashMovementTypeLegacyRequest request, string user, CancellationToken ct = default);
    Task<Result<string>> DeletePettyCashMovementTypeLegacyAsync(int companyId, int id, string user, CancellationToken ct = default);
}
