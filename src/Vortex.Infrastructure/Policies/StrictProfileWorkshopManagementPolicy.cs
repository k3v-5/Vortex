using System;
using Vortex.Domain.Policies;

namespace Vortex.Infrastructure.Policies;

public class StrictProfileWorkshopManagementPolicy : IWorkshopManagementPolicy
{
    public int CompanyId { get; set; } = TenantPolicyDefaults.SpecializedProfileId; 
    public int PreventiveKmOverdueTolerance => 500; 
    public decimal ExternalOrderAutoAuthorizationLimit => 5000m;
    public decimal StandardLaborHourRate => 500.0m; 
    public bool RequiresDualAuthorizationForExternalOrders => true;
    public int PostServiceChecklistItemsCount => 25; 

    public bool IsVehicleBlockedForTrip(int currentOdometer, int nextScheduledMaintenanceKm)
    {
        if (nextScheduledMaintenanceKm <= 0) return false;
        return (currentOdometer - nextScheduledMaintenanceKm) > PreventiveKmOverdueTolerance;
    }

    public bool ValidateExternalOrderAuthorization(decimal amount, string? secondAuthorizer)
    {

        if (amount > ExternalOrderAutoAuthorizationLimit && string.IsNullOrWhiteSpace(secondAuthorizer))
        {
            return false;
        }
        return true;
    }
}
