using Vortex.Common.Results;

namespace Vortex.Domain.Policies;

public interface IFinancialStatementPolicy
{
    int CompanyId { get; }
    string PolicyCode { get; }
    string PolicyName { get; }
    decimal MaxAllowedBudgetVariancePercent { get; }
    int MaxDaysForMonthlyClosingGracePeriod { get; }
    bool RequireHmacSha256ApprovalForFinancialStatements { get; }
    bool RequireSatGroupCodeValidationOnAllAccounts { get; }
    decimal ThresholdAmountForDualSignatureReclassificationMxn { get; }
    string DefaultPrefix { get; }
    string DefaultAccountantName { get; }
    string DefaultProfessionalLicense { get; }
    string DefaultAuthorizerName { get; }
    string DefaultAuthorizerPosition { get; }
    string DefaultStrictClosingControl { get; }
    string DefaultMonthlyGraceDaysParam { get; }
    decimal DefaultNetRevenueKpi { get; }
    decimal DefaultGrossProfitKpi { get; }
    decimal DefaultOperatingIncomeKpi { get; }
    decimal DefaultNetIncomeKpi { get; }
    decimal DefaultTotalAssetsKpi { get; }
    decimal DefaultTotalLiabilitiesKpi { get; }
    decimal DefaultBaseMonthRevenue { get; }
    decimal GetInitialAccountBalance(string accountNumber);

    Result<bool> ValidateFinancialStatementPublishing(
        string statementType,
        int fiscalYear,
        int fiscalMonth,
        decimal totalAssets,
        decimal totalLiabilitiesAndEquity,
        string? approvalTokenHmac);

    Result<bool> ValidateAccountingPeriodClosure(
        int fiscalYear,
        int fiscalMonth,
        bool hasUnbalancedEntries,
        string? authorizationTokenHmac);

    Result<bool> ValidateAccountMovementReclassification(
        decimal amountMxn,
        string sourceAccount,
        string targetAccount,
        string? authorizationTokenHmac);
}
