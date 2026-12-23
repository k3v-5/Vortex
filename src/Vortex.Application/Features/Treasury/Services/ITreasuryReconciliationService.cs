using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using Vortex.Common.Results;
using Vortex.Application.Features.Treasury.DTOs;

namespace Vortex.Application.Features.Treasury.Services;

public interface ITreasuryReconciliationService
{
    Task<Result<List<CorporateBankAccountDto>>> GetBankAccountsAsync(int companyId, CancellationToken ct = default);
    Task<Result<CorporateBankAccountDto>> CreateBankAccountAsync(int companyId, CreateCorporateBankAccountRequest request, CancellationToken ct = default);
    Task<Result<CorporateBankAccountDto>> UpdateBankAccountAsync(int companyId, UpdateCorporateBankAccountRequest request, CancellationToken ct = default);

    Task<Result<List<BankMovementTransactionDto>>> GetBankMovementsAsync(int companyId, int? accountId, DateTime? fromDate, DateTime? toDate, CancellationToken ct = default);
    Task<Result<BankMovementTransactionDto>> CreateBankMovementAsync(int companyId, RegisterBankMovementRequest request, CancellationToken ct = default);
    Task<Result<BankMovementTransactionDto>> TransferBetweenAccountsAsync(int companyId, TransferBetweenAccountsRequest request, CancellationToken ct = default);

    Task<Result<List<ManualBankReconciliationBatchDto>>> GetReconciliationBatchesAsync(int companyId, int? accountId, int? fiscalYear, CancellationToken ct = default);
    Task<Result<ManualBankReconciliationBatchDto>> CreateReconciliationBatchAsync(int companyId, CreateReconciliationBatchRequest request, CancellationToken ct = default);
    Task<Result<ManualBankReconciliationBatchDto>> ApproveReconciliationBatchAsync(int companyId, ApproveReconciliationBatchRequest request, CancellationToken ct = default);
    Task<Result<bool>> MatchBankMovementsAsync(int companyId, MatchBankMovementsRequest request, CancellationToken ct = default);

    Task<Result<List<CashFlowCategoryBudgetDto>>> GetCashFlowBudgetsAsync(int companyId, CancellationToken ct = default);
    Task<Result<CashFlowCategoryBudgetDto>> UpdateCashFlowBudgetAsync(int companyId, UpsertCashFlowBudgetRequest request, CancellationToken ct = default);

    Task<Result<List<TreasuryLayOutBatchDto>>> GetTreasuryLayoutsAsync(int companyId, CancellationToken ct = default);
    Task<Result<TreasuryLayOutBatchDto>> GenerateTreasuryLayoutAsync(int companyId, GenerateTreasuryDispersalLayoutRequest request, CancellationToken ct = default);
    Task<Result<TreasuryLayOutBatchDto>> DisperseTreasuryLayoutAsync(int companyId, DisperseTreasuryLayoutRequest request, CancellationToken ct = default);

    Task<Result<List<WorkerMedicalDisabilityDto>>> GetWorkerDisabilitiesAsync(int companyId, int? employeeId, CancellationToken ct = default);
    Task<Result<WorkerMedicalDisabilityDto>> CreateWorkerDisabilityAsync(int companyId, RegisterWorkerDisabilityRequest request, CancellationToken ct = default);
    Task<Result<WorkerMedicalDisabilityDto>> CreateSuaDisabilityIncidentAsync(int companyId, RegisterSuaDisabilityIncidentRequest request, CancellationToken ct = default);

    Task<Result<BankMovementTransactionDto>> LinkDepositToTripAsync(int companyId, LinkDepositToTripRequest request, CancellationToken ct = default);
    Task<Result<BankMovementTransactionDto>> AuthorizePensionDisbursementAsync(int companyId, AuthorizePensionDisbursementRequest request, CancellationToken ct = default);
    Task<Result<BankMovementTransactionDto>> ResolveSpeiReturnAsync(int companyId, ResolveSpeiReturnRequest request, CancellationToken ct = default);

    Task<Result<TreasurySummaryKpiDto>> GetTreasurySummaryKpisAsync(int companyId, CancellationToken ct = default);

    Task<Result<IReadOnlyList<Vortex.Application.Dtos.WorkerDisabilityLegacyDto>>> GetWorkerDisabilitiesLegacyAsync(int companyId, int? employeeId, string? filter, CancellationToken ct = default);
    Task<Result<Vortex.Application.Dtos.WorkerDisabilityLegacyDto>> GetWorkerDisabilityLegacyByIdAsync(int id, int companyId, CancellationToken ct = default);
    Task<Result<Vortex.Application.Dtos.WorkerDisabilityLegacyDto>> SaveWorkerDisabilityLegacyAsync(int companyId, Vortex.Application.Dtos.SaveWorkerDisabilityLegacyRequest request, CancellationToken ct = default);
    Task<Result<Vortex.Application.Dtos.WorkerDisabilityLegacyDto>> AuthorizeWorkerDisabilityLegacyAsync(int companyId, int id, bool authorize, string? user, CancellationToken ct = default);
    Task<Result<string>> DeleteWorkerDisabilityLegacyAsync(int companyId, int id, string? user, CancellationToken ct = default);

    Task<Result<IReadOnlyList<Vortex.Application.Dtos.TreasuryLayoutDepositItemDto>>> GetTreasuryAdvanceExpenseSelectionLegacyAsync(int companyId, string? depositKind = null, string? status = null, int? bankId = null, int? employeeId = null, string? businessUnit = null, DateTime? fromDate = null, DateTime? toDate = null, string? search = null, CancellationToken ct = default);
    Task<Result<IReadOnlyList<Vortex.Application.Dtos.TreasuryLayoutBankAccountLookupDto>>> GetTreasuryWithdrawalBankAccountsLegacyAsync(int companyId, string? treasuryType = null, CancellationToken ct = default);
    Task<Result<IReadOnlyList<Vortex.Application.Dtos.TreasuryBusinessUnitLookupDto>>> GetTreasuryBusinessUnitsLegacyAsync(int companyId, CancellationToken ct = default);
    Task<Result<Vortex.Application.Dtos.TreasuryLayoutDepositItemDto>> StageTreasuryAdvanceExpenseItemLegacyAsync(Vortex.Application.Dtos.StageTreasuryLayoutDepositItemRequest request, int companyId, string user, CancellationToken ct = default);
    Task<Result<Vortex.Application.Dtos.TreasuryLayoutValidationResultDto>> ValidateTreasuryLayoutSelectionLegacyAsync(int companyId, Vortex.Application.Dtos.ValidateTreasuryLayoutRequest request, CancellationToken ct = default);
    Task<Result<Vortex.Application.Dtos.TreasuryLayoutGeneratedBatchLegacyDto>> GenerateTreasuryAdvanceExpenseLayoutLegacyAsync(int companyId, Vortex.Application.Dtos.GenerateTreasuryLayoutBatchLegacyRequest request, string user, CancellationToken ct = default);
    Task<Result<Vortex.Application.Dtos.LastCheckNumberLegacyDto>> GetLastCheckNumberForBankAccountLegacyAsync(int companyId, int bankAccountId, CancellationToken ct = default);
    Task<Result<IReadOnlyList<Vortex.Application.Dtos.TreasuryLayoutDepositItemDto>>> SaveTreasuryDepositReferencesLegacyAsync(int companyId, Vortex.Application.Dtos.SaveTreasuryDepositReferencesLegacyRequest request, string user, CancellationToken ct = default);
    Task<Result<Vortex.Application.Dtos.TreasuryLayoutDepositItemDto>> GenerateTreasuryPolicyWithoutReferenceLegacyAsync(int companyId, Vortex.Application.Dtos.GenerateTreasuryPolicyWithoutReferenceRequest request, string user, CancellationToken ct = default);
    Task<Result<Vortex.Application.Dtos.TreasuryLayoutDepositItemDto>> CancelTreasuryDepositReferenceLegacyAsync(int companyId, Vortex.Application.Dtos.CancelTreasuryDepositReferenceRequest request, string user, CancellationToken ct = default);
    Task<Result<string>> CancelTreasuryLayoutDepositLegacyAsync(int companyId, Vortex.Application.Dtos.CancelTreasuryLayoutDepositRequest request, string user, CancellationToken ct = default);
    Task<Result<int>> UndoTreasuryLayoutByTokenLegacyAsync(int companyId, Vortex.Application.Dtos.UndoTreasuryLayoutByTokenRequest request, string user, CancellationToken ct = default);
    Task<Result<Vortex.Application.Dtos.TreasuryLayoutExportResultDto>> ExportTreasuryLayoutReferencesLegacyAsync(int companyId, string? batchToken = null, DateTime? fromDate = null, DateTime? toDate = null, CancellationToken ct = default);

    Task<Result<IReadOnlyList<Vortex.Application.Dtos.TreasuryLayoutDepositItemDto>>> GetViaticosTreasurySelectionLegacyAsync(int companyId, string? status = null, int? bankId = null, int? employeeId = null, DateTime? fromDate = null, DateTime? toDate = null, string? search = null, CancellationToken ct = default);
    Task<Result<Vortex.Application.Dtos.TreasuryLayoutDepositItemDto>> StageViaticosDepositFromAdvanceLegacyAsync(Vortex.Application.Dtos.StageViaticosDepositFromAdvanceRequest request, CancellationToken ct = default);
    Task<Result<Vortex.Application.Dtos.ViaticosLayoutGeneratedBatchLegacyDto>> GenerateViaticosTreasuryLayoutBatchLegacyAsync(Vortex.Application.Dtos.GenerateViaticosLayoutBatchLegacyRequest request, CancellationToken ct = default);
    Task<Result<string>> DeleteUnpaidViaticoDepositLegacyAsync(int companyId, int depositItemId, string user, CancellationToken ct = default);
    Task<Result<IReadOnlyList<Vortex.Application.Dtos.TreasuryLayoutDepositItemDto>>> SaveViaticosDepositReferencesLegacyAsync(int companyId, Vortex.Application.Dtos.SaveTreasuryDepositReferencesLegacyRequest request, string user, CancellationToken ct = default);
    Task<Result<Vortex.Application.Dtos.TreasuryLayoutDepositItemDto>> GenerateViaticosPolicyWithoutReferenceLegacyAsync(int companyId, Vortex.Application.Dtos.GenerateTreasuryPolicyWithoutReferenceRequest request, string user, CancellationToken ct = default);
    Task<Result<string>> CancelViaticosDepositLegacyAsync(int companyId, Vortex.Application.Dtos.CancelTreasuryLayoutDepositRequest request, string user, CancellationToken ct = default);
    Task<Result<int>> UndoViaticosLayoutByTokenLegacyAsync(int companyId, Vortex.Application.Dtos.UndoTreasuryLayoutByTokenRequest request, string user, CancellationToken ct = default);
    Task<Result<IReadOnlyList<Vortex.Application.Dtos.ViaticosPolicyPrintItemDto>>> GetViaticosPolicyPrintSummaryLegacyAsync(int companyId, IReadOnlyList<int> depositItemIds, CancellationToken ct = default);
}
