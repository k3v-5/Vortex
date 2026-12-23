using System;
using Vortex.Common.Results;
using Vortex.Domain.Entities;
using Vortex.Domain.Policies;

namespace Vortex.Infrastructure.Policies;

public class DefaultPayrollPolicy : IPayrollPolicy
{
    public Result ValidateOperatorEligibility(Employee employee, DateTime dispatchDate)
    {
        if (employee.Status != "ACTIVO")
        {
            return Result.Failure($"El operador {employee.FullName} no puede asignarse a viajes porque su estatus es '{employee.Status}'.");
        }

        if (employee.DriverProfile == null || !employee.DriverProfile.IsDriver)
        {
            return Result.Failure($"El empleado {employee.FullName} no tiene registrado el perfil de operador de transporte.");
        }

        if (!employee.DriverProfile.IsLicenseValid(dispatchDate))
        {
            var expDate = employee.DriverProfile.LicenseExpiryDate?.ToString("yyyy-MM-dd") ?? "SIN FECHA";
            return Result.Failure($"La licencia federal del operador {employee.FullName} está vencida (Vigencia: {expDate}).");
        }

        if (!employee.DriverProfile.IsMedicalCertificateValid(dispatchDate))
        {
            var medDate = employee.DriverProfile.MedicalCertificateExpiry?.ToString("yyyy-MM-dd") ?? "SIN FECHA";
            return Result.Failure($"El examen psicofísico / aptitud médica del operador está vencido (Vigencia: {medDate}).");
        }

        return Result.Success();
    }

    public Result<PayrollCalculationResult> CalculateDriverTripPay(
        Employee employee,
        decimal kilometersTraveled,
        bool isDoubleArticulated,
        int unjustifiedAbsences)
    {
        var kmRate = employee.Employment?.PayPerKilometerRate > 0
            ? employee.Employment.PayPerKilometerRate
            : 2.50m;

        var kmPay = Math.Round(kilometersTraveled * kmRate, 2);
        var doubleBonus = isDoubleArticulated ? Math.Round(kilometersTraveled * 0.35m, 2) : 0.00m;
        var punctualityBonus = unjustifiedAbsences == 0 ? 800.00m : 0.00m;

        var dailyRate = employee.Employment?.DailySalary > 0 ? employee.Employment.DailySalary : 500.00m;
        var deductions = unjustifiedAbsences * dailyRate;

        var baseSalary = employee.Employment?.WeeklySalary ?? 0.00m;
        var netPay = baseSalary + kmPay + doubleBonus + punctualityBonus - deductions;
        if (netPay < 0) netPay = 0;

        var notes = $"Cálculo estándar a ${kmRate:F2}/km por {kilometersTraveled:F1} km. " +
                    (isDoubleArticulated ? $"Bono doble articulado: ${doubleBonus:F2}. " : "") +
                    (unjustifiedAbsences > 0 ? $"Deducción por {unjustifiedAbsences} falta(s): -${deductions:F2}." : "Bono puntualidad aplicado.");

        return Result<PayrollCalculationResult>.Success(new PayrollCalculationResult(
            BaseSalary: baseSalary,
            KilometersPay: kmPay,
            DoubleArticulatedBonus: doubleBonus,
            PunctualityBonus: punctualityBonus,
            Deductions: deductions,
            NetPay: netPay,
            PolicyApplied: "DefaultPayrollPolicy (Empresas Estándar)",
            Notes: notes));
    }
}
