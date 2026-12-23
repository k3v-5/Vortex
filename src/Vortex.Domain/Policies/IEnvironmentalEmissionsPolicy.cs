using System;
using Vortex.Common.Results;
using Vortex.Domain.Common;

namespace Vortex.Domain.Policies;

public interface IEnvironmentalEmissionsPolicy
{
        decimal MaxSmokeAbsorptionCoefficientK { get; }

        decimal MaxSmokeOpacityPercentage { get; }

        decimal DieselCo2eEmissionFactor { get; }

        decimal MinimumInsuredEnvironmentalAmount { get; }

        int VerificationValidityDays { get; }

        bool RequiresEuroVIOrEpa2010 { get; }

        bool RequiresSmartWayAerodynamics { get; }

        Result<bool> EvaluateVerificationCompliance(decimal coefficientK, decimal opacityPercentage, int vehicleModelYear);

        decimal CalculateTripCo2eKg(decimal dieselLiters);

        decimal CalculateCarbonIntensityGramsPerTonKm(decimal totalCo2eKg, decimal tonKilometers);
}

public class DefaultEnvironmentalEmissionsPolicy : IEnvironmentalEmissionsPolicy
{
    public decimal MaxSmokeAbsorptionCoefficientK => 1.20m;
    public decimal MaxSmokeOpacityPercentage => 40.0m;
    public decimal DieselCo2eEmissionFactor => 2.68m;
    public decimal MinimumInsuredEnvironmentalAmount => 2500000.00m; 
    public int VerificationValidityDays => 180; 
    public bool RequiresEuroVIOrEpa2010 => false;
    public bool RequiresSmartWayAerodynamics => false;

    public Result<bool> EvaluateVerificationCompliance(decimal coefficientK, decimal opacityPercentage, int vehicleModelYear)
    {

        decimal limitK = vehicleModelYear >= 2008 ? 1.00m : (vehicleModelYear >= 2004 ? 1.50m : 2.00m);
        decimal limitOpacity = vehicleModelYear >= 2008 ? 35.0m : (vehicleModelYear >= 2004 ? 48.0m : 58.0m);

        if (coefficientK > limitK)
        {
            return Result<bool>.Failure(
                $"El coeficiente de absorción k ({coefficientK:N2} m^-1) supera el límite normativo de {limitK:N2} m^-1 para modelo {vehicleModelYear}.");
        }

        if (opacityPercentage > limitOpacity)
        {
            return Result<bool>.Failure(
                $"La opacidad de humo ({opacityPercentage:N1}%) excede el límite máximo permitido de {limitOpacity:N1}% (NOM-045).");
        }

        return Result<bool>.Success(true);
    }

    public decimal CalculateTripCo2eKg(decimal dieselLiters)
    {
        return Math.Round(Math.Max(0m, dieselLiters) * DieselCo2eEmissionFactor, 2);
    }

    public decimal CalculateCarbonIntensityGramsPerTonKm(decimal totalCo2eKg, decimal tonKilometers)
    {
        if (tonKilometers <= 0m) return 0m;

        return Math.Round((Math.Max(0m, totalCo2eKg) * 1000m) / tonKilometers, 2);
    }
}

public class StrictProfileEnvironmentalEmissionsPolicy : IEnvironmentalEmissionsPolicy
{
    public decimal MaxSmokeAbsorptionCoefficientK => 0.80m; 
    public decimal MaxSmokeOpacityPercentage => 25.0m;
    public decimal DieselCo2eEmissionFactor => 2.68m;
    public decimal MinimumInsuredEnvironmentalAmount => 5000000.00m; 
    public int VerificationValidityDays => 180;
    public bool RequiresEuroVIOrEpa2010 => true;
    public bool RequiresSmartWayAerodynamics => true;

    public Result<bool> EvaluateVerificationCompliance(decimal coefficientK, decimal opacityPercentage, int vehicleModelYear)
    {

        if (coefficientK > MaxSmokeAbsorptionCoefficientK)
        {
            return Result<bool>.Failure(
                $"Coeficiente de opacidad k ({coefficientK:N2} m^-1) supera el umbral estricto Seguridad/Eficiencia de {MaxSmokeAbsorptionCoefficientK:N2} m^-1.");
        }

        if (opacityPercentage > MaxSmokeOpacityPercentage)
        {
            return Result<bool>.Failure(
                $"Opacidad de humo ({opacityPercentage:N1}%) excede el límite de certificación Eficiencia de {MaxSmokeOpacityPercentage:N1}%.");
        }

        return Result<bool>.Success(true);
    }

    public decimal CalculateTripCo2eKg(decimal dieselLiters)
    {
        return Math.Round(Math.Max(0m, dieselLiters) * DieselCo2eEmissionFactor, 2);
    }

    public decimal CalculateCarbonIntensityGramsPerTonKm(decimal totalCo2eKg, decimal tonKilometers)
    {
        if (tonKilometers <= 0m) return 0m;
        return Math.Round((Math.Max(0m, totalCo2eKg) * 1000m) / tonKilometers, 2);
    }
}
