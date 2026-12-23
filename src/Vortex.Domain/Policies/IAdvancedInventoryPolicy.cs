using System;

namespace Vortex.Domain.Policies;

public interface IAdvancedInventoryPolicy
{
    decimal PhysicalCountVarianceTolerancePercentage { get; }
    decimal PhysicalCountVarianceAmountMaxThreshold { get; }
    string DefaultValuationMethod { get; }
    decimal CriticalStockSafetyMultiplier { get; }
    bool RequiresDualAuthorizationForTransfers(decimal totalTransferValue);
    bool ValidateUreaDensity(decimal densityGramsCm3);
    bool RequiresEvidenceOnWarehouseEntry(decimal invoiceAmount);
}

public class AdvancedInventoryDefaultPolicy : IAdvancedInventoryPolicy
{
    public decimal PhysicalCountVarianceTolerancePercentage => 2.0m;
    public decimal PhysicalCountVarianceAmountMaxThreshold => 2500m;
    public string DefaultValuationMethod => "AVERAGE_COST";
    public decimal CriticalStockSafetyMultiplier => 1.20m;

    public bool RequiresDualAuthorizationForTransfers(decimal totalTransferValue)
    {

        return totalTransferValue > 50000m;
    }

    public bool ValidateUreaDensity(decimal densityGramsCm3)
    {

        return densityGramsCm3 >= 1.080m && densityGramsCm3 <= 1.100m;
    }

    public bool RequiresEvidenceOnWarehouseEntry(decimal invoiceAmount)
    {

        return invoiceAmount >= 10000m;
    }
}

public class AdvancedInventoryStrictPolicy : IAdvancedInventoryPolicy
{
    public decimal PhysicalCountVarianceTolerancePercentage => 0.5m;
    public decimal PhysicalCountVarianceAmountMaxThreshold => 500m;
    public string DefaultValuationMethod => "FIFO_PEPS";
    public decimal CriticalStockSafetyMultiplier => 1.50m;

    public bool RequiresDualAuthorizationForTransfers(decimal totalTransferValue)
    {

        return totalTransferValue > 10000m;
    }

    public bool ValidateUreaDensity(decimal densityGramsCm3)
    {

        return densityGramsCm3 >= 1.087m && densityGramsCm3 <= 1.093m;
    }

    public bool RequiresEvidenceOnWarehouseEntry(decimal invoiceAmount)
    {

        return true;
    }
}
