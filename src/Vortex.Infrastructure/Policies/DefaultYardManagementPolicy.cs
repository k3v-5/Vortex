using System;
using Vortex.Domain.Entities;
using Vortex.Domain.Policies;

namespace Vortex.Infrastructure.Policies;

public class DefaultYardManagementPolicy : IYardManagementPolicy
{
    public int CompanyId { get; set; } = TenantPolicyDefaults.StandardProfileId;
    public int StandardFreeDemurrageHours => 4;
    public decimal DefaultDemurrageHourlyRate => 350.00m;
    public bool Requires17PointsInspectionAtGate => false;
    public bool RequiresIso17712SecuritySealOnExit => false;
    public int CriticalYardDwellTimeAlertHours => 48;

    public bool CanAuthorizeGatePass(YardVehicleCheckIn checkIn, out string validationError)
    {
        if (string.IsNullOrWhiteSpace(checkIn.EconomicNumber) && string.IsNullOrWhiteSpace(checkIn.Trailer1Number))
        {
            validationError = "Debe indicarse al menos un número económico o remolque para autorizar acceso.";
            return false;
        }

        validationError = string.Empty;
        return true;
    }

    public decimal CalculateDemurrageCharge(DateTime arrivalUtc, DateTime departureUtc, int freeHours, decimal hourlyRate)
    {
        if (departureUtc <= arrivalUtc) return 0m;
        var totalHours = (decimal)(departureUtc - arrivalUtc).TotalHours;
        var chargeableHours = Math.Max(0m, Math.Ceiling(totalHours - freeHours));
        return chargeableHours * hourlyRate;
    }
}
