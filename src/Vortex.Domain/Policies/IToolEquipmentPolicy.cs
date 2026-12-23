using System;
using System.Collections.Generic;
using Vortex.Domain.Entities;

namespace Vortex.Domain.Policies;

public interface IToolEquipmentPolicy
{
    int CompanyId { get; }
    string PolicyName { get; }
    int GetAuditFrequencyDays();
    decimal GetLossRecoveryPercentage(bool isGrossNegligence);
    int GetMaxPayrollInstallments();
    bool RequiresMdmEnrollmentForMobile();
    bool RequiresImmediateRemoteLockOnLoss();
    IReadOnlyList<string> GetMandatoryCabAccessories();
    decimal CalculatePayrollDeduction(decimal replacementCost, bool isGrossNegligence);
    (bool IsCompliant, string Reason) EvaluateCabCompliance(VehicleAccessoryAuditRecord audit);
}

public class DefaultToolEquipmentPolicy : IToolEquipmentPolicy
{
    public int CompanyId { get; set; } = TenantPolicyDefaults.StandardProfileId;
    public string PolicyName => "Política Estándar Operativa (Vortex Transportes)";

    public int GetAuditFrequencyDays() => 60;

    public decimal GetLossRecoveryPercentage(bool isGrossNegligence)
    {
        return isGrossNegligence ? 0.75m : 0.50m;
    }

    public int GetMaxPayrollInstallments() => 4;

    public bool RequiresMdmEnrollmentForMobile() => false;

    public bool RequiresImmediateRemoteLockOnLoss() => false;

    public IReadOnlyList<string> GetMandatoryCabAccessories() => new[]
    {
        "Extintor PQS 4.5kg",
        "Juego de 3 Triángulos Reflejantes Físico-Mecánica",
        "Cables Pasacorriente Calibre 2",
        "Gata Hidráulica 20T"
    };

    public decimal CalculatePayrollDeduction(decimal replacementCost, bool isGrossNegligence)
    {
        if (replacementCost <= 0) return 0m;
        decimal rate = GetLossRecoveryPercentage(isGrossNegligence);
        return Math.Round(replacementCost * rate, 2, MidpointRounding.AwayFromZero);
    }

    public (bool IsCompliant, string Reason) EvaluateCabCompliance(VehicleAccessoryAuditRecord audit)
    {
        if (audit == null) return (false, "Auditoría nula.");

        if (!audit.HasExtinguisherValid)
            return (false, "Falta extintor vigente o se encuentra vencido conforme a Físico-Mecánica-SCT.");

        if (!audit.HasReflectiveTriangles || audit.ReflectiveTrianglesCount < 3)
            return (false, "Requiere al menos 3 triángulos reflejantes de seguridad.");

        if (!audit.HasJumperCables)
            return (false, "Faltan cables pasacorriente de servicio pesado.");

        if (!audit.HasHydraulicJack)
            return (false, "Falta gata hidráulica para cambio de neumáticos.");

        return (true, "Unidad cumple con el equipamiento básico de seguridad.");
    }
}

public class StrictProfileToolEquipmentPolicy : IToolEquipmentPolicy
{
    public int CompanyId { get; set; } = TenantPolicyDefaults.SpecializedProfileId;
    public string PolicyName => "Política Vortex Logistics Seguridad / HazMat / OEA";

    public int GetAuditFrequencyDays() => 15;

    public decimal GetLossRecoveryPercentage(bool isGrossNegligence)
    {

        return 1.00m;
    }

    public int GetMaxPayrollInstallments() => 2;

    public bool RequiresMdmEnrollmentForMobile() => true;

    public bool RequiresImmediateRemoteLockOnLoss() => true;

    public IReadOnlyList<string> GetMandatoryCabAccessories() => new[]
    {
        "Extintor PQS 4.5kg con Manómetro Certificado",
        "Juego de 3 Triángulos Reflejantes Físico-Mecánica",
        "Cables Pasacorriente Blindados 800A",
        "Gata Hidráulica Botella 30T",
        "Candado Satelital GPS con Precinto Electrónico",
        "Kit de Fugas y Derrames HazMat NOM-005-SCT"
    };

    public decimal CalculatePayrollDeduction(decimal replacementCost, bool isGrossNegligence)
    {
        if (replacementCost <= 0) return 0m;
        decimal rate = GetLossRecoveryPercentage(isGrossNegligence);
        return Math.Round(replacementCost * rate, 2, MidpointRounding.AwayFromZero);
    }

    public (bool IsCompliant, string Reason) EvaluateCabCompliance(VehicleAccessoryAuditRecord audit)
    {
        if (audit == null) return (false, "Auditoría nula.");

        if (!audit.HasExtinguisherValid)
            return (false, "Violación Seguridad: Extintor ausente o vencido.");

        if (!audit.HasReflectiveTriangles || audit.ReflectiveTrianglesCount < 3)
            return (false, "Violación Físico-Mecánica: Faltan triángulos reflejantes reglamentarios (mínimo 3).");

        if (!audit.HasSatellitePadlockGps)
            return (false, "Alerta de Seguridad Patrimonial Seguridad: Candado satelital GPS ausente o inoperativo.");

        if (!audit.HasHazmatSpillKit)
            return (false, "Violación Ambiental / HazMat: Falta kit de contención de derrames químicos en cabina.");

        return (true, "Unidad debidamente equipada y certificada para cruce internacional y transporte seguro.");
    }
}
