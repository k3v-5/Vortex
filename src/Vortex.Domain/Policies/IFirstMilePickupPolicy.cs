using System;
using Vortex.Domain.Entities;

namespace Vortex.Domain.Policies;

public interface IFirstMilePickupPolicy
{
    int CompanyId { get; }
    decimal VolumetricDivisor { get; }
    int FreeWaitMinutesDefault { get; }
    decimal DetentionFeePerHourDefault { get; }
    decimal HighValueThresholdForPhotoEvidence { get; }

    decimal CalculateVolumetricWeight(decimal lengthCm, decimal widthCm, decimal heightCm);
    decimal CalculateBillableWeight(decimal grossWeightKg, decimal volumetricWeightKg);
    decimal CalculateDetentionFee(int totalWaitMinutes, int freeWaitMinutes, decimal hourlyFee);
    bool RequiresMandatoryEvidencePhoto(decimal declaredCommercialValue);
    bool CanFinalizePickup(FirstMilePickupOrder order, out string reason);
}

public class DefaultFirstMilePickupPolicy : IFirstMilePickupPolicy
{
    public int CompanyId { get; set; } = TenantPolicyDefaults.StandardProfileId; 
    public decimal VolumetricDivisor => 5000m; 
    public int FreeWaitMinutesDefault => 45;
    public decimal DetentionFeePerHourDefault => 450m;
    public decimal HighValueThresholdForPhotoEvidence => 50000m;

    public decimal CalculateVolumetricWeight(decimal lengthCm, decimal widthCm, decimal heightCm)
    {
        if (lengthCm <= 0 || widthCm <= 0 || heightCm <= 0) return 0m;
        var volume = lengthCm * widthCm * heightCm;
        return Math.Round(volume / VolumetricDivisor, 2, MidpointRounding.AwayFromZero);
    }

    public decimal CalculateBillableWeight(decimal grossWeightKg, decimal volumetricWeightKg)
    {
        return Math.Max(grossWeightKg, volumetricWeightKg);
    }

    public decimal CalculateDetentionFee(int totalWaitMinutes, int freeWaitMinutes, decimal hourlyFee)
    {
        var excessMinutes = totalWaitMinutes - freeWaitMinutes;
        if (excessMinutes <= 0) return 0m;

        var hours = (decimal)excessMinutes / 60m;
        return Math.Round(hours * hourlyFee, 2, MidpointRounding.AwayFromZero);
    }

    public bool RequiresMandatoryEvidencePhoto(decimal declaredCommercialValue)
    {
        return declaredCommercialValue >= HighValueThresholdForPhotoEvidence;
    }

    public bool CanFinalizePickup(FirstMilePickupOrder order, out string reason)
    {
        if (order.Packages == null || order.Packages.Count == 0)
        {
            reason = "No se puede completar una recolección sin al menos un bulto o guía amparada.";
            return false;
        }

        reason = string.Empty;
        return true;
    }
}

public class StrictProfileFirstMilePickupPolicy : IFirstMilePickupPolicy
{
    public int CompanyId { get; set; } = TenantPolicyDefaults.SpecializedProfileId; 
    public decimal VolumetricDivisor => 4500m; 
    public int FreeWaitMinutesDefault => 30; 
    public decimal DetentionFeePerHourDefault => 750m; 
    public decimal HighValueThresholdForPhotoEvidence => 25000m; 

    public decimal CalculateVolumetricWeight(decimal lengthCm, decimal widthCm, decimal heightCm)
    {
        if (lengthCm <= 0 || widthCm <= 0 || heightCm <= 0) return 0m;
        var volume = lengthCm * widthCm * heightCm;
        return Math.Round(volume / VolumetricDivisor, 2, MidpointRounding.AwayFromZero);
    }

    public decimal CalculateBillableWeight(decimal grossWeightKg, decimal volumetricWeightKg)
    {
        return Math.Max(grossWeightKg, volumetricWeightKg);
    }

    public decimal CalculateDetentionFee(int totalWaitMinutes, int freeWaitMinutes, decimal hourlyFee)
    {
        var excessMinutes = totalWaitMinutes - freeWaitMinutes;
        if (excessMinutes <= 0) return 0m;

        var hours = (decimal)excessMinutes / 60m;
        return Math.Round(hours * hourlyFee, 2, MidpointRounding.AwayFromZero);
    }

    public bool RequiresMandatoryEvidencePhoto(decimal declaredCommercialValue)
    {
        return declaredCommercialValue >= HighValueThresholdForPhotoEvidence;
    }

    public bool CanFinalizePickup(FirstMilePickupOrder order, out string reason)
    {
        if (order.Packages == null || order.Packages.Count == 0)
        {
            reason = "Seguridad: Se requiere al menos un paquete con código de barras registrado.";
            return false;
        }

        foreach (var pkg in order.Packages)
        {
            if (!pkg.IsScannedAtPickup)
            {
                reason = $"Seguridad: El bulto {pkg.WaybillTrackingCode} debe ser escaneado con código de barras antes de completar la custodia.";
                return false;
            }
        }

        reason = string.Empty;
        return true;
    }
}
