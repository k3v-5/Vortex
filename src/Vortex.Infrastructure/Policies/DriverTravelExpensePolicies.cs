using System;
using Vortex.Domain.Entities;
using Vortex.Domain.Policies;

namespace Vortex.Infrastructure.Policies;

public class DefaultDriverTravelExpensePolicy : IDriverTravelExpensePolicy
{
    public decimal MaxDailyFoodAllowance => 500.00m;
    public decimal MaxDailyLodgingAllowance => 1000.00m;
    public decimal MaxNonInvoicedPercentage => 0.20m;
    public bool AllowSimplifiedTicketsWithoutRfc => true;
    public bool BlockNewAdvanceIfUnsettledExist => false;

    public (bool IsValid, string Message) ValidateAdvanceRequest(DriverTravelAdvance advance, int existingUnsettledCount)
    {
        if (advance.RequestedAmount <= 0)
        {
            return (false, "El importe solicitado de viáticos debe ser mayor a cero.");
        }

        if (existingUnsettledCount >= 3)
        {
            return (false, $"El operador tiene {existingUnsettledCount} viáticos pendientes de comprobar. Límite máximo estándar es de 2.");
        }

        var days = Math.Max(1, (int)(advance.EstimatedReturnDateUtc - advance.DepartureDateUtc).TotalDays);
        var expectedMax = days * (MaxDailyFoodAllowance + MaxDailyLodgingAllowance) + 3000m; 
        if (advance.RequestedAmount > expectedMax * 2m)
        {
            return (false, $"El importe solicitado (${advance.RequestedAmount:N2}) excede sustancialmente el estimado tabulado para {days} días (${expectedMax:N2}).");
        }

        return (true, string.Empty);
    }

    public (bool IsValid, string Message) ValidateExpenseProof(TravelExpenseProof proof, DriverTravelAdvance advance)
    {
        if (proof.TotalAmount <= 0)
        {
            return (false, "El importe del comprobante debe ser mayor a cero.");
        }

        if (proof.DocumentType == "CFDI_FACTURA" && string.IsNullOrWhiteSpace(proof.FiscalUuid))
        {
            return (false, "Los comprobantes de tipo Factura CFDI requieren un UUID fiscal válido.");
        }

        if (!AllowSimplifiedTicketsWithoutRfc && proof.DocumentType == "TICKET_SIMPLIFICADO")
        {
            return (false, "No se permiten tickets simplificados sin RFC bajo esta política.");
        }

        return (true, string.Empty);
    }

    public (bool CanClose, string Message) ValidateAdvanceLiquidation(DriverTravelAdvance advance, decimal totalVerified)
    {
        if (advance.Status == DriverAdvanceStatus.LIQUIDADO)
        {
            return (false, "El anticipo ya se encuentra liquidado previamente.");
        }

        if (advance.Status == DriverAdvanceStatus.CANCELADO)
        {
            return (false, "No se puede liquidar un anticipo cancelado.");
        }

        return (true, string.Empty);
    }
}

public class StrictProfileDriverTravelExpensePolicy : IDriverTravelExpensePolicy
{
    public decimal MaxDailyFoodAllowance => 400.00m;
    public decimal MaxDailyLodgingAllowance => 850.00m;
    public decimal MaxNonInvoicedPercentage => 0.00m; 
    public bool AllowSimplifiedTicketsWithoutRfc => false;
    public bool BlockNewAdvanceIfUnsettledExist => true;

    public (bool IsValid, string Message) ValidateAdvanceRequest(DriverTravelAdvance advance, int existingUnsettledCount)
    {
        if (advance.RequestedAmount <= 0)
        {
            return (false, "El importe solicitado de viáticos debe ser mayor a cero.");
        }

        if (BlockNewAdvanceIfUnsettledExist && existingUnsettledCount > 0)
        {
            return (false, $"Política estricta: El operador cuenta con {existingUnsettledCount} viático(s) pendiente(s) de comprobar. No se autoriza nueva dispersión.");
        }

        var days = Math.Max(1, (int)(advance.EstimatedReturnDateUtc - advance.DepartureDateUtc).TotalDays);
        var expectedMax = days * (MaxDailyFoodAllowance + MaxDailyLodgingAllowance) + 2000m;
        if (advance.RequestedAmount > expectedMax)
        {
            return (false, $"Importe solicitado (${advance.RequestedAmount:N2}) supera el límite estricto tabulado (${expectedMax:N2}) para {days} días.");
        }

        return (true, string.Empty);
    }

    public (bool IsValid, string Message) ValidateExpenseProof(TravelExpenseProof proof, DriverTravelAdvance advance)
    {
        if (proof.TotalAmount <= 0)
        {
            return (false, "El importe del comprobante debe ser mayor a cero.");
        }

        if (proof.DocumentType != "CFDI_FACTURA")
        {
            return (false, "Política de Cero Comprobantes Informales: Todo gasto debe ampararse con Factura CFDI 4.0 timbrada.");
        }

        if (string.IsNullOrWhiteSpace(proof.FiscalUuid) || proof.FiscalUuid.Length < 32)
        {
            return (false, "El UUID fiscal del CFDI es inválido o se encuentra incompleto.");
        }

        if (string.IsNullOrWhiteSpace(proof.SupplierRfc) || proof.SupplierRfc.Length < 12)
        {
            return (false, "El RFC del proveedor emisor del CFDI es obligatorio y debe tener formato válido.");
        }

        return (true, string.Empty);
    }

    public (bool CanClose, string Message) ValidateAdvanceLiquidation(DriverTravelAdvance advance, decimal totalVerified)
    {
        if (advance.Status == DriverAdvanceStatus.LIQUIDADO)
        {
            return (false, "El anticipo ya se encuentra liquidado previamente.");
        }

        if (advance.Status == DriverAdvanceStatus.CANCELADO)
        {
            return (false, "No se puede liquidar un anticipo cancelado.");
        }

        var balance = advance.DisbursedAmount - totalVerified;
        if (balance > 100.00m)
        {
            return (false, $"Existe un saldo no comprobado de ${balance:N2} MXN a favor de la empresa. Se requiere comprobante adicional o depósito de devolución de remanente para cerrar.");
        }

        return (true, string.Empty);
    }
}
