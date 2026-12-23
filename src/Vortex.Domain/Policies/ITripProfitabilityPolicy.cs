using System;
using Vortex.Domain.Entities;

namespace Vortex.Domain.Policies;

public interface ITripProfitabilityPolicy
{
    decimal MinimumAcceptableMarginPercentage { get; }
    decimal MaxFuelVarianceTolerancePercentage { get; }
    bool RequiresDualAuthorizationForLossTrips { get; }
    bool AllowClosureWithoutCommercialTariff { get; }

    (decimal OperatingCost, decimal ContributionMargin, decimal MarginPercentage, TripProfitabilityRating Rating) CalculateProfitability(
        decimal freightRevenue,
        decimal distanceKm,
        decimal dieselCost,
        decimal tollCost,
        decimal driverPayroll,
        decimal adminPercentage,
        decimal maintCostPerKm);
}

public class DefaultTripProfitabilityPolicy : ITripProfitabilityPolicy
{
    public decimal MinimumAcceptableMarginPercentage => 15.0m;
    public decimal MaxFuelVarianceTolerancePercentage => 5.0m;
    public bool RequiresDualAuthorizationForLossTrips => false;
    public bool AllowClosureWithoutCommercialTariff => true;

    public (decimal OperatingCost, decimal ContributionMargin, decimal MarginPercentage, TripProfitabilityRating Rating) CalculateProfitability(
        decimal freightRevenue,
        decimal distanceKm,
        decimal dieselCost,
        decimal tollCost,
        decimal driverPayroll,
        decimal adminPercentage,
        decimal maintCostPerKm)
    {
        var maintCost = distanceKm * maintCostPerKm;
        var directCosts = dieselCost + tollCost + driverPayroll + maintCost;
        var adminCost = freightRevenue * (adminPercentage / 100m);
        var totalOperatingCost = Math.Round(directCosts + adminCost, 2);
        var contributionMargin = Math.Round(freightRevenue - directCosts, 2);

        decimal marginPercentage = 0m;
        if (freightRevenue > 0)
        {
            var netProfit = freightRevenue - totalOperatingCost;
            marginPercentage = Math.Round((netProfit / freightRevenue) * 100m, 2);
        }

        TripProfitabilityRating rating;
        if (marginPercentage >= 35.0m)
            rating = TripProfitabilityRating.ExcelenteMargen;
        else if (marginPercentage >= 18.0m)
            rating = TripProfitabilityRating.Aceptable;
        else if (marginPercentage >= 5.0m)
            rating = TripProfitabilityRating.BajoMargen;
        else
            rating = TripProfitabilityRating.EnPerdida;

        return (totalOperatingCost, contributionMargin, marginPercentage, rating);
    }
}

public class StrictProfileTripProfitabilityPolicy : ITripProfitabilityPolicy
{
    public decimal MinimumAcceptableMarginPercentage => 22.0m;
    public decimal MaxFuelVarianceTolerancePercentage => 2.0m;
    public bool RequiresDualAuthorizationForLossTrips => true;
    public bool AllowClosureWithoutCommercialTariff => false;

    public (decimal OperatingCost, decimal ContributionMargin, decimal MarginPercentage, TripProfitabilityRating Rating) CalculateProfitability(
        decimal freightRevenue,
        decimal distanceKm,
        decimal dieselCost,
        decimal tollCost,
        decimal driverPayroll,
        decimal adminPercentage,
        decimal maintCostPerKm)
    {
        var maintCost = distanceKm * maintCostPerKm;
        var directCosts = dieselCost + tollCost + driverPayroll + maintCost;
        var adminCost = freightRevenue * (adminPercentage / 100m);
        var totalOperatingCost = Math.Round(directCosts + adminCost, 2);
        var contributionMargin = Math.Round(freightRevenue - directCosts, 2);

        decimal marginPercentage = 0m;
        if (freightRevenue > 0)
        {
            var netProfit = freightRevenue - totalOperatingCost;
            marginPercentage = Math.Round((netProfit / freightRevenue) * 100m, 2);
        }

        TripProfitabilityRating rating;
        if (marginPercentage >= 35.0m)
            rating = TripProfitabilityRating.ExcelenteMargen;
        else if (marginPercentage >= 22.0m)
            rating = TripProfitabilityRating.Aceptable;
        else if (marginPercentage >= 8.0m)
            rating = TripProfitabilityRating.BajoMargen;
        else
            rating = TripProfitabilityRating.EnPerdida;

        return (totalOperatingCost, contributionMargin, marginPercentage, rating);
    }
}
