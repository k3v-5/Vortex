namespace Vortex.Domain.Policies;

public interface ICostAccountingAndBudgetPolicy
{
        decimal GetMaxBudgetVarianceTolerancePercentage(int companyId);

        bool EnforceCostCenterRequiredOnTransactions(int companyId);

        int GetCashFlowForecastHorizonDays(int companyId);

        decimal GetMaxAllowableFuelIepsIncentive(int companyId);

        (bool IsValid, string Reason) ValidateBudgetVariance(decimal budgeted, decimal executed, int companyId);

        (bool IsValid, string Reason) ValidateFuelIepsQuota(decimal incentiveAmount, decimal quotaAmount, int companyId);
}
