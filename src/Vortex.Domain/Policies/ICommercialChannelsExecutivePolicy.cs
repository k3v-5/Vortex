namespace Vortex.Domain.Policies;

public interface ICommercialChannelsExecutivePolicy
{
    decimal GetMaxExternalCommissionPercent();
    bool RequiresCreditNoteManagerApproval();
    decimal GetMaxMonthlyFuelCardSpendingLimit();
    decimal GetMinTraineeGraduationGrade();
    bool RequiresDoubleSignoffForRemittances();
    bool ValidateChannelCommission(decimal requestedCommissionPercent);
    bool ValidateReturnReasonEligibility(string returnCategory, decimal estimatedAmount);
}
