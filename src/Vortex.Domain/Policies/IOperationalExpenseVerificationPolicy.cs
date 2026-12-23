using Vortex.Common.Results;

namespace Vortex.Domain.Policies;

public interface IOperationalExpenseVerificationPolicy
{
    int CompanyId { get; }
    string PolicyCode { get; }
    string PolicyName { get; }
    int MaxDaysToVerifyExpense { get; }
    decimal MaxNonDeductibleCashAllowanceMxn { get; }
    decimal AmountThresholdRequiringSoxHmacMxn { get; }
    decimal MaxPayrollAgreementDeductionRatioPercent { get; }
    bool RequireXmlUuidForHighwayExpenses { get; }

    Result<bool> ValidateExpenseReceiptVerification(
        string documentType,
        decimal netAmountMxn,
        bool isFiscalDeductible,
        string? cfdiUuid,
        string? authorizationTokenHmac);

    Result<bool> ValidateBalanceToAgreementConversion(
        decimal pendingBalanceMxn,
        int installmentsCount,
        string? authorizationTokenHmac);
}
