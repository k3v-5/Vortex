using Vortex.Domain.Entities;

namespace Vortex.Domain.Policies;

public interface IExtraordinaryExpensePolicy
{
    decimal AutoApprovalMaxAmount { get; }
    bool AllowSimplifiedTaxReceiptRmf { get; }
    bool RequiresActiveTripForManeuver { get; }
    decimal MaxInvoiceVarianceAmount { get; }
    decimal DualApprovalThresholdAmount { get; }
    bool RequiresXmlInvoiceForExpensesOver(decimal amount);
    bool CanAutoAuthorize(decimal amount, string category);
    bool IsManeuverVoucherValid(ManeuverVoucher voucher, out string validationError);
    bool IsReconciliationAcceptable(decimal voucherAmount, decimal invoiceAmount, out string validationError);
}

public class DefaultExtraordinaryExpensePolicy : IExtraordinaryExpensePolicy
{
    public decimal AutoApprovalMaxAmount => 1500m;
    public bool AllowSimplifiedTaxReceiptRmf => true;
    public bool RequiresActiveTripForManeuver => false; 
    public decimal MaxInvoiceVarianceAmount => 100m;
    public decimal DualApprovalThresholdAmount => 10000m;

    public bool RequiresXmlInvoiceForExpensesOver(decimal amount) => amount > 3000m;

    public bool CanAutoAuthorize(decimal amount, string category)
    {

        if (category == "Bascula" || category == "Pension")
        {
            return amount <= AutoApprovalMaxAmount;
        }
        return amount <= 500m;
    }

    public bool IsManeuverVoucherValid(ManeuverVoucher voucher, out string validationError)
    {
        validationError = string.Empty;
        if (voucher.Amount <= 0)
        {
            validationError = "El importe del vale de maniobra debe ser mayor a 0.";
            return false;
        }
        if (voucher.VendorId <= 0)
        {
            validationError = "Debe especificar un proveedor válido de maniobras.";
            return false;
        }
        return true;
    }

    public bool IsReconciliationAcceptable(decimal voucherAmount, decimal invoiceAmount, out string validationError)
    {
        validationError = string.Empty;
        var variance = Math.Abs(voucherAmount - invoiceAmount);
        if (variance > MaxInvoiceVarianceAmount)
        {
            validationError = $"La discrepancia de ${variance:N2} excede la tolerancia permitida de ${MaxInvoiceVarianceAmount:N2}.";
            return false;
        }
        return true;
    }
}

public class StrictProfileExtraordinaryExpensePolicy : IExtraordinaryExpensePolicy
{
    public decimal AutoApprovalMaxAmount => 0m; 
    public bool AllowSimplifiedTaxReceiptRmf => false;
    public bool RequiresActiveTripForManeuver => true; 
    public decimal MaxInvoiceVarianceAmount => 0m; 
    public decimal DualApprovalThresholdAmount => 5000m;

    public bool RequiresXmlInvoiceForExpensesOver(decimal amount) => amount > 500m;

    public bool CanAutoAuthorize(decimal amount, string category) => false; 

    public bool IsManeuverVoucherValid(ManeuverVoucher voucher, out string validationError)
    {
        validationError = string.Empty;
        if (voucher.Amount <= 0)
        {
            validationError = "El importe del vale de maniobra debe ser mayor a 0.";
            return false;
        }
        if (voucher.VendorId <= 0)
        {
            validationError = "Debe especificar un proveedor de maniobras homologado y auditado Seguridad.";
            return false;
        }
        if (RequiresActiveTripForManeuver && string.IsNullOrWhiteSpace(voucher.TripFolio))
        {
            validationError = "Bajo política corporativa estricta es obligatorio vincular el vale de maniobra a un folio de viaje activo verificado.";
            return false;
        }
        return true;
    }

    public bool IsReconciliationAcceptable(decimal voucherAmount, decimal invoiceAmount, out string validationError)
    {
        validationError = string.Empty;
        var variance = Math.Abs(voucherAmount - invoiceAmount);
        if (variance > MaxInvoiceVarianceAmount)
        {
            validationError = $"Bajo política corporativa estricta la discrepancia debe ser 0.00. Se detectó una diferencia de ${variance:N2}.";
            return false;
        }
        return true;
    }
}
