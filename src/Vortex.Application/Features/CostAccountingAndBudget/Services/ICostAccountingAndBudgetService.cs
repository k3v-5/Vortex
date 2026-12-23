using Vortex.Application.Features.CostAccountingAndBudget.DTOs;
using Vortex.Common.Results;

namespace Vortex.Application.Features.CostAccountingAndBudget.Services;

public interface ICostAccountingAndBudgetService
{

    Task<Result<CostAccountingKpiDto>> GetKpisAsync(int companyId, CancellationToken cancellationToken = default);

    Task<Result<PagedResult<CostCenterDto>>> GetCostCentersAsync(int companyId, int pageNumber = 1, int pageSize = 20, string? status = null, CancellationToken cancellationToken = default);
    Task<Result<CostCenterDto>> GetCostCenterByIdAsync(int id, int companyId, CancellationToken cancellationToken = default);
    Task<Result<CostCenterDto>> CreateCostCenterAsync(CreateCostCenterRequest request, string userName, CancellationToken cancellationToken = default);
    Task<Result<CostCenterDto>> UpdateCostCenterAsync(UpdateCostCenterRequest request, string userName, CancellationToken cancellationToken = default);
    Task<Result<LegacyCostCenterResultDto>> SaveLegacyCostCenterAsync(int companyId, SaveLegacyCostCenterRequest request, string userName, CancellationToken cancellationToken = default);
    Task<Result<string>> DeleteLegacyCostCenterAsync(int companyId, int id, string userName, CancellationToken cancellationToken = default);
    Task<Result<LegacyCostCenterResultDto>> SaveSimpleCostCenterAsync(int companyId, SaveLegacySimpleCostCenterRequest request, string userName, CancellationToken cancellationToken = default);
    Task<Result<string>> DeleteSimpleCostCenterAsync(int companyId, int id, string userName, CancellationToken cancellationToken = default);

    Task<Result<PagedResult<AnnualBudgetDto>>> GetAnnualBudgetsAsync(int companyId, int? fiscalYear = null, int pageNumber = 1, int pageSize = 20, CancellationToken cancellationToken = default);
    Task<Result<AnnualBudgetDto>> CreateAnnualBudgetAsync(CreateAnnualBudgetRequest request, string userName, CancellationToken cancellationToken = default);
    Task<Result<AnnualBudgetDto>> CreateBudgetExecutionAsync(int budgetId, decimal executedAmount, int companyId, string userName, CancellationToken cancellationToken = default);

    Task<Result<PagedResult<BudgetOperationalGoalDto>>> GetBudgetGoalsAsync(int companyId, int? fiscalYear = null, int pageNumber = 1, int pageSize = 20, CancellationToken cancellationToken = default);
    Task<Result<BudgetOperationalGoalDto>> CreateBudgetGoalAsync(CreateBudgetGoalRequest request, string userName, CancellationToken cancellationToken = default);

    Task<Result<PagedResult<FinancialRatioAnalysisDto>>> GetFinancialRatiosAsync(int companyId, string? fiscalPeriod = null, int pageNumber = 1, int pageSize = 20, CancellationToken cancellationToken = default);
    Task<Result<FinancialRatioAnalysisDto>> CalculateFinancialRatiosAsync(CalculateFinancialRatiosRequest request, CancellationToken cancellationToken = default);

    Task<Result<PagedResult<CashFlowForecastScheduleDto>>> GetCashFlowForecastsAsync(int companyId, string? forecastType = null, int pageNumber = 1, int pageSize = 20, CancellationToken cancellationToken = default);
    Task<Result<CashFlowForecastScheduleDto>> CreateCashFlowForecastAsync(CreateCashFlowForecastRequest request, string userName, CancellationToken cancellationToken = default);
    Task<Result<CashFlowForecastScheduleDto>> ReconcileCashFlowForecastAsync(ReconcileCashFlowForecastRequest request, string userName, CancellationToken cancellationToken = default);

    Task<Result<PagedResult<TaxFuelIepsCostParameterDto>>> GetTaxFuelIepsParametersAsync(int companyId, int pageNumber = 1, int pageSize = 20, CancellationToken cancellationToken = default);
    Task<Result<TaxFuelIepsCostParameterDto>> CreateTaxFuelIepsParameterAsync(CreateTaxFuelIepsCostParameterRequest request, string userName, CancellationToken cancellationToken = default);
    Task<Result<List<FuelTypeCatalogLegacyDto>>> GetFuelTypesCatalogLegacyAsync(int companyId, CancellationToken cancellationToken = default);
    Task<Result<TaxFuelIepsCostParameterDto>> GetTaxFuelIepsByIdLegacyAsync(int companyId, int id, CancellationToken cancellationToken = default);
    Task<Result<TaxFuelIepsCostParameterDto>> UpdateTaxFuelIepsLegacyAsync(int companyId, int id, SaveTaxFuelIepsLegacyRequest request, string userName, CancellationToken cancellationToken = default);
    Task<Result<string>> DeleteTaxFuelIepsLegacyAsync(int companyId, int id, string userName, CancellationToken cancellationToken = default);

    Task<Result<IReadOnlyList<AnnualBudgetDto>>> GetAnnualBudgetLegacyByYearAsync(int companyId, int fiscalYear, CancellationToken cancellationToken = default);
    Task<Result<Vortex.Application.Dtos.SaveAnnualBudgetBatchLegacyResultDto>> SaveAnnualBudgetBatchLegacyAsync(Vortex.Application.Dtos.SaveAnnualBudgetBatchLegacyRequest request, CancellationToken cancellationToken = default);
    Task<Result<IReadOnlyList<BudgetOperationalGoalDto>>> GetBudgetGoalsLegacyByYearAsync(int companyId, int fiscalYear, CancellationToken cancellationToken = default);
    Task<Result<Vortex.Application.Dtos.SaveBudgetGoalsBatchLegacyResultDto>> SaveBudgetGoalsBatchLegacyAsync(Vortex.Application.Dtos.SaveBudgetGoalsBatchLegacyRequest request, CancellationToken cancellationToken = default);
}
