using Vortex.Domain.Policies;

namespace Vortex.Infrastructure.Policies;

public class DefaultCommercialChannelsExecutivePolicy : ICommercialChannelsExecutivePolicy
{
    public decimal GetMaxExternalCommissionPercent() => 5.00m; 

    public bool RequiresCreditNoteManagerApproval() => false; 

    public decimal GetMaxMonthlyFuelCardSpendingLimit() => 80000.00m; 

    public decimal GetMinTraineeGraduationGrade() => 80.00m; 

    public bool RequiresDoubleSignoffForRemittances() => false;

    public bool ValidateChannelCommission(decimal requestedCommissionPercent)
    {
        return requestedCommissionPercent >= 0 && requestedCommissionPercent <= GetMaxExternalCommissionPercent();
    }

    public bool ValidateReturnReasonEligibility(string returnCategory, decimal estimatedAmount)
    {

        return estimatedAmount <= 50000.00m;
    }
}

public class StrictProfileCommercialChannelsExecutivePolicy : ICommercialChannelsExecutivePolicy
{
    public decimal GetMaxExternalCommissionPercent() => 3.00m; 

    public bool RequiresCreditNoteManagerApproval() => true; 

    public decimal GetMaxMonthlyFuelCardSpendingLimit() => 50000.00m; 

    public decimal GetMinTraineeGraduationGrade() => 90.00m; 

    public bool RequiresDoubleSignoffForRemittances() => true; 

    public bool ValidateChannelCommission(decimal requestedCommissionPercent)
    {
        return requestedCommissionPercent >= 0 && requestedCommissionPercent <= GetMaxExternalCommissionPercent();
    }

    public bool ValidateReturnReasonEligibility(string returnCategory, decimal estimatedAmount)
    {

        if (estimatedAmount > 20000.00m && returnCategory == "DANIO_MERCANCIA")
        {
            return true; 
        }
        return estimatedAmount <= 20000.00m;
    }
}
