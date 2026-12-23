using Vortex.Common.Results;
using Vortex.Domain.Entities;

namespace Vortex.Domain.Policies;

public record PayrollCalculationResult(
    decimal BaseSalary,
    decimal KilometersPay,
    decimal DoubleArticulatedBonus,
    decimal PunctualityBonus,
    decimal Deductions,
    decimal NetPay,
    string PolicyApplied,
    string Notes);

public interface IPayrollPolicy
{
        Result ValidateOperatorEligibility(Employee employee, DateTime dispatchDate);

        Result<PayrollCalculationResult> CalculateDriverTripPay(
        Employee employee,
        decimal kilometersTraveled,
        bool isDoubleArticulated,
        int unjustifiedAbsences);
}
