using System;
using Vortex.Domain.Entities;
using Vortex.Domain.Policies;

namespace Vortex.Infrastructure.Policies;

public class DefaultDistributionNetworkPolicy : IDistributionNetworkPolicy
{
    public double GetMaxGeofenceToleranceMeters() => 500.0;
    public int GetStandardUnloadingWindowMinutes() => 120;
    public int GetMaxDamageClaimHours() => 24;
    public bool RequiresStrictCoordinateValidation() => false;
    public bool RequiresAutomatedArrivalNotification() => true;

    public bool ValidateDeliveryProximity(decimal facilityLat, decimal facilityLon, decimal deliveryLat, decimal deliveryLon, double customToleranceMeters)
    {
        double tolerance = customToleranceMeters > 0 ? customToleranceMeters : GetMaxGeofenceToleranceMeters();
        double distance = CalculateHaversineDistanceMeters(
            (double)facilityLat, (double)facilityLon,
            (double)deliveryLat, (double)deliveryLon);

        return distance <= tolerance;
    }

    private static double CalculateHaversineDistanceMeters(double lat1, double lon1, double lat2, double lon2)
    {
        const double R = 6371000; 
        double dLat = ToRadians(lat2 - lat1);
        double dLon = ToRadians(lon2 - lon1);

        double a = Math.Sin(dLat / 2) * Math.Sin(dLat / 2) +
                   Math.Cos(ToRadians(lat1)) * Math.Cos(ToRadians(lat2)) *
                   Math.Sin(dLon / 2) * Math.Sin(dLon / 2);

        double c = 2 * Math.Atan2(Math.Sqrt(a), Math.Sqrt(1 - a));
        return R * c;
    }

    private static double ToRadians(double degrees) => degrees * Math.PI / 180.0;
}

public class StrictProfileDistributionNetworkPolicy : IDistributionNetworkPolicy
{
    public double GetMaxGeofenceToleranceMeters() => 100.0;
    public int GetStandardUnloadingWindowMinutes() => 45;
    public int GetMaxDamageClaimHours() => 12;
    public bool RequiresStrictCoordinateValidation() => true;
    public bool RequiresAutomatedArrivalNotification() => true;

    public bool ValidateDeliveryProximity(decimal facilityLat, decimal facilityLon, decimal deliveryLat, decimal deliveryLon, double customToleranceMeters)
    {
        double tolerance = customToleranceMeters > 0 ? customToleranceMeters : GetMaxGeofenceToleranceMeters();
        double distance = CalculateHaversineDistanceMeters(
            (double)facilityLat, (double)facilityLon,
            (double)deliveryLat, (double)deliveryLon);

        return distance <= tolerance;
    }

    private static double CalculateHaversineDistanceMeters(double lat1, double lon1, double lat2, double lon2)
    {
        const double R = 6371000;
        double dLat = ToRadians(lat2 - lat1);
        double dLon = ToRadians(lon2 - lon1);

        double a = Math.Sin(dLat / 2) * Math.Sin(dLat / 2) +
                   Math.Cos(ToRadians(lat1)) * Math.Cos(ToRadians(lat2)) *
                   Math.Sin(dLon / 2) * Math.Sin(dLon / 2);

        double c = 2 * Math.Atan2(Math.Sqrt(a), Math.Sqrt(1 - a));
        return R * c;
    }

    private static double ToRadians(double degrees) => degrees * Math.PI / 180.0;
}
