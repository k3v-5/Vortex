using System;

namespace Vortex.Domain.Policies;

public interface IYardTireManagementPolicy
{
    decimal GetMinimumTreadDepthDismountMm(string axleType);
    int GetMaximumRetreadCyclesAllowed(string axleType);
    (decimal MinTorqueFootPounds, decimal MaxTorqueFootPounds) GetWheelNutTorqueRangeFootPounds();
    bool AllowRetreadTiresOnSteerAxle();
    (decimal MinPressurePsi, decimal MaxPressurePsi) GetAcceptablePressureRangePsi(string axleType);
    bool RequiresDigitalTorqueWrenchSerial();
    decimal GetPreventiveWarningThresholdDeltaMm();
}

public class DefaultYardTireManagementPolicy : IYardTireManagementPolicy
{
    public decimal GetMinimumTreadDepthDismountMm(string axleType)
    {
        return axleType.ToUpperInvariant() switch
        {
            "DIRECCION" => 4.0m,
            "TRACCION" => 3.0m,
            _ => 2.0m 
        };
    }

    public int GetMaximumRetreadCyclesAllowed(string axleType)
    {
        if (string.Equals(axleType, "DIRECCION", StringComparison.OrdinalIgnoreCase))
            return 0; 

        return 2; 
    }

    public (decimal MinTorqueFootPounds, decimal MaxTorqueFootPounds) GetWheelNutTorqueRangeFootPounds()
    {
        return (450.0m, 500.0m);
    }

    public bool AllowRetreadTiresOnSteerAxle() => false;

    public (decimal MinPressurePsi, decimal MaxPressurePsi) GetAcceptablePressureRangePsi(string axleType)
    {
        return (100.0m, 115.0m);
    }

    public bool RequiresDigitalTorqueWrenchSerial() => false;

    public decimal GetPreventiveWarningThresholdDeltaMm() => 1.5m; 
}

public class StrictProfileYardTireManagementPolicy : IYardTireManagementPolicy
{
    public decimal GetMinimumTreadDepthDismountMm(string axleType)
    {
        return axleType.ToUpperInvariant() switch
        {
            "DIRECCION" => 5.0m,
            "TRACCION" => 4.0m,
            _ => 3.0m 
        };
    }

    public int GetMaximumRetreadCyclesAllowed(string axleType)
    {
        if (string.Equals(axleType, "DIRECCION", StringComparison.OrdinalIgnoreCase))
            return 0; 

        return 3; 
    }

    public (decimal MinTorqueFootPounds, decimal MaxTorqueFootPounds) GetWheelNutTorqueRangeFootPounds()
    {
        return (460.0m, 490.0m);
    }

    public bool AllowRetreadTiresOnSteerAxle() => false;

    public (decimal MinPressurePsi, decimal MaxPressurePsi) GetAcceptablePressureRangePsi(string axleType)
    {
        return (102.0m, 110.0m); 
    }

    public bool RequiresDigitalTorqueWrenchSerial() => true;

    public decimal GetPreventiveWarningThresholdDeltaMm() => 2.0m; 
}
