using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using Vortex.Application.Dtos;
using Vortex.Common.Results;

namespace Vortex.Application.Interfaces;

public partial interface IEmployeeSeveranceService
{
    Task<Result<SeveranceDashboardSummaryDto>> GetDashboardSummaryAsync(int? companyId, CancellationToken cancellationToken = default);

    Task<Result<PagedResult<EmployeeSeveranceSettlementResponseDto>>> GetSettlementsAsync(SeveranceSettlementFilterDto filter, CancellationToken cancellationToken = default);

    Task<Result<EmployeeSeveranceSettlementResponseDto>> GetSettlementByIdAsync(int id, int? companyId, CancellationToken cancellationToken = default);

    Task<Result<EmployeeSeveranceSettlementResponseDto>> CalculateSeveranceSettlementAsync(CalculateSeveranceSettlementDto dto, CancellationToken cancellationToken = default);

    Task<Result<EmployeeSeveranceSettlementResponseDto>> CalculateSeveranceCalculationAsync(CalculateSeveranceSettlementDto dto, CancellationToken cancellationToken = default);

    Task<Result<EmployeeSeveranceSettlementResponseDto>> ApproveSeveranceSettlementAsync(ApproveSeveranceSettlementDto dto, int? companyId, CancellationToken cancellationToken = default);

    Task<Result<EmployeeSeveranceSettlementResponseDto>> DisburseSeveranceSettlementAsync(DisburseSeveranceSettlementDto dto, int? companyId, CancellationToken cancellationToken = default);

    Task<Result<EmployeeSeveranceSettlementResponseDto>> CreateDeductionItemAsync(AddSeveranceDeductionDto dto, int? companyId, CancellationToken cancellationToken = default);

    Task<Result<EmployeeSeveranceSettlementResponseDto>> DeleteDeductionItemAsync(int settlementId, int deductionId, int? companyId, CancellationToken cancellationToken = default);

    Task<Result<SeveranceConciliationAgreementDto>> ScheduleCfcrlAgreementAsync(ScheduleCfcrlAgreementDto dto, int? companyId, CancellationToken cancellationToken = default);

    Task<Result<SeveranceConciliationAgreementDto>> UpdateCfcrlAgreementStatusAsync(UpdateCfcrlAgreementStatusDto dto, int? companyId, CancellationToken cancellationToken = default);

    Task<Result<IReadOnlyList<SeveranceSeparationCauseCatalogDto>>> GetSeparationCausesAsync(int? companyId, CancellationToken cancellationToken = default);

    Task<Result<FiniquitoReceiptLegacyDto>> GetFiniquitoReceiptLegacyAsync(int companyId, int receiptId, CancellationToken cancellationToken = default);
    Task<Result<FiniquitoReceiptLegacyDto>> SaveFiniquitoReceiptLegacyAsync(SaveFiniquitoReceiptLegacyRequest request, CancellationToken cancellationToken = default);
    Task<Result<FiniquitoReceiptLegacyDto>> AddFiniquitoConceptLegacyAsync(int receiptId, AddFiniquitoConceptLegacyRequest request, CancellationToken cancellationToken = default);
    Task<Result<FiniquitoReceiptLegacyDto>> DeleteFiniquitoConceptLegacyAsync(int receiptId, int companyId, int conceptItemId, bool isPerception, string? user, CancellationToken cancellationToken = default);
    Task<Result<FiniquitoReceiptLegacyDto>> RecalculateFiniquitoLegacyAsync(int receiptId, RecalculateFiniquitoLegacyRequest request, CancellationToken cancellationToken = default);
    Task<Result<FiniquitoReceiptLegacyDto>> AuthorizeFiniquitoLegacyAsync(int receiptId, AuthorizeFiniquitoLegacyRequest request, CancellationToken cancellationToken = default);
    Task<Result<FiniquitoReceiptLegacyDto>> UnauthorizeFiniquitoLegacyAsync(int receiptId, AuthorizeFiniquitoLegacyRequest request, CancellationToken cancellationToken = default);
    Task<Result<string>> DeleteFiniquitoReceiptLegacyAsync(int receiptId, int companyId, string? user, CancellationToken cancellationToken = default);

    // Sub-lote D-01.53 (abcFiniquito2.aspx — Finiquito No Fiscal)
    Task<Result<FiniquitoNoFiscalReceiptLegacyDto>> GetFiniquitoNoFiscalLegacyAsync(int companyId, int receiptId, CancellationToken cancellationToken = default);
    Task<Result<FiniquitoNoFiscalReceiptLegacyDto>> SaveFiniquitoNoFiscalLegacyAsync(SaveFiniquitoReceiptLegacyRequest request, CancellationToken cancellationToken = default);
    Task<Result<FiniquitoNoFiscalReceiptLegacyDto>> RecalculateFiniquitoNoFiscalLegacyAsync(int receiptId, RecalculateFiniquitoLegacyRequest request, CancellationToken cancellationToken = default);
    Task<Result<FiniquitoNoFiscalReceiptLegacyDto>> RegenerateFiniquitoNoFiscalAmountsLegacyAsync(int receiptId, AuthorizeFiniquitoLegacyRequest request, CancellationToken cancellationToken = default);
    Task<Result<FiniquitoNoFiscalReceiptLegacyDto>> AuthorizeFiniquitoNoFiscalLegacyAsync(int receiptId, AuthorizeFiniquitoLegacyRequest request, CancellationToken cancellationToken = default);
    Task<Result<FiniquitoNoFiscalReceiptLegacyDto>> UnauthorizeFiniquitoNoFiscalLegacyAsync(int receiptId, AuthorizeFiniquitoLegacyRequest request, CancellationToken cancellationToken = default);
}
