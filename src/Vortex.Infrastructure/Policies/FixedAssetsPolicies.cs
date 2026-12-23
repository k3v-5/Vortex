using System;
using Vortex.Domain.Policies;

namespace Vortex.Infrastructure.Policies;

public class DefaultFixedAssetsPolicy : IFixedAssetsPolicy
{
    public decimal GetAnnualDepreciationRate(string assetCategoryCode)
    {
        return assetCategoryCode.ToUpperInvariant() switch
        {
            "TRACTO" => 10.0m, 
            "REMOLQUE" => 20.0m, 
            "COMPUTO" => 33.3m, 
            "GPS" => 25.0m, 
            "EDIFICIO" => 5.0m, 
            _ => 10.0m
        };
    }

    public bool RequiresDualCurrencyTracking() => false;
    public bool AllowManualDepreciationAdjustment() => false;
    public int TelemetryTrackingIntervalSeconds() => 900; 
    public bool AutoBlockOnPanicButton() => true;
    public decimal MinimumBookValueThreshold() => 1.0m;
}

public class StrictProfileFixedAssetsPolicy : IFixedAssetsPolicy
{
    public decimal GetAnnualDepreciationRate(string assetCategoryCode)
    {
        return assetCategoryCode.ToUpperInvariant() switch
        {
            "TRACTO" => 20.0m, 
            "REMOLQUE" => 25.0m,
            "COMPUTO" => 50.0m,
            "GPS" => 33.3m,
            "EDIFICIO" => 5.0m,
            _ => 15.0m
        };
    }

    public bool RequiresDualCurrencyTracking() => true; 
    public bool AllowManualDepreciationAdjustment() => true;
    public int TelemetryTrackingIntervalSeconds() => 180; 
    public bool AutoBlockOnPanicButton() => true;
    public decimal MinimumBookValueThreshold() => 100.0m;
}
