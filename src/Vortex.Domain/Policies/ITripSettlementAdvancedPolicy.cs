using System;

namespace Vortex.Domain.Policies;

public interface ITripSettlementAdvancedPolicy
{
    string PolicyName { get; }
    decimal DefaultCommissionRate { get; }
    decimal EmptyKilometerRate { get; }
    decimal DieselBonusTargetKmPerLiter { get; }
    decimal DieselBonusAmount { get; }
    decimal PartnerManagementFeeRate { get; }
    decimal PartnerIvaRetentionRate { get; }
    decimal DualAuthorizationThreshold { get; }
    bool StrictReopeningControlRequired { get; }

    (bool IsEligible, decimal BonusAmount, string Reason) EvaluateFuelBonus(decimal fuelEfficiencyKmPerLiter, decimal totalDistanceKm);
    (bool RequiresDualAuth, string? ErrorCode) EvaluateSettlementAuthorization(decimal netPayableAmount);
    (bool IsAllowed, string? ErrorCode, string? ErrorMessage) ValidateReopening(string userRole, bool isDirectorApproved);
}

public class DefaultTripSettlementAdvancedPolicy : ITripSettlementAdvancedPolicy
{
    public string PolicyName => "Políticas Estándar de Liquidación de Viajes y Socios (Nacional)";
    public decimal DefaultCommissionRate => 0.15m; 
    public decimal EmptyKilometerRate => 1.80m; 
    public decimal DieselBonusTargetKmPerLiter => 2.45m;
    public decimal DieselBonusAmount => 500.00m;
    public decimal PartnerManagementFeeRate => 0.10m; 
    public decimal PartnerIvaRetentionRate => 0.04m; 
    public decimal DualAuthorizationThreshold => 35000.00m; 
    public bool StrictReopeningControlRequired => false;

    public (bool IsEligible, decimal BonusAmount, string Reason) EvaluateFuelBonus(decimal fuelEfficiencyKmPerLiter, decimal totalDistanceKm)
    {
        if (totalDistanceKm < 200m)
            return (false, 0m, "Viaje corto (<200 km), no aplica bono de rendimiento.");

        if (fuelEfficiencyKmPerLiter >= DieselBonusTargetKmPerLiter)
        {
            return (true, DieselBonusAmount, $"Rendimiento de {fuelEfficiencyKmPerLiter:F2} km/lt supera la meta de {DieselBonusTargetKmPerLiter:F2} km/lt.");
        }

        return (false, 0m, $"Rendimiento de {fuelEfficiencyKmPerLiter:F2} km/lt por debajo de meta ({DieselBonusTargetKmPerLiter:F2} km/lt).");
    }

    public (bool RequiresDualAuth, string? ErrorCode) EvaluateSettlementAuthorization(decimal netPayableAmount)
    {
        if (netPayableAmount > DualAuthorizationThreshold)
        {
            return (true, "SETTLEMENT_DUAL_AUTHORIZATION_REQUIRED");
        }
        return (false, null);
    }

    public (bool IsAllowed, string? ErrorCode, string? ErrorMessage) ValidateReopening(string userRole, bool isDirectorApproved)
    {
        return (true, null, null);
    }
}

public class StrictProfileTripSettlementAdvancedPolicy : ITripSettlementAdvancedPolicy
{
    public string PolicyName => "Políticas Especializadas de Liquidación HazMat (Especializada E2)";
    public decimal DefaultCommissionRate => 0.18m; 
    public decimal EmptyKilometerRate => 2.20m; 
    public decimal DieselBonusTargetKmPerLiter => 2.65m;
    public decimal DieselBonusAmount => 1200.00m;
    public decimal PartnerManagementFeeRate => 0.12m; 
    public decimal PartnerIvaRetentionRate => 0.04m; 
    public decimal DualAuthorizationThreshold => 20000.00m; 
    public bool StrictReopeningControlRequired => true;

    public (bool IsEligible, decimal BonusAmount, string Reason) EvaluateFuelBonus(decimal fuelEfficiencyKmPerLiter, decimal totalDistanceKm)
    {
        if (totalDistanceKm < 300m)
            return (false, 0m, "Ruta especializada (<300 km), no califica para bono de rendimiento.");

        if (fuelEfficiencyKmPerLiter >= DieselBonusTargetKmPerLiter)
        {
            return (true, DieselBonusAmount, $"Auditoría ECM: Rendimiento de {fuelEfficiencyKmPerLiter:F2} km/lt supera la meta de {DieselBonusTargetKmPerLiter:F2} km/lt con telemetría certificada.");
        }

        return (false, 0m, $"Rendimiento insuficiente ({fuelEfficiencyKmPerLiter:F2} km/lt vs {DieselBonusTargetKmPerLiter:F2} km/lt requerido en E2).");
    }

    public (bool RequiresDualAuth, string? ErrorCode) EvaluateSettlementAuthorization(decimal netPayableAmount)
    {
        if (netPayableAmount > DualAuthorizationThreshold)
        {
            return (true, "SETTLEMENT_DUAL_AUTHORIZATION_REQUIRED");
        }
        return (false, null);
    }

    public (bool IsAllowed, string? ErrorCode, string? ErrorMessage) ValidateReopening(string userRole, bool isDirectorApproved)
    {
        if (!isDirectorApproved)
        {
            return (false, "SETTLEMENT_REOPENING_REQUIRES_DIRECTOR_APPROVAL",
                "Por política de gobierno corporativo, se prohíbe reabrir o modificar una liquidación cerrada sin la aprobación previa de la Dirección General.");
        }
        return (true, null, null);
    }
}
