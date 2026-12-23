using System;
using Vortex.Domain.Entities;

namespace Vortex.Domain.Policies
{
    public interface IDistributionNetworkPolicy
    {
        double GetMaxGeofenceToleranceMeters();
        int GetStandardUnloadingWindowMinutes();
        int GetMaxDamageClaimHours();
        bool RequiresStrictCoordinateValidation();
        bool RequiresAutomatedArrivalNotification();
        bool ValidateDeliveryProximity(decimal facilityLat, decimal facilityLon, decimal deliveryLat, decimal deliveryLon, double customToleranceMeters);
    }
}
