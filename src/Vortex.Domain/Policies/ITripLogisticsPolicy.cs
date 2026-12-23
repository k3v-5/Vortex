using Vortex.Domain.Entities;

namespace Vortex.Domain.Policies;

public interface ITripLogisticsPolicy
{
        bool ValidateEmptyLegAuthorization(TripEmptyLegRecord leg, out string error);

        bool ValidateMasterLogActivation(TripMasterLog log, out string error);

        bool ValidateFuelConciliationDiscrepancy(decimal expectedConsumptionLiters, decimal actualRefuelLiters, out string error);
}
