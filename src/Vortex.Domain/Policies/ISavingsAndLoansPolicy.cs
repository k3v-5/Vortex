namespace Vortex.Domain.Policies;

public interface ISavingsAndLoansPolicy
{
        bool ValidateLoanApplication(
        decimal requestedAmount,
        decimal currentSavingsBalance,
        int installments,
        out decimal calculatedInterestRate,
        out string error);

        bool ValidateEconomicSupport(
        string supportType,
        decimal amount,
        bool isNonRefundable,
        out string error);

        bool ValidateBiweeklyContribution(
        decimal biweeklyAmount,
        decimal workerSalary,
        out string error);
}
