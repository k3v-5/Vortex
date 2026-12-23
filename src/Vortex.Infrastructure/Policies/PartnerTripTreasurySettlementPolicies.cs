using System;
using Vortex.Common.Results;
using Vortex.Domain.Entities;
using Vortex.Domain.Policies;

namespace Vortex.Infrastructure.Policies;

public class DefaultPartnerTripTreasurySettlementPolicy : IPartnerTripTreasurySettlementPolicy
{
    private const decimal DualApprovalThreshold = 50000m;

    public Result<bool> ValidateSettlementAuthorization(PartnerTripSettlement settlement, decimal authorizedAmount, int userId, string userRole)
    {
        if (settlement == null)
            return Result<bool>.Failure("La liquidación especificada no existe.");

        if (settlement.NetPayableAmount <= 0)
            return Result<bool>.Failure("El saldo neto a liquidar debe ser mayor a cero.");

        if (settlement.NetPayableAmount > DualApprovalThreshold && userRole != "DIRECCION" && userRole != "DIRECTOR_ALL")
        {
            return Result<bool>.Failure($"La liquidación excede el umbral de ${DualApprovalThreshold:N2} MXN y requiere aprobación de Dirección General.");
        }

        return Result<bool>.Success(true);
    }

    public decimal CalculateWithholdingTax(decimal grossAmount, string recipientType)
    {
        if (grossAmount <= 0) return 0m;
        return Math.Round(grossAmount * 0.0125m, 2, MidpointRounding.AwayFromZero);
    }

    public bool RequiresDualAuthorization(PartnerTripSettlement settlement)
    {
        return settlement.NetPayableAmount > DualApprovalThreshold;
    }

    public string GetPreferredBankLayoutFormat()
    {
        return "BBVA_MULTICASH";
    }

    public bool RequiresExpenseXmlValidation()
    {
        return false;
    }
}

public class StrictProfilePartnerTripTreasurySettlementPolicy : IPartnerTripTreasurySettlementPolicy
{
    private const decimal DualApprovalThreshold = 30000m;

    public Result<bool> ValidateSettlementAuthorization(PartnerTripSettlement settlement, decimal authorizedAmount, int userId, string userRole)
    {
        if (settlement == null)
            return Result<bool>.Failure("La liquidación especificada no existe.");

        if (settlement.NetPayableAmount <= 0)
            return Result<bool>.Failure("El saldo neto a liquidar debe ser estrictamente positivo.");

        foreach (var deduction in settlement.Deductions)
        {
            if (deduction.IsDeductible && string.IsNullOrWhiteSpace(deduction.TaxVoucherUuid))
            {
                return Result<bool>.Failure($"El gasto '{deduction.ExpenseConceptName}' con folio '{deduction.VoucherFolio}' carece de UUID fiscal del SAT obligatorio.");
            }
        }

        if (settlement.NetPayableAmount > DualApprovalThreshold && userRole != "DIRECCION" && userRole != "DIRECTOR_ALL")
        {
            return Result<bool>.Failure($"Liquidaciones superiores a ${DualApprovalThreshold:N2} MXN bajo política especializada requieren visado de Dirección Ejecutiva.");
        }

        return Result<bool>.Success(true);
    }

    public decimal CalculateWithholdingTax(decimal grossAmount, string recipientType)
    {
        if (grossAmount <= 0) return 0m;
        if (recipientType == "MORAL_FLETES")
        {
            return Math.Round(grossAmount * 0.04m, 2, MidpointRounding.AwayFromZero);
        }
        return Math.Round(grossAmount * 0.0125m, 2, MidpointRounding.AwayFromZero);
    }

    public bool RequiresDualAuthorization(PartnerTripSettlement settlement)
    {
        return settlement.NetPayableAmount > DualApprovalThreshold;
    }

    public string GetPreferredBankLayoutFormat()
    {
        return "SANTANDER_SPID";
    }

    public bool RequiresExpenseXmlValidation()
    {
        return true;
    }
}
