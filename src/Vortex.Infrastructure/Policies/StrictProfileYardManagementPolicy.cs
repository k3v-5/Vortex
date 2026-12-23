using System;
using Vortex.Domain.Entities;
using Vortex.Domain.Policies;

namespace Vortex.Infrastructure.Policies;

public class StrictProfileYardManagementPolicy : IYardManagementPolicy
{
    public int CompanyId { get; set; } = TenantPolicyDefaults.SpecializedProfileId;
    public int StandardFreeDemurrageHours => 2; 
    public decimal DefaultDemurrageHourlyRate => 850.00m; 
    public bool Requires17PointsInspectionAtGate => true; 
    public bool RequiresIso17712SecuritySealOnExit => true; 
    public int CriticalYardDwellTimeAlertHours => 24; 

    public bool CanAuthorizeGatePass(YardVehicleCheckIn checkIn, out string validationError)
    {
        if (string.IsNullOrWhiteSpace(checkIn.EconomicNumber) && string.IsNullOrWhiteSpace(checkIn.Trailer1Number))
        {
            validationError = "[POLÍTICA Seguridad] Se requiere identificación plena de tractor o remolque para control de accesos.";
            return false;
        }

        if (Requires17PointsInspectionAtGate && !checkIn.Inspection17PointsPassed)
        {
            validationError = "[POLÍTICA Seguridad] La unidad no aprobó la inspección de seguridad vehicular de 17 puntos en caseta.";
            return false;
        }

        if (checkIn.AccessType == YardAccessType.Exit && RequiresIso17712SecuritySealOnExit)
        {
            if (string.IsNullOrWhiteSpace(checkIn.SecuritySealNumber))
            {
                validationError = "[POLÍTICA Seguridad] La salida de patio de remolques cargados exige sello de alta seguridad ISO 17712 registrado.";
                return false;
            }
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
