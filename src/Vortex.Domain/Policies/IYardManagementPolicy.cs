using System;
using Vortex.Domain.Entities;

namespace Vortex.Domain.Policies;

public interface IYardManagementPolicy
{
    int CompanyId { get; }
    int StandardFreeDemurrageHours { get; }
    decimal DefaultDemurrageHourlyRate { get; }
    bool Requires17PointsInspectionAtGate { get; }
    bool RequiresIso17712SecuritySealOnExit { get; }
    int CriticalYardDwellTimeAlertHours { get; }

    bool CanAuthorizeGatePass(YardVehicleCheckIn checkIn, out string validationError);
    decimal CalculateDemurrageCharge(DateTime arrivalUtc, DateTime departureUtc, int freeHours, decimal hourlyRate);
}
