using System;
using Vortex.Domain.Entities;

namespace Vortex.Domain.Policies;

public interface IDriverSettlementPayrollPolicy
{
    int CompanyId { get; }
    string PolicyName { get; }
    bool RequiresPhysicalPodBeforeSettlement { get; }
    decimal MaxDeductionsPercentageOfGross { get; }
    decimal DieselBonusYieldThresholdKmPerLiter { get; }
    bool RequiresDualAuthorizationForDisbursement { get; }
    decimal DualAuthorizationThresholdAmount { get; }

    bool ValidateSettlementAuthorization(DriverPayrollSettlement settlement, out string validationError);
    decimal CalculateDieselPerformanceBonus(decimal actualYield, decimal targetYield, decimal actualLiters, decimal dieselPrice);
}

public class DefaultDriverSettlementPayrollPolicy : IDriverSettlementPayrollPolicy
{
    public int CompanyId { get; set; } = TenantPolicyDefaults.StandardProfileId;
    public string PolicyName => "DefaultDriverSettlementPayrollPolicy";
    public bool RequiresPhysicalPodBeforeSettlement => false;
    public decimal MaxDeductionsPercentageOfGross => 0.30m; 
    public decimal DieselBonusYieldThresholdKmPerLiter => 2.20m;
    public bool RequiresDualAuthorizationForDisbursement => false;
    public decimal DualAuthorizationThresholdAmount => 25000.00m;

    public bool ValidateSettlementAuthorization(DriverPayrollSettlement settlement, out string validationError)
    {
        validationError = string.Empty;

        if (settlement == null)
        {
            validationError = "La liquidación especificada es nula.";
            return false;
        }

        if (settlement.TotalPerceptions <= 0)
        {
            validationError = "La liquidación debe contener percepciones positivas devengadas.";
            return false;
        }

        var maxAllowedDeductions = settlement.TotalPerceptions * MaxDeductionsPercentageOfGross;
        var operationalDeductions = settlement.YardAndDamageDeductions + settlement.PersonalLoanDeductions;
        if (operationalDeductions > maxAllowedDeductions)
        {
            validationError = $"Las deducciones de daños y préstamos (${operationalDeductions:N2}) exceden el tope legal LFT permitido del 30% (${maxAllowedDeductions:N2}).";
            return false;
        }

        if (settlement.NetPayableAmount < 0)
        {
            validationError = "El importe neto a pagar no puede ser negativo. Se debe generar saldo pendiente diferido.";
            return false;
        }

        return true;
    }

    public decimal CalculateDieselPerformanceBonus(decimal actualYield, decimal targetYield, decimal actualLiters, decimal dieselPrice)
    {
        if (actualYield <= targetYield || actualYield < DieselBonusYieldThresholdKmPerLiter)
            return 0.0m;

        var expectedLiters = targetYield > 0 ? (actualLiters * (actualYield / targetYield)) : actualLiters;
        var savedLiters = Math.Max(0.0m, expectedLiters - actualLiters);
        var bonus = Math.Round(savedLiters * dieselPrice * 0.10m, 2);
        return bonus;
    }
}

public class StrictProfileDriverSettlementPayrollPolicy : IDriverSettlementPayrollPolicy
{
    public int CompanyId { get; set; } = TenantPolicyDefaults.SpecializedProfileId;
    public string PolicyName => "StrictProfileDriverSettlementPayrollPolicy";
    public bool RequiresPhysicalPodBeforeSettlement => true;
    public decimal MaxDeductionsPercentageOfGross => 0.25m; 
    public decimal DieselBonusYieldThresholdKmPerLiter => 2.45m;
    public bool RequiresDualAuthorizationForDisbursement => true;
    public decimal DualAuthorizationThresholdAmount => 0.00m; 

    public bool ValidateSettlementAuthorization(DriverPayrollSettlement settlement, out string validationError)
    {
        validationError = string.Empty;

        if (settlement == null)
        {
            validationError = "La liquidación especificada es nula.";
            return false;
        }

        if (settlement.TotalPerceptions <= 0)
        {
            validationError = "La política especializada requiere al menos un viaje con flete devengado y percepciones registradas.";
            return false;
        }

        if (RequiresPhysicalPodBeforeSettlement && settlement.DocumentAudits != null && settlement.DocumentAudits.Count > 0)
        {
            var hasUnreceivedPod = false;
            foreach (var doc in settlement.DocumentAudits)
            {
                if (doc.DocumentType == "POD_FIRMADO_CLIENTE" && (!doc.IsPhysicallyReceived || !doc.IsApprovedForSettlement))
                {
                    hasUnreceivedPod = true;
                    break;
                }
            }

            if (hasUnreceivedPod)
            {
                validationError = "No se puede autorizar la liquidación porque existen viajes con acuse de recibo (POD) pendiente de recepción y validación documental.";
                return false;
            }
        }

        var maxAllowedDeductions = settlement.TotalPerceptions * MaxDeductionsPercentageOfGross;
        var operationalDeductions = settlement.YardAndDamageDeductions + settlement.PersonalLoanDeductions;
        if (operationalDeductions > maxAllowedDeductions)
        {
            validationError = $"Las deducciones operativas (${operationalDeductions:N2}) exceden el tope restrictivo del 25% (${maxAllowedDeductions:N2}).";
            return false;
        }

        if (settlement.NetPayableAmount < 0)
        {
            validationError = "La política especializada prohíbe liquidaciones con saldo negativo.";
            return false;
        }

        return true;
    }

    public decimal CalculateDieselPerformanceBonus(decimal actualYield, decimal targetYield, decimal actualLiters, decimal dieselPrice)
    {
        if (actualYield <= targetYield || actualYield < DieselBonusYieldThresholdKmPerLiter)
            return 0.0m;

        var expectedLiters = targetYield > 0 ? (actualLiters * (actualYield / targetYield)) : actualLiters;
        var savedLiters = Math.Max(0.0m, expectedLiters - actualLiters);
        var bonus = Math.Round(savedLiters * dieselPrice * 0.15m, 2);
        return bonus;
    }
}
