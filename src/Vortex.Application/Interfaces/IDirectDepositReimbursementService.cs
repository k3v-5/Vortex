using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using Vortex.Application.Dtos;
using Vortex.Common.Results;

namespace Vortex.Application.Interfaces;

public interface IDirectDepositReimbursementService
{

    Task<Result<DirectDepositRequestDto>> CreateDirectDepositRequestAsync(CreateDirectDepositRequestDto request, int companyId, string createdBy, CancellationToken cancellationToken = default);
    Task<Result<DirectDepositRequestDto>> AuthorizeDirectDepositRequestAsync(AuthorizeDirectDepositRequestDto request, int companyId, string authorizedBy, CancellationToken cancellationToken = default);
    Task<Result<DirectDepositRequestDto>> DisperseDirectDepositRequestAsync(DisperseDirectDepositRequestDto request, int companyId, string dispersedBy, CancellationToken cancellationToken = default);
    Task<Result<DirectDepositRequestDto>> GetDirectDepositByIdAsync(int id, CancellationToken cancellationToken = default);
    Task<Result<List<DirectDepositRequestDto>>> GetDirectDepositsAsync(int companyId, string? status = null, int? beneficiaryId = null, string? search = null, CancellationToken cancellationToken = default);

    Task<Result<RouteExpenseReimbursementDto>> CreateRouteExpenseReimbursementAsync(CreateRouteExpenseReimbursementDto request, int companyId, string createdBy, CancellationToken cancellationToken = default);
    Task<Result<RouteExpenseReimbursementDto>> ReviewRouteExpenseReimbursementAsync(ReviewRouteExpenseReimbursementDto request, int companyId, string reviewedBy, CancellationToken cancellationToken = default);
    Task<Result<RouteExpenseReimbursementDto>> GetRouteExpenseReimbursementByIdAsync(int id, CancellationToken cancellationToken = default);
    Task<Result<List<RouteExpenseReimbursementDto>>> GetRouteExpenseReimbursementsAsync(int companyId, string? status = null, int? operatorId = null, string? search = null, CancellationToken cancellationToken = default);
    Task<Result<int>> DeleteUnfundedExpensesAsync(List<int> reimbursementIds, int companyId, string user, CancellationToken cancellationToken = default);

    Task<Result<DepositReturnRecordDto>> CreateDepositReturnRecordAsync(CreateDepositReturnRecordDto request, int companyId, string createdBy, CancellationToken cancellationToken = default);
    Task<Result<List<DepositReturnRecordDto>>> GetDepositReturnsAsync(int companyId, string? status = null, string? entityType = null, CancellationToken cancellationToken = default);

    Task<Result<AdditionalViaticoDepositDto>> CreateAdditionalViaticoDepositAsync(CreateAdditionalViaticoDepositDto request, int companyId, string createdBy, CancellationToken cancellationToken = default);
    Task<Result<AdditionalViaticoDepositDto>> AuthorizeAdditionalViaticoDepositAsync(AuthorizeAdditionalViaticoDepositDto request, int companyId, string authorizedBy, CancellationToken cancellationToken = default);
    Task<Result<List<AdditionalViaticoDepositDto>>> GetAdditionalViaticosAsync(int companyId, string? status = null, int? operatorId = null, CancellationToken cancellationToken = default);
    Task<Result<AdditionalViaticoDepositLegacyResultDto>> SaveAdditionalViaticoDepositLegacyAsync(SaveAdditionalViaticoDepositLegacyRequest request, int companyId, string user, CancellationToken cancellationToken = default);
    Task<Result<string>> CancelAdditionalViaticoDepositLegacyAsync(int id, int companyId, string? user, CancellationToken cancellationToken = default);
    Task<Result<List<AdditionalViaticoDepositDto>>> GetAdditionalViaticosByTripAssignmentAsync(int tripAssignmentId, int companyId, CancellationToken cancellationToken = default);

    Task<Result<PettyCashTreasuryDisbursementDto>> CreatePettyCashTreasuryDisbursementAsync(CreatePettyCashTreasuryDisbursementDto request, int companyId, string createdBy, CancellationToken cancellationToken = default);
    Task<Result<PettyCashTreasuryDisbursementDto>> GeneratePettyCashLayoutAsync(GeneratePettyCashLayoutDto request, int companyId, string generatedBy, CancellationToken cancellationToken = default);
    Task<Result<List<PettyCashTreasuryDisbursementDto>>> GetPettyCashDisbursementsAsync(int companyId, string? status = null, CancellationToken cancellationToken = default);

    Task<Result<BankDepositAgreementDto>> CreateBankDepositAgreementAsync(CreateBankDepositAgreementDto request, int companyId, string createdBy, CancellationToken cancellationToken = default);
    Task<Result<List<BankDepositAgreementDto>>> GetBankDepositAgreementsAsync(int companyId, bool onlyActive = true, CancellationToken cancellationToken = default);

    Task<Result<DirectDepositSummaryDto>> GetSummaryMetricsAsync(int companyId, CancellationToken cancellationToken = default);
    Task<Result<List<DirectDepositAuditLogDto>>> GetAuditLogsAsync(int companyId, string? entityType = null, int? entityId = null, CancellationToken cancellationToken = default);

    Task<Result<SimpleDirectDepositLegacyDto>> SaveSimpleDirectDepositLegacyAsync(SaveSimpleDirectDepositLegacyRequest request, int companyId, string user, CancellationToken ct = default);
    Task<Result<SimpleDirectDepositLegacyDto>> GetSimpleDirectDepositByIdLegacyAsync(int id, int companyId, CancellationToken ct = default);
    Task<Result<string>> DeleteSimpleDirectDepositLegacyAsync(int id, int companyId, string user, CancellationToken ct = default);

    Task<Result<IReadOnlyList<DirectDepositBankAccountLookupDto>>> ListTreasuryBankAccountsLegacyAsync(int companyId, CancellationToken ct = default);
    Task<Result<IReadOnlyList<CxpExpenseConceptLookupDto>>> ListCxpExpenseConceptsLegacyAsync(int companyId, CancellationToken ct = default);
    Task<Result<NextCheckNumberResultDto>> GetNextCheckNumberForBankAccountLegacyAsync(int bankAccountId, int companyId, CancellationToken ct = default);
    Task<Result<bool>> GetSkipPolicyFlagForBankAccountLegacyAsync(int bankAccountId, int companyId, CancellationToken ct = default);
    Task<Result<CompleteDirectDepositLegacyDto>> SaveCompleteDirectDepositLegacyAsync(SaveCompleteDirectDepositLegacyRequest request, int companyId, string user, CancellationToken ct = default);
    Task<Result<CompleteDirectDepositLegacyDto>> GetCompleteDirectDepositByIdLegacyAsync(int id, int companyId, CancellationToken ct = default);
    Task<Result<string>> DeleteCompleteDirectDepositLegacyAsync(int id, int companyId, string user, CancellationToken ct = default);
    Task<Result<IReadOnlyList<DirectDepositEvidenceDto>>> ListDirectDepositEvidencesLegacyAsync(int directDepositRequestId, int companyId, CancellationToken ct = default);
    Task<Result<DirectDepositEvidenceDto>> UploadDirectDepositEvidenceLegacyAsync(UploadDirectDepositEvidenceLegacyRequest request, int companyId, string user, CancellationToken ct = default);
    Task<Result<string>> DeleteDirectDepositEvidenceLegacyAsync(int evidenceId, int companyId, string user, CancellationToken ct = default);
    Task<Result<IReadOnlyList<DirectDepositLabelPrintDto>>> ListDirectDepositLabelPrintHistoryLegacyAsync(int directDepositRequestId, int companyId, CancellationToken ct = default);
    Task<Result<DirectDepositLabelPrintDto>> RecordDirectDepositLabelPrintLegacyAsync(RecordDirectDepositLabelPrintRequest request, int companyId, string user, CancellationToken ct = default);

    Task<Result<DirectDepositReimbursementRequestDto>> SaveReimbursementDepositRequestLegacyAsync(SaveReimbursementDepositRequestLegacy request, int companyId, string user, CancellationToken ct = default);
    Task<Result<DirectDepositReimbursementRequestDto>> GetReimbursementDepositRequestByIdLegacyAsync(int id, int companyId, CancellationToken ct = default);
    Task<Result<DirectDepositReimbursementRequestDto>> SubmitReimbursementDepositRequestLegacyAsync(int id, int companyId, string user, CancellationToken ct = default);
    Task<Result<IReadOnlyList<DirectDepositReimbursementRequestDto>>> PickReimbursementDepositRequestsLegacyAsync(int companyId, string? filter = null, string? user = null, bool showAll = false, CancellationToken ct = default);

    Task<Result<IReadOnlyList<TreasuryLayoutTemplateLegacyDto>>> GetPettyCashLayoutTemplatesLegacyAsync(int companyId, CancellationToken ct = default);
    Task<Result<TreasuryLayoutTemplateLegacyDto>> SavePettyCashLayoutTemplateLegacyAsync(SaveTreasuryLayoutTemplateLegacyRequest request, int companyId, string user, CancellationToken ct = default);
    Task<Result<IReadOnlyList<TreasuryLayoutBankAccountLookupDto>>> GetPettyCashLayoutBankAccountsLegacyAsync(int companyId, CancellationToken ct = default);
    Task<Result<IReadOnlyList<TreasuryLayoutDepositItemDto>>> GetPettyCashLayoutItemsLegacyAsync(int companyId, string? status = null, System.DateTime? fromDate = null, System.DateTime? toDate = null, string? search = null, CancellationToken ct = default);
    Task<Result<TreasuryLayoutDepositItemDto>> StagePettyCashLayoutItemLegacyAsync(StageTreasuryLayoutDepositItemRequest request, int companyId, string user, CancellationToken ct = default);
    Task<Result<TreasuryLayoutGeneratedBatchLegacyDto>> GeneratePettyCashBatchLayoutLegacyAsync(GenerateTreasuryLayoutBatchLegacyRequest request, int companyId, string user, CancellationToken ct = default);
    Task<Result<IReadOnlyList<TreasuryLayoutExecutionArchiveDto>>> GetPettyCashLayoutHistoryLegacyAsync(int companyId, string? batchToken = null, CancellationToken ct = default);
    Task<Result<IReadOnlyList<TreasuryLayoutDepositItemDto>>> SavePettyCashDepositReferenceLegacyAsync(SaveTreasuryDepositReferencesLegacyRequest request, int companyId, string user, CancellationToken ct = default);
    Task<Result<TreasuryLayoutDepositItemDto>> GeneratePettyCashPolicyWithoutReferenceLegacyAsync(GenerateTreasuryPolicyWithoutReferenceRequest request, int companyId, string user, CancellationToken ct = default);
    Task<Result<TreasuryLayoutDepositItemDto>> CancelPettyCashDepositReferenceLegacyAsync(CancelTreasuryDepositReferenceRequest request, int companyId, string user, CancellationToken ct = default);
    Task<Result<string>> CancelPettyCashLayoutDepositLegacyAsync(CancelTreasuryLayoutDepositRequest request, int companyId, string user, CancellationToken ct = default);
    Task<Result<int>> UndoPettyCashLayoutByTokenLegacyAsync(UndoTreasuryLayoutByTokenRequest request, int companyId, string user, CancellationToken ct = default);
}
