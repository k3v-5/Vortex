using System;
using Vortex.Domain.Policies;

namespace Vortex.Infrastructure.Policies;

public class DefaultWorkshopManagementPolicy : IWorkshopManagementPolicy
{
    public int CompanyId { get; set; } = TenantPolicyDefaults.StandardProfileId; 
    public int PreventiveKmOverdueTolerance => 2000;
    public decimal ExternalOrderAutoAuthorizationLimit => 15000m;
    public decimal StandardLaborHourRate => 350.0m;
    public bool RequiresDualAuthorizationForExternalOrders => false;
    public int PostServiceChecklistItemsCount => 10;

    public bool IsVehicleBlockedForTrip(int currentOdometer, int nextScheduledMaintenanceKm)
    {
        if (nextScheduledMaintenanceKm <= 0) return false;
        return (currentOdometer - nextScheduledMaintenanceKm) > PreventiveKmOverdueTolerance;
    }

    public bool ValidateExternalOrderAuthorization(decimal amount, string? secondAuthorizer)
    {

        if (amount > 50000m && string.IsNullOrWhiteSpace(secondAuthorizer))
        {
            return false;
        }
        return true;
    }
}
