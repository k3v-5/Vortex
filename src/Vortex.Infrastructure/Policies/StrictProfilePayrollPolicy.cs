using System;
using Vortex.Common.Results;
using Vortex.Domain.Entities;
using Vortex.Domain.Policies;

namespace Vortex.Infrastructure.Policies;

public class StrictProfilePayrollPolicy : IPayrollPolicy
{
    public Result ValidateOperatorEligibility(Employee employee, DateTime dispatchDate)
    {
        if (employee.Status != "ACTIVO")
        {
            return Result.Failure($"[Vortex Logistics] El operador {employee.FullName} está en estatus '{employee.Status}' y no puede operar unidades.");
        }

        if (employee.DriverProfile == null || !employee.DriverProfile.IsDriver)
        {
            return Result.Failure($"[Vortex Logistics] El empleado {employee.FullName} no tiene perfil activo de conductor de autotransporte federal.");
        }

        if (!employee.DriverProfile.LicenseExpiryDate.HasValue)
        {
            return Result.Failure($"[Vortex Logistics] El operador {employee.FullName} no cuenta con fecha de vigencia de licencia federal registrada.");
        }

        var daysRemaining = (employee.DriverProfile.LicenseExpiryDate.Value.Date - dispatchDate.Date).TotalDays;
        if (daysRemaining < 0)
        {
            return Result.Failure($"[Vortex Logistics] La licencia federal del operador {employee.FullName} está VENCIDA desde {employee.DriverProfile.LicenseExpiryDate.Value:yyyy-MM-dd}. Asignación prohibida por SICT.");
        }

        if (daysRemaining < 30)
        {
            return Result.Failure($"[Vortex Logistics] La licencia federal vence en {daysRemaining:F0} días (margen menor a 30 días reglamentarios). Asignación restringida hasta trámite de renovación.");
        }

        if (!employee.DriverProfile.IsMedicalCertificateValid(dispatchDate))
        {
            return Result.Failure($"[Vortex Logistics] Dictamen psicofísico / aptitud médica SICT vencido o no aprobado para el operador {employee.FullName}.");
        }

        return Result.Success();
    }

    public Result<PayrollCalculationResult> CalculateDriverTripPay(
        Employee employee,
        decimal kilometersTraveled,
        bool isDoubleArticulated,
        int unjustifiedAbsences)
    {
        var baseKmRate = 3.20m;
        var kmPay = Math.Round(kilometersTraveled * baseKmRate, 2);

        var doubleBonus = 0.00m;
        if (isDoubleArticulated)
        {
            if (employee.DriverProfile?.DoubleArticulatedCertified != true)
            {
                return Result<PayrollCalculationResult>.Failure(
                    "[Vortex Logistics] El operador no cuenta con certificación autorizada para maniobrar configuración Doble Articulado (Full).");
            }
            doubleBonus = Math.Round(kilometersTraveled * 0.60m, 2);
        }

        var punctualityBonus = unjustifiedAbsences == 0 ? 1500.00m : 0.00m;
        var deductions = unjustifiedAbsences * 750.00m;

        var baseSalary = employee.Employment?.WeeklySalary ?? 1200.00m;
        var netPay = baseSalary + kmPay + doubleBonus + punctualityBonus - deductions;
        if (netPay < 0) netPay = 0;

        var notes = $"[Vortex Logistics] Tarifa especializada carretera: ${baseKmRate:F2}/km por {kilometersTraveled:F1} km. " +
                    (isDoubleArticulated ? $"Bono Full (+0.60/km): ${doubleBonus:F2}. " : "") +
                    (unjustifiedAbsences == 0 ? "Bono puntualidad y récord seguro ($1,500.00) otorgado." : $"Deducción estricta por {unjustifiedAbsences} falta(s): -${deductions:F2}.");

        return Result<PayrollCalculationResult>.Success(new PayrollCalculationResult(
            BaseSalary: baseSalary,
            KilometersPay: kmPay,
            DoubleArticulatedBonus: doubleBonus,
            PunctualityBonus: punctualityBonus,
            Deductions: deductions,
            NetPay: netPay,
            PolicyApplied: "StrictProfilePayrollPolicy (Vortex Logistics)",
            Notes: notes));
    }
}
