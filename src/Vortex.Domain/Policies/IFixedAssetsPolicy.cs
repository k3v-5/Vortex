using System;

namespace Vortex.Domain.Policies;

public interface IFixedAssetsPolicy
{
    decimal GetAnnualDepreciationRate(string assetCategoryCode);
    bool RequiresDualCurrencyTracking();
    bool AllowManualDepreciationAdjustment();
    int TelemetryTrackingIntervalSeconds();
    bool AutoBlockOnPanicButton();
    decimal MinimumBookValueThreshold();
}
