using System;
using Vortex.Domain.Entities;

namespace Vortex.Domain.Policies;

public interface IMobileTelephonyPolicy
{
    int CompanyId { get; }

        bool RequireRuggedDevice { get; }

        bool RequireMdmEnrollment { get; }

        bool RequireInternationalRoaming { get; }

        int MinimumBatteryHealthThreshold { get; }

        (bool IsAllowed, string? Reason) ValidateDeviceAssignment(MobileTelephonyDevice device, MobileTelephonySimChip? chip);

        decimal CalculateLossDamageDeduction(
        decimal deviceCommercialValue,
        bool hasPoliceReport,
        bool isNegligentDamage,
        decimal employeeMonthlySalary);
}

public class DefaultMobileTelephonyPolicy : IMobileTelephonyPolicy
{
    public int CompanyId { get; set; } = TenantPolicyDefaults.StandardProfileId;
    public bool RequireRuggedDevice => false;
    public bool RequireMdmEnrollment => false;
    public bool RequireInternationalRoaming => false;
    public int MinimumBatteryHealthThreshold => 70;

    public (bool IsAllowed, string? Reason) ValidateDeviceAssignment(MobileTelephonyDevice device, MobileTelephonySimChip? chip)
    {
        if (device.Status != "DISPONIBLE")
        {
            return (false, $"El dispositivo {device.Brand} {device.Model} no está disponible (Estatus: {device.Status}).");
        }

        if (device.BatteryHealthPercentage < MinimumBatteryHealthThreshold)
        {
            return (false, $"La batería del equipo está por debajo del umbral mínimo permitido ({device.BatteryHealthPercentage}% < {MinimumBatteryHealthThreshold}%).");
        }

        if (chip != null && chip.Status != "DISPONIBLE")
        {
            return (false, $"El chip telefónico {chip.PhoneNumber} no está disponible (Estatus: {chip.Status}).");
        }

        return (true, null);
    }

    public decimal CalculateLossDamageDeduction(
        decimal deviceCommercialValue,
        bool hasPoliceReport,
        bool isNegligentDamage,
        decimal employeeMonthlySalary)
    {

        if (!isNegligentDamage)
        {
            return 0m;
        }

        decimal percentage = hasPoliceReport ? 0.20m : 0.50m;
        decimal rawDeduction = deviceCommercialValue * percentage;

        return Math.Min(rawDeduction, employeeMonthlySalary);
    }
}

public class StrictProfileMobileTelephonyPolicy : IMobileTelephonyPolicy
{
    public int CompanyId { get; set; } = TenantPolicyDefaults.SpecializedProfileId;
    public bool RequireRuggedDevice => true;
    public bool RequireMdmEnrollment => true;
    public bool RequireInternationalRoaming => true;
    public int MinimumBatteryHealthThreshold => 80;

    public (bool IsAllowed, string? Reason) ValidateDeviceAssignment(MobileTelephonyDevice device, MobileTelephonySimChip? chip)
    {
        if (device.Status != "DISPONIBLE")
        {
            return (false, $"El equipo {device.Brand} {device.Model} no está disponible para asignación (Estatus: {device.Status}).");
        }

        if (device.BatteryHealthPercentage < MinimumBatteryHealthThreshold)
        {
            return (false, $"Equipo de alto rendimiento rechazado: salud de batería insuficiente ({device.BatteryHealthPercentage}% < {MinimumBatteryHealthThreshold}%).");
        }

        if (!device.MdmEnrolled)
        {
            return (false, "Política de Seguridad Seguridad: El dispositivo debe contar con enrolamiento MDM verificado previo a la entrega en ruta.");
        }

        if (chip != null)
        {
            if (chip.Status != "DISPONIBLE")
            {
                return (false, $"La SIM {chip.PhoneNumber} no está disponible (Estatus: {chip.Status}).");
            }

            if (!chip.RoamingEnabled)
            {
                return (false, "Política Binacional: El chip celular debe tener Roaming internacional activo para tráfico transfronterizo.");
            }
        }

        return (true, null);
    }

    public decimal CalculateLossDamageDeduction(
        decimal deviceCommercialValue,
        bool hasPoliceReport,
        bool isNegligentDamage,
        decimal employeeMonthlySalary)
    {

        if (hasPoliceReport)
        {
            return 0m;
        }

        if (!isNegligentDamage)
        {
            return 0m;
        }

        decimal rawDeduction = deviceCommercialValue * 0.25m;
        decimal halfMonthSalary = employeeMonthlySalary * 0.50m;

        return Math.Min(rawDeduction, halfMonthSalary);
    }
}
