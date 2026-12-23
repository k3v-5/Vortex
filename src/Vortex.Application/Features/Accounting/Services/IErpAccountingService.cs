using System.Collections.Generic;
using System.Threading.Tasks;
using Vortex.Application.Features.Accounting.Dtos;
using Vortex.Common.Results;

namespace Vortex.Application.Features.Accounting.Services;

public interface IErpAccountingService
{
    Task<ErpAccountingKpisDto> GetKpisAsync(int companyId);

    Task<IReadOnlyList<SapAccountConceptDto>> GetSapConceptsAsync(int companyId);
    Task<SapAccountConceptDto> CreateSapConceptAsync(CreateSapAccountConceptRequest request, int companyId);

    Task<IReadOnlyList<AccountingPeriodDto>> GetAccountingPeriodsAsync(int companyId);
    Task<AccountingPeriodDto> CreateAccountingPeriodAsync(CreateAccountingPeriodRequest request, int companyId);
    Task<AccountingPeriodDto> CloseAccountingPeriodAsync(CloseAccountingPeriodRequest request, int companyId);

    Task<IReadOnlyList<InProcessAccountingVoucherDto>> GetInProcessVouchersAsync(int companyId);
    Task<InProcessAccountingVoucherDto> CreateInProcessVoucherAsync(CreateInProcessVoucherRequest request, int companyId);
    Task<InProcessAccountingVoucherDto> PostAccountingVoucherAsync(PostAccountingVoucherRequest request, int companyId);

    Task<IReadOnlyList<CorporateBudgetPlanningDto>> GetCorporateBudgetsAsync(int companyId);
    Task<CorporateBudgetPlanningDto> CreateCorporateBudgetAsync(CreateCorporateBudgetRequest request, int companyId);

    Task<IReadOnlyList<InterAccountFundTransferDto>> GetInterAccountTransfersAsync(int companyId);
    Task<InterAccountFundTransferDto> ExecuteInterAccountTransferAsync(ExecuteInterAccountTransferRequest request, int companyId);

    Task<IReadOnlyList<FinancialBillingCutoffDto>> GetFinancialCutoffsAsync(int companyId);
    Task<FinancialBillingCutoffDto> CreateFinancialCutoffAsync(CreateFinancialBillingCutoffRequest request, int companyId);

    Task<IReadOnlyList<LogisticsAgingBalanceItemDto>> GetLogisticsAgingBalancesAsync(int companyId);
    Task<LogisticsAgingBalanceItemDto> RegisterLogisticsAgingBalanceAsync(RegisterLogisticsAgingBalanceRequest request, int companyId);

    Task<IReadOnlyList<CorporateExpenseCardDto>> GetCorporateExpenseCardsAsync(int companyId);
    Task<CorporateExpenseCardDto> CreateCorporateExpenseCardAsync(CreateCorporateExpenseCardRequest request, int companyId);
    Task<IReadOnlyList<ExpenseCardAssignmentDto>> GetCardAssignmentsAsync(int cardId, int companyId);
    Task<ExpenseCardAssignmentDto> AssignExpenseCardAsync(AssignExpenseCardRequest request, int companyId);

    Task<Result<LegacySapConceptResultDto>> SaveLegacySapConceptAsync(SaveLegacySapConceptRequest request, int companyId);
    Task<Result<string>> DeleteLegacySapConceptAsync(int id, int companyId, string user);
}
