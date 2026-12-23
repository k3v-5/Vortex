using System;
using Vortex.Domain.Entities;
using Vortex.Domain.Policies;

namespace Vortex.Infrastructure.Policies;

public class DefaultYardYmsPolicy : IYardYmsPolicy
{
    public int CompanyId { get; set; } = TenantPolicyDefaults.StandardProfileId;
    public int StandardFreeStayHours => 6;
    public decimal HourlyDemurrageStayRate => 250.00m;
    public bool RequiresCipat17Points => false;
    public decimal MaxAllowedVarianceForManeuverReconciliation => 50.00m;
    public bool RequiresHmacDigitalSignature => false;

    public decimal CalculateStayCost(DateTime entryUtc, DateTime? exitUtc, int freeHours, decimal hourlyRate)
    {
        var effectiveEnd = exitUtc ?? DateTime.UtcNow;
        if (effectiveEnd <= entryUtc) return 0m;

        var totalHours = (decimal)(effectiveEnd - entryUtc).TotalHours;
        var chargeableHours = Math.Max(0m, Math.Ceiling(totalHours - freeHours));
        return chargeableHours * hourlyRate;
    }

    public bool ValidateManeuverVoucherReconciliation(decimal voucherAmount, decimal invoiceAmount, decimal variance, out string validationError)
    {
        if (Math.Abs(variance) > MaxAllowedVarianceForManeuverReconciliation)
        {
            validationError = $"La discrepancia (${Math.Abs(variance):N2}) supera la tolerancia permitida (${MaxAllowedVarianceForManeuverReconciliation:N2}).";
            return false;
        }

        validationError = string.Empty;
        return true;
    }

    public bool CanAuthorizeVehicleExit(YardVehicleStayRecord stay, out string validationError)
    {
        if (stay.Status == "HOLD")
        {
            validationError = "La unidad se encuentra retenida administrativamente o por seguridad patrimonial.";
            return false;
        }

        if (string.IsNullOrWhiteSpace(stay.SecuritySealNumberOut) && stay.VehicleType == "TRAILER")
        {
            validationError = "El remolque requiere registro de sello de seguridad de salida.";
            return false;
        }

        validationError = string.Empty;
        return true;
    }
}

public class StrictProfileYardYmsPolicy : IYardYmsPolicy
{
    public int CompanyId { get; set; } = TenantPolicyDefaults.SpecializedProfileId;
    public int StandardFreeStayHours => 2;
    public decimal HourlyDemurrageStayRate => 500.00m;
    public bool RequiresCipat17Points => true;
    public decimal MaxAllowedVarianceForManeuverReconciliation => 0.00m; 
    public bool RequiresHmacDigitalSignature => true;

    public decimal CalculateStayCost(DateTime entryUtc, DateTime? exitUtc, int freeHours, decimal hourlyRate)
    {
        var effectiveEnd = exitUtc ?? DateTime.UtcNow;
        if (effectiveEnd <= entryUtc) return 0m;

        var totalHours = (decimal)(effectiveEnd - entryUtc).TotalHours;
        var chargeableHours = Math.Max(0m, Math.Ceiling(totalHours - freeHours));
        return chargeableHours * hourlyRate;
    }

    public bool ValidateManeuverVoucherReconciliation(decimal voucherAmount, decimal invoiceAmount, decimal variance, out string validationError)
    {
        if (Math.Abs(variance) > MaxAllowedVarianceForManeuverReconciliation)
        {
            validationError = $"Política Seguridad Estricta: Discrepancia no permitida (${variance:N2}). Se exige tolerancia cero ($0.00).";
            return false;
        }

        validationError = string.Empty;
        return true;
    }

    public bool CanAuthorizeVehicleExit(YardVehicleStayRecord stay, out string validationError)
    {
        if (stay.Status == "HOLD")
        {
            validationError = "Unidad en retención preventiva por auditoría Seguridad o falta de pago.";
            return false;
        }

        if (!stay.HasCipatInspection)
        {
            validationError = "Requiere inspección física obligatoria de 17 puntos Seguridad antes de la salida.";
            return false;
        }

        if (string.IsNullOrWhiteSpace(stay.SecuritySealNumberOut))
        {
            validationError = "Sello fiscal / alta seguridad ISO 17712 mandatorio para salida.";
            return false;
        }

        validationError = string.Empty;
        return true;
    }
}
