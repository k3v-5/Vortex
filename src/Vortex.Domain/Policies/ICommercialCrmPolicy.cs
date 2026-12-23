using System;

namespace Vortex.Domain.Policies;

public interface ICommercialCrmPolicy
{
    decimal CalculateMinimumAcceptableMargin(decimal distanceKm, bool isHazMat, bool isRefrigerated, bool isCofepris);
    bool RequiresExecutivePricingApproval(decimal totalAmount, decimal marginPercentage);
    bool ValidateCofeprisCompliance(string? cargoSector, string? sanitaryRegistration);
    int DefaultPaymentTermsDays { get; }
    decimal MinimumFreightRatePerKm { get; }
}

public class CommercialCrmDefaultPolicy : ICommercialCrmPolicy
{
    public decimal MinimumFreightRatePerKm => 24.50m;
    public int DefaultPaymentTermsDays => 30;

    public decimal CalculateMinimumAcceptableMargin(decimal distanceKm, bool isHazMat, bool isRefrigerated, bool isCofepris)
    {
        decimal margin = 15.0m;
        if (distanceKm < 300m) margin += 2.0m; 
        if (isHazMat) margin += 3.0m;
        if (isRefrigerated) margin += 2.5m;
        if (isCofepris) margin += 2.0m;
        return margin;
    }

    public bool RequiresExecutivePricingApproval(decimal totalAmount, decimal marginPercentage)
    {

        return marginPercentage < 12.0m || totalAmount > 250000m;
    }

    public bool ValidateCofeprisCompliance(string? cargoSector, string? sanitaryRegistration)
    {

        if (string.IsNullOrWhiteSpace(cargoSector)) return true;
        return !string.IsNullOrWhiteSpace(sanitaryRegistration) && sanitaryRegistration.Length >= 6;
    }
}

public class CommercialCrmStrictPolicy : ICommercialCrmPolicy
{
    public decimal MinimumFreightRatePerKm => 32.00m;
    public int DefaultPaymentTermsDays => 15;

    public decimal CalculateMinimumAcceptableMargin(decimal distanceKm, bool isHazMat, bool isRefrigerated, bool isCofepris)
    {
        decimal margin = 20.0m;
        if (distanceKm < 400m) margin += 3.5m;
        if (isHazMat) margin += 5.0m;
        if (isRefrigerated) margin += 4.0m;
        if (isCofepris) margin += 4.5m;
        return margin;
    }

    public bool RequiresExecutivePricingApproval(decimal totalAmount, decimal marginPercentage)
    {

        return marginPercentage < 18.0m || totalAmount > 100000m;
    }

    public bool ValidateCofeprisCompliance(string? cargoSector, string? sanitaryRegistration)
    {

        if (string.IsNullOrWhiteSpace(cargoSector)) return true;
        return !string.IsNullOrWhiteSpace(sanitaryRegistration) && sanitaryRegistration.Trim().Length >= 8;
    }
}
