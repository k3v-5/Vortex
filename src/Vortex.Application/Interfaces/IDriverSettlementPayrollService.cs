using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using Vortex.Application.Dtos;
using Vortex.Common.Results;
using Vortex.Domain.Common;

namespace Vortex.Application.Interfaces;

public partial interface IDriverSettlementPayrollService
{
    Task<DriverSettlementSummaryKpiDto> GetSummaryAsync(int? companyId = null, CancellationToken cancellationToken = default);

    Task<List<DriverPayrollSettlementDto>> GetSettlementsAsync(
        int? companyId = null,
        string? filtro = null,
        int? driverId = null,
        string? status = null,
        CancellationToken cancellationToken = default);

    Task<Result<DriverPayrollSettlementDto>> GetSettlementByIdAsync(int id, int? companyId = null, CancellationToken cancellationToken = default);

    Task<Result<DriverPayrollSettlementDto>> CreateSettlementAsync(CreateDriverPayrollSettlementDto dto, CancellationToken cancellationToken = default);

    Task<Result<DriverPayrollSettlementDto>> AuthorizeSettlementAsync(AuthorizeDriverPayrollSettlementDto dto, CancellationToken cancellationToken = default);

    Task<Result<DriverPayrollSettlementDto>> RevokeSettlementAsync(RevokeDriverPayrollSettlementDto dto, CancellationToken cancellationToken = default);

    Task<Result<bool>> CancelSettlementAsync(CancelDriverPayrollSettlementDto dto, CancellationToken cancellationToken = default);

    Task<Result<DriverSettlementBonusDetailDto>> CreateBonusAsync(AddSettlementBonusDto dto, CancellationToken cancellationToken = default);

    Task<Result<DriverSettlementExpenseLineDto>> CreateExpenseAsync(AddSettlementExpenseDto dto, CancellationToken cancellationToken = default);

    Task<Result<DriverSettlementDocumentAuditDto>> AuditDocumentAsync(AuditSettlementDocumentDto dto, CancellationToken cancellationToken = default);

    Task<List<DriverSettlementBankBatchDto>> GetBankBatchesAsync(int? companyId = null, CancellationToken cancellationToken = default);

    Task<Result<DriverSettlementBankBatchDto>> GenerateBankBatchAsync(GenerateBankBatchDto dto, CancellationToken cancellationToken = default);

    Task<Result<DriverPayrollSettlementDto>> StampCfdiAsync(int id, int companyId, string user, CancellationToken cancellationToken = default);

    Task<Result<IReadOnlyList<Vortex.Application.Dtos.SettlementExpenseConceptLegacyDto>>> GetSettlementExpenseConceptsLegacyAsync(int companyId, string? filter = null, CancellationToken cancellationToken = default);
    Task<Result<(string Message, Vortex.Application.Dtos.SettlementExpenseConceptLegacyDto Data)>> SaveSettlementExpenseConceptLegacyAsync(Vortex.Application.Dtos.SaveSettlementExpenseConceptLegacyRequest request, CancellationToken cancellationToken = default);
    Task<Result<string>> DeleteSettlementExpenseConceptLegacyAsync(int companyId, int id, string user, CancellationToken cancellationToken = default);

    Task<Result<IReadOnlyList<SettlementExpenseConceptV9LegacyDto>>> GetSettlementExpenseConceptsV9LegacyAsync(int companyId, string? filter = null, CancellationToken cancellationToken = default);
    Task<Result<(string Message, SettlementExpenseConceptV9LegacyDto Data)>> SaveSettlementExpenseConceptV9LegacyAsync(SaveSettlementExpenseConceptV9LegacyRequest request, CancellationToken cancellationToken = default);
    Task<Result<string>> DeleteSettlementExpenseConceptWithLockLegacyAsync(int companyId, int id, string user, CancellationToken cancellationToken = default);
    Task<Result<IReadOnlyList<SettlementConceptRuleLegacyDto>>> GetSettlementConceptRulesLegacyAsync(int companyId, int conceptId, CancellationToken cancellationToken = default);
    Task<Result<string>> SaveSettlementConceptRuleLegacyAsync(SaveSettlementConceptRuleLegacyRequest request, CancellationToken cancellationToken = default);

    Task<Result<IReadOnlyList<SettlementBonusBenefitRuleLegacyDto>>> ListSettlementBonusBenefitRulesLegacyAsync(int companyId, int? workerEmployeeId = null, int? salaryTabulatorCatalogId = null, CancellationToken cancellationToken = default);
    Task<Result<string>> SaveSettlementBonusBenefitRuleLegacyAsync(SaveSettlementBonusBenefitRuleLegacyRequest request, CancellationToken cancellationToken = default);
    Task<Result<string>> DeleteSettlementBonusBenefitRuleLegacyAsync(int companyId, int id, string user, CancellationToken cancellationToken = default);

    Task<Result<IReadOnlyList<SettlementTreasuryBankAccountOptionDto>>> GetSettlementBankAccountsLegacyAsync(int companyId, string scope, CancellationToken cancellationToken = default);
    Task<Result<IReadOnlyList<SettlementTreasuryDepositItemDto>>> GetSettlementLayoutItemsLegacyAsync(SettlementTreasuryLayoutFilterDto filter, CancellationToken cancellationToken = default);
    Task<Result<SettlementTreasuryDepositItemDto>> StageSettlementTreasuryItemLegacyAsync(StageSettlementTreasuryItemRequest request, CancellationToken cancellationToken = default);
    Task<Result<GenerateSettlementLayoutBatchResultDto>> GenerateSettlementLayoutBatchLegacyAsync(GenerateSettlementLayoutBatchRequest request, CancellationToken cancellationToken = default);
    Task<Result<int>> GetLastCheckNumberLegacyAsync(int companyId, int withdrawalBankAccountId, CancellationToken cancellationToken = default);
    Task<Result<SettlementPolicyPeriodResultDto>> SaveSettlementDepositReferenceLegacyAsync(SaveSettlementDepositReferenceRequest request, CancellationToken cancellationToken = default);
    Task<Result<SaveSettlementMassiveReferencesResultDto>> SaveSettlementMassiveReferencesLegacyAsync(SaveSettlementMassiveReferencesRequest request, CancellationToken cancellationToken = default);
    Task<Result<SettlementTreasuryDepositItemDto>> GenerateSettlementPolicyWithoutReferenceLegacyAsync(GenerateSettlementPolicyWithoutRefRequest request, CancellationToken cancellationToken = default);
    Task<Result<string>> RemoveSettlementDepositEvidenceLegacyAsync(int companyId, string scope, int depositItemId, string user, CancellationToken cancellationToken = default);
    Task<Result<SettlementTreasuryDepositItemDto>> CancelSettlementReferenceLegacyAsync(CancelSettlementReferenceOrDepositRequest request, CancellationToken cancellationToken = default);
    Task<Result<string>> CancelSettlementDepositLegacyAsync(CancelSettlementReferenceOrDepositRequest request, CancellationToken cancellationToken = default);
    Task<Result<int>> UndoSettlementLayoutTokenLegacyAsync(UndoSettlementLayoutTokenRequest request, CancellationToken cancellationToken = default);
    Task<Result<SettlementTimbradoCheckDto>> CheckSettlementTimbradoLegacyAsync(int companyId, string scope, int depositItemId, CancellationToken cancellationToken = default);
    Task<Result<SettlementCheckLabelPrintDto>> PrintSettlementCheckLabelLegacyAsync(int companyId, string scope, int depositItemId, string user, CancellationToken cancellationToken = default);

    Task<Result<IReadOnlyList<SettlementSupportTypeDto>>> ListSettlementSupportTypesLegacyAsync(int companyId, string? search = null, CancellationToken cancellationToken = default);
    Task<Result<SettlementSupportTypeDto>> GetSettlementSupportTypeByIdLegacyAsync(int companyId, int id, CancellationToken cancellationToken = default);
    Task<Result<SettlementSupportTypeDto>> SaveSettlementSupportTypeLegacyAsync(int companyId, SaveSettlementSupportTypeRequest request, string user, CancellationToken cancellationToken = default);
    Task<Result<string>> DeleteSettlementSupportTypeLegacyAsync(int companyId, int id, string user, CancellationToken cancellationToken = default);

    // Sub-lot D-01.204: L1110 brwReporteliquidacion.aspx & L1111 brwReporteLiquidacionesTimbradas.aspx
    Task<Result<DriverSettlementsReportResultLegacyDto>> QueryDriverSettlementsReportLegacyAsync(int companyId, int? settlementId = null, string? driverName = null, int? driverEmployeeId = null, System.DateTime? startDateUtc = null, System.DateTime? endDateUtc = null, string? folio = null, string? statusMode = null, System.DateTime? stampStartDateUtc = null, System.DateTime? stampEndDateUtc = null, string? bankReference = null, CancellationToken ct = default);
    Task<Result<BatchSettlementOperationResultLegacyDto>> ExecuteBatchSettlementOperationLegacyAsync(BatchSettlementOperationLegacyRequest request, CancellationToken ct = default);
    Task<Result<StampedOrNegativeSettlementsReportResultLegacyDto>> QueryStampedOrNegativeSettlementsReportLegacyAsync(int companyId, string? operatorName = null, System.DateTime? startDateUtc = null, System.DateTime? endDateUtc = null, string? mode = null, CancellationToken ct = default);
    Task<Result<BatchStampPositiveNegativeResultLegacyDto>> BatchStampPositiveNegativeSettlementsLegacyAsync(BatchStampPositiveNegativeLegacyRequest request, CancellationToken ct = default);
}
