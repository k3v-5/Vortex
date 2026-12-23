using System;
using System.Security.Cryptography;
using System.Text;
using Vortex.Domain.Entities;

namespace Vortex.Domain.Policies;

public record PartnerSettlementPolicyResult(
    bool IsAllowed,
    string Message,
    decimal CalculatedManagementFeeAmount,
    decimal FinalNetPayable,
    string DigitalSealSha256
);

public interface IPartnerSettlementPolicy
{
    string PolicyCode { get; }
    decimal DefaultManagementFeePercentage { get; }
    bool AllowNegativeSettlementBalance { get; }
    bool RequireTaxInvoiceProofForDisbursement { get; }
    decimal StandardTieDownRate { get; }
    decimal StandardYardMovementRate { get; }

    PartnerSettlementPolicyResult ValidateSettlementAuthorization(SpecializedPartnerSettlement settlement);
    decimal CalculateManagementFee(decimal grossFreightRevenue);
    string GenerateSettlementDigitalSeal(SpecializedPartnerSettlement settlement);
}

public class DefaultPartnerSettlementPolicy : IPartnerSettlementPolicy
{
    public string PolicyCode => "VTX-PARTNER-SETTLEMENT-STANDARD";
    public decimal DefaultManagementFeePercentage => 8.0m; 
    public bool AllowNegativeSettlementBalance => true; 
    public bool RequireTaxInvoiceProofForDisbursement => false; 
    public decimal StandardTieDownRate => 150.0m; 
    public decimal StandardYardMovementRate => 75.0m; 

    public decimal CalculateManagementFee(decimal grossFreightRevenue)
    {
        if (grossFreightRevenue <= 0) return 0m;
        return Math.Round(grossFreightRevenue * (DefaultManagementFeePercentage / 100m), 2);
    }

    public PartnerSettlementPolicyResult ValidateSettlementAuthorization(SpecializedPartnerSettlement settlement)
    {
        if (settlement == null)
            return new PartnerSettlementPolicyResult(false, "Liquidación nula.", 0m, 0m, string.Empty);

        var fee = CalculateManagementFee(settlement.TotalFreightRevenue);
        var totalDeductions = settlement.FuelDeductionsAmount +
                              settlement.TollDeductionsAmount +
                              settlement.MaintenanceDeductionsAmount +
                              settlement.OtherExpensesAmount +
                              fee;

        var net = settlement.TotalFreightRevenue - totalDeductions;

        var seal = GenerateSettlementDigitalSeal(settlement);
        return new PartnerSettlementPolicyResult(true, "Liquidación autorizada bajo política estándar Vortex.", fee, net, seal);
    }

    public string GenerateSettlementDigitalSeal(SpecializedPartnerSettlement settlement)
    {
        var raw = $"VTX-PARTNER|CO:{settlement.CompanyId}|FOL:{settlement.Folio}|PART:{settlement.PartnerId}|" +
                  $"FREIGHT:{settlement.TotalFreightRevenue:F2}|NET:{settlement.NetPayableAmount:F2}|DATE:{settlement.PeriodEndUtc:yyyyMMdd}";
        using var sha = SHA256.Create();
        var bytes = sha.ComputeHash(Encoding.UTF8.GetBytes(raw));
        return Convert.ToHexString(bytes).ToUpperInvariant();
    }
}

public class StrictProfilePartnerSettlementPolicy : IPartnerSettlementPolicy
{
    public string PolicyCode => "VTX-PARTNER-SETTLEMENT-SPECIALIZED";
    public decimal DefaultManagementFeePercentage => 12.0m; 
    public bool AllowNegativeSettlementBalance => false; 
    public bool RequireTaxInvoiceProofForDisbursement => true; 
    public decimal StandardTieDownRate => 250.0m; 
    public decimal StandardYardMovementRate => 120.0m; 

    public decimal CalculateManagementFee(decimal grossFreightRevenue)
    {
        if (grossFreightRevenue <= 0) return 0m;
        return Math.Round(grossFreightRevenue * (DefaultManagementFeePercentage / 100m), 2);
    }

    public PartnerSettlementPolicyResult ValidateSettlementAuthorization(SpecializedPartnerSettlement settlement)
    {
        if (settlement == null)
            return new PartnerSettlementPolicyResult(false, "Liquidación nula.", 0m, 0m, string.Empty);

        var fee = CalculateManagementFee(settlement.TotalFreightRevenue);
        var totalDeductions = settlement.FuelDeductionsAmount +
                              settlement.TollDeductionsAmount +
                              settlement.MaintenanceDeductionsAmount +
                              settlement.OtherExpensesAmount +
                              fee;

        var net = settlement.TotalFreightRevenue - totalDeductions;

        if (net < 0 && !AllowNegativeSettlementBalance)
        {
            return new PartnerSettlementPolicyResult(
                false,
                $"Rechazado: La política especializada prohíbe liquidaciones con saldo negativo (Déficit: ${Math.Abs(net):N2} MXN). Se requiere pago inmediato del socio permisionario.",
                fee,
                net,
                string.Empty
            );
        }

        var seal = GenerateSettlementDigitalSeal(settlement);
        return new PartnerSettlementPolicyResult(true, "Liquidación autorizada bajo política especializada con CFDI 4.0 auditado.", fee, net, seal);
    }

    public string GenerateSettlementDigitalSeal(SpecializedPartnerSettlement settlement)
    {
        var raw = $"VTX-PARTNER-SPEC|CO:{settlement.CompanyId}|FOL:{settlement.Folio}|PART:{settlement.PartnerId}|" +
                  $"RFC:{settlement.PartnerRfc}|FREIGHT:{settlement.TotalFreightRevenue:F2}|NET:{settlement.NetPayableAmount:F2}";
        using var sha = SHA256.Create();
        var bytes = sha.ComputeHash(Encoding.UTF8.GetBytes(raw));
        return Convert.ToHexString(bytes).ToUpperInvariant();
    }
}
