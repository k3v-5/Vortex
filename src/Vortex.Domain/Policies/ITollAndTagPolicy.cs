using System;

namespace Vortex.Domain.Policies;

public interface ITollAndTagPolicy
{
    bool IsTollValidationMandatoryBeforeSettlement();
    decimal GetAllowedCostToleranceVariance();
    bool IsOffRouteCrossRestricted();
    int GetMaxDaysToDisputeClaim();
    string GetDefaultAxleConfiguration();
    bool RequiresCfdiInvoiceUuidForDeduction();
}

public class DefaultTollAndTagPolicy : ITollAndTagPolicy
{
    public bool IsTollValidationMandatoryBeforeSettlement() => false;
    public decimal GetAllowedCostToleranceVariance() => 200.0m;
    public bool IsOffRouteCrossRestricted() => false;
    public int GetMaxDaysToDisputeClaim() => 30;
    public string GetDefaultAxleConfiguration() => "C5";
    public bool RequiresCfdiInvoiceUuidForDeduction() => false;
}

public class StrictProfileTollAndTagPolicy : ITollAndTagPolicy
{
    public bool IsTollValidationMandatoryBeforeSettlement() => true;
    public decimal GetAllowedCostToleranceVariance() => 0.0m;
    public bool IsOffRouteCrossRestricted() => true;
    public int GetMaxDaysToDisputeClaim() => 15;
    public string GetDefaultAxleConfiguration() => "C9";
    public bool RequiresCfdiInvoiceUuidForDeduction() => true;
}
