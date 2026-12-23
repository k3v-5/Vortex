namespace Vortex.Domain.Policies;

public interface IFuelDieselPolicy
{
    (bool IsValid, string Reason) ValidateOdometerProgression(decimal priorOdometer, decimal currentOdometer);
    (bool IsValid, string Severity, decimal VariancePct) ValidateEfficiencyVariance(decimal expectedEfficiency, decimal actualEfficiency);
    (bool IsValid, string Reason) ValidateInvoiceTolerance(decimal contractedAmount, decimal invoicedAmount);
    (bool IsValid, string Reason) ValidateMaxTankCapacity(string vehicleType, decimal litersRequested);
}
