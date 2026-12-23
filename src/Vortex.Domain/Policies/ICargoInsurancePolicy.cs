using System;

namespace Vortex.Domain.Policies;

public interface ICargoInsurancePolicy
{
    int CompanyId { get; }
    string CompanyName { get; }
    decimal DefaultDeductibleMaterialDamagePercent { get; }
    decimal DefaultDeductibleTotalTheftPercent { get; }
    decimal DefaultDeductibleCargoPercent { get; }
    bool RequiresMandatoryAllRiskCargoInsurance();
    bool RequiresCrossBorderDotEndorsement();

    (decimal InsuranceCovered, decimal OperatorLiability, decimal CompanyAbsorbed) CalculateClaimLiabilityDistribution(
        decimal totalDamageCost,
        decimal deductibleRatePercent,
        bool isOperatorNegligent,
        decimal operatorMonthlySalary);
}

public class DefaultCargoInsurancePolicy : ICargoInsurancePolicy
{
    public int CompanyId { get; set; } = TenantPolicyDefaults.StandardProfileId;
    public string CompanyName => "Vortex Transportes";
    public decimal DefaultDeductibleMaterialDamagePercent => 5.0m;
    public decimal DefaultDeductibleTotalTheftPercent => 10.0m;
    public decimal DefaultDeductibleCargoPercent => 10.0m;

    public bool RequiresMandatoryAllRiskCargoInsurance() => false; 
    public bool RequiresCrossBorderDotEndorsement() => false;

    public (decimal InsuranceCovered, decimal OperatorLiability, decimal CompanyAbsorbed) CalculateClaimLiabilityDistribution(
        decimal totalDamageCost,
        decimal deductibleRatePercent,
        bool isOperatorNegligent,
        decimal operatorMonthlySalary)
    {
        if (totalDamageCost <= 0)
            return (0m, 0m, 0m);

        var deductible = Math.Round(totalDamageCost * (deductibleRatePercent / 100m), 2);
        var insuranceCovered = Math.Max(0m, totalDamageCost - deductible);

        decimal operatorLiability = 0m;
        if (isOperatorNegligent)
        {

            var proposedOperatorCharge = Math.Round(deductible * 0.50m, 2);
            var maxAllowedSalaryCap = operatorMonthlySalary > 0 ? operatorMonthlySalary : 15000m;
            operatorLiability = Math.Min(proposedOperatorCharge, maxAllowedSalaryCap);
        }

        var companyAbsorbed = Math.Max(0m, deductible - operatorLiability);

        return (insuranceCovered, operatorLiability, companyAbsorbed);
    }
}

public class StrictProfileCargoInsurancePolicy : ICargoInsurancePolicy
{
    public int CompanyId { get; set; } = TenantPolicyDefaults.SpecializedProfileId;
    public string CompanyName => "Vortex Logistics (Seguridad / Eficiencia)";
    public decimal DefaultDeductibleMaterialDamagePercent => 3.0m;
    public decimal DefaultDeductibleTotalTheftPercent => 5.0m;
    public decimal DefaultDeductibleCargoPercent => 0.0m; 

    public bool RequiresMandatoryAllRiskCargoInsurance() => true; 
    public bool RequiresCrossBorderDotEndorsement() => true; 

    public (decimal InsuranceCovered, decimal OperatorLiability, decimal CompanyAbsorbed) CalculateClaimLiabilityDistribution(
        decimal totalDamageCost,
        decimal deductibleRatePercent,
        bool isOperatorNegligent,
        decimal operatorMonthlySalary)
    {
        if (totalDamageCost <= 0)
            return (0m, 0m, 0m);

        var deductible = Math.Round(totalDamageCost * (deductibleRatePercent / 100m), 2);
        var insuranceCovered = Math.Max(0m, totalDamageCost - deductible);

        decimal operatorLiability = 0m;
        if (isOperatorNegligent && operatorMonthlySalary > 0)
        {

            operatorLiability = Math.Min(Math.Round(deductible * 0.20m, 2), operatorMonthlySalary * 0.50m);
        }

        var companyAbsorbed = Math.Max(0m, deductible - operatorLiability);

        return (insuranceCovered, operatorLiability, companyAbsorbed);
    }
}
