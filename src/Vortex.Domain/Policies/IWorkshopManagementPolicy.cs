using System;

namespace Vortex.Domain.Policies;

public interface IWorkshopManagementPolicy
{
    int CompanyId { get; }
    int PreventiveKmOverdueTolerance { get; }
    decimal ExternalOrderAutoAuthorizationLimit { get; }
    decimal StandardLaborHourRate { get; }
    bool RequiresDualAuthorizationForExternalOrders { get; }
    int PostServiceChecklistItemsCount { get; }

    bool IsVehicleBlockedForTrip(int currentOdometer, int nextScheduledMaintenanceKm);
    bool ValidateExternalOrderAuthorization(decimal amount, string? secondAuthorizer);
}
